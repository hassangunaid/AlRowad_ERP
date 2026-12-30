using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    public partial class AuctionUnbilledLinesPickerForm : Form
    {
        private enum GroupMode
        {
            ByBuyer,
            ByDate,
            ByItem,
            None
        }

        private sealed class PickerRowTag
        {
            public bool IsGroupHeader { get; set; }
            public string GroupKey { get; set; }
            public AuctionAvailableSaleLineDto Line { get; set; }
        }

        private readonly AuctionBuyerInvoiceRepository _invoiceRepo = new AuctionBuyerInvoiceRepository();
        private readonly string _initialBuyerId;
        private readonly HashSet<int> _alreadyLoadedDetailIds;

        private List<AuctionAvailableSaleLineDto> _allLines = new List<AuctionAvailableSaleLineDto>();
        private readonly HashSet<int> _selectedDetailIds = new HashSet<int>();
        private bool _isUpdatingChecks = false;
        private bool _isLoadingFilters = false;

        public List<AuctionAvailableSaleLineDto> SelectedLines { get; private set; } = new List<AuctionAvailableSaleLineDto>();
        public string SelectedBuyerId { get; private set; } = string.Empty;
        public string SelectedBuyerName { get; private set; } = string.Empty;

        public AuctionUnbilledLinesPickerForm(
            string initialBuyerId,
            bool showAllBuyers,
            IEnumerable<int> alreadyLoadedDetailIds)
        {
            InitializeComponent();
            _initialBuyerId = initialBuyerId?.Trim() ?? string.Empty;
            _alreadyLoadedDetailIds = new HashSet<int>(alreadyLoadedDetailIds ?? Enumerable.Empty<int>());

            chkShowAllBuyers.Checked = showAllBuyers;
            dtpFromDate.DateValue = DateTime.Today;
            dtpToDate.DateValue = DateTime.Today;

            BindGroupByOptions();
            WireEvents();
        }

        private void BindGroupByOptions()
        {
            var options = new List<CodeNameLookupDto>
            {
                new CodeNameLookupDto { Code = GroupMode.ByBuyer.ToString(), Name = "حسب المشتري" },
                new CodeNameLookupDto { Code = GroupMode.ByDate.ToString(), Name = "حسب التاريخ" },
                new CodeNameLookupDto { Code = GroupMode.ByItem.ToString(), Name = "حسب الصنف" },
                new CodeNameLookupDto { Code = GroupMode.None.ToString(), Name = "بدون تجميع (الكل)" }
            };
            cmbGroupBy.DataSource = options;
            cmbGroupBy.DisplayMember = "Name";
            cmbGroupBy.ValueMember = "Code";
            cmbGroupBy.SelectedValue = GroupMode.ByBuyer.ToString();
        }

        private void WireEvents()
        {
            Load += async (s, e) => await LoadDataAsync();
            btnRefresh.Click += async (s, e) => await LoadDataAsync();
            chkShowAllBuyers.CheckedChanged += async (s, e) => await LoadDataAsync();

            cmbGroupBy.SelectedIndexChanged += (s, e) => { if (!_isLoadingFilters) RenderGroupedGrid(); };
            cmbBuyerFilter.SelectedIndexChanged += (s, e) => { if (!_isLoadingFilters) RenderGroupedGrid(); };
            cmbItemFilter.SelectedIndexChanged += (s, e) => { if (!_isLoadingFilters) RenderGroupedGrid(); };
            chkUseDateFilter.CheckedChanged += (s, e) =>
            {
                dtpFromDate.Enabled = chkUseDateFilter.Checked;
                dtpToDate.Enabled = chkUseDateFilter.Checked;
                if (!_isLoadingFilters) RenderGroupedGrid();
            };
            dtpFromDate.Leave += (s, e) => { if (chkUseDateFilter.Checked && !_isLoadingFilters) RenderGroupedGrid(); };
            dtpToDate.Leave += (s, e) => { if (chkUseDateFilter.Checked && !_isLoadingFilters) RenderGroupedGrid(); };

            chkSelectAll.CheckedChanged += ChkSelectAll_CheckedChanged;
            dgvLines.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (dgvLines.IsCurrentCellDirty && dgvLines.CurrentCell?.ColumnIndex == colSelect.Index)
                    dgvLines.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            dgvLines.CellValueChanged += DgvLines_CellValueChanged;
            dgvLines.CellDoubleClick += DgvLines_CellDoubleClick;
            btnConfirm.Click += BtnConfirm_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            dtpFromDate.Enabled = false;
            dtpToDate.Enabled = false;
        }

        private async Task LoadDataAsync()
        {
            try
            {
                btnRefresh.Enabled = false;
                _allLines = await _invoiceRepo.GetAvailableSaleLinesAsync(null, !chkShowAllBuyers.Checked);

                if (_alreadyLoadedDetailIds.Count > 0)
                    _allLines = _allLines.Where(x => !_alreadyLoadedDetailIds.Contains(x.DetailId)).ToList();

                PopulateFilterCombos();
                RenderGroupedGrid();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionUnbilledLinesPickerForm.LoadDataAsync");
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
                string prevBuyer = cmbBuyerFilter.SelectedValue?.ToString() ?? _initialBuyerId;
                string prevItem = cmbItemFilter.SelectedValue?.ToString() ?? string.Empty;

                var buyers = new List<CodeNameLookupDto>
                {
                    new CodeNameLookupDto { Code = string.Empty, Name = "-- جميع المشترين --" }
                };
                buyers.AddRange(_allLines
                    .Where(x => !string.IsNullOrWhiteSpace(x.BuyerId))
                    .GroupBy(x => x.BuyerId, StringComparer.OrdinalIgnoreCase)
                    .Select(g => new CodeNameLookupDto { Code = g.Key, Name = g.First().BuyerName })
                    .OrderBy(x => x.Name));

                cmbBuyerFilter.DataSource = buyers;
                cmbBuyerFilter.DisplayMember = "Name";
                cmbBuyerFilter.ValueMember = "Code";
                cmbBuyerFilter.SelectedValue = buyers.Any(b => string.Equals(b.Code, prevBuyer, StringComparison.OrdinalIgnoreCase))
                    ? prevBuyer
                    : string.Empty;

                var items = new List<CodeNameLookupDto>
                {
                    new CodeNameLookupDto { Code = string.Empty, Name = "-- جميع الأصناف --" }
                };
                items.AddRange(_allLines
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

        private List<AuctionAvailableSaleLineDto> GetFilteredLines()
        {
            IEnumerable<AuctionAvailableSaleLineDto> q = _allLines;

            string buyerId = cmbBuyerFilter.SelectedValue?.ToString() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(buyerId))
                q = q.Where(x => string.Equals(x.BuyerId, buyerId, StringComparison.OrdinalIgnoreCase));

            string itemStr = cmbItemFilter.SelectedValue?.ToString() ?? string.Empty;
            if (int.TryParse(itemStr, out int itemId) && itemId > 0)
                q = q.Where(x => x.ItemId == itemId);

            if (chkUseDateFilter.Checked)
            {
                DateTime from = dtpFromDate.DateValue.Date;
                DateTime to = dtpToDate.DateValue.Date;
                if (to < from) to = from;
                q = q.Where(x => x.ReceiptDate.Date >= from && x.ReceiptDate.Date <= to);
            }

            return q.ToList();
        }

        private GroupMode GetGroupMode()
        {
            string val = cmbGroupBy.SelectedValue?.ToString() ?? GroupMode.ByBuyer.ToString();
            return Enum.TryParse(val, out GroupMode mode) ? mode : GroupMode.ByBuyer;
        }

        private void RenderGroupedGrid()
        {
            _isUpdatingChecks = true;
            try
            {
                dgvLines.Rows.Clear();
                var filtered = GetFilteredLines();
                var mode = GetGroupMode();

                if (mode == GroupMode.None)
                {
                    foreach (var line in filtered)
                        AddDetailRow(line, string.Empty);
                }
                else
                {
                    IEnumerable<IGrouping<string, AuctionAvailableSaleLineDto>> groups;
                    switch (mode)
                    {
                        case GroupMode.ByDate:
                            groups = filtered.GroupBy(x => x.ReceiptDate.ToString("yyyy/MM/dd"));
                            break;
                        case GroupMode.ByItem:
                            groups = filtered.GroupBy(x => x.ItemName).OrderBy(g => g.Key);
                            break;
                        default:
                            groups = filtered.GroupBy(x => $"{x.BuyerName} ({x.BuyerId})").OrderBy(g => g.Key);
                            break;
                    }

                    string modeTitle = mode == GroupMode.ByDate ? "التاريخ" : (mode == GroupMode.ByItem ? "الصنف" : "المشتري");

                    foreach (var grp in groups)
                    {
                        int hdrIdx = dgvLines.Rows.Add();
                        var hdrRow = dgvLines.Rows[hdrIdx];
                        bool allGroupChecked = grp.All(l => _selectedDetailIds.Contains(l.DetailId));

                        hdrRow.Cells[colSelect.Index].Value = allGroupChecked;
                        hdrRow.Cells[colDetailId.Index].Value = -1;
                        hdrRow.Cells[colReceiptCode.Index].Value = $"[{modeTitle}]";
                        hdrRow.Cells[colReceiptDate.Index].Value = grp.Key;
                        hdrRow.Cells[colBuyerName.Index].Value = $"تحديد الكل للمجموعة ({grp.Count()} سطر)";
                        hdrRow.Cells[colQuantity.Index].Value = grp.Sum(x => x.Quantity);
                        hdrRow.Cells[colTotalAmount.Index].Value = grp.Sum(x => x.TotalAmount);
                        hdrRow.Tag = new PickerRowTag { IsGroupHeader = true, GroupKey = grp.Key };

                        hdrRow.DefaultCellStyle.BackColor = Color.FromArgb(224, 231, 255);
                        hdrRow.DefaultCellStyle.ForeColor = Color.FromArgb(30, 58, 138);
                        hdrRow.DefaultCellStyle.Font = new Font(dgvLines.Font, FontStyle.Bold);

                        foreach (var line in grp)
                            AddDetailRow(line, grp.Key);
                    }
                }

                SyncGlobalSelectAllCheckBox();
                UpdateSummary();
            }
            finally
            {
                _isUpdatingChecks = false;
            }
        }

        private void AddDetailRow(AuctionAvailableSaleLineDto line, string groupKey)
        {
            int idx = dgvLines.Rows.Add();
            var row = dgvLines.Rows[idx];
            row.Cells[colSelect.Index].Value = _selectedDetailIds.Contains(line.DetailId);
            row.Cells[colDetailId.Index].Value = line.DetailId;
            row.Cells[colReceiptCode.Index].Value = line.ReceiptCode;
            row.Cells[colReceiptDate.Index].Value = line.ReceiptDate.ToString("yyyy/MM/dd");
            row.Cells[colBuyerName.Index].Value = line.BuyerName;
            row.Cells[colFarmerName.Index].Value = line.FarmerName;
            row.Cells[colItemName.Index].Value = line.ItemName;
            row.Cells[colUnitName.Index].Value = line.UnitName;
            row.Cells[colQuantity.Index].Value = line.Quantity;
            row.Cells[colUnitPrice.Index].Value = line.UnitPrice;
            row.Cells[colTotalAmount.Index].Value = line.TotalAmount;
            row.Tag = new PickerRowTag { IsGroupHeader = false, GroupKey = groupKey, Line = line };
        }

        private void DgvLines_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_isUpdatingChecks || e.RowIndex < 0 || e.ColumnIndex != colSelect.Index) return;
            var row = dgvLines.Rows[e.RowIndex];
            if (!(row.Tag is PickerRowTag tag)) return;

            bool isChecked = row.Cells[colSelect.Index].Value is bool b && b;
            _isUpdatingChecks = true;
            try
            {
                if (tag.IsGroupHeader)
                {
                    foreach (DataGridViewRow r in dgvLines.Rows)
                    {
                        if (r.Tag is PickerRowTag childTag && !childTag.IsGroupHeader && childTag.GroupKey == tag.GroupKey)
                        {
                            r.Cells[colSelect.Index].Value = isChecked;
                            if (isChecked) _selectedDetailIds.Add(childTag.Line.DetailId);
                            else _selectedDetailIds.Remove(childTag.Line.DetailId);
                        }
                    }
                }
                else if (tag.Line != null)
                {
                    if (isChecked) _selectedDetailIds.Add(tag.Line.DetailId);
                    else _selectedDetailIds.Remove(tag.Line.DetailId);

                    if (!string.IsNullOrEmpty(tag.GroupKey))
                        SyncGroupHeaderCheckBox(tag.GroupKey);
                }

                SyncGlobalSelectAllCheckBox();
                UpdateSummary();
            }
            finally
            {
                _isUpdatingChecks = false;
            }
        }

        private void DgvLines_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvLines.Rows[e.RowIndex];
            bool cur = row.Cells[colSelect.Index].Value is bool b && b;
            row.Cells[colSelect.Index].Value = !cur;
        }

        private void SyncGroupHeaderCheckBox(string groupKey)
        {
            DataGridViewRow hdrRow = null;
            bool anyChild = false;
            bool allChecked = true;

            foreach (DataGridViewRow r in dgvLines.Rows)
            {
                if (!(r.Tag is PickerRowTag t)) continue;
                if (t.IsGroupHeader && t.GroupKey == groupKey)
                {
                    hdrRow = r;
                }
                else if (!t.IsGroupHeader && t.GroupKey == groupKey)
                {
                    anyChild = true;
                    if (!(r.Cells[colSelect.Index].Value is bool cb && cb))
                        allChecked = false;
                }
            }

            if (hdrRow != null)
                hdrRow.Cells[colSelect.Index].Value = anyChild && allChecked;
        }

        private void ChkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (_isUpdatingChecks) return;
            bool selectAll = chkSelectAll.Checked;
            _isUpdatingChecks = true;
            try
            {
                foreach (DataGridViewRow r in dgvLines.Rows)
                {
                    if (!(r.Tag is PickerRowTag t)) continue;
                    r.Cells[colSelect.Index].Value = selectAll;
                    if (!t.IsGroupHeader && t.Line != null)
                    {
                        if (selectAll) _selectedDetailIds.Add(t.Line.DetailId);
                        else _selectedDetailIds.Remove(t.Line.DetailId);
                    }
                }
                UpdateSummary();
            }
            finally
            {
                _isUpdatingChecks = false;
            }
        }

        private void SyncGlobalSelectAllCheckBox()
        {
            bool anyDetail = false;
            bool allChecked = true;
            foreach (DataGridViewRow r in dgvLines.Rows)
            {
                if (r.Tag is PickerRowTag t && !t.IsGroupHeader)
                {
                    anyDetail = true;
                    if (!(r.Cells[colSelect.Index].Value is bool cb && cb))
                    {
                        allChecked = false;
                        break;
                    }
                }
            }
            chkSelectAll.Checked = anyDetail && allChecked;
        }

        private void UpdateSummary()
        {
            var chosen = _allLines.Where(x => _selectedDetailIds.Contains(x.DetailId)).ToList();
            decimal total = chosen.Sum(x => x.TotalAmount);
            decimal qty = chosen.Sum(x => x.Quantity);
            int buyerCount = chosen.Select(x => x.BuyerId).Distinct(StringComparer.OrdinalIgnoreCase).Count();

            string buyerNote = buyerCount > 1 ? $" | ⚠ تنبيه: تم اختيار ({buyerCount}) مشترين" : string.Empty;
            lblSummary.Text = $"المحدد: {chosen.Count} سطر | الكمية: {SystemSettingsHelper.Format(qty, NumericCategory.SalesQuantity)} | الإجمالي: {SystemSettingsHelper.Format(total, NumericCategory.AccountingAmount)}{buyerNote}";
            lblSummary.ForeColor = buyerCount > 1 ? Color.FromArgb(185, 28, 28) : Color.FromArgb(30, 58, 95);
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            var chosen = _allLines.Where(x => _selectedDetailIds.Contains(x.DetailId)).ToList();
            if (chosen.Count == 0)
            {
                MessageBox.Show("يرجى تحديد سطر حراج واحد على الأقل للإدراج.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var buyers = chosen.Select(x => x.BuyerId).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (buyers.Count > 1)
            {
                MessageBox.Show(
                    "لا يمكن إدراج سطور لأكثر من مشتري في فاتورة واحدة.\nيرجى اختيار سطور لمشتري واحد فقط (يمكنك التصفية أو التجميع حسب المشتري).",
                    "قيد رقابي",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(_initialBuyerId) &&
                !string.Equals(buyers[0], _initialBuyerId, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "المشتري المحدد في النافذة يختلف عن المشتري المختار حالياً في الفاتورة.\nيرجى اختيار سطور نفس المشتري أو مسح الفاتورة أولاً.",
                    "قيد رقابي",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            SelectedLines = chosen;
            SelectedBuyerId = chosen[0].BuyerId;
            SelectedBuyerName = chosen[0].BuyerName;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
