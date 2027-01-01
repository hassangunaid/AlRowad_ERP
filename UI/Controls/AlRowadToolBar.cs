using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.UI.Infrastructure;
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
            ApplyOnyxIcons();
            this.tree_form.Click += tree_form_Click;
            this.btn_Lock.Click += btn_Lock_Click;
        }

        private void ApplyOnyxIcons()
        {
            btn_New.Image = OnyxIconFactory.CreateNewDocIcon(24);
            btn_AddFrom.Image = OnyxIconFactory.CreateAddFromIcon(24);
            btn_Edit.Image = OnyxIconFactory.CreateEditDocIcon(24);
            btn_Search.Image = OnyxIconFactory.CreateSearchDocIcon(24);
            btn_Cancel.Image = OnyxIconFactory.CreateCancelDocIcon(24);
            btn_Save.Image = OnyxIconFactory.CreateSaveDocIcon(24);
            btn_Delete.Image = OnyxIconFactory.CreateDeleteDocIcon(24);
            btn_Print.Image = OnyxIconFactory.CreatePrintDocIcon(24);

            btn_First.Image = OnyxIconFactory.CreateNavFirstIcon(22);
            btn_Prev.Image = OnyxIconFactory.CreateNavPrevIcon(22);
            btn_Next.Image = OnyxIconFactory.CreateNavNextIcon(22);
            btn_Last.Image = OnyxIconFactory.CreateNavLastIcon(22);

            tree_form.Image = OnyxIconFactory.CreateQuickNavIcon(24);
            btn_Lock.Image = OnyxIconFactory.CreateLockIcon(24);
            btn_Close.Image = OnyxIconFactory.CreateCloseDocIcon(24);
        }

        private void btn_New_Click(object sender, EventArgs e)
        {
            // سيتم توجيه هذا الحدث من الشاشة الأب BaseEntryForm
        }

        private void btn_Lock_Click(object sender, EventArgs e)
        {
            SystemLockService.LockWorkspace(this.FindForm());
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