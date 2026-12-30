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
        private enum AssistantGroupOrder
        {
            ByShipment,
            ByDate,
            ByFarmer,
            ByFarmerThenDate,
            ByFarmerThenShipment,
            ByItem,
            None
        }

        private readonly ShipmentEvaluationRepository _repo = new ShipmentEvaluationRepository();
        private List<ShipmentEvaluationAssistantRowDto> _allRows = new List<ShipmentEvaluationAssistantRowDto>();
        private bool _isLoadingFilters = false;

        public ShipmentEvaluationAssistantForm()
        {
            InitializeComponent();
            dtpFromDate.DateValue = DateTime.Today;
            dtpToDate.DateValue = DateTime.Today;
            dtpFromDate.Enabled = false;
            dtpToDate.Enabled = false;

            BindGroupOptions();
            WireEvents();
        }

        private void BindGroupOptions()
        {
            var options = new List<CodeNameLookupDto>
            {
                new CodeNameLookupDto { Code = AssistantGroupOrder.ByShipment.ToString(), Name = "حسب الحمولة" },
                new CodeNameLookupDto { Code = AssistantGroupOrder.ByDate.ToString(), Name = "حسب التاريخ" },
                new CodeNameLookupDto { Code = AssistantGroupOrder.ByFarmer.ToString(), Name = "حسب المزارع" },
                new CodeNameLookupDto { Code = AssistantGroupOrder.ByFarmerThenDate.ToString(), Name = "حسب المزارع ثم التاريخ" },
                new CodeNameLookupDto { Code = AssistantGroupOrder.ByFarmerThenShipment.ToString(), Name = "حسب المزارع ثم الحمولة" },
                new CodeNameLookupDto { Code = AssistantGroupOrder.ByItem.ToString(), Name = "حسب الصنف" },
                new CodeNameLookupDto { Code = AssistantGroupOrder.None.ToString(), Name = "بدون تجميع (الكل)" }
            };
            cmbGroupBy.DataSource = options;
            cmbGroupBy.DisplayMember = "Name";
            cmbGroupBy.ValueMember = "Code";
            cmbGroupBy.SelectedValue = AssistantGroupOrder.ByFarmerThenShipment.ToString();
        }

        private void WireEvents()
        {
            Load += async (s, e) => await LoadDataAsync();
            btnRefresh.Click += async (s, e) => await LoadDataAsync();
            btnOpenEvaluation.Click += (s, e) => OpenSelectedInEvaluationForm();
            dgvAssistant.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenSelectedInEvaluationForm(); };

            cmbGroupBy.SelectedIndexChanged += (s, e) => { if (!_isLoadingFilters) RenderGroupedGrid(); };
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

                cmbStatusFilter.DataSource = statuses;
                cmbStatusFilter.DisplayMember = "Name";
                cmbStatusFilter.ValueMember = "Code";
                cmbStatusFilter.SelectedValue = statuses.Any(s => s.Code == prevStatus) ? prevStatus : string.Empty;

                var farmers = new List<CodeNameLookupDto>
                {
                    new CodeNameLookupDto { Code = string.Empty, Name = "-- جميع المزارعين --" }
                };
                farmers.AddRange(_allRows
                    .Where(x => !string.IsNullOrWhiteSpace(x.FarmerId))
                    .GroupBy(x => x.FarmerId, StringComparer.OrdinalIgnoreCase)
                    .Select(g => new CodeNameLookupDto { Code = g.Key, Name = g.First().FarmerName })
                    .OrderBy(x => x.Name));

                cmbFarmerFilter.DataSource = farmers;
                cmbFarmerFilter.DisplayMember = "Name";
                cmbFarmerFilter.ValueMember = "Code";
                cmbFarmerFilter.SelectedValue = farmers.Any(f => f.Code == prevFarmer) ? prevFarmer : string.Empty;

                var items = new List<CodeNameLookupDto>
                {
                    new CodeNameLookupDto { Code = string.Empty, Name = "-- جميع الأصناف --" }
                };
                items.AddRange(_allRows
                    .GroupBy(x => x.ItemId)
                    .Select(g => new CodeNameLookupDto { Code = g.Key.ToString(), Name = g.First().ItemName })
                    .OrderBy(x => x.Name));

                cmbItemFilter.DataSource = items;
                cmbItemFilter.DisplayMember = "Name";
                cmbItemFilter.ValueMember = "Code";
                cmbItemFilter.SelectedValue = items.Any(i => i.Code == prevItem) ? prevItem : string.Empty;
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

        private AssistantGroupOrder GetGroupOrder()
        {
            string val = cmbGroupBy.SelectedValue?.ToString() ?? AssistantGroupOrder.ByFarmerThenShipment.ToString();
            return Enum.TryParse(val, out AssistantGroupOrder order) ? order : AssistantGroupOrder.ByFarmerThenShipment;
        }

        private void RenderGroupedGrid()
        {
            dgvAssistant.Rows.Clear();
            var filtered = GetFilteredRows();
            var order = GetGroupOrder();

            if (order == AssistantGroupOrder.None)
            {
                foreach (var r in filtered)
                    AddDetailRow(r);
            }
            else
            {
                IEnumerable<IGrouping<string, ShipmentEvaluationAssistantRowDto>> groups;
                switch (order)
                {
                    case AssistantGroupOrder.ByShipment:
                        groups = filtered.GroupBy(x => $"حمولة #{x.ShipmentCode} ({x.ReceiptDate:yyyy/MM/dd})");
                        break;
                    case AssistantGroupOrder.ByDate:
                        groups = filtered.GroupBy(x => $"تاريخ: {x.ReceiptDate:yyyy/MM/dd}");
                        break;
                    case AssistantGroupOrder.ByFarmer:
                        groups = filtered.GroupBy(x => $"المزارع: {x.FarmerName}").OrderBy(g => g.Key);
                        break;
                    case AssistantGroupOrder.ByFarmerThenDate:
                        groups = filtered.GroupBy(x => $"المزارع: {x.FarmerName} | تاريخ: {x.ReceiptDate:yyyy/MM/dd}")
                            .OrderBy(g => g.First().FarmerName).ThenByDescending(g => g.First().ReceiptDate);
                        break;
                    case AssistantGroupOrder.ByFarmerThenShipment:
                        groups = filtered.GroupBy(x => $"المزارع: {x.FarmerName} | حمولة #{x.ShipmentCode} ({x.ReceiptDate:yyyy/MM/dd})")
                            .OrderBy(g => g.First().FarmerName).ThenByDescending(g => g.First().ShipmentId);
                        break;
                    default:
                        groups = filtered.GroupBy(x => $"الصنف: {x.ItemName}").OrderBy(g => g.Key);
                        break;
                }

                foreach (var grp in groups)
                {
                    // صف رأس المجموعة + إجمالي المجموعة
                    int hdrIdx = dgvAssistant.Rows.Add();
                    var hdrRow = dgvAssistant.Rows[hdrIdx];
                    hdrRow.Cells[colShipmentId.Index].Value = grp.First().ShipmentId;
                    hdrRow.Cells[colShipmentCode.Index].Value = "إجمالي";
                    hdrRow.Cells[colFarmerName.Index].Value = $"{grp.Key} ({grp.Count()} سطر)";
                    hdrRow.Cells[colQuantity.Index].Value = grp.Sum(x => x.Quantity);
                    hdrRow.Cells[colEstTotal.Index].Value = grp.Sum(x => x.EstimatedTotal);
                    hdrRow.Cells[colActTotal.Index].Value = grp.Sum(x => x.ActualTotal);
                    hdrRow.Cells[colNetAmount.Index].Value = grp.Sum(x => x.NetAmount);

                    hdrRow.DefaultCellStyle.BackColor = Color.FromArgb(224, 231, 255);
                    hdrRow.DefaultCellStyle.ForeColor = Color.FromArgb(30, 58, 138);
                    hdrRow.DefaultCellStyle.Font = new Font(dgvAssistant.Font, FontStyle.Bold);

                    foreach (var item in grp)
                        AddDetailRow(item);
                }
            }

            UpdateGrandSummary(filtered);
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
    }
}
