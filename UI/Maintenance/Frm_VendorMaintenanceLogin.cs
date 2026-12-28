using System;
using System.Windows.Forms;
using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.UI.Base;

namespace AlRowad_ERP.UI.Forms.Maintenance
{
    /// <summary>
    /// بوابة دخول مستقلة لوحدة الصيانة الفنية الخاصة بالشركة المصنّعة / الدعم الفني.
    /// تُفتح من شاشة تسجيل الدخول فقط (الزر السفلي أو Ctrl+Alt+M) وتتحقق عبر PBKDF2 من App.config
    /// دون تسجيل أي كلمة سر أو بصمة في السجلات إطلاقاً.
    /// </summary>
    public partial class Frm_VendorMaintenanceLogin : BaseForm
    {
        public Frm_VendorMaintenanceLogin()
        {
            InitializeComponent();
            UpdateConfigurationBanner();
        }

        private void UpdateConfigurationBanner()
        {
            bool configured = VendorRestoreGuard.IsConfigured();
            if (!configured)
            {
                lblError.ForeColor = System.Drawing.Color.FromArgb(146, 43, 33);
                lblError.Text =
                    "البوابة مقفلة افتراضياً: لم تُضبط بصمة كلمة سر الصيانة (VendorRestorePasswordHash) في App.config / AlRowad_ERP.exe.config.\n" +
                    "لتفعيلها لأول مرة: شغّل Scripts\\Generate_VendorRestorePasswordHash.ps1 عبر Windows PowerShell.";
                lblError.Visible = true;
            }
            else
            {
                lblError.Text = string.Empty;
                lblError.Visible = false;
            }
        }

        private void BtnEnter_Click(object sender, EventArgs e)
        {
            string configuredHash = VendorRestoreGuard.GetConfiguredHash();
            DateTime nowUtc = DateTime.UtcNow;

            bool isValid = VendorRestoreGuard.ValidateVendorLogin(
                txtVendorPassword.Text,
                configuredHash,
                VendorRestoreGuard.SessionFailedAttempts,
                VendorRestoreGuard.SessionLockoutUntilUtc,
                nowUtc,
                out bool passwordFailed,
                out string errorMessage);

            if (!isValid)
            {
                if (passwordFailed)
                {
                    VendorRestoreGuard.RegisterSessionFailure(nowUtc);
                    DatabaseHelper.LogSystemError(
                        "فشل محاولة الدخول إلى وحدة الصيانة الفنية (كلمة سر غير صحيحة).",
                        string.Empty,
                        "VendorMaintenance.Login");
                }

                txtVendorPassword.Clear();
                lblError.Text = errorMessage;
                lblError.Visible = true;
                txtVendorPassword.Focus();
                return;
            }

            VendorRestoreGuard.ResetSessionLockout();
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
