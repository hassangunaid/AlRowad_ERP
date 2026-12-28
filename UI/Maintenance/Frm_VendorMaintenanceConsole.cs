using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Data;
using AlRowad_ERP.Infrastructure.Services;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using AlRowad_ERP.UI.Forms.Settings;

namespace AlRowad_ERP.UI.Forms.Maintenance
{
    /// <summary>
    /// وحدة الصيانة الفنية السيادية — خاصة بأفراد الدعم الفني والشركة المصنّعة فقط.
    /// معزولة كلياً عن الشاشة الرئيسية وجلسات المستخدمين وتُفتح حصراً من شاشة تسجيل الدخول.
    /// تضم حالياً الاستعادة الفعلية المحمية وأداة تدوير كلمة سر الصيانة، ومهيّأة للتوسعة
    /// بوحدات تقييم ومطابقة الحسابات والتقييم المخزني والتكاليف.
    /// </summary>
    public partial class Frm_VendorMaintenanceConsole : BaseForm
    {
        private string _localBackupFolder = @"D:\AlRowad_Backups";
        private string _cloudBackupFolder = string.Empty;
        private string _selectedBackupFilePath = string.Empty;
        private List<BackupFileInfoDto> _backupFiles = new List<BackupFileInfoDto>();
        private bool _restorePerformed = false;

        public bool RestorePerformed => _restorePerformed;

        public Frm_VendorMaintenanceConsole()
        {
            InitializeComponent();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadConnectionAndSecurityInfo();
            await LoadBackupFoldersAndRefreshAsync();
        }

        private void LoadConnectionAndSecurityInfo()
        {
            try
            {
                string connStr = DatabaseHelper.GetCurrentConnectionString();
                var builder = new SqlConnectionStringBuilder(connStr);
                string server = string.IsNullOrWhiteSpace(builder.DataSource) ? "—" : builder.DataSource;
                string dbName = string.IsNullOrWhiteSpace(builder.InitialCatalog) ? "—" : builder.InitialCatalog;
                string authMode = builder.IntegratedSecurity ? "مصادقة ويندوز (Windows Auth)" : "مصادقة SQL Server";

                lblEnvBadge.Text = $"الخادم: {server}  |  القاعدة: {dbName}";
                lblConnInfoValue.Text =
                    $"الخادم: {server}\r\n" +
                    $"قاعدة البيانات النشطة: {dbName}\r\n" +
                    $"نمط الاتصال: {authMode}";
            }
            catch (Exception ex)
            {
                lblEnvBadge.Text = "تعذر قراءة بيانات الاتصال";
                lblConnInfoValue.Text = $"تعذر تحليل سلسلة الاتصال: {ex.Message}";
            }

            UpdateSecurityStatusLabel();
        }

        private void UpdateSecurityStatusLabel()
        {
            bool configured = VendorRestoreGuard.IsConfigured();
            lblHashStatusValue.Text = configured
                ? "مضبوط وآمن (PBKDF2-HMAC-SHA256) ✅"
                : "غير مضبوط — البوابة مقفلة افتراضياً ⚠️";
            lblHashStatusValue.ForeColor = configured
                ? System.Drawing.Color.FromArgb(30, 132, 73)
                : System.Drawing.Color.FromArgb(146, 43, 33);
        }

        #region تبويب الاستعادة الفعلية للبيانات

        private async Task LoadBackupFoldersAndRefreshAsync()
        {
            try
            {
                BackupSettingsDto settings = await BackupSettingsRepository.GetActiveSettingsAsync();
                if (settings != null)
                {
                    if (!string.IsNullOrWhiteSpace(settings.BackupPath))
                        _localBackupFolder = settings.BackupPath.Trim();

                    _cloudBackupFolder = settings.CloudBackupEnabled
                        ? (settings.CloudBackupPath ?? string.Empty).Trim()
                        : string.Empty;
                }
            }
            catch (Exception ex)
            {
                AppendLog($"تنبيه: تعذر قراءة مجلدات النسخ من الإعدادات ({ex.Message}). يمكنك اختيار أي ملف .bak يدوياً.");
            }

            RefreshBackupList();
        }

        private void RefreshBackupList()
        {
            _backupFiles = BackupEngine.ListBackupFiles(_localBackupFolder, _cloudBackupFolder);
            dgvBackups.DataSource = null;
            dgvBackups.DataSource = _backupFiles;

            if (_backupFiles.Count > 0)
                SetSelectedBackupFile(_backupFiles[0].FullPath);
            else if (!string.IsNullOrWhiteSpace(_selectedBackupFilePath) && File.Exists(_selectedBackupFilePath))
                SetSelectedBackupFile(_selectedBackupFilePath);
            else
                SetSelectedBackupFile(string.Empty);
        }

