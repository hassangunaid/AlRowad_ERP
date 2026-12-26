using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Settings
{
    /// <summary>
    /// شاشة إدارة صلاحيات المستخدمين مع اكتشاف ومزامنة تلقائية لأي شاشة جديدة في المشروع.
    /// التصميم مفصول بالكامل في Frm_Permissions.Designer.cs وتستخدم شريط AlRowadSettingsToolBar الموحد.
    /// </summary>
    [ScreenPermission("إدارة النظام", "إدارة الصلاحيات", SortOrder = 65)]
    public partial class Frm_Permissions : BaseEntryForm
    {
        private readonly UserRepository _userRepo = new UserRepository();
        private readonly PermissionRepository _permissionRepo = new PermissionRepository();

        private List<UserListItemDto> _users = new List<UserListItemDto>();
        private BindingList<UserPermissionDto> _matrix = new BindingList<UserPermissionDto>();
        private bool _isBindingUsers = false;

        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;

        // التسجيل الرقابي يتم داخل PermissionRepository
        protected override bool EnableCentralizedAuditLog => false;

        public Frm_Permissions()
        {
            InitializeComponent();

            MainTableName = SystemConstants.Tables.User_Permissions;
            this.Load -= Frm_Permissions_Load;
            this.Load += Frm_Permissions_Load;
        }

        private async void Frm_Permissions_Load(object sender, EventArgs e)
        {
            if (IsInDesignMode) return;
            await InitializePermissionsScreenAsync();
        }

        private async Task InitializePermissionsScreenAsync()
        {
            try
            {
                _isBindingUsers = true;
                ShowLoading();

                // مزامنة تلقائية للشاشات المكتشفة عند فتح شاشة الصلاحيات لأول مرة
                await _permissionRepo.SyncDiscoveredScreensAsync();

                _users = await _userRepo.GetAllUsersAsync();
                cmbUsers.DisplayMember = nameof(UserListItemDto.Username);
                cmbUsers.ValueMember = nameof(UserListItemDto.UserId);
                cmbUsers.DataSource = _users;

                UserListItemDto preferred = _users.FirstOrDefault(u => !u.IsSuperAdmin) ?? _users.FirstOrDefault();
                if (preferred != null)
                {
                    cmbUsers.SelectedValue = preferred.UserId;
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_Permissions.Initialize");
                MessageBox.Show($"تعذر تهيئة شاشة الصلاحيات:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBindingUsers = false;
                HideLoading();
            }

            await LoadSelectedUserPermissionsAsync();
        }

        private UserListItemDto GetSelectedUser()
        {
            return cmbUsers.SelectedItem as UserListItemDto;
        }

        private async Task LoadSelectedUserPermissionsAsync()
        {
            UserListItemDto selected = GetSelectedUser();
            if (selected == null)
            {
                _matrix = new BindingList<UserPermissionDto>();
                dgvPermissions.DataSource = _matrix;
                lblSuperAdminNote.Visible = false;
                ChangeFormMode(FormMode.View);
                return;
            }

            try
            {
                ShowLoading();
                lblSuperAdminNote.Visible = selected.IsSuperAdmin;

                List<UserPermissionDto> rows = await _permissionRepo.GetUserPermissionsMatrixAsync(selected.UserId);
                _matrix = new BindingList<UserPermissionDto>(rows);
                dgvPermissions.DataSource = _matrix;

                ChangeFormMode(FormMode.RecordSelected);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_Permissions.LoadMatrix");
                MessageBox.Show($"تعذر تحميل صلاحيات المستخدم:\n{ex.Message}", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ChangeFormMode(FormMode.View);
            }
            finally
            {
                HideLoading();
            }
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            bool isAdmin = ActiveUser != null && ActiveUser.IsSuperAdmin;
            bool editable = !isReadOnly && isAdmin;

            cmbUsers.Enabled = !editable;
            btnSyncScreens.Enabled = !editable && isAdmin;
            btnGrantAll.Enabled = editable;
            btnClearAll.Enabled = editable;

            dgvPermissions.ReadOnly = !editable;
            colModuleName.ReadOnly = true;
            colDisplayName.ReadOnly = true;
            colPermissionCode.ReadOnly = true;
            colCanView.ReadOnly = !editable;
            colCanAdd.ReadOnly = !editable;
            colCanEdit.ReadOnly = !editable;
            colCanDelete.ReadOnly = !editable;
            colCanPrint.ReadOnly = !editable;

            if (SettingsToolBar != null && !isAdmin)
            {
                SettingsToolBar.btn_Edit.Enabled = false;
                SettingsToolBar.btn_Save.Enabled = false;
                SettingsToolBar.btn_Cancel.Enabled = false;
            }
        }

        #region أحداث الواجهة

        private async void CmbUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isBindingUsers) return;
            if (CurrentMode == FormMode.Edit) return;
            await LoadSelectedUserPermissionsAsync();
        }

        private async void BtnSyncScreens_Click(object sender, EventArgs e)
        {
            if (ActiveUser == null || !ActiveUser.IsSuperAdmin)
            {
                MessageBox.Show("مزامنة الشاشات متاحة لمدير النظام فقط.", "صلاحية مقيّدة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ShowLoading();
                int added = await _permissionRepo.SyncDiscoveredScreensAsync();
                await LoadSelectedUserPermissionsAsync();

                MessageBox.Show(
                    added > 0
                        ? $"تم اكتشاف وإدراج ({added}) شاشة جديدة تلقائياً في جدول الصلاحيات."
                        : "جميع شاشات النظام الحالية مسجلة ومحدّثة بالفعل.",
                    "مزامنة الشاشات التلقائية",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_Permissions.SyncScreens");
                MessageBox.Show($"تعذرت مزامنة الشاشات:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                HideLoading();
            }
        }

        private void BtnGrantAll_Click(object sender, EventArgs e)
        {
            SetAllPermissions(true);
        }

        private void BtnClearAll_Click(object sender, EventArgs e)
        {
            SetAllPermissions(false);
        }

        private void SetAllPermissions(bool value)
        {
            if (CurrentMode != FormMode.Edit) return;

            foreach (var item in _matrix)
            {
                item.CanView = value;
                item.CanAdd = value;
                item.CanEdit = value;
                item.CanDelete = value;
                item.CanPrint = value;
            }
            dgvPermissions.Refresh();
        }

        #endregion

        #region تجاوزات BaseEntryForm المرتبطة بشريط AlRowadSettingsToolBar

        public override void OnEdit()
        {
            if (ActiveUser == null || !ActiveUser.IsSuperAdmin)
            {
                MessageBox.Show("تعديل الصلاحيات متاح لمدير النظام فقط.", "صلاحية مقيّدة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (GetSelectedUser() == null)
            {
                MessageBox.Show("يرجى اختيار مستخدم أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ChangeFormMode(FormMode.Edit);
        }

        public override async void OnCancel()
        {
            await LoadSelectedUserPermissionsAsync();
        }

        public override void OnDelete()
        {
            MessageBox.Show("لا يتم حذف الصلاحيات؛ يمكنك إلغاء تفعيلها وحفظ التعديلات.", "قيد رقابي", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
            UserListItemDto selected = GetSelectedUser();
            if (selected == null)
                return false;

            dgvPermissions.EndEdit();
            await _permissionRepo.SaveUserPermissionsAsync(selected.UserId, _matrix, GetEffectiveUserId(), transaction);
            return true;
        }

        protected override async void RefreshData()
        {
            UserListItemDto selected = GetSelectedUser();
            if (selected != null && selected.UserId == UserSession.UserId)
            {
                var grants = await _permissionRepo.GetUserGrantsAsync(selected.UserId);
                UserSession.SetPermissions(grants);
            }

            await LoadSelectedUserPermissionsAsync();
        }

        #endregion
    }
}
