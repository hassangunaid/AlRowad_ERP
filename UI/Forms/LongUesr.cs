using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Entities;
using AlRowad_ERP.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AlRowad_ERP.UI.Base;
using AlRowad_ERP.Core;

namespace AlRowad_ERP.Forms
{
    public partial class LongUesr : BaseForm
    {
        #region الحقول والمتغيرات (Fields)

        // منع تنفيذ حدث التغيير أثناء البرمجة لتجنب الحلقات اللانهائية (Infinite Loops)
        private bool _isSyncing = false;
        private List<UserEntity> _activeUsers = new List<UserEntity>();

        #endregion

        #region التهيئة (Constructor & Initialization)

        public LongUesr()
        {
            InitializeComponent();
            ConfigureFormUI();
            BindEvents();
        }

        private void ConfigureFormUI()
        {
            this.Text = "تسجيل الدخول - نظام الرواد ERP";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.CancelButton = button2;

            textBox4.UseSystemPasswordChar = true;

            // تحسين تجربة البحث في القائمة المنسدلة للمستخدمين
            Name_User.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            Name_User.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        private void BindEvents()
        {
            this.Load += LongUesr_Load;
            button1.Click += BtnLogin_Click;
            button2.Click += BtnCancel_Click;

            // أحداث التزامن بين رقم المستخدم والقائمة المنسدلة
            textBox3.TextChanged += TextBox3_TextChanged;
            Name_User.SelectionChangeCommitted += Name_User_SelectionChangeCommitted;
        }

        #endregion

        #region تحميل البيانات (Data Loading)

        private async void LongUesr_Load(object sender, EventArgs e)
        {
            await LoadInitialDataAsync();
        }

        private async Task LoadInitialDataAsync()
        {
            try
            {
                SetBusyState(true);

                var users = await AuthRepository.GetAllActiveUsersAsync();
                _activeUsers = users?.ToList() ?? new List<UserEntity>();

                _isSyncing = true;
                Name_User.DataSource = _activeUsers;
                Name_User.DisplayMember = "FullName"; // عرض الاسم بالعربي للمستخدم
                Name_User.ValueMember = "Username";   // القيمة المخفية هي رقم/اسم المستخدم
                Name_User.SelectedIndex = -1;
                _isSyncing = false;

                LoadRememberedSettings();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ في تحميل بيانات النظام:\n" + ex.Message,
                    "خطأ اتصال",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetBusyState(false);
            }
        }

        #endregion

        #region محرك المفتاح الذكي (Smart Enter Navigation)

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                // 1. مرحلة الفحص والاعتماد عند حقل كلمة السر (الضغطة الأولى)
                if (this.ActiveControl == textBox4)
                {
                    if (string.IsNullOrWhiteSpace(textBox4.Text))
                    {
                        MessageBox.Show(
                            SystemConstants.Messages.RequiredFields,
                            "تنبيه",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return true;
                    }

                    // نقل التركيز لزر "دخول" ليكون جاهزاً للضغطة الثانية
                    button1.Focus();
                    return true;
                }

                // 2. مرحلة التنفيذ (الضغطة الثانية) على الأزرار
                if (this.ActiveControl == button1 || this.ActiveControl == button2)
                {
                    return base.ProcessCmdKey(ref msg, keyData);
                }

                // 3. مرحلة التنقل التلقائي (Navigation/Tab) لباقي الأدوات
                this.SelectNextControl(this.ActiveControl, true, true, true, true);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        #endregion

        #region محرك التزامن (Sync Engine)

        // 1. عند كتابة رقم المستخدم في الحقل، يتم اختيار الاسم العربي تلقائياً
        private void TextBox3_TextChanged(object sender, EventArgs e)
        {
            if (_isSyncing || Name_User.DataSource == null)
                return;

            try
            {
                _isSyncing = true;
                string enteredUser = textBox3.Text.Trim();

                if (string.IsNullOrWhiteSpace(enteredUser))
                {
                    Name_User.SelectedIndex = -1;
                    return;
                }

                // التحقق من وجود المستخدم في القائمة قبل التعيين لتجنب بقاء اختيار قديم
                bool exists = _activeUsers.Any(u =>
                    string.Equals(u.Username, enteredUser, StringComparison.OrdinalIgnoreCase));

                if (exists)
                {
                    Name_User.SelectedValue = enteredUser;
                }
                else
                {
                    Name_User.SelectedIndex = -1;
                }
            }
            finally
            {
                _isSyncing = false;
            }
        }

        // 2. عند اختيار الاسم العربي من القائمة، يتم جلب رقم المستخدم ووضعه في textBox3
        private void Name_User_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (_isSyncing || Name_User.SelectedValue == null)
                return;

            try
            {
                _isSyncing = true;
                textBox3.Text = Name_User.SelectedValue.ToString();
            }
            finally
            {
                _isSyncing = false;
            }
        }

        #endregion

        #region إدارة الذاكرة المحلية (Remember Me)

        private void LoadRememberedSettings()
        {
            if (Properties.Settings.Default.RememberMe)
            {
                checkBox1.Checked = true;
                textBox3.Text = Properties.Settings.Default.LastUsername;
                textBox4.Focus();
            }
            else
            {
                textBox3.Focus();
            }
        }

        private void SaveRememberedSettings()
        {
            if (checkBox1.Checked)
            {
                Properties.Settings.Default.RememberMe = true;
                Properties.Settings.Default.LastUsername = textBox3.Text.Trim();
            }
            else
            {
                Properties.Settings.Default.RememberMe = false;
                Properties.Settings.Default.LastUsername = string.Empty;
            }

            Properties.Settings.Default.Save();
        }

        #endregion

        #region أحداث الأزرار والتحقق (Actions & Authentication)

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out string userNumber, out string password))
                return;

            try
            {
                SetBusyState(true);

                UserEntity loggedInUser = await AuthRepository.AuthenticateUserAsync(userNumber, password);

                if (loggedInUser != null)
                {
                    SaveRememberedSettings();
                    UserSession.SetSession(loggedInUser);
                    SystemConstants.CurrentUser = loggedInUser;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        SystemConstants.Messages.LoginFailed,
                        "فشل الدخول",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    textBox4.Clear();
                    textBox4.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء الاتصال بقاعدة البيانات:\n" + ex.Message,
                    "خطأ نظام",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetBusyState(false);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion

        #region دوال مساعدة (Helper Methods)

        private bool ValidateInputs(out string userNumber, out string password)
        {
            userNumber = textBox3.Text.Trim();
            password = textBox4.Text.Trim();

            if (string.IsNullOrEmpty(userNumber))
            {
                MessageBox.Show(SystemConstants.Messages.RequiredFields, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show(SystemConstants.Messages.RequiredFields, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return false;
            }

            return true;
        }

        private void SetBusyState(bool isBusy)
        {
            button1.Enabled = !isBusy;
            textBox3.Enabled = !isBusy;
            textBox4.Enabled = !isBusy;
            Name_User.Enabled = !isBusy;
            this.UseWaitCursor = isBusy;
        }

        #endregion
    }
}