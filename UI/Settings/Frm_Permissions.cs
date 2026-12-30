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
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Settings
{
    /// <summary>
    /// شاشة إدارة صلاحيات المستخدمين:
    /// تبويب 1: صلاحيات الشاشات (مع شجرة الأنظمة والوحدات على غرار الأونكس)
    /// تبويب 2: صلاحيات العمليات (سياسات السماح الخاصة المفصولة عن الشاشات)
    /// </summary>
    [ScreenPermission("إدارة النظام", "إدارة الصلاحيات", SortOrder = 65)]
    public partial class Frm_Permissions : BaseEntryForm
    {
        private readonly UserRepository _userRepo = new UserRepository();
        private readonly PermissionRepository _permissionRepo = new PermissionRepository();

        private List<UserListItemDto> _users = new List<UserListItemDto>();
        private List<UserPermissionDto> _allMatrix = new List<UserPermissionDto>();
        private BindingList<UserPermissionDto> _screenMatrix = new BindingList<UserPermissionDto>();
        private List<UserPermissionDto> _operationItems = new List<UserPermissionDto>();
        private readonly List<CheckBox> _operationCheckBoxes = new List<CheckBox>();
        private bool _isBindingUsers = false;
        private bool _isBuildingTree = false;
        private string _selectedModuleFilter = string.Empty;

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
                _allMatrix = new List<UserPermissionDto>();
                _screenMatrix = new BindingList<UserPermissionDto>();
                _operationItems = new List<UserPermissionDto>();
                dgvPermissions.DataSource = _screenMatrix;
                tvModules.Nodes.Clear();
                pnlOperations.Controls.Clear();
                _operationCheckBoxes.Clear();
                lblSuperAdminNote.Visible = false;
                ChangeFormMode(FormMode.View);
                return;
            }

            try
            {
                ShowLoading();
                lblSuperAdminNote.Visible = selected.IsSuperAdmin;

                _allMatrix = await _permissionRepo.GetUserPermissionsMatrixAsync(selected.UserId);
                _operationItems = _allMatrix.Where(x => x.IsOperationPermission).ToList();

                BuildModuleTree();
                ApplyScreenModuleFilter();
                BuildOperationCheckBoxes();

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

        private void BuildModuleTree()
        {
            _isBuildingTree = true;
            try
            {
                tvModules.Nodes.Clear();
                var screensOnly = _allMatrix.Where(x => !x.IsOperationPermission).ToList();
                var root = new TreeNode($"جميع الشاشات ({screensOnly.Count})") { Tag = string.Empty };

                var modules = screensOnly
                    .GroupBy(x => string.IsNullOrWhiteSpace(x.ModuleName) ? "عام" : x.ModuleName.Trim())
                    .OrderBy(g => g.Min(x => x.SortOrder))
                    .ThenBy(g => g.Key);

                foreach (var mod in modules)
                {
                    var node = new TreeNode($"{mod.Key} ({mod.Count()})") { Tag = mod.Key };
                    root.Nodes.Add(node);
                }

                tvModules.Nodes.Add(root);
                root.Expand();

                TreeNode toSelect = root;
                if (!string.IsNullOrWhiteSpace(_selectedModuleFilter))
                {
                    foreach (TreeNode child in root.Nodes)
                    {
                        if (string.Equals(child.Tag as string, _selectedModuleFilter, StringComparison.OrdinalIgnoreCase))
                        {
                            toSelect = child;
                            break;
                        }
                    }
                }
                tvModules.SelectedNode = toSelect;
                _selectedModuleFilter = toSelect.Tag as string ?? string.Empty;
            }
            finally
            {
                _isBuildingTree = false;
            }
        }

        private void ApplyScreenModuleFilter()
        {
            var filtered = _allMatrix
                .Where(x => !x.IsOperationPermission &&
                            (string.IsNullOrWhiteSpace(_selectedModuleFilter) ||
                             string.Equals(
                                 string.IsNullOrWhiteSpace(x.ModuleName) ? "عام" : x.ModuleName.Trim(),
                                 _selectedModuleFilter,
                                 StringComparison.OrdinalIgnoreCase)))
                .ToList();

            _screenMatrix = new BindingList<UserPermissionDto>(filtered);
            dgvPermissions.DataSource = _screenMatrix;
        }

        private void BuildOperationCheckBoxes()
        {
            pnlOperations.SuspendLayout();
            pnlOperations.Controls.Clear();
            _operationCheckBoxes.Clear();

            if (_operationItems.Count == 0)
            {
                var emptyLbl = new Label
                {
                    Text = "لا توجد صلاحيات عمليات مسجلة حالياً.",
                    Location = new Point(16, 16),
                    Size = new Size(400, 26),
                    ForeColor = Color.FromArgb(100, 116, 139)
                };
                pnlOperations.Controls.Add(emptyLbl);
                pnlOperations.ResumeLayout();
                return;
            }

            int colWidth = Math.Max(480, (pnlOperations.ClientSize.Width - 48) / 2);
            int yLeft = 14;
            int yRight = 14;

            for (int i = 0; i < _operationItems.Count; i++)
            {
                var item = _operationItems[i];
                bool isLeftCol = (i % 2 == 0);
                int x = isLeftCol ? 16 : (16 + colWidth + 16);
                int y = isLeftCol ? yLeft : yRight;

                var chk = new CheckBox
                {
                    Text = $"[{item.ModuleName}] {item.DisplayName}",
                    Checked = item.CanEdit || item.CanView,
                    Location = new Point(x, y),
                    Size = new Size(colWidth, 28),
                    Tag = item,
                    AutoEllipsis = true,
                    Enabled = CurrentMode == FormMode.Edit && ActiveUser != null && ActiveUser.IsSuperAdmin
                };
                chk.CheckedChanged += (s, e) =>
                {
                    if (s is CheckBox box && box.Tag is UserPermissionDto dto)
                    {
                        dto.CanView = box.Checked;
                        dto.CanEdit = box.Checked;
                    }
                };

                pnlOperations.Controls.Add(chk);
                _operationCheckBoxes.Add(chk);

                if (isLeftCol) yLeft += 34;
                else yRight += 34;
            }

            pnlOperations.ResumeLayout();
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            bool isAdmin = ActiveUser != null && ActiveUser.IsSuperAdmin;
            bool editable = !isReadOnly && isAdmin;

            cmbUsers.Enabled = !editable;
            btnSyncScreens.Enabled = !editable && isAdmin;
            btnGrantAll.Enabled = editable;
            btnClearAll.Enabled = editable;
            tvModules.Enabled = true;

            dgvPermissions.ReadOnly = !editable;
            colModuleName.ReadOnly = true;
            colDisplayName.ReadOnly = true;
            colPermissionCode.ReadOnly = true;
            colCanView.ReadOnly = !editable;
            colCanAdd.ReadOnly = !editable;
            colCanEdit.ReadOnly = !editable;
            colCanDelete.ReadOnly = !editable;
            colCanPrint.ReadOnly = !editable;

            foreach (var chk in _operationCheckBoxes)
            {
                chk.Enabled = editable;
            }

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

        private void TvModules_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (_isBuildingTree || e.Node == null) return;
            _selectedModuleFilter = e.Node.Tag as string ?? string.Empty;
            ApplyScreenModuleFilter();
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
                        ? $"تم اكتشاف وإدراج ({added}) شاشة/صلاحية جديدة تلقائياً في جدول الصلاحيات."
                        : "جميع شاشات وصلاحيات النظام الحالية مسجلة ومحدّثة بالفعل.",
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
            SetAllPermissionsForActiveTab(true);
        }

        private void BtnClearAll_Click(object sender, EventArgs e)
        {
            SetAllPermissionsForActiveTab(false);
        }

        private void SetAllPermissionsForActiveTab(bool value)
        {
            if (CurrentMode != FormMode.Edit) return;

            if (tabPermissions.SelectedTab == tpOperations)
            {
                foreach (var chk in _operationCheckBoxes)
                    chk.Checked = value;
                return;
            }

            foreach (var item in _screenMatrix)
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
            await _permissionRepo.SaveUserPermissionsAsync(selected.UserId, _allMatrix, GetEffectiveUserId(), transaction);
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
