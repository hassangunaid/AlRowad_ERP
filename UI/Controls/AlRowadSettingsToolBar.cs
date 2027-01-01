using System.Drawing;
using System.Windows.Forms;
using AlRowad_ERP.UI.Base;
using AlRowad_ERP.UI.Infrastructure;

namespace AlRowad_ERP.Controls
{
    public partial class AlRowadSettingsToolBar : UserControl
    {
        public AlRowadSettingsToolBar()
        {
            InitializeComponent();
            ApplyCustomStyling();
            btn_Lock.Click += (s, e) => SystemLockService.LockWorkspace(this.FindForm());
        }

        private void ApplyCustomStyling()
        {
            btn_Edit.Image = OnyxIconFactory.CreateEditDocIcon(24);
            btn_Save.Image = OnyxIconFactory.CreateSaveDocIcon(24);
            btn_Cancel.Image = OnyxIconFactory.CreateCancelDocIcon(24);
            btn_Lock.Image = OnyxIconFactory.CreateLockIcon(24);
            btn_Close.Image = OnyxIconFactory.CreateCloseDocIcon(24);

            foreach (var btn in new[] { btn_Edit, btn_Save, btn_Cancel, btn_Lock, btn_Close })
            {
                btn.BackColor = Color.FromArgb(248, 250, 252);
                btn.ForeColor = Color.FromArgb(30, 41, 59);
            }
        }

        /// <summary>
        /// ضبط أزرار الشريط حصرياً بناءً على حالة الشاشة المعتمدة في الدستور
        /// </summary>
        public void UpdateButtonsState(FormMode mode)
        {
            switch (mode)
            {
                case FormMode.View:
                case FormMode.RecordSelected:
                    btn_Edit.Enabled = true;
                    btn_Save.Enabled = false;
                    btn_Cancel.Enabled = false;
                    btn_Lock.Enabled = true;
                    btn_Close.Enabled = true;
                    break;

                case FormMode.New:
                case FormMode.Edit:
                    btn_Edit.Enabled = false;
                    btn_Save.Enabled = true;
                    btn_Cancel.Enabled = true;
                    btn_Lock.Enabled = true;
                    btn_Close.Enabled = false; // منع الخروج أثناء التعديل لمنع فقدان البيانات
                    break;
            }
        }
    }
}