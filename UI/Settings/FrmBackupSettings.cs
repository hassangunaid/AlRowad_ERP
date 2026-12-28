using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Data;
using AlRowad_ERP.Infrastructure.Services;
using AlRowad_ERP.UI.Base;

namespace AlRowad_ERP.UI.Forms.Settings
{
    [ScreenPermission("إدارة النظام", "النسخ الاحتياطي", SortOrder = 50)]
    public partial class FrmBackupSettings : BaseEntryForm
    {
        private int _currentSettingId = 0;
        private string _selectedBackupFilePath = string.Empty;
        private string _lastTestDatabaseName = string.Empty;
        private List<BackupFileInfoDto> _backupFiles = new List<BackupFileInfoDto>();

        public FrmBackupSettings()
        {
            InitializeComponent();
            PrimaryIdFieldName = "txt_BackupPath";
            MainTableName = "System_Backup_Settings";
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // الفئة الأم BaseEntryForm اكتشفت settingsToolBar وربطت أحداثه تلقائياً
            await LoadConfigurationAsync();
            RefreshBackupFilesList();
        }

        #region تجاوزات BaseEntryForm السيادية وفق الدستور

        public override void OnNew()
        {
            ChangeFormMode(FormMode.Edit);
        }

        public override void OnEdit()
        {
            ChangeFormMode(FormMode.Edit);
        }

        public override void OnCancel()
        {
            _ = LoadConfigurationAsync();
            ChangeFormMode(FormMode.RecordSelected);
        }

