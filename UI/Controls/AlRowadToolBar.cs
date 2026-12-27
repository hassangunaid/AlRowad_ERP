using AlRowad_ERP.Forms;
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

            OpenDevelopmentLauncher();
        }

        public void OpenDevelopmentLauncher()
        {
#if DEBUG
            Form ownerForm = this.FindForm();
            using (var launcher = new DevelopmentLauncherForm())
            {
                if (ownerForm != null && !ownerForm.IsDisposed)
                {
                    launcher.ShowDialog(ownerForm);
                }
                else
                {
                    launcher.ShowDialog();
                }
            }
#else
            MessageBox.Show(
                "هذه الميزة متاحة في بيئة التطوير فقط.",
                "تنبيه",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
#endif
        }

        private void AlRowadToolBar_Load(object sender, EventArgs e)
        {
#if !DEBUG
            if (this.tree_form != null)
                this.tree_form.Visible = false;
#endif
        }
    }
}