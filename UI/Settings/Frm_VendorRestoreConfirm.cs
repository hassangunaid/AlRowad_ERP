using System;
using System.IO;
using System.Windows.Forms;
using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.UI.Base;

namespace AlRowad_ERP.UI.Forms.Settings
{
    /// <summary>
    /// نافذة تأكيد أمنية منفصلة لتنفيذ الاستعادة الفعلية فوق قاعدة البيانات الحية.
    /// تتطلب كتابة اسم قاعدة البيانات بدقة + كلمة سر الشركة المصنّعة (PBKDF2 من App.config)
    /// مع قفل مؤقت بعد 3 محاولات خاطئة، ولا تسجّل أي كلمة سر أو بصمة في السجلات إطلاقاً.
    /// </summary>
    public partial class Frm_VendorRestoreConfirm : BaseForm
    {
        private static int _failedAttempts = 0;
        private static DateTime? _lockoutUntilUtc = null;

        private readonly string _targetDatabaseName;
        private readonly string _backupFilePath;

        public Frm_VendorRestoreConfirm(string targetDatabaseName, string backupFilePath)
        {
            InitializeComponent();
            _targetDatabaseName = (targetDatabaseName ?? string.Empty).Trim();
            _backupFilePath = backupFilePath ?? string.Empty;

            lblTargetDbValue.Text = _targetDatabaseName;
            lblBackupFileValue.Text = Path.GetFileName(_backupFilePath);
            lblBackupFileValue.AccessibleDescription = _backupFilePath;
            lblDbPrompt.Text = $"اكتب اسم قاعدة البيانات بدقة للتأكيد ({_targetDatabaseName}):";
            lblError.Text = string.Empty;
            lblError.Visible = false;
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            string configuredHash = VendorRestoreGuard.GetConfiguredHash();
            DateTime nowUtc = DateTime.UtcNow;

            bool isValid = VendorRestoreGuard.ValidateConfirmation(
                txtConfirmDbName.Text,
                _targetDatabaseName,
                txtVendorPassword.Text,
                configuredHash,
                _failedAttempts,
                _lockoutUntilUtc,
                nowUtc,
                out bool passwordFailed,
                out string errorMessage);

            if (!isValid)
            {
                if (passwordFailed)
                {
                    _failedAttempts++;
                    if (_failedAttempts >= VendorRestoreGuard.MaxFailedAttempts)
                    {
                        _lockoutUntilUtc = nowUtc.Add(VendorRestoreGuard.LockoutDuration);
                        _failedAttempts = 0;
                    }

                    // تسجيل محاولة الفشل دون تسجيل كلمة السر أو البصمة مطلقاً
                    DatabaseHelper.LogSystemError(
                        $"فشل التحقق من كلمة سر الشركة المصنّعة للاستعادة الفعلية. القاعدة: {_targetDatabaseName} | الملف: {Path.GetFileName(_backupFilePath)} | المستخدم: {UserSession.Username}",
                        string.Empty,
                        "BackupRestore.VendorAuth");
                }

                txtVendorPassword.Clear();
                lblError.Text = errorMessage;
                lblError.Visible = true;

                if (passwordFailed)
                    txtVendorPassword.Focus();
                else
                    txtConfirmDbName.Focus();

                return;
            }

            _failedAttempts = 0;
            _lockoutUntilUtc = null;
            txtVendorPassword.Clear();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            txtVendorPassword.Clear();
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
