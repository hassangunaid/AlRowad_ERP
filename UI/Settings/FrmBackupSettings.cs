using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Data;
using AlRowad_ERP.Infrastructure.Services;
using AlRowad_ERP.UI.Base;

using AlRowad_ERP.Core.Security;

namespace AlRowad_ERP.UI.Forms.Settings
{
    [ScreenPermission("إدارة النظام", "النسخ الاحتياطي", SortOrder = 50)]
    public partial class FrmBackupSettings : BaseEntryForm
    {
        private int _currentSettingId = 0;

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
        }

        #endregion

        #region العمليات والتحميل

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
    }
}