        private void SetSelectedBackupFile(string fullPath)
        {
            _selectedBackupFilePath = fullPath ?? string.Empty;
            lblSelectedFile.Text = string.IsNullOrWhiteSpace(_selectedBackupFilePath)
                ? "الملف المختار: — (لم يتم العثور على ملفات .bak؛ استخدم «اختيار ملف .bak آخر...»)"
                : $"الملف المختار: {_selectedBackupFilePath}";

            bool hasFile = !string.IsNullOrWhiteSpace(_selectedBackupFilePath);
            btnVerify.Enabled = hasFile;
            btnLiveRestore.Enabled = hasFile;
        }

        private void SetActionsBusy(bool busy)
        {
            btnRefresh.Enabled = !busy;
            btnBrowseFile.Enabled = !busy;
            btnVerify.Enabled = !busy && !string.IsNullOrWhiteSpace(_selectedBackupFilePath);
            btnLiveRestore.Enabled = !busy && !string.IsNullOrWhiteSpace(_selectedBackupFilePath);
            btnClose.Enabled = !busy;
            UseWaitCursor = busy;
        }

        private void AppendLog(string message)
        {
            if (txtLog == null || txtLog.IsDisposed) return;
            txtLog.AppendText($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}{new string('-', 72)}{Environment.NewLine}");
        }