        public override void OnDelete()
        {
            MessageBox.Show(
                "إعدادات المنظومة الأساسية محمية برمجياً ولا يمكن حذفها نهائياً.",
                "قيد سيادي",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
            var localValidation = BackupEngine.ValidateDirectoryPath(txt_BackupPath.Text, createIfMissing: true);
            if (!localValidation.IsValid)
            {
                MessageBox.Show(
                    "تعذر التحقق من المسار المحلي للنسخ الاحتياطي:\n\n" + localValidation.ErrorMessage,
                    "فحص مسار النسخ المحلي",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txt_BackupPath.Focus();
                return false;
            }
            txt_BackupPath.Text = localValidation.NormalizedPath;

            if (chkCloudBackup.Checked)
            {
                var cloudValidation = BackupEngine.ValidateDirectoryPath(txt_CloudPath.Text, createIfMissing: true);
                if (!cloudValidation.IsValid)
                {
                    var answer = MessageBox.Show(
                        "المسار السحابي/الشبكي المحدد غير متاح حالياً:\n\n" +
                        cloudValidation.ErrorMessage +
                        "\n\nهل تريد حفظ الإعدادات رغم عدم جاهزية هذا المسار حالياً؟\n(اضغط لا لاختيار مسار آخر صالح الآن)",
                        "فحص المسار السحابي",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (answer != DialogResult.Yes)
                    {
                        txt_CloudPath.Focus();
                        return false;
                    }
                }
                else
                {
                    txt_CloudPath.Text = cloudValidation.NormalizedPath;
                }
            }

            var dto = new BackupSettingsDto
            {
                SettingId = _currentSettingId,
                BackupPath = txt_BackupPath.Text.Trim(),
                AutoBackupEnabled = chkAutoBackup.Checked,
                BackupIntervalHours = (int)numIntervalHours.Value,
                MaxBackupFiles = (int)numMaxFiles.Value,
                CloudBackupEnabled = chkCloudBackup.Checked,
                CloudBackupPath = txt_CloudPath.Text.Trim()
            };

            _currentSettingId = await BackupSettingsRepository.SaveSettingsAsync(dto, this.CurrentUserId, transaction);

            return true;
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);

            txt_BackupPath.ReadOnly = true;
            btnBrowse.Enabled = !isReadOnly;
            chkAutoBackup.Enabled = !isReadOnly;
            numIntervalHours.Enabled = !isReadOnly;
            numMaxFiles.Enabled = !isReadOnly;

            chkCloudBackup.Enabled = !isReadOnly;
            btnBrowseCloud.Enabled = !isReadOnly && chkCloudBackup.Checked;
            txt_CloudPath.ReadOnly = true;

            // زر النسخ المباشر متاح في وضع التصفح فقط
            btnBackupNow.Enabled = isReadOnly;

            // أدوات تبويب فحص واختبار الاستعادة متاحة في وضع التصفح (وتحذف/تستعيد للمدير فقط)
            bool isAdmin = UserSession.IsSuperAdmin || UserSession.UserId <= 0;
            btnRefreshBackups.Enabled = isReadOnly;
            btnBrowseBackupFile.Enabled = isReadOnly;
            btnVerifyBackup.Enabled = isReadOnly && !string.IsNullOrWhiteSpace(_selectedBackupFilePath);
            btnTestRestore.Enabled = isReadOnly && isAdmin && !string.IsNullOrWhiteSpace(_selectedBackupFilePath);
            btnDropTestDb.Enabled = isReadOnly && isAdmin;
            dgvBackups.Enabled = true;
            txtRestoreLog.ReadOnly = true;
        }

        #endregion

        #region العمليات والتحميل (تبويب الإعدادات)

        private async Task LoadConfigurationAsync()
        {
            try
            {
                BackupSettingsDto settings = await BackupSettingsRepository.GetActiveSettingsAsync();

                if (settings != null)
                {
                    _currentSettingId = settings.SettingId;
                    txt_BackupPath.Text = settings.BackupPath;
                    chkAutoBackup.Checked = settings.AutoBackupEnabled;
                    numIntervalHours.Value = settings.BackupIntervalHours;
                    numMaxFiles.Value = settings.MaxBackupFiles;
                    chkCloudBackup.Checked = settings.CloudBackupEnabled;
                    txt_CloudPath.Text = settings.CloudBackupPath;

                    lblLastBackup.Text = settings.LastBackupDate.HasValue
                        ? $"آخر عملية نسخ: {settings.LastBackupDate.Value:yyyy-MM-dd HH:mm}"
                        : "آخر عملية نسخ: لم تتم بعد";

                    ChangeFormMode(FormMode.RecordSelected);
                }
                else
                {
                    _currentSettingId = 0;
                    txt_BackupPath.Text = @"D:\AlRowad_Backups";
                    txt_CloudPath.Text = string.Empty;
                    chkAutoBackup.Checked = true;
                    chkCloudBackup.Checked = false;
                    numIntervalHours.Value = 24;
                    numMaxFiles.Value = 7;
                    lblLastBackup.Text = "آخر عملية نسخ: لا يوجد سجل سابق";

                    ChangeFormMode(FormMode.New);
                }

                RefreshBackupFilesList();
            }
            catch (Exception ex)
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "LoadBackupConfig");
                MessageBox.Show($"خطأ أثناء استرجاع إعدادات المنظومة: {ex.Message}", "خطأ شبكة/بيانات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChkCloudBackup_CheckedChanged(object sender, EventArgs e)
        {
            btnBrowseCloud.Enabled = (CurrentMode == FormMode.Edit || CurrentMode == FormMode.New) && chkCloudBackup.Checked;
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "اختر المجلد المحلي على القرص لحفظ النسخ الاحتياطية";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    var check = BackupEngine.ValidateDirectoryPath(fbd.SelectedPath, createIfMissing: false);
                    if (!check.IsValid)
                    {
                        MessageBox.Show(
                            "المسار المختار غير جاهز للكتابة:\n\n" + check.ErrorMessage,
                            "فحص المسار المحلي",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }
                    txt_BackupPath.Text = check.NormalizedPath;
                }
            }
        }

        private void BtnBrowseCloud_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "اختر مجلد مزامنة Google Drive / OneDrive أو المسار الشبكي المشترك";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    var check = BackupEngine.ValidateDirectoryPath(fbd.SelectedPath, createIfMissing: false);
                    if (!check.IsValid)
                    {
                        MessageBox.Show(
                            "المسار السحابي المختار غير جاهز للكتابة:\n\n" + check.ErrorMessage,
                            "فحص المسار السحابي",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }
                    txt_CloudPath.Text = check.NormalizedPath;
                }
            }
        }

