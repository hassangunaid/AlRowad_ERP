using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Data;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Settings
{
    /// <summary>
    /// شاشة إدارة بيانات المستخدمين وتغيير كلمات المرور (PBKDF2-HMAC-SHA256).
    /// التصميم مفصول بالكامل في Frm_Users.Designer.cs وتستخدم شريط الأدوات الموحد AlRowadToolBar
    /// المربوط تلقائياً بالأب BaseEntryForm، دون أي SQL أو DataTable/DataRow داخل الواجهة.
    /// </summary>
    [ScreenPermission("إدارة النظام", "بيانات المستخدمين", SortOrder = 60)]
    public partial class Frm_Users : BaseEntryForm
    {
        private const string MaskedPasswordPlaceholder = "••••••••";

        private readonly UserRepository _userRepo = new UserRepository();

        private List<UserListItemDto> _users = new List<UserListItemDto>();
        private UserListItemDto _selectedUser;
        private bool _isLoadingGrid = false;
        private bool _isPasswordDirty = false;
        private bool _suppressPasswordDirty = false;

        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;

        // التسجيل الرقابي يتم بأمان داخل UserRepository لمنع تسريب أي كلمة مرور أو بصمة إلى سجل التدقيق
        protected override bool EnableCentralizedAuditLog => false;

        public Frm_Users()
        {
            InitializeComponent();

            MainTableName = SystemConstants.Tables.Users;
            PrimaryIdFieldName = "txt_UserId";

            this.Load -= Frm_Users_Load;
            this.Load += Frm_Users_Load;
        }

        #region التحميل وإدارة الحالة

        private async void Frm_Users_Load(object sender, EventArgs e)
        {
            if (IsInDesignMode) return;

            bool isAdmin = ActiveUser != null && ActiveUser.IsSuperAdmin;
            lblRoleBanner.Text = isAdmin
                ? "الصلاحية الحالية: مدير نظام كامل — يمكنك إدارة جميع الحسابات وتشفير/إعادة تعيين كلمات المرور."
                : "الصلاحية الحالية: مستخدم قياسي — يمكنك تغيير كلمة المرور الخاصة بحسابك فقط.";

            await LoadUsersAsync(ActiveUser?.UserID ?? 0);
        }

        private async Task LoadUsersAsync(int selectUserId)
        {
            try
            {
                _isLoadingGrid = true;
                ShowLoading();

                bool isAdmin = ActiveUser != null && ActiveUser.IsSuperAdmin;
                List<UserListItemDto> rows;

                if (isAdmin)
                {
                    rows = await _userRepo.GetAllUsersAsync();
                }
                else
                {
                    rows = new List<UserListItemDto>();
                    var self = await _userRepo.GetUserByIdAsync(ActiveUser?.UserID ?? 0);
                    if (self != null) rows.Add(self);
                }

                _users = rows;
                dgvUsers.DataSource = null;
                dgvUsers.DataSource = _users;

                UserListItemDto target = _users.FirstOrDefault(u => u.UserId == selectUserId) ?? _users.FirstOrDefault();
                if (target != null)
                {
                    SelectGridRowByUserId(target.UserId);
                    DisplayUser(target);
                    ChangeFormMode(FormMode.RecordSelected);
                }
                else
                {
                    ClearEditor();
                    ChangeFormMode(FormMode.View);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_Users.LoadUsersAsync");
                MessageBox.Show($"تعذر تحميل بيانات المستخدمين:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingGrid = false;
                HideLoading();
            }
        }

        private void SelectGridRowByUserId(int userId)
        {
            if (dgvUsers == null) return;
            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                if (row.DataBoundItem is UserListItemDto item && item.UserId == userId)
                {
                    row.Selected = true;
                    dgvUsers.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        private void SetPasswordFieldsMasked(bool showMaskedPlaceholder)
        {
            _suppressPasswordDirty = true;
            try
            {
                chkShowPassword.Checked = false;
                txtPassword.UseSystemPasswordChar = true;
                txtConfirmPassword.UseSystemPasswordChar = true;

                string value = showMaskedPlaceholder ? MaskedPasswordPlaceholder : string.Empty;
                txtPassword.Text = value;
                txtConfirmPassword.Text = value;
                _isPasswordDirty = false;
            }
            finally
            {
                _suppressPasswordDirty = false;
            }
        }

        private void DisplayUser(UserListItemDto user)
        {
            _selectedUser = user;
            if (user == null)
            {
                ClearEditor();
                return;
            }

            txt_UserId.Text = user.UserId.ToString();
            txtUsername.Text = user.Username;
            txtFullName.Text = user.FullName;
            // عرض قناع ثابت في حقل كلمة المرور فقط دون تحميل أي كلمة مرور أو بصمة إلى الواجهة
            SetPasswordFieldsMasked(true);
            chkIsActive.Checked = user.IsActive;
            chkIsSuperAdmin.Checked = user.IsSuperAdmin;

            UpdateEncryptionBadge(user.IsPasswordHashed);

            string created = user.CreatedAt.HasValue ? user.CreatedAt.Value.ToString("yyyy-MM-dd HH:mm") : "-";
            string updated = user.UpdatedAt.HasValue ? user.UpdatedAt.Value.ToString("yyyy-MM-dd HH:mm") : "-";
            lblAuditInfo.Text =
                $"الإنشاء: {(string.IsNullOrWhiteSpace(user.CreatedByName) ? "-" : user.CreatedByName)} ({created})\n" +
                $"آخر تعديل: {(string.IsNullOrWhiteSpace(user.UpdatedByName) ? "-" : user.UpdatedByName)} ({updated})";
        }

        private void ClearEditor()
        {
            _selectedUser = null;
            txt_UserId.Clear();
            txtUsername.Clear();
            txtFullName.Clear();
            SetPasswordFieldsMasked(false);
            chkIsActive.Checked = true;
            chkIsSuperAdmin.Checked = false;
            lblEncryptionBadge.Text = "ستُشفّر تلقائياً (PBKDF2)";
            lblEncryptionBadge.BackColor = Color.FromArgb(230, 240, 252);
            lblEncryptionBadge.ForeColor = Color.FromArgb(26, 82, 118);
            lblAuditInfo.Text = string.Empty;
        }

        private void UpdateEncryptionBadge(bool isHashed)
        {
            if (isHashed)
            {
                lblEncryptionBadge.Text = "مشفر وآمن (PBKDF2-HMAC-SHA256)";
                lblEncryptionBadge.BackColor = Color.FromArgb(212, 239, 223);
                lblEncryptionBadge.ForeColor = Color.FromArgb(20, 90, 50);
            }
            else
            {
                lblEncryptionBadge.Text = "غير مشفر (نص قديم) — غيّر كلمة المرور لتشفيره";
                lblEncryptionBadge.BackColor = Color.FromArgb(250, 219, 216);
                lblEncryptionBadge.ForeColor = Color.FromArgb(146, 43, 33);
            }
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            bool isAdmin = ActiveUser != null && ActiveUser.IsSuperAdmin;
            bool isEditing = !isReadOnly;

            txt_UserId.ReadOnly = true;
            txtUsername.ReadOnly = !isEditing || !isAdmin;
            txtFullName.ReadOnly = !isEditing || !isAdmin;
            txtPassword.ReadOnly = !isEditing || !isAdmin;
            txtConfirmPassword.ReadOnly = !isEditing || !isAdmin;
            chkShowPassword.Enabled = isEditing && isAdmin && (CurrentMode == FormMode.New || _isPasswordDirty);
            chkIsActive.Enabled = isEditing && isAdmin;
            chkIsSuperAdmin.Enabled = isEditing && isAdmin;

            dgvUsers.Enabled = !isEditing;

            btnChangePassword.Enabled = !isEditing && _selectedUser != null && (isAdmin || _selectedUser.UserId == CurrentUserId);
            btnRefresh.Enabled = !isEditing;

            lblPasswordHint.Text = CurrentMode == FormMode.New
                ? "كلمة المرور إلزامية (حرف أو رقم واحد على الأقل) وتُشفّر تلقائياً."
                : "عند التعديل: اترك القناع كما هو للإبقاء على كلمة المرور الحالية، أو استبدله (حرف أو رقم واحد على الأقل).";

            // ضبط صلاحيات أزرار شريط الأدوات الموحّد AlRowadToolBar حسب نوع المستخدم والقيود الرقابية
            if (MainToolBar != null)
            {
                MainToolBar.btn_Delete.Enabled = false;
                MainToolBar.btn_Print.Enabled = false;
                MainToolBar.btn_AddFrom.Enabled = false;

                if (!isAdmin)
                {
                    MainToolBar.btn_New.Enabled = false;
                    MainToolBar.btn_Edit.Enabled = false;
                    MainToolBar.btn_Save.Enabled = false;
                    MainToolBar.btn_Cancel.Enabled = false;
                    MainToolBar.btn_Search.Enabled = false;
                }
            }
        }

        #endregion

        #region أحداث الواجهة

        private void TxtPassword_TextChanged(object sender, EventArgs e)
        {
            if (_suppressPasswordDirty) return;
            if (CurrentMode != FormMode.Edit && CurrentMode != FormMode.New) return;

            if (CurrentMode == FormMode.Edit && !_isPasswordDirty)
            {
                _isPasswordDirty = true;
                chkShowPassword.Enabled = ActiveUser != null && ActiveUser.IsSuperAdmin;

                // تفريغ حقل التأكيد تلقائياً عند بدء تعديل كلمة المرور لأول مرة
                if (txtConfirmPassword.Text == MaskedPasswordPlaceholder)
                {
                    txtConfirmPassword.Clear();
                }
            }
        }

        private void ChkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool show = chkShowPassword.Checked;
            txtPassword.UseSystemPasswordChar = !show;
            txtConfirmPassword.UseSystemPasswordChar = !show;
        }

        private void DgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (_isLoadingGrid) return;
            if (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit) return;

            if (dgvUsers.CurrentRow?.DataBoundItem is UserListItemDto item)
            {
                DisplayUser(item);
                ChangeFormMode(FormMode.RecordSelected);
            }
        }

        private void DgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvUsers.Columns[e.ColumnIndex].Name != "colPasswordStatus") return;

            if (dgvUsers.Rows[e.RowIndex].DataBoundItem is UserListItemDto item)
            {
                if (item.IsPasswordHashed)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(20, 90, 50);
                    e.CellStyle.BackColor = Color.FromArgb(232, 246, 238);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(146, 43, 33);
                    e.CellStyle.BackColor = Color.FromArgb(253, 237, 236);
                }
                e.CellStyle.Font = new Font(dgvUsers.Font, FontStyle.Bold);
            }
        }

        private async void BtnChangePassword_Click(object sender, EventArgs e)
        {
            await OpenChangePasswordDialogAsync();
        }

        private async void BtnRefresh_Click(object sender, EventArgs e)
        {
            await LoadUsersAsync(_selectedUser?.UserId ?? 0);
        }

        #endregion

        #region تجاوزات BaseEntryForm المرتبطة بشريط AlRowadToolBar

        public override void OnNew()
        {
            if (ActiveUser == null || !ActiveUser.IsSuperAdmin)
            {
                MessageBox.Show("إضافة مستخدمين جدد متاحة لمدير النظام فقط.", "صلاحية مقيّدة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ClearEditor();
            ChangeFormMode(FormMode.New);
            txtUsername.Focus();
        }

        public override async void OnEdit()
        {
            if (ActiveUser == null || !ActiveUser.IsSuperAdmin)
            {
                MessageBox.Show("تعديل بيانات المستخدمين متاح لمدير النظام فقط.", "صلاحية مقيّدة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedUser == null)
            {
                MessageBox.Show("يرجى اختيار مستخدم من القائمة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!await TryAcquireEditLockAsync())
                return;

            SetPasswordFieldsMasked(true);
            ChangeFormMode(FormMode.Edit);
            txtFullName.Focus();
        }

        public override async void OnCancel()
        {
            await ReleaseActiveLockAsync();

            if (_selectedUser != null)
            {
                DisplayUser(_selectedUser);
                ChangeFormMode(FormMode.RecordSelected);
            }
            else
            {
                await LoadUsersAsync(0);
            }
        }

        public override void OnDelete()
        {
            MessageBox.Show(
                "لحماية سجل التدقيق التاريخي للعمليات المحاسبية، لا يُسمح بحذف المستخدمين نهائياً.\nيمكنك تعديل المستخدم وإلغاء تفعيل خيار (الحساب نشط) بدلاً من ذلك.",
                "قيد رقابي",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        public override async void OnSearch()
        {
            if (ActiveUser == null || !ActiveUser.IsSuperAdmin)
                return;

            try
            {
                using (var search = new UniversalSearchForm("بحث عن المستخدمين (F9)", _userRepo.GetSearchQuery()))
                {
                    if (search.ShowDialog(this) == DialogResult.OK &&
                        int.TryParse(search.المعرف_المختار, out int selectedId))
                    {
                        await LoadUsersAsync(selectedId);
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_Users.OnSearch");
                MessageBox.Show($"حدث خطأ أثناء البحث عن المستخدمين:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override bool ValidateFields(Control parent)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("يرجى إدخال اسم المستخدم.", "التحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            string pwd = txtPassword.Text ?? string.Empty;
            string confirm = txtConfirmPassword.Text ?? string.Empty;

            if (CurrentMode == FormMode.New)
            {
                if (pwd.Length < UserRepository.MinPasswordLength)
                {
                    MessageBox.Show("يرجى إدخال كلمة المرور (حرف أو رقم واحد على الأقل).", "التحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return false;
                }

                if (!string.Equals(pwd, confirm, StringComparison.Ordinal))
                {
                    MessageBox.Show("كلمتا المرور غير متطابقتين.", "التحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirmPassword.Focus();
                    return false;
                }
            }
            else if (CurrentMode == FormMode.Edit && _isPasswordDirty && pwd.Length > 0)
            {
                if (pwd.Length < UserRepository.MinPasswordLength)
                {
                    MessageBox.Show("كلمة المرور الجديدة يجب أن تتكون من حرف أو رقم واحد على الأقل.", "التحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return false;
                }

                if (!string.Equals(pwd, confirm, StringComparison.Ordinal))
                {
                    MessageBox.Show("كلمتا المرور غير متطابقتين.", "التحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirmPassword.Focus();
                    return false;
                }
            }

            return true;
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
            bool isNew = CurrentMode == FormMode.New;
            string passwordToSave = isNew
                ? (txtPassword.Text ?? string.Empty)
                : ((_isPasswordDirty && !string.IsNullOrEmpty(txtPassword.Text)) ? txtPassword.Text : string.Empty);

            var model = new UserSaveModel
            {
                UserId = isNew ? 0 : (_selectedUser?.UserId ?? 0),
                Username = txtUsername.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                NewPassword = passwordToSave,
                IsActive = chkIsActive.Checked,
                IsSuperAdmin = chkIsSuperAdmin.Checked,
                ActorUserId = GetEffectiveUserId(),
                RowVersion = isNew ? null : _selectedUser?.RowVersion
            };

            int savedId = await _userRepo.SaveUserAsync(model, isNew, transaction);
            txt_UserId.Text = savedId.ToString();

            SetPasswordFieldsMasked(true);
            return true;
        }

        protected override async void RefreshData()
        {
            int targetId = 0;
            int.TryParse(txt_UserId.Text, out targetId);
            await LoadUsersAsync(targetId);

            if (ActiveUser != null && _selectedUser != null && _selectedUser.UserId == ActiveUser.UserID)
            {
                ActiveUser.Username = _selectedUser.Username;
                ActiveUser.FullName = _selectedUser.FullName;
                ActiveUser.IsActive = _selectedUser.IsActive;
                ActiveUser.IsSuperAdmin = _selectedUser.IsSuperAdmin;
                if (ActiveUser.IsActive)
                {
                    UserSession.SetSession(ActiveUser);
                }
            }
        }

        #endregion

        #region تغيير كلمة المرور

        private async Task OpenChangePasswordDialogAsync()
        {
            if (_selectedUser == null)
            {
                MessageBox.Show("يرجى اختيار مستخدم من القائمة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isAdmin = ActiveUser != null && ActiveUser.IsSuperAdmin;
            bool isSelf = ActiveUser != null && _selectedUser.UserId == ActiveUser.UserID;
            if (!isAdmin && !isSelf)
            {
                MessageBox.Show("لا تملك صلاحية تغيير كلمة مرور مستخدم آخر.", "صلاحية مقيّدة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool requireCurrent = !isAdmin;

            using (var dlg = new Frm_ChangePassword(_selectedUser.Username, requireCurrent))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    ShowLoading();
                    await _userRepo.ChangePasswordAsync(
                        _selectedUser.UserId,
                        dlg.CurrentPassword,
                        dlg.NewPassword,
                        requireCurrent,
                        GetEffectiveUserId());

                    await LoadUsersAsync(_selectedUser.UserId);

                    MessageBox.Show(
                        $"تم تحديث كلمة المرور للمستخدم ({_selectedUser.Username}) وتشفيرها بنجاح بخوارزمية PBKDF2-HMAC-SHA256.",
                        "نجاح تغيير كلمة المرور",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.LogError(ex, "Frm_Users.ChangePassword");
                    MessageBox.Show($"تعذر تغيير كلمة المرور:\n{ex.Message}", "تنبيه أمني", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    HideLoading();
                }
            }
        }

        #endregion
    }
}
