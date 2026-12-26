using AlRowad_ERP.Data;
using System;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Settings
{
    public partial class Frm_ChangePassword : Form
    {
        private readonly bool _requireCurrentPassword;

        public string CurrentPassword => txtCurrentPassword.Text ?? string.Empty;
        public string NewPassword => txtNewPassword.Text ?? string.Empty;

        public Frm_ChangePassword()
            : this(string.Empty, true)
        {
        }

        public Frm_ChangePassword(string username, bool requireCurrentPassword)
        {
            InitializeComponent();

            _requireCurrentPassword = requireCurrentPassword;

            if (!string.IsNullOrWhiteSpace(username))
            {
                this.Text = $"تغيير كلمة المرور — {username}";
            }

            lblCurrentPassword.Visible = _requireCurrentPassword;
            txtCurrentPassword.Visible = _requireCurrentPassword;

            if (!_requireCurrentPassword)
            {
                // رفع عناصر الإدخال عندما لا يُطلب إدخال كلمة المرور الحالية (إعادة تعيين بواسطة مدير النظام)
                const int offset = 38;
                lblNewPassword.Top -= offset;
                txtNewPassword.Top -= offset;
                lblConfirmPassword.Top -= offset;
                txtConfirmPassword.Top -= offset;
                chkShowPasswords.Top -= offset;
                btnOk.Top -= offset;
                btnCancel.Top -= offset;
                this.ClientSize = new System.Drawing.Size(this.ClientSize.Width, this.ClientSize.Height - offset);
            }
        }

        private void ChkShowPasswords_CheckedChanged(object sender, EventArgs e)
        {
            bool show = chkShowPasswords.Checked;
            txtCurrentPassword.UseSystemPasswordChar = !show;
            txtNewPassword.UseSystemPasswordChar = !show;
            txtConfirmPassword.UseSystemPasswordChar = !show;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (_requireCurrentPassword && string.IsNullOrEmpty(CurrentPassword))
            {
                MessageBox.Show("يرجى إدخال كلمة المرور الحالية.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCurrentPassword.Focus();
                return;
            }

            if (NewPassword.Length < UserRepository.MinPasswordLength)
            {
                string msg = UserRepository.MinPasswordLength == 1
                    ? "يرجى إدخال كلمة المرور الجديدة (حرف أو رقم واحد على الأقل)."
                    : $"كلمة المرور الجديدة يجب ألا تقل عن {UserRepository.MinPasswordLength} أحرف/أرقام.";
                MessageBox.Show(msg, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (!string.Equals(NewPassword, txtConfirmPassword.Text, StringComparison.Ordinal))
            {
                MessageBox.Show("كلمتا المرور غير متطابقتين.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