        private async void BtnBackupNow_Click(object sender, EventArgs e)
        {
            var localValidation = BackupEngine.ValidateDirectoryPath(txt_BackupPath.Text, createIfMissing: true);
            if (!localValidation.IsValid)
            {
                MessageBox.Show(
                    "لا يمكن بدء النسخ الاحتياطي لأن المسار المحلي غير متاح:\n\n" + localValidation.ErrorMessage,
                    "فحص المسار المحلي",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            try
            {
                ShowLoading();
                btnBackupNow.Enabled = false;

                BackupExecutionResult result = await BackupEngine.ExecuteBackupAsync(
                    DatabaseHelper.GetCurrentConnectionString(),
                    localValidation.NormalizedPath,
                    (int)numMaxFiles.Value,
                    chkCloudBackup.Checked,
                    txt_CloudPath.Text.Trim());

                if (result.LocalBackupSucceeded)
                {
                    if (_currentSettingId > 0)
                    {
                        await BackupSettingsRepository.UpdateLastBackupDateAsync(_currentSettingId);
                    }

                    lblLastBackup.Text = $"آخر عملية نسخ: {DateTime.Now:yyyy-MM-dd HH:mm}";
                    RefreshBackupFilesList();

                    if (!result.CloudSyncRequested)
                    {
                        MessageBox.Show(
                            $"تم أخذ النسخة الاحتياطية المحلية والتحقق من سلامتها بنجاح:\n{result.LocalBackupPath}\n\n(المزامنة السحابية غير مفعّلة حالياً.)",
                            "نجاح النسخ الاحتياطي",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else if (result.CloudSyncSucceeded)
                    {
                        MessageBox.Show(
                            $"اكتملت عملية النسخ الاحتياطي المحلي والمزامنة السحابية بنجاح.\n\nالنسخة المحلية:\n{result.LocalBackupPath}\n\nالنسخة السحابية:\n{result.CloudBackupPath}",
                            "نجاح النسخ الاحتياطي والمزامنة",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(
                            $"تم حفظ النسخة الاحتياطية المحلية والتحقق من سلامتها بنجاح:\n{result.LocalBackupPath}\n\n⚠️ لكن تعذرت المزامنة إلى المسار السحابي/الشبكي!\n\nالسبب:\n{result.CloudSyncMessage}",
                            "اكتمل محلياً — فشلت المزامنة السحابية",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "ManualBackupExecution");
                MessageBox.Show($"فشل إجراء النسخ الاحتياطي: {ex.Message}", "خطأ حرج", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                HideLoading();
                btnBackupNow.Enabled = true;
            }
        }

        #endregion

        #region تبويب فحص واختبار الاستعادة الآمن

        private void RefreshBackupFilesList()
        {
            _backupFiles = BackupEngine.ListBackupFiles(
                txt_BackupPath.Text.Trim(),
                chkCloudBackup.Checked ? txt_CloudPath.Text.Trim() : string.Empty);

            dgvBackups.DataSource = null;
            dgvBackups.DataSource = _backupFiles;

            if (_backupFiles.Count > 0)
            {
                SetSelectedBackupFile(_backupFiles[0].FullPath);
            }
            else if (!string.IsNullOrWhiteSpace(_selectedBackupFilePath) && File.Exists(_selectedBackupFilePath))
            {
                SetSelectedBackupFile(_selectedBackupFilePath);
            }
            else
            {
                SetSelectedBackupFile(string.Empty);
            }

            UpdateRestoreButtonsState();
        }

        private void SetSelectedBackupFile(string fullPath)
        {
            _selectedBackupFilePath = fullPath ?? string.Empty;
            lblSelectedBackup.Text = string.IsNullOrWhiteSpace(_selectedBackupFilePath)
                ? "الملف المختار: — (لم يتم العثور على ملفات .bak؛ استخدم «اختيار ملف .bak آخر...»)"
                : $"الملف المختار: {_selectedBackupFilePath}";
            UpdateRestoreButtonsState();
        }

        private void UpdateRestoreButtonsState()
        {
            bool browsing = CurrentMode != FormMode.Edit && CurrentMode != FormMode.New;
            bool isAdmin = UserSession.IsSuperAdmin || UserSession.UserId <= 0;
            bool hasFile = !string.IsNullOrWhiteSpace(_selectedBackupFilePath);

            btnRefreshBackups.Enabled = browsing;
            btnBrowseBackupFile.Enabled = browsing;
            btnVerifyBackup.Enabled = browsing && hasFile;
            btnTestRestore.Enabled = browsing && isAdmin && hasFile;
            btnDropTestDb.Enabled = browsing && isAdmin;
            btnLiveRestore.Enabled = browsing && isAdmin && hasFile;
        }

        private void SetRestoreActionsBusy(bool busy)
        {
            btnRefreshBackups.Enabled = !busy;
            btnBrowseBackupFile.Enabled = !busy;
            btnVerifyBackup.Enabled = !busy;
            btnTestRestore.Enabled = !busy;
            btnDropTestDb.Enabled = !busy;
            btnLiveRestore.Enabled = !busy;
            btnBackupNow.Enabled = !busy;

            if (!busy)
                UpdateRestoreButtonsState();
        }

        private void AppendRestoreLog(string message)
        {
            if (txtRestoreLog == null || txtRestoreLog.IsDisposed) return;
            string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}{new string('-', 70)}{Environment.NewLine}";
            txtRestoreLog.AppendText(entry);
        }

        private void DgvBackups_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBackups.CurrentRow?.DataBoundItem is BackupFileInfoDto info)
            {
                SetSelectedBackupFile(info.FullPath);
            }
        }

        private void BtnRefreshBackups_Click(object sender, EventArgs e)
        {
            RefreshBackupFilesList();
            AppendRestoreLog($"تم تحديث قائمة النسخ الاحتياطية. العدد المتاح: {_backupFiles.Count}.");
        }

        private void BtnBrowseBackupFile_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "اختر ملف نسخة احتياطية (*.bak)";
                ofd.Filter = "ملفات النسخ الاحتياطي (*.bak)|*.bak|كل الملفات (*.*)|*.*";
                if (Directory.Exists(txt_BackupPath.Text.Trim()))
                    ofd.InitialDirectory = txt_BackupPath.Text.Trim();

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    SetSelectedBackupFile(ofd.FileName);
                    AppendRestoreLog($"تم تحديد ملف خارجي: {ofd.FileName}");
                }
            }
        }

        private async void BtnVerifyBackup_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_selectedBackupFilePath))
            {
                MessageBox.Show("يرجى اختيار ملف نسخة احتياطية (.bak) أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ShowLoading();
                SetRestoreActionsBusy(true);

                var result = await BackupEngine.VerifyBackupFileAsync(
                    DatabaseHelper.GetCurrentConnectionString(),
                    _selectedBackupFilePath);

                AppendRestoreLog(result.Message);
                MessageBox.Show(
                    result.Message,
                    result.IsValid ? "نجاح فحص النسخة" : "فشل فحص النسخة",
                    MessageBoxButtons.OK,
                    result.IsValid ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                var info = ErrorCatalog.Resolve(ex, "BackupRestore.Verify");
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "BackupRestore.Verify");
                AppendRestoreLog($"خطأ أثناء الفحص [{info.ErrorCode}]: {ex.Message}");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(info), "خطأ فحص النسخة", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                HideLoading();
                SetRestoreActionsBusy(false);
            }
        }

