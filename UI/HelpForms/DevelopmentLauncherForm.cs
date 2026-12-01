using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    public class DevelopmentLauncherForm : Form
    {
        private ComboBox cmbForms;
        private Button btnLaunchSelected;
        private Button btnLaunchFullSystem;
        private Label lblTitle;

        public DevelopmentLauncherForm()
        {
            // 🌟 تم حذف InitializeComponent() واستبدالها بالبناء البرمجي المباشر
            SetupUI();
            LoadAllForms();
        }

        private void SetupUI()
        {
            this.Text = "بيئة التطوير - إطلاق سريع";
            this.Size = new Size(500, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            lblTitle = new Label
            {
                Text = "اختر الشاشة التي تريد اختبارها:",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Tahoma", 10, FontStyle.Bold)
            };

            cmbForms = new ComboBox
            {
                Location = new Point(20, 50),
                Width = 440,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Tahoma", 10)
            };

            btnLaunchSelected = new Button
            {
                Text = "فتح الشاشة المحددة",
                Location = new Point(260, 100),
                Size = new Size(200, 40),
                Font = new Font("Tahoma", 10, FontStyle.Bold),
                BackColor = Color.LightBlue
            };
            btnLaunchSelected.Click += BtnLaunchSelected_Click;

            btnLaunchFullSystem = new Button
            {
                Text = "فتح النظام كاملاً (تسجيل الدخول)",
                Location = new Point(20, 100),
                Size = new Size(220, 40),
                Font = new Font("Tahoma", 10, FontStyle.Bold),
                BackColor = Color.LightGreen
            };
            btnLaunchFullSystem.Click += BtnLaunchFullSystem_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(cmbForms);
            this.Controls.Add(btnLaunchSelected);
            this.Controls.Add(btnLaunchFullSystem);
        }

        private void LoadAllForms()
        {
            var formTypes = Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => t.IsSubclassOf(typeof(Form)) && !t.IsAbstract && t.Name != "DevelopmentLauncherForm")
                .OrderBy(t => t.Name)
                .ToList();

            cmbForms.DataSource = formTypes;
            cmbForms.DisplayMember = "Name";
        }

        private void BtnLaunchSelected_Click(object sender, EventArgs e)
        {
            if (cmbForms.SelectedItem is Type selectedFormType)
            {
                try
                {
                    Form formToLaunch = (Form)Activator.CreateInstance(selectedFormType);
                    this.Hide();
                    formToLaunch.ShowDialog();
                    this.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"حدث خطأ أثناء فتح الشاشة:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnLaunchFullSystem_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}