using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Entities;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
using AlRowad_ERP.Repositories;
using AlRowad_ERP.UI.Base;
using AlRowad_ERP.UI.Forms.Maintenance;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    public partial class LongUesr : BaseForm
    {
        #region الحقول والمتغيرات (Fields)

        private readonly CompanyRepository _companyRepo = new CompanyRepository();
        private bool _isSyncing = false;
        private bool _initialDataLoaded = false;
        private List<UserEntity> _activeUsers = new List<UserEntity>();

        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;

        private sealed class LookupItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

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

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!IsInDesignMode && _initialDataLoaded)
            {
                ApplyInitialFocus();
            }
        }

        #endregion

        #region تحميل البيانات (Data Loading)

        private async void LongUesr_Load(object sender, EventArgs e)
        {
            if (IsInDesignMode) return;
            await LoadInitialDataAsync();
        }

        private async Task LoadInitialDataAsync()
        {
            try
            {
                SetBusyState(true);

                // جلب بيانات المؤسسة والمستخدمين النشطين بالتوازي
                var companyTask = _companyRepo.GetCompanyInfoAsync();
                var usersTask = AuthRepository.GetAllActiveUsersAsync();

                await Task.WhenAll(companyTask, usersTask);

                BindCompanyAndBranch(companyTask.Result);

                _activeUsers = usersTask.Result?.ToList() ?? new List<UserEntity>();

                _isSyncing = true;
                Name_User.DataSource = _activeUsers;
                Name_User.DisplayMember = "FullName";
                Name_User.ValueMember = "Username";
                Name_User.SelectedIndex = -1;
                _isSyncing = false;

                LoadRememberedSettings();
                _initialDataLoaded = true;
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
                // فك القفل عن الأدوات أولاً ثم توجيه التركيز لتجنب تجاهل Focus على أداة معطّلة
                SetBusyState(false);
            }

            ApplyInitialFocus();
        }

        private void BindCompanyAndBranch(CompanyInfoDto company)
        {
            string companyName = !string.IsNullOrWhiteSpace(company?.Company_Name_Ar)
                ? company.Company_Name_Ar.Trim()
                : (!string.IsNullOrWhiteSpace(company?.Company_Name_En)
                    ? company.Company_Name_En.Trim()
                    : "نظام الرواد ERP");

            int companyId = company?.Company_ID > 0 ? company.Company_ID : 1;

            // تعبئة اسم المؤسسة (comboBox1) من جدول Company_Info
            var companies = new List<LookupItem>
            {
                new LookupItem { Id = companyId, Name = companyName }
            };
            comboBox1.DataSource = companies;
            comboBox1.DisplayMember = nameof(LookupItem.Name);
            comboBox1.ValueMember = nameof(LookupItem.Id);
            comboBox1.SelectedIndex = 0;

            // تعبئة اسم الفرع (comboBox2) — افتراضياً المركز الرئيسي مع العنوان إن كان مختصراً
            string branchName = "المركز الرئيسي";
            if (!string.IsNullOrWhiteSpace(company?.Address))
            {
                string addr = company.Address.Trim();
                if (addr.Length <= 40)
                    branchName = $"المركز الرئيسي - {addr}";
            }

            var branches = new List<LookupItem>
            {
                new LookupItem { Id = 1, Name = branchName }
            };
            comboBox2.DataSource = branches;
            comboBox2.DisplayMember = nameof(LookupItem.Name);
            comboBox2.ValueMember = nameof(LookupItem.Id);
            comboBox2.SelectedIndex = 0;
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

        #region إدارة الذاكرة المحلية والتركيز الذكي (Remember Me & Focus)

        private void LoadRememberedSettings()
        {
            if (Properties.Settings.Default.RememberMe)
            {
                checkBox1.Checked = true;
                textBox3.Text = Properties.Settings.Default.LastUsername?.Trim() ?? string.Empty;
            }
            else
            {
                checkBox1.Checked = false;
            }
        }

        /// <summary>
        /// توجيه التركيز تلقائياً إلى كلمة السر عند تفعيل «تذكرني» وتوفر اسم مستخدم محفوظ، وإلا إلى رقم المستخدم
        /// </summary>
        private void ApplyInitialFocus()
        {
            if (this.IsDisposed || !this.IsHandleCreated)
                return;

            bool focusPassword = checkBox1.Checked && !string.IsNullOrWhiteSpace(textBox3.Text);
            Control target = focusPassword ? (Control)textBox4 : textBox3;

            this.BeginInvoke(new Action(() =>
            {
                if (this.IsDisposed || target == null || !target.Enabled || !target.CanFocus)
                    return;

                this.ActiveControl = target;
                target.Focus();
                if (target is TextBox tb)
                    tb.SelectAll();
            }));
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
            if (TryHandleVendorMaintenancePassword())
                return;

            if (!ValidateInputs(out string userNumber, out string password))
                return;

            bool shouldRefocusPassword = false;

            try
            {
                SetBusyState(true);

                UserEntity loggedInUser = await AuthRepository.AuthenticateUserAsync(userNumber, password);

                if (loggedInUser != null)
                {
                    SaveRememberedSettings();
                    UserSession.SetSession(loggedInUser);
                    SystemConstants.CurrentUser = loggedInUser;
                    await new SystemSettingsRepository().LoadIntoHelperAsync();
                    var userGrants = await new PermissionRepository().GetUserGrantsAsync(loggedInUser.UserID);
                    UserSession.SetPermissions(userGrants);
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
                    shouldRefocusPassword = true;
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

            if (shouldRefocusPassword && !this.IsDisposed)
            {
                this.ActiveControl = textBox4;
                textBox4.Focus();
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool TryHandleVendorMaintenancePassword()
        {
            string rawPassword = textBox4.Text;
            if (string.IsNullOrEmpty(rawPassword))
                return false;

            string configuredHash = VendorRestoreGuard.GetConfiguredHash();
            if (!VendorRestoreGuard.IsValidPbkdf2Hash(configuredHash))
                return false;

            bool userBoxEmpty = string.IsNullOrWhiteSpace(textBox3.Text);
            DateTime nowUtc = DateTime.UtcNow;
            bool lockoutActive = VendorRestoreGuard.SessionLockoutUntilUtc.HasValue &&
                                 nowUtc < VendorRestoreGuard.SessionLockoutUntilUtc.Value;

            // إذا كان رقم المستخدم مملوءاً (مثلاً عبر «تذكرني»)، نتحقق بصمت دون التأثير على عدّاد قفل الصيانة لأخطاء المستخدمين العاديين
            if (!userBoxEmpty)
            {
                if (lockoutActive)
                    return false;

                if (!PasswordHasher.VerifyPassword(rawPassword, configuredHash, out _))
                    return false;

                VendorRestoreGuard.ResetSessionLockout();
                textBox4.Clear();
                OpenVendorMaintenanceConsole();
                return true;
            }

            // عند ترك رقم المستخدم فارغاً مع إدخال كلمة سر، نتحقق عبر حارس الصيانة الفنية مع القفل المؤقت
            bool isValid = VendorRestoreGuard.ValidateVendorLogin(
                rawPassword,
                configuredHash,
                VendorRestoreGuard.SessionFailedAttempts,
                VendorRestoreGuard.SessionLockoutUntilUtc,
                nowUtc,
                out bool passwordFailed,
                out string errorMessage);

            if (isValid)
            {
                VendorRestoreGuard.ResetSessionLockout();
                textBox4.Clear();
                OpenVendorMaintenanceConsole();
                return true;
            }

            if (passwordFailed)
            {
                VendorRestoreGuard.RegisterSessionFailure(nowUtc);
                DatabaseHelper.LogSystemError(
                    "فشل محاولة الدخول إلى وحدة الصيانة الفنية من شاشة تسجيل الدخول.",
                    string.Empty,
                    "VendorMaintenance.Login");
            }

            MessageBox.Show(errorMessage, "فشل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Error);
            textBox4.Clear();
            this.ActiveControl = textBox4;
            textBox4.Focus();
            return true;
        }

        private void OpenVendorMaintenanceConsole()
        {
            try
            {
                this.Hide();
                using (var console = new Frm_VendorMaintenanceConsole())
                {
                    console.ShowDialog();
                }
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    this.Show();
                    this.Activate();
                    textBox4.Clear();
                    ApplyInitialFocus();
                }
            }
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
            comboBox1.Enabled = !isBusy;
            comboBox2.Enabled = !isBusy;
            textBox3.Enabled = !isBusy;
            textBox4.Enabled = !isBusy;
            Name_User.Enabled = !isBusy;
            checkBox1.Enabled = !isBusy;
            this.UseWaitCursor = isBusy;
        }

        #endregion
    }
}