        private async void BtnTestRestore_Click(object sender, EventArgs e)
        {
            if (UserSession.UserId > 0 && !UserSession.IsSuperAdmin)
            {
                MessageBox.Show("اختبار الاستعادة متاح لمدير النظام الكامل فقط.", "صلاحية مقيّدة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_selectedBackupFilePath))
            {
                MessageBox.Show("يرجى اختيار ملف نسخة احتياطية (.bak) أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connStr = DatabaseHelper.GetCurrentConnectionString();
            string activeDb = new SqlConnectionStringBuilder(connStr).InitialCatalog;
            string testDbName = BackupEngine.GetDefaultTestDatabaseName(activeDb);

            var confirm = MessageBox.Show(
                $"سيتم اختبار استعادة الملف المحدد إلى قاعدة بيانات تجريبية مستقلة:\n\n" +
                $"• الملف: {Path.GetFileName(_selectedBackupFilePath)}\n" +
                $"• قاعدة الاختبار: {testDbName}\n\n" +
                $"✅ لن تتأثر قاعدة البيانات النشطة ({activeDb}) إطلاقاً.\nهل تريد المتابعة؟",
                "تأكيد اختبار الاستعادة الآمن",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                ShowLoading();
                SetRestoreActionsBusy(true);

                var result = await BackupEngine.TestRestoreToTempDatabaseAsync(
                    connStr,
                    _selectedBackupFilePath,
                    testDbName);

                _lastTestDatabaseName = result.Succeeded ? result.TargetDatabaseName : _lastTestDatabaseName;
                AppendRestoreLog(result.Message);

                MessageBox.Show(
                    result.Message,
                    result.Succeeded ? "نجاح اختبار الاستعادة" : "فشل اختبار الاستعادة",
                    MessageBoxButtons.OK,
                    result.Succeeded ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                var info = ErrorCatalog.Resolve(ex, "BackupRestore.TestRestore");
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "BackupRestore.TestRestore");
                AppendRestoreLog($"خطأ أثناء اختبار الاستعادة [{info.ErrorCode}]: {ex.Message}");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(info), "خطأ اختبار الاستعادة", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                HideLoading();
                SetRestoreActionsBusy(false);
            }
        }

        private async void BtnDropTestDb_Click(object sender, EventArgs e)
        {
            if (UserSession.UserId > 0 && !UserSession.IsSuperAdmin)
            {
                MessageBox.Show("حذف قاعدة الاختبار متاح لمدير النظام الكامل فقط.", "صلاحية مقيّدة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connStr = DatabaseHelper.GetCurrentConnectionString();
            string activeDb = new SqlConnectionStringBuilder(connStr).InitialCatalog;
            string targetDb = !string.IsNullOrWhiteSpace(_lastTestDatabaseName)
                ? _lastTestDatabaseName
                : BackupEngine.GetDefaultTestDatabaseName(activeDb);

            var confirm = MessageBox.Show(
                $"هل تريد حذف قاعدة الاختبار المؤقتة التالية فقط لتوفير المساحة؟\n\n{targetDb}\n\n" +
                $"✅ القاعدة النشطة ({activeDb}) محمية ولا يمكن حذفها من هذه الشاشة.",
                "تأكيد حذف قاعدة الاختبار",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                ShowLoading();
                SetRestoreActionsBusy(true);

                string msg = await BackupEngine.DropTestDatabaseAsync(connStr, targetDb);
                AppendRestoreLog(msg);
                MessageBox.Show(msg, "تنظيف قاعدة الاختبار", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                var info = ErrorCatalog.Resolve(ex, "BackupRestore.DropTestDb");
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "BackupRestore.DropTestDb");
                AppendRestoreLog($"خطأ أثناء الحذف [{info.ErrorCode}]: {ex.Message}");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(info), "خطأ حذف قاعدة الاختبار", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                HideLoading();
                SetRestoreActionsBusy(false);
            }
        }

        private async void BtnLiveRestore_Click(object sender, EventArgs e)
        {
            if (UserSession.UserId > 0 && !UserSession.IsSuperAdmin)
            {
                MessageBox.Show(
                    "الاستعادة الفعلية متاحة لمدير النظام الكامل (SuperAdmin) فقط وبموافقة الشركة المصنّعة.",
                    "صلاحية مقيّدة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_selectedBackupFilePath) || !File.Exists(_selectedBackupFilePath))
            {
                MessageBox.Show("يرجى اختيار ملف نسخة احتياطية (.bak) موجود وصالح أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!VendorRestoreGuard.IsConfigured())
            {
                MessageBox.Show(
                    "ميزة الاستعادة الفعلية مقفلة أمنياً لأن بصمة كلمة سر الشركة المصنّعة غير مضبوطة.\n\n" +
                    "للتفعيل من قِبل الشركة المصنّعة فقط:\n" +
                    "1) شغّل السكربت المحلي: Scripts\\Generate_VendorRestorePasswordHash.ps1\n" +
                    "2) انسخ البصمة الناتجة (PBKDF2$...) إلى المفتاح:\n" +
                    "   VendorRestorePasswordHash\n" +
                    "   داخل ملف AlRowad_ERP.exe.config (أو App.config قبل البناء).\n" +
                    "3) أعد تشغيل النظام ثم حاول مجدداً.",
                    "إعداد أمني مطلوب — مقفل افتراضياً",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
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
                ShowLoading();
                SetRestoreActionsBusy(true);

                var result = await BackupEngine.RestoreDatabaseWithReplaceAsync(
                    connStr,
                    _selectedBackupFilePath,
                    activeDb,
                    txt_BackupPath.Text.Trim());

                if (result.Succeeded)
                {
                    await TryWriteLiveRestoreAuditAsync(connStr, activeDb, _selectedBackupFilePath, result.SafetyBackupPath);
                }

                AppendRestoreLog(result.Message);

                if (!result.Succeeded)
                {
                    MessageBox.Show(result.Message, "تعذرت الاستعادة الفعلية", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var restartChoice = MessageBox.Show(
                    result.Message + "\n\nيُنصح بشدة بإعادة تشغيل النظام الآن لإعادة تحميل جميع الشاشات والإعدادات من القاعدة المستعادة.\nهل تريد إعادة تشغيل النظام الآن؟",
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
                var info = ErrorCatalog.Resolve(ex, "BackupRestore.LiveRestore");
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "BackupRestore.LiveRestore");
                AppendRestoreLog($"خطأ أثناء الاستعادة الفعلية [{info.ErrorCode}]: {ex.Message}");
                MessageBox.Show(
                    ErrorCatalog.FormatUserMessage(info) + "\n\n" + ex.Message,
                    "فشل الاستعادة الفعلية",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                HideLoading();
                SetRestoreActionsBusy(false);
            }
        }

        private static async Task TryWriteLiveRestoreAuditAsync(
            string connectionString,
            string activeDb,
            string restoredFilePath,
            string safetyBackupPath)
        {
            string summary =
                $"Db={activeDb}; RestoredFile={Path.GetFileName(restoredFilePath)}; " +
                $"SafetyBackup={Path.GetFileName(safetyBackupPath)}; Operator={UserSession.Username}";

            try
            {
                string logDir = Path.GetDirectoryName(safetyBackupPath);
                if (!string.IsNullOrWhiteSpace(logDir) && Directory.Exists(logDir))
                {
                    string auditFile = Path.Combine(logDir, "AlRowad_Restore_Audit.log");
                    string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] LIVE_RESTORE | {summary}{Environment.NewLine}";
                    File.AppendAllText(auditFile, line);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[FrmBackupSettings] Audit file write failed: {ex.Message}");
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
                            "System_Backup_Settings",
                            activeDb,
                            "LIVE_RESTORE",
                            $"SafetyBackup={safetyBackupPath}",
                            $"RestoredFile={restoredFilePath}",
                            "استعادة طارئة محمية بكلمة سر الشركة المصنّعة (لا يتم تسجيل كلمة السر أو البصمة).",
                            UserSession.UserId > 0 ? (int?)UserSession.UserId : null);
                        tx.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                // قد لا يحتوي سجل المستخدمين في النسخة الأقدم على User_ID الحالي
                System.Diagnostics.Debug.WriteLine($"[FrmBackupSettings] DB audit insert failed: {ex.Message}");
            }
        }

        #endregion
    }
}