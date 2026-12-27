using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.HelpForms;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Controls
{
    [ToolboxItem(true)]
    public partial class AlRowadToolBar : UserControl
    {
        public event EventHandler TreeFormClicked;
        public AlRowadToolBar()
        {
            InitializeComponent();
            this.tree_form.Click += tree_form_Click;
        }

        private void btn_New_Click(object sender, EventArgs e)
        {
            // سيتم توجيه هذا الحدث من الشاشة الأب BaseEntryForm
        }

        private void tree_form_Click(object sender, EventArgs e)
        {
            if (TreeFormClicked != null)
            {
                TreeFormClicked.Invoke(this, EventArgs.Empty);
                return;
            }

            OpenQuickScreenNavigator();
        }

        /// <summary>
        /// فتح نافذة الانتقال السريع الآمنة للمستخدم في بيئتي Debug و Release.
        /// مستقلة كلياً عن DevelopmentLauncherForm وتخضع لنظام الصلاحيات والجلسة.
        /// </summary>
        public void OpenQuickScreenNavigator()
        {
            if (SystemConstants.CurrentUser == null || UserSession.UserId <= 0)
            {
                MessageBox.Show(
                    "انتهت جلسة المستخدم أو لم يتم تسجيل الدخول. يرجى إعادة الدخول للنظام.",
                    "حماية الجلسة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                return;
            }

            Form ownerForm = this.FindForm();
            using (var navigator = new Frm_QuickScreenNavigator())
            {
                if (ownerForm != null && !ownerForm.IsDisposed)
                {
                    navigator.ShowDialog(ownerForm);
                }
                else
                {
                    navigator.ShowDialog();
                }
            }
        }

        private void AlRowadToolBar_Load(object sender, EventArgs e)
        {
            // زر tree_form مفعّل في Debug و Release لفتح الانتقال السريع الآمن
        }
    }
}