using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    [ScreenPermission("إدارة الوكيل المسوّق", "مساعد التقييم الفعلي", SortOrder = 25)]
    public partial class ShipmentEvaluationAssistantForm : BaseForm
    {
        private enum GroupField
        {
            None,
            Farmer,
            Shipment,
            Date,
            Item,
            Status
        }

        private enum SortField
        {
            None,
            Date,
            ShipmentCode,
            FarmerName,
            ItemName,
            NetAmount,
            Quantity
        }

        private readonly ShipmentEvaluationRepository _repo = new ShipmentEvaluationRepository();
        private List<ShipmentEvaluationAssistantRowDto> _allRows = new List<ShipmentEvaluationAssistantRowDto>();
        private bool _isLoadingFilters = false;
        private bool _isUpdatingCascade = false;

        public ShipmentEvaluationAssistantForm()
        {
            InitializeComponent();
            dtpFromDate.DateValue = DateTime.Today;
            dtpToDate.DateValue = DateTime.Today;
            dtpFromDate.Enabled = false;
            dtpToDate.Enabled = false;

            InitializeGroupAndSortCombos();
            WireEvents();
        }

        private void InitializeGroupAndSortCombos()
        {
            _isUpdatingCascade = true;
            try
            {
                BindComboItems(cmbGroup1, GetAllGroupOptions(), GroupField.Farmer.ToString());
                RebuildGroupCascade(fromLevel: 1);
                cmbGroup2.SelectedValue = GroupField.Shipment.ToString();
                RebuildGroupCascade(fromLevel: 2);

                BindComboItems(cmbSort1, GetAllSortOptions(), SortField.Date.ToString());
                RebuildSortCascade(fromLevel: 1);
                cmbSort2.SelectedValue = SortField.ShipmentCode.ToString();
                RebuildSortCascade(fromLevel: 2);

                var dirOptions = new List<CodeNameLookupDto>
                {
                    new CodeNameLookupDto { Code = "ASC", Name = "1- تصاعدي" },
                    new CodeNameLookupDto { Code = "DESC", Name = "2- تنازلي" }
                };
                cmbSortDir.DataSource = dirOptions;
                cmbSortDir.DisplayMember = "Name";
                cmbSortDir.ValueMember = "Code";
                cmbSortDir.SelectedValue = "DESC";
            }
            finally
            {
                _isUpdatingCascade = false;
            }
        }

        private static List<CodeNameLookupDto> GetAllGroupOptions() => new List<CodeNameLookupDto>
        {
            new CodeNameLookupDto { Code = GroupField.None.ToString(), Name = "-- بدون --" },
            new CodeNameLookupDto { Code = GroupField.Farmer.ToString(), Name = "المزارع" },
            new CodeNameLookupDto { Code = GroupField.Shipment.ToString(), Name = "رقم الحمولة" },
            new CodeNameLookupDto { Code = GroupField.Date.ToString(), Name = "التاريخ" },
            new CodeNameLookupDto { Code = GroupField.Item.ToString(), Name = "الصنف" },
            new CodeNameLookupDto { Code = GroupField.Status.ToString(), Name = "الحالة" }
        };

        private static List<CodeNameLookupDto> GetAllSortOptions() => new List<CodeNameLookupDto>
        {
            new CodeNameLookupDto { Code = SortField.None.ToString(), Name = "-- بدون --" },
            new CodeNameLookupDto { Code = SortField.Date.ToString(), Name = "التاريخ" },
            new CodeNameLookupDto { Code = SortField.ShipmentCode.ToString(), Name = "رقم الحمولة" },
            new CodeNameLookupDto { Code = SortField.FarmerName.ToString(), Name = "المزارع" },
            new CodeNameLookupDto { Code = SortField.ItemName.ToString(), Name = "الصنف" },
            new CodeNameLookupDto { Code = SortField.NetAmount.ToString(), Name = "صافي المزارع" },
            new CodeNameLookupDto { Code = SortField.Quantity.ToString(), Name = "الكمية" }
        };

        private static void BindComboItems(ComboBox combo, List<CodeNameLookupDto> items, string selectedCode)
        {
            combo.DataSource = items;
            combo.DisplayMember = "Name";
            combo.ValueMember = "Code";
            combo.SelectedValue = items.Any(x => x.Code == selectedCode) ? selectedCode : items[0].Code;
        }

        private void RebuildGroupCascade(int fromLevel)
        {
            var g1 = ParseEnum(cmbGroup1.SelectedValue, GroupField.None);
            var g2 = ParseEnum(cmbGroup2.SelectedValue, GroupField.None);
            var g3 = ParseEnum(cmbGroup3.SelectedValue, GroupField.None);
            var g4 = ParseEnum(cmbGroup4.SelectedValue, GroupField.None);

            if (fromLevel <= 1)
            {
                var used1 = g1 == GroupField.None ? new HashSet<string>() : new HashSet<string> { g1.ToString() };
                var opts2 = GetAllGroupOptions().Where(o => o.Code == GroupField.None.ToString() || !used1.Contains(o.Code)).ToList();
                string target2 = g1 == GroupField.None ? GroupField.None.ToString() : g2.ToString();
                BindComboItems(cmbGroup2, opts2, target2);
                cmbGroup2.Enabled = g1 != GroupField.None;
                g2 = ParseEnum(cmbGroup2.SelectedValue, GroupField.None);
            }

            if (fromLevel <= 2)
            {
                var used2 = new HashSet<string>();
                if (g1 != GroupField.None) used2.Add(g1.ToString());
                if (g2 != GroupField.None) used2.Add(g2.ToString());
                var opts3 = GetAllGroupOptions().Where(o => o.Code == GroupField.None.ToString() || !used2.Contains(o.Code)).ToList();
                string target3 = (g1 == GroupField.None || g2 == GroupField.None) ? GroupField.None.ToString() : g3.ToString();
                BindComboItems(cmbGroup3, opts3, target3);
                cmbGroup3.Enabled = g1 != GroupField.None && g2 != GroupField.None;
                g3 = ParseEnum(cmbGroup3.SelectedValue, GroupField.None);
            }

            if (fromLevel <= 3)
            {
                var used3 = new HashSet<string>();
                if (g1 != GroupField.None) used3.Add(g1.ToString());
                if (g2 != GroupField.None) used3.Add(g2.ToString());
                if (g3 != GroupField.None) used3.Add(g3.ToString());
                var opts4 = GetAllGroupOptions().Where(o => o.Code == GroupField.None.ToString() || !used3.Contains(o.Code)).ToList();
                string target4 = (g1 == GroupField.None || g2 == GroupField.None || g3 == GroupField.None) ? GroupField.None.ToString() : g4.ToString();
                BindComboItems(cmbGroup4, opts4, target4);
                cmbGroup4.Enabled = g1 != GroupField.None && g2 != GroupField.None && g3 != GroupField.None;
            }
        }

        private void RebuildSortCascade(int fromLevel)
        {
            var s1 = ParseEnum(cmbSort1.SelectedValue, SortField.None);
            var s2 = ParseEnum(cmbSort2.SelectedValue, SortField.None);
            var s3 = ParseEnum(cmbSort3.SelectedValue, SortField.None);
            var s4 = ParseEnum(cmbSort4.SelectedValue, SortField.None);

            if (fromLevel <= 1)
            {
                var used1 = s1 == SortField.None ? new HashSet<string>() : new HashSet<string> { s1.ToString() };
                var opts2 = GetAllSortOptions().Where(o => o.Code == SortField.None.ToString() || !used1.Contains(o.Code)).ToList();
                string target2 = s1 == SortField.None ? SortField.None.ToString() : s2.ToString();
                BindComboItems(cmbSort2, opts2, target2);
                cmbSort2.Enabled = s1 != SortField.None;
                s2 = ParseEnum(cmbSort2.SelectedValue, SortField.None);
            }

            if (fromLevel <= 2)
            {
                var used2 = new HashSet<string>();
                if (s1 != SortField.None) used2.Add(s1.ToString());
                if (s2 != SortField.None) used2.Add(s2.ToString());
                var opts3 = GetAllSortOptions().Where(o => o.Code == SortField.None.ToString() || !used2.Contains(o.Code)).ToList();
                string target3 = (s1 == SortField.None || s2 == SortField.None) ? SortField.None.ToString() : s3.ToString();
                BindComboItems(cmbSort3, opts3, target3);
                cmbSort3.Enabled = s1 != SortField.None && s2 != SortField.None;
                s3 = ParseEnum(cmbSort3.SelectedValue, SortField.None);
            }

            if (fromLevel <= 3)
            {
                var used3 = new HashSet<string>();
                if (s1 != SortField.None) used3.Add(s1.ToString());
                if (s2 != SortField.None) used3.Add(s2.ToString());
                if (s3 != SortField.None) used3.Add(s3.ToString());
                var opts4 = GetAllSortOptions().Where(o => o.Code == SortField.None.ToString() || !used3.Contains(o.Code)).ToList();
                string target4 = (s1 == SortField.None || s2 == SortField.None || s3 == SortField.None) ? SortField.None.ToString() : s4.ToString();
                BindComboItems(cmbSort4, opts4, target4);
                cmbSort4.Enabled = s1 != SortField.None && s2 != SortField.None && s3 != SortField.None;
            }
        }

        private void WireEvents()
        {
            Load += async (s, e) => await LoadDataAsync();
            btnRefresh.Click += async (s, e) => await LoadDataAsync();
            btnOpenEvaluation.Click += (s, e) => OpenSelectedInEvaluationForm();
            btnPrintReport.Click += async (s, e) => await PrintCurrentViewAsync();
            dgvAssistant.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenSelectedInEvaluationForm(); };

            cmbGroup1.SelectedIndexChanged += (s, e) => OnGroupChanged(1);
            cmbGroup2.SelectedIndexChanged += (s, e) => OnGroupChanged(2);
            cmbGroup3.SelectedIndexChanged += (s, e) => OnGroupChanged(3);
            cmbGroup4.SelectedIndexChanged += (s, e) => OnGroupChanged(4);

            cmbSort1.SelectedIndexChanged += (s, e) => OnSortChanged(1);
            cmbSort2.SelectedIndexChanged += (s, e) => OnSortChanged(2);
            cmbSort3.SelectedIndexChanged += (s, e) => OnSortChanged(3);
            cmbSort4.SelectedIndexChanged += (s, e) => OnSortChanged(4);
            cmbSortDir.SelectedIndexChanged += (s, e) => { if (!_isUpdatingCascade && !_isLoadingFilters) RenderGroupedGrid(); };

            cmbStatusFilter.SelectedIndexChanged += (s, e) => { if (!_isLoadingFilters) RenderGroupedGrid(); };
            cmbFarmerFilter.SelectedIndexChanged += (s, e) => { if (!_isLoadingFilters) RenderGroupedGrid(); };
            cmbItemFilter.SelectedIndexChanged += (s, e) => { if (!_isLoadingFilters) RenderGroupedGrid(); };
            chkHideInvoiced.CheckedChanged += (s, e) => { if (!_isLoadingFilters) RenderGroupedGrid(); };
            chkUseDateFilter.CheckedChanged += (s, e) =>
            {
                dtpFromDate.Enabled = chkUseDateFilter.Checked;
                dtpToDate.Enabled = chkUseDateFilter.Checked;
                if (!_isLoadingFilters) RenderGroupedGrid();
            };
            dtpFromDate.Leave += (s, e) => { if (chkUseDateFilter.Checked && !_isLoadingFilters) RenderGroupedGrid(); };
            dtpToDate.Leave += (s, e) => { if (chkUseDateFilter.Checked && !_isLoadingFilters) RenderGroupedGrid(); };
        }

        private void OnGroupChanged(int level)
        {
            if (_isUpdatingCascade) return;
            _isUpdatingCascade = true;
            try
            {
                if (level <= 3) RebuildGroupCascade(level);
            }
            finally
            {
                _isUpdatingCascade = false;
            }
            if (!_isLoadingFilters) RenderGroupedGrid();
        }

        private void OnSortChanged(int level)
        {
            if (_isUpdatingCascade) return;
            _isUpdatingCascade = true;
            try
            {
                if (level <= 3) RebuildSortCascade(level);
            }
            finally
            {
                _isUpdatingCascade = false;
            }
            if (!_isLoadingFilters) RenderGroupedGrid();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                btnRefresh.Enabled = false;
                _allRows = await _repo.GetEvaluationAssistantRowsAsync() ?? new List<ShipmentEvaluationAssistantRowDto>();
                PopulateFilterCombos();
                RenderGroupedGrid();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentEvaluationAssistantForm.LoadDataAsync");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(ErrorCatalog.Resolve(ex)), "خطأ تحميل", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRefresh.Enabled = true;
            }
        }

        private void PopulateFilterCombos()
        {
            _isLoadingFilters = true;
            try
            {
                string prevStatus = cmbStatusFilter.SelectedValue?.ToString() ?? string.Empty;
                string prevFarmer = cmbFarmerFilter.SelectedValue?.ToString() ?? string.Empty;
                string prevItem = cmbItemFilter.SelectedValue?.ToString() ?? string.Empty;

                var statuses = new List<CodeNameLookupDto>
                {
                    new CodeNameLookupDto { Code = string.Empty, Name = "-- جميع الحالات --" }
                };
                statuses.AddRange(_allRows
                    .Where(x => !string.IsNullOrWhiteSpace(x.StatusCode))
                    .GroupBy(x => x.StatusCode, StringComparer.OrdinalIgnoreCase)
                    .Select(g => new CodeNameLookupDto { Code = g.Key, Name = string.IsNullOrWhiteSpace(g.First().StatusNameAr) ? g.Key : g.First().StatusNameAr }));

                BindComboItems(cmbStatusFilter, statuses, prevStatus);

                var farmers = new List<CodeNameLookupDto>
                {
                    new CodeNameLookupDto { Code = string.Empty, Name = "-- جميع المزارعين --" }
                };
                farmers.AddRange(_allRows
                    .Where(x => !string.IsNullOrWhiteSpace(x.FarmerId))
                    .GroupBy(x => x.FarmerId, StringComparer.OrdinalIgnoreCase)
                    .Select(g => new CodeNameLookupDto { Code = g.Key, Name = g.First().FarmerName })
                    .OrderBy(x => x.Name));

                BindComboItems(cmbFarmerFilter, farmers, prevFarmer);

                var items = new List<CodeNameLookupDto>
                {
                    new CodeNameLookupDto { Code = string.Empty, Name = "-- جميع الأصناف --" }
                };
                items.AddRange(_allRows
                    .GroupBy(x => x.ItemId)
                    .Select(g => new CodeNameLookupDto { Code = g.Key.ToString(), Name = g.First().ItemName })
                    .OrderBy(x => x.Name));

                BindComboItems(cmbItemFilter, items, prevItem);
            }
            finally
            {
                _isLoadingFilters = false;
            }
        }

        private List<ShipmentEvaluationAssistantRowDto> GetFilteredRows()
        {
            IEnumerable<ShipmentEvaluationAssistantRowDto> q = _allRows;

            string status = cmbStatusFilter.SelectedValue?.ToString() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(status))
                q = q.Where(x => string.Equals(x.StatusCode, status, StringComparison.OrdinalIgnoreCase));

            string farmer = cmbFarmerFilter.SelectedValue?.ToString() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(farmer))
                q = q.Where(x => string.Equals(x.FarmerId, farmer, StringComparison.OrdinalIgnoreCase));

            string itemStr = cmbItemFilter.SelectedValue?.ToString() ?? string.Empty;
            if (int.TryParse(itemStr, out int itemId) && itemId > 0)
                q = q.Where(x => x.ItemId == itemId);

            if (chkHideInvoiced.Checked)
                q = q.Where(x => !x.IsInvoicedToFarmer);

            if (chkUseDateFilter.Checked)
            {
                DateTime from = dtpFromDate.DateValue.Date;
                DateTime to = dtpToDate.DateValue.Date;
                if (to < from) to = from;
                q = q.Where(x => x.ReceiptDate.Date >= from && x.ReceiptDate.Date <= to);
            }

            return q.ToList();
        }

        private void RenderGroupedGrid()
        {
            dgvAssistant.Rows.Clear();
            var filtered = GetFilteredRows();

            var g1 = ParseEnum(cmbGroup1.SelectedValue, GroupField.None);
            var g2 = ParseEnum(cmbGroup2.SelectedValue, GroupField.None);
            var g3 = ParseEnum(cmbGroup3.SelectedValue, GroupField.None);
            var g4 = ParseEnum(cmbGroup4.SelectedValue, GroupField.None);

            var sortLevels = new[]
            {
                ParseEnum(cmbSort1.SelectedValue, SortField.None),
                ParseEnum(cmbSort2.SelectedValue, SortField.None),
                ParseEnum(cmbSort3.SelectedValue, SortField.None),
                ParseEnum(cmbSort4.SelectedValue, SortField.None)
            };
            bool descending = string.Equals(cmbSortDir.SelectedValue?.ToString(), "DESC", StringComparison.OrdinalIgnoreCase);

            if (g1 == GroupField.None)
            {
                foreach (var r in ApplyMultiSort(filtered, sortLevels, descending))
                    AddDetailRow(r);
            }
            else
            {
                // الإجمالي يعود للمفلتر الأول فقط (Group1)، والمستويات 2..4 ترتب العرض داخله دون تكرار إجماليات
                var primaryGroups = filtered.GroupBy(r => GetGroupKey(r, g1));
                var orderedGroups = descending
                    ? primaryGroups.OrderByDescending(g => GetGroupSortValue(g.First(), g1))
                    : primaryGroups.OrderBy(g => GetGroupSortValue(g.First(), g1));

                foreach (var grp in orderedGroups)
                {
                    int hdrIdx = dgvAssistant.Rows.Add();
                    var hdrRow = dgvAssistant.Rows[hdrIdx];
                    hdrRow.Cells[colShipmentId.Index].Value = grp.First().ShipmentId;
                    hdrRow.Cells[colShipmentCode.Index].Value = "إجمالي";
                    hdrRow.Cells[colFarmerName.Index].Value = $"{GetGroupLabel(grp.First(), g1)} ({grp.Count()} سطر)";
                    hdrRow.Cells[colQuantity.Index].Value = grp.Sum(x => x.Quantity);
                    hdrRow.Cells[colEstTotal.Index].Value = grp.Sum(x => x.EstimatedTotal);
                    hdrRow.Cells[colActTotal.Index].Value = grp.Sum(x => x.ActualTotal);
                    hdrRow.Cells[colNetAmount.Index].Value = grp.Sum(x => x.NetAmount);

                    hdrRow.DefaultCellStyle.BackColor = Color.FromArgb(224, 231, 255);
                    hdrRow.DefaultCellStyle.ForeColor = Color.FromArgb(30, 58, 138);
                    hdrRow.DefaultCellStyle.Font = new Font(dgvAssistant.Font, FontStyle.Bold);

                    var subOrdered = OrderRowsWithinPrimaryGroup(grp, new[] { g2, g3, g4 }, sortLevels, descending);
                    foreach (var item in subOrdered)
                        AddDetailRow(item);
                }
            }

            UpdateGrandSummary(filtered);
        }

        private static IEnumerable<ShipmentEvaluationAssistantRowDto> OrderRowsWithinPrimaryGroup(
            IEnumerable<ShipmentEvaluationAssistantRowDto> rows,
            GroupField[] subGroups,
            SortField[] sortLevels,
            bool descending)
        {
            IOrderedEnumerable<ShipmentEvaluationAssistantRowDto> ordered = null;

            foreach (var sg in subGroups)
            {
                if (sg == GroupField.None) continue;
                ordered = ordered == null
                    ? (descending ? rows.OrderByDescending(r => GetGroupSortValue(r, sg)) : rows.OrderBy(r => GetGroupSortValue(r, sg)))
                    : (descending ? ordered.ThenByDescending(r => GetGroupSortValue(r, sg)) : ordered.ThenBy(r => GetGroupSortValue(r, sg)));
            }

            foreach (var sf in sortLevels)
            {
                if (sf == SortField.None) continue;
                ordered = ordered == null
                    ? (descending ? rows.OrderByDescending(r => GetSortValue(r, sf)) : rows.OrderBy(r => GetSortValue(r, sf)))
                    : (descending ? ordered.ThenByDescending(r => GetSortValue(r, sf)) : ordered.ThenBy(r => GetSortValue(r, sf)));
            }

            return ordered ?? rows;
        }

        private static IEnumerable<ShipmentEvaluationAssistantRowDto> ApplyMultiSort(
            IEnumerable<ShipmentEvaluationAssistantRowDto> rows,
            SortField[] sortLevels,
            bool descending)
        {
            IOrderedEnumerable<ShipmentEvaluationAssistantRowDto> ordered = null;
            foreach (var sf in sortLevels)
            {
                if (sf == SortField.None) continue;
                ordered = ordered == null
                    ? (descending ? rows.OrderByDescending(r => GetSortValue(r, sf)) : rows.OrderBy(r => GetSortValue(r, sf)))
                    : (descending ? ordered.ThenByDescending(r => GetSortValue(r, sf)) : ordered.ThenBy(r => GetSortValue(r, sf)));
            }
            return ordered ?? rows;
        }

        private static string GetGroupKey(ShipmentEvaluationAssistantRowDto row, GroupField field)
        {
            switch (field)
            {
                case GroupField.Farmer: return row.FarmerId ?? string.Empty;
                case GroupField.Shipment: return row.ShipmentId.ToString();
                case GroupField.Date: return row.ReceiptDate.ToString("yyyy-MM-dd");
                case GroupField.Item: return row.ItemId.ToString();
                case GroupField.Status: return row.StatusCode ?? string.Empty;
                default: return string.Empty;
            }
        }

        private static string GetGroupLabel(ShipmentEvaluationAssistantRowDto row, GroupField field)
        {
            switch (field)
            {
                case GroupField.Farmer: return $"المزارع: {row.FarmerName}";
                case GroupField.Shipment: return $"حمولة #{row.ShipmentCode} ({row.ReceiptDate:yyyy/MM/dd})";
                case GroupField.Date: return $"تاريخ: {row.ReceiptDate:yyyy/MM/dd}";
                case GroupField.Item: return $"الصنف: {row.ItemName}";
                case GroupField.Status: return $"الحالة: {(string.IsNullOrWhiteSpace(row.StatusNameAr) ? row.StatusCode : row.StatusNameAr)}";
                default: return string.Empty;
            }
        }

        private static object GetGroupSortValue(ShipmentEvaluationAssistantRowDto row, GroupField field)
        {
            switch (field)
            {
                case GroupField.Farmer: return row.FarmerName ?? string.Empty;
                case GroupField.Shipment: return row.ShipmentId;
                case GroupField.Date: return row.ReceiptDate.Date;
                case GroupField.Item: return row.ItemName ?? string.Empty;
                case GroupField.Status: return row.StatusNameAr ?? string.Empty;
                default: return 0;
            }
        }

        private static object GetSortValue(ShipmentEvaluationAssistantRowDto row, SortField field)
        {
            switch (field)
            {
                case SortField.Date: return row.ReceiptDate.Date;
                case SortField.ShipmentCode: return row.ShipmentId;
                case SortField.FarmerName: return row.FarmerName ?? string.Empty;
                case SortField.ItemName: return row.ItemName ?? string.Empty;
                case SortField.NetAmount: return row.NetAmount;
                case SortField.Quantity: return row.Quantity;
                default: return 0;
            }
        }

        private static TEnum ParseEnum<TEnum>(object value, TEnum fallback) where TEnum : struct
        {
            if (value == null) return fallback;
            return Enum.TryParse(value.ToString(), out TEnum parsed) ? parsed : fallback;
        }

        private void AddDetailRow(ShipmentEvaluationAssistantRowDto item)
        {
            int idx = dgvAssistant.Rows.Add();
            var row = dgvAssistant.Rows[idx];
            row.Cells[colShipmentId.Index].Value = item.ShipmentId;
            row.Cells[colShipmentCode.Index].Value = item.ShipmentCode;
            row.Cells[colReceiptDate.Index].Value = item.ReceiptDate.ToString("yyyy/MM/dd");
            row.Cells[colFarmerName.Index].Value = item.FarmerName;
            row.Cells[colItemName.Index].Value = item.ItemName;
            row.Cells[colUnitName.Index].Value = item.UnitName;
            row.Cells[colStatusName.Index].Value = item.StatusNameAr;
            row.Cells[colQuantity.Index].Value = item.Quantity;
            row.Cells[colEstPrice.Index].Value = item.EstimatedPrice;
            row.Cells[colEstTotal.Index].Value = item.EstimatedTotal;
            row.Cells[colActPrice.Index].Value = item.ActualPrice;
            row.Cells[colActTotal.Index].Value = item.ActualTotal;
            row.Cells[colNetAmount.Index].Value = item.NetAmount;
            row.Cells[colInvoicedStatus.Index].Value = item.IsInvoicedToFarmer ? "مفوتر" : "مفتوح";
            row.Tag = item;
        }

        private void UpdateGrandSummary(List<ShipmentEvaluationAssistantRowDto> rows)
        {
            int shipments = rows.Select(x => x.ShipmentId).Distinct().Count();
            decimal qty = rows.Sum(x => x.Quantity);
            decimal est = rows.Sum(x => x.EstimatedTotal);
            decimal act = rows.Sum(x => x.ActualTotal);
            decimal net = rows.Sum(x => x.NetAmount);

            lblGrandSummary.Text = $"الإجمالي العام: {shipments} حمولة ({rows.Count} سطر) | الكمية: {SystemSettingsHelper.Format(qty, NumericCategory.SalesQuantity)} | التقديري: {SystemSettingsHelper.Format(est, NumericCategory.AccountingAmount)} | الفعلي: {SystemSettingsHelper.Format(act, NumericCategory.AccountingAmount)} | صافي المزارعين: {SystemSettingsHelper.Format(net, NumericCategory.AccountingAmount)}";
        }

        private void OpenSelectedInEvaluationForm()
        {
            if (dgvAssistant.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار سطر أو حمولة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            object idObj = dgvAssistant.CurrentRow.Cells[colShipmentId.Index].Value;
            if (idObj == null || !int.TryParse(idObj.ToString(), out int shipmentId) || shipmentId <= 0)
                return;

            using (var evalForm = new ShipmentEvaluationForm(shipmentId))
            {
                evalForm.ShowDialog(this);
            }
            _ = LoadDataAsync();
        }

        private async Task PrintCurrentViewAsync()
        {
            if (dgvAssistant.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات معروضة للطباعة.", "تنبيه الطباعة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string filterSummary = $"التجميع: [{cmbGroup1.Text}]"
                + (cmbGroup2.Enabled && cmbGroup2.SelectedValue?.ToString() != "None" ? $" ثم [{cmbGroup2.Text}]" : "")
                + $" | الحالة: {cmbStatusFilter.Text} | المزارع: {cmbFarmerFilter.Text} | الصنف: {cmbItemFilter.Text}"
                + (chkUseDateFilter.Checked ? $" | الفترة: {dtpFromDate.DateValue:yyyy/MM/dd} إلى {dtpToDate.DateValue:yyyy/MM/dd}" : "")
                + (chkHideInvoiced.Checked ? " | بدون المفوترة" : "");

            string sortSummary = $"{cmbSort1.Text}"
                + (cmbSort2.Enabled && cmbSort2.SelectedValue?.ToString() != "None" ? $" ← {cmbSort2.Text}" : "")
                + $" ({cmbSortDir.Text})";

            var reportData = new List<EvaluationAssistantReportDto>(dgvAssistant.Rows.Count);
            foreach (DataGridViewRow row in dgvAssistant.Rows)
            {
                if (row.IsNewRow) continue;
                bool isHeader = row.Tag == null;
                reportData.Add(new EvaluationAssistantReportDto
                {
                    Row_Type = isHeader ? "HEADER" : "DETAIL",
                    Filter_Summary = filterSummary,
                    Sort_Summary = sortSummary,
                    Grand_Summary = lblGrandSummary.Text,
                    Shipment_Code = row.Cells[colShipmentCode.Index].Value?.ToString() ?? string.Empty,
                    Receipt_Date_Text = row.Cells[colReceiptDate.Index].Value?.ToString() ?? string.Empty,
                    Farmer_Name = row.Cells[colFarmerName.Index].Value?.ToString() ?? string.Empty,
                    Item_Name = row.Cells[colItemName.Index].Value?.ToString() ?? string.Empty,
                    Unit_Name = row.Cells[colUnitName.Index].Value?.ToString() ?? string.Empty,
                    Status_Name = row.Cells[colStatusName.Index].Value?.ToString() ?? string.Empty,
                    Quantity = ParseDec(row.Cells[colQuantity.Index].Value),
                    Estimated_Price = ParseDec(row.Cells[colEstPrice.Index].Value),
                    Estimated_Total = ParseDec(row.Cells[colEstTotal.Index].Value),
                    Actual_Price = ParseDec(row.Cells[colActPrice.Index].Value),
                    Actual_Total = ParseDec(row.Cells[colActTotal.Index].Value),
                    Net_Amount = ParseDec(row.Cells[colNetAmount.Index].Value),
                    Invoiced_Status = row.Cells[colInvoicedStatus.Index].Value?.ToString() ?? string.Empty
                });
            }

            UseWaitCursor = true;
            try
            {
                await AlRowad_ERP.Reports.Form.Frm_ReportViewer.OpenDynamicMasterReportTabAsync(
                    "RPT17_EvaluationAssistantContent.rdlc",
                    "Rpt_EvaluationAssistantContent",
                    reportData,
                    "تقرير مساعد التقييم الفعلي",
                    null,
                    AlRowad_ERP.Reports.Form.ReportPageOrientation.Landscape);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentEvaluationAssistantForm.PrintCurrentViewAsync");
                MessageBox.Show($"حدث خطأ أثناء فتح تقرير مساعد التقييم: {ex.Message}", "خطأ الطباعة", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private static decimal ParseDec(object val)
        {
            if (val == null) return 0m;
            if (val is decimal d) return d;
            return decimal.TryParse(val.ToString(), out decimal parsed) ? parsed : 0m;
        }
    }
}
