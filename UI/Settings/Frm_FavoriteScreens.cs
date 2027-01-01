using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Settings
{
    [ScreenPermission("إدارة النظام", "تحديد الشاشات المفضلة", SortOrder = 66)]
    public partial class Frm_FavoriteScreens : BaseForm
    {
        private readonly SystemWorkspaceRepository _repo = new SystemWorkspaceRepository();
        private List<FavoriteScreenDto> _allScreens = new List<FavoriteScreenDto>();

        public Frm_FavoriteScreens()
        {
            InitializeComponent();
            Load += async (s, e) => await LoadScreensAsync();
            txtSearch.TextChanged += (s, e) => RenderRows();
            btnSave.Click += async (s, e) => await SaveAsync();
            btnClose.Click += (s, e) => Close();
            dgvScreens.CellValueChanged += DgvScreens_CellValueChanged;
            dgvScreens.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (dgvScreens.IsCurrentCellDirty)
                    dgvScreens.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
        }

        private async Task LoadScreensAsync()
        {
            try
            {
                int userId = UserSession.UserId > 0
                    ? UserSession.UserId
                    : (SystemConstants.CurrentUser?.UserID ?? 0);
                bool isSuperAdmin = UserSession.IsSuperAdmin ||
                    (SystemConstants.CurrentUser?.IsSuperAdmin ?? false);

                var discovered = ScreenPermissionDiscovery.DiscoverScreens()
                    .Where(s => !s.IsOperationPermission &&
                                (isSuperAdmin ||
                                 UserSession.UserId <= 0 ||
                                 UserSession.HasPermission(s.PermissionCode, PermissionAction.View)))
                    .ToList();

                _allScreens = discovered.Select(s => new FavoriteScreenDto
                {
                    PermissionCode = s.PermissionCode,
                    ModuleName = s.ModuleName,
                    DisplayName = s.DisplayName,
                    SortOrder = s.SortOrder,
                    IsFavorite = false
                }).ToList();

                RenderRows();

                if (userId > 0)
                {
                    var existingFavs = await _repo.GetUserFavoritesAsync(userId);
                    var favSet = new HashSet<string>(existingFavs.Select(x => x.PermissionCode), StringComparer.OrdinalIgnoreCase);

                    foreach (var item in _allScreens)
                        item.IsFavorite = favSet.Contains(item.PermissionCode);

                    if (!IsDisposed)
                        RenderRows();
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_FavoriteScreens.LoadScreensAsync");
                MessageBox.Show($"تعذر تحميل الشاشات:\n{ex.Message}", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RenderRows()
        {
            string q = txtSearch.Text.Trim();
            var filtered = string.IsNullOrWhiteSpace(q)
                ? _allScreens
                : _allScreens.Where(x =>
                    x.DisplayName.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    x.ModuleName.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    x.PermissionCode.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            dgvScreens.SuspendLayout();
            try
            {
                dgvScreens.Rows.Clear();
                foreach (var item in filtered)
                {
                    int idx = dgvScreens.Rows.Add();
                    var row = dgvScreens.Rows[idx];
                    row.Cells[colIsFavorite.Index].Value = item.IsFavorite;
                    row.Cells[colModuleName.Index].Value = item.ModuleName;
                    row.Cells[colDisplayName.Index].Value = item.DisplayName;
                    row.Cells[colPermissionCode.Index].Value = item.PermissionCode;
                    row.Tag = item;
                }
            }
            finally
            {
                dgvScreens.ResumeLayout();
            }
        }

        private void DgvScreens_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colIsFavorite.Index) return;
            var row = dgvScreens.Rows[e.RowIndex];
            if (row.Tag is FavoriteScreenDto dto)
            {
                dto.IsFavorite = row.Cells[colIsFavorite.Index].Value is bool b && b;
            }
        }

        private async Task SaveAsync()
        {
            try
            {
                btnSave.Enabled = false;
                int userId = UserSession.UserId > 0
                    ? UserSession.UserId
                    : (SystemConstants.CurrentUser?.UserID ?? 0);
                var selectedCodes = _allScreens.Where(x => x.IsFavorite).Select(x => x.PermissionCode).ToList();
                await _repo.SaveUserFavoritesAsync(userId, selectedCodes);
                DialogResult = DialogResult.OK;
                MessageBox.Show("تم حفظ الشاشات المفضلة بنجاح.", "حفظ المفضلة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_FavoriteScreens.SaveAsync");
                MessageBox.Show($"تعذر حفظ المفضلة:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }
    }
}
