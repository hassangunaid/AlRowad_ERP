using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Infrastructure
{
    /// <summary>
    /// خدمة تأمين الجلسة والنظام المشتركة (متاحة من الشاشة الرئيسية وشريطي الأدوات في جميع الشاشات)
    /// </summary>
    public static class SystemLockService
    {
        public static void LockWorkspace(Form owner = null)
        {
            string username = SystemConstants.CurrentUser?.Username ?? UserSession.Username;
            int userId = UserSession.UserId;
            if (userId <= 0)
            {
                MessageBox.Show(
                    "لا توجد جلسة مستخدم نشطة لتأمينها.",
                    "تأمين النظام",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var repo = new SystemWorkspaceRepository();

            using (var lockDlg = new Form())
            {
                lockDlg.Text = "تأمين النظام";
                lockDlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                lockDlg.MaximizeBox = false;
                lockDlg.MinimizeBox = false;
                lockDlg.ControlBox = false;
                lockDlg.StartPosition = owner != null ? FormStartPosition.CenterParent : FormStartPosition.CenterScreen;
                lockDlg.ClientSize = new Size(380, 170);
                lockDlg.RightToLeft = RightToLeft.Yes;
                lockDlg.RightToLeftLayout = true;

                var lblInfo = new Label
                {
                    Text = $"الجلسة مؤمّنة للمستخدم: {username}\nأدخل كلمة المرور للمتابعة:",
                    Location = new Point(16, 14),
                    Size = new Size(348, 42),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                var txtPwd = new TextBox
                {
                    Location = new Point(16, 64),
                    Size = new Size(348, 28),
                    UseSystemPasswordChar = true
                };
                var btnUnlock = new Button
                {
                    Text = "فتح القفل",
                    Location = new Point(16, 110),
                    Size = new Size(165, 34),
                    BackColor = Color.FromArgb(21, 128, 61),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                var btnExitApp = new Button
                {
                    Text = "خروج من النظام",
                    Location = new Point(199, 110),
                    Size = new Size(165, 34),
                    BackColor = Color.FromArgb(185, 28, 28),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };

                btnUnlock.Click += async (s, e) =>
                {
                    btnUnlock.Enabled = false;
                    try
                    {
                        bool ok = await repo.VerifyUserPasswordAsync(userId, txtPwd.Text);
                        if (ok)
                        {
                            lockDlg.DialogResult = DialogResult.OK;
                            lockDlg.Close();
                        }
                        else
                        {
                            MessageBox.Show("كلمة المرور غير صحيحة.", "تأمين النظام", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtPwd.SelectAll();
                            txtPwd.Focus();
                        }
                    }
                    finally
                    {
                        if (!lockDlg.IsDisposed) btnUnlock.Enabled = true;
                    }
                };

                btnExitApp.Click += (s, e) =>
                {
                    lockDlg.DialogResult = DialogResult.Abort;
                    lockDlg.Close();
                };

                lockDlg.AcceptButton = btnUnlock;
                lockDlg.Controls.AddRange(new Control[] { lblInfo, txtPwd, btnUnlock, btnExitApp });

                DialogResult res = owner != null && !owner.IsDisposed
                    ? lockDlg.ShowDialog(owner)
                    : lockDlg.ShowDialog();

                if (res == DialogResult.Abort)
                    Application.Exit();
            }
        }
    }
}