        private void DgvBackups_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBackups.CurrentRow?.DataBoundItem is BackupFileInfoDto info)
            {
                SetSelectedBackupFile(info.FullPath);
            }
        }

        private async void BtnRefresh_Click(object sender, EventArgs e)
        {
            await LoadBackupFoldersAndRefreshAsync();
            AppendLog($"تم تحديث قائمة ملفات النسخ الاحتياطي. العدد المتاح: {_backupFiles.Count}.");
        }

        private void BtnBrowseFile_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "اختر ملف نسخة احتياطية (*.bak)";
                ofd.Filter = "ملفات النسخ الاحتياطي (*.bak)|*.bak|كل الملفات (*.*)|*.*";
                if (Directory.Exists(_localBackupFolder))
                    ofd.InitialDirectory = _localBackupFolder;

                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    SetSelectedBackupFile(ofd.FileName);
                    AppendLog($"تم اختيار ملف خارجي: {ofd.FileName}");
                }
            }
        }

        private async void BtnVerify_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_selectedBackupFilePath))
            {
                MessageBox.Show("يرجى اختيار ملف نسخة احتياطية (.bak) أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SetActionsBusy(true);
                var result = await BackupEngine.VerifyBackupFileAsync(
                    DatabaseHelper.GetCurrentConnectionString(),
                    _selectedBackupFilePath);

                AppendLog(result.Message);
                MessageBox.Show(
                    result.Message,
                    result.IsValid ? "نجاح فحص النسخة" : "فشل فحص النسخة",
                    MessageBoxButtons.OK,
                    result.IsValid ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                var info = ErrorCatalog.Resolve(ex, "VendorMaintenance.Verify");
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "VendorMaintenance.Verify");
                AppendLog($"خطأ أثناء الفحص [{info.ErrorCode}]: {ex.Message}");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(info), "خطأ فحص النسخة", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetActionsBusy(false);
            }
        }

        private async void BtnLiveRestore_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_selectedBackupFilePath) || !File.Exists(_selectedBackupFilePath))
            {
                MessageBox.Show("يرجى اختيار ملف نسخة احتياطية (.bak) موجود وصالح أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connStr = DatabaseHelper.GetCurrentConnectionString();
            string activeDb = new SqlConnectionStringBuilder(connStr).InitialCatalog;

            using (var confirmDlg = new Frm_VendorRestoreConfirm(activeDb, _selectedBackupFilePath))
            {
                if (confirmDlg.ShowDialog(this) != DialogResult.OK)
                    return;
            }

            try
            {
                SetActionsBusy(true);

                var result = await BackupEngine.RestoreDatabaseWithReplaceAsync(
                    connStr,
                    _selectedBackupFilePath,
                    activeDb,
                    _localBackupFolder);

                if (result.Succeeded)
                {
                    _restorePerformed = true;
                    await TryWriteAuditTrailAsync(connStr, activeDb, _selectedBackupFilePath, result.SafetyBackupPath);
                }

                AppendLog(result.Message);

                if (!result.Succeeded)
                {
                    MessageBox.Show(result.Message, "تعذرت الاستعادة الفعلية", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var restartChoice = MessageBox.Show(
                    result.Message + "\n\nيُنصح بشدة بإعادة تشغيل البرنامج الآن لضمان قراءة الحالة الجديدة.\nهل تريد إعادة تشغيل البرنامج الآن؟",
                    "نجاح الاستعادة الفعلية",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (restartChoice == DialogResult.Yes)
                {
                    Application.Restart();
                }
            }
            catch (Exception ex)
            {
                var info = ErrorCatalog.Resolve(ex, "VendorMaintenance.LiveRestore");
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "VendorMaintenance.LiveRestore");
                AppendLog($"خطأ أثناء الاستعادة الفعلية [{info.ErrorCode}]: {ex.Message}");
                MessageBox.Show(
                    ErrorCatalog.FormatUserMessage(info) + "\n\n" + ex.Message,
                    "فشل الاستعادة الفعلية",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetActionsBusy(false);
            }
        }

        private static async Task TryWriteAuditTrailAsync(
            string connectionString,
            string activeDb,
            string restoredFilePath,
            string safetyBackupPath)
        {
            string summary =
                $"Db={activeDb}; RestoredFile={Path.GetFileName(restoredFilePath)}; " +
                $"SafetyBackup={Path.GetFileName(safetyBackupPath)}; Source=VendorMaintenanceConsole";

            try
            {
                string logDir = Path.GetDirectoryName(safetyBackupPath);
                if (!string.IsNullOrWhiteSpace(logDir) && Directory.Exists(logDir))
                {
                    string auditFile = Path.Combine(logDir, "AlRowad_Restore_Audit.log");
                    File.AppendAllText(auditFile, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] LIVE_RESTORE | {summary}{Environment.NewLine}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[VendorMaintenance] Audit file write failed: {ex.Message}");
            }

            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync();
                    using (var tx = conn.BeginTransaction())
                    {
                        DatabaseHelper.LogAuditTransaction(
                            tx,
                            "Vendor_Maintenance_Console",
                            activeDb,
                            "LIVE_RESTORE",
                            $"SafetyBackup={safetyBackupPath}",
                            $"RestoredFile={restoredFilePath}",
                            "استعادة فعلية من وحدة الصيانة الفنية (لا يتم تسجيل كلمة السر أو البصمة).",
                            null);
                        tx.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[VendorMaintenance] DB audit insert failed: {ex.Message}");
            }
        }

        #endregion

        #region تبويب إعدادات الصيانة والأمان (تدوير كلمة سر الصيانة)

        private void BtnGenerateHash_Click(object sender, EventArgs e)
        {
            string p1 = txtNewVendorPwd.Text;
            string p2 = txtConfirmVendorPwd.Text;

            if (string.IsNullOrEmpty(p1))
            {
                MessageBox.Show("يرجى إدخال كلمة السر الجديدة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewVendorPwd.Focus();
                return;
            }

            if (!string.Equals(p1, p2, StringComparison.Ordinal))
            {
                MessageBox.Show("كلمتا السر غير متطابقتين.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmVendorPwd.Focus();
                return;
            }

            string hash = PasswordHasher.HashPassword(p1);
            txtGeneratedConfigLine.Text = $"<add key=\"{VendorRestoreGuard.ConfigKey}\" value=\"{hash}\" />";
            txtGeneratedConfigLine.Tag = hash;
            txtNewVendorPwd.Clear();
            txtConfirmVendorPwd.Clear();
            btnCopyHash.Enabled = true;
            btnSaveHashToConfig.Enabled = true;
        }

        private void BtnCopyHash_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGeneratedConfigLine.Text))
                return;

            Clipboard.SetText(txtGeneratedConfigLine.Text);
            MessageBox.Show("تم نسخ سطر البصمة إلى الحافظة بنجاح.", "تم النسخ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSaveHashToConfig_Click(object sender, EventArgs e)
        {
            string hash = txtGeneratedConfigLine.Tag as string;
            if (string.IsNullOrWhiteSpace(hash) || !VendorRestoreGuard.IsValidPbkdf2Hash(hash))
            {
                MessageBox.Show("يرجى توليد بصمة جديدة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "سيتم تحديث كلمة سر وحدة الصيانة الفنية داخل ملف إعدادات البرنامج الحالي (AlRowad_ERP.exe.config).\n" +
                "هل أنت متأكد من المتابعة؟",
                "تأكيد تحديث كلمة سر الصيانة",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                VendorRestoreGuard.SaveConfiguredHash(hash);
                UpdateSecurityStatusLabel();
                AppendLog("تم تحديث بصمة كلمة سر وحدة الصيانة الفنية في ملف إعدادات البرنامج بنجاح.");
                MessageBox.Show(
                    "تم حفظ البصمة الجديدة في ملف إعدادات البرنامج بنجاح.\nاحتفظ بكلمة السر الأصلية سراً لدى الشركة المصنّعة.",
                    "تم الحفظ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"تعذر التعديل المباشر على ملف الإعدادات (ربما بسبب صلاحيات المجلد):\n{ex.Message}\n\n" +
                    "يمكنك نسخ السطر يدوياً ووضعه في قسم <appSettings> داخل AlRowad_ERP.exe.config.",
                    "تنبيه صلاحيات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        #endregion

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
