using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    public partial class Frm_FarmerInvoiceSourceDialog : Form
    {
        private enum GroupMode
        {
            ByShipment,
            ByDate,
            ByItem,
            None
        }

        private sealed class GroupHeaderTag
        {
            public string GroupKey { get; set; }
        }

        private readonly string _farmerId;
        private readonly FarmerInvoiceRepository _repo;
        private List<AvailableEvaluatedLineDto> _allLines = new List<AvailableEvaluatedLineDto>();
        private readonly HashSet<int> _selectedDetailIds = new HashSet<int>();
        private bool _isUpdatingChecks = false;
        private bool _isLoadingFilters = false;

        public List<FarmerInvoiceDetailDto> SelectedLines { get; private set; }

        public Frm_FarmerInvoiceSourceDialog(string farmerId)
        {
            InitializeComponent();
            _farmerId = farmerId;
            _repo = new FarmerInvoiceRepository();
            SelectedLines = new List<FarmerInvoiceDetailDto>();

            dtp_FromDate.DateValue = DateTime.Today;
            dtp_ToDate.DateValue = DateTime.Today;
            dtp_FromDate.Enabled = false;
            dtp_ToDate.Enabled = false;

            BindGroupOptions();
            WireEvents();
        }

        private void BindGroupOptions()
        {
            var options = new List<CodeNameLookupDto>
            {
                new CodeNameLookupDto { Code = GroupMode.ByShipment.ToString(), Name = "حسب الحمولة" },
                new CodeNameLookupDto { Code = GroupMode.ByDate.ToString(), Name = "حسب التاريخ" },
                new CodeNameLookupDto { Code = GroupMode.ByItem.ToString(), Name = "حسب الصنف" },
                new CodeNameLookupDto { Code = GroupMode.None.ToString(), Name = "بدون تجميع (الكل)" }
            };
            cmb_GroupBy.DataSource = options;
            cmb_GroupBy.DisplayMember = "Name";
            cmb_GroupBy.ValueMember = "Code";
            cmb_GroupBy.SelectedValue = GroupMode.ByShipment.ToString();
        }

        private void WireEvents()
        {
            cmb_GroupBy.SelectedIndexChanged += (s, e) => { if (!_isLoadingFilters) RenderGroupedGrid(); };
            cmb_ItemFilter.SelectedIndexChanged += (s, e) => { if (!_isLoadingFilters) RenderGroupedGrid(); };
            chk_UseDateFilter.CheckedChanged += (s, e) =>
            {
                dtp_FromDate.Enabled = chk_UseDateFilter.Checked;
                dtp_ToDate.Enabled = chk_UseDateFilter.Checked;
                if (!_isLoadingFilters) RenderGroupedGrid();
            };
            dtp_FromDate.Leave += (s, e) => { if (chk_UseDateFilter.Checked && !_isLoadingFilters) RenderGroupedGrid(); };
            dtp_ToDate.Leave += (s, e) => { if (chk_UseDateFilter.Checked && !_isLoadingFilters) RenderGroupedGrid(); };

            dgv_AvailableLines.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (dgv_AvailableLines.IsCurrentCellDirty && dgv_AvailableLines.CurrentCell?.ColumnIndex == Col_Select.Index)
                    dgv_AvailableLines.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            dgv_AvailableLines.CellValueChanged += Dgv_AvailableLines_CellValueChanged;
            dgv_AvailableLines.CellDoubleClick += Dgv_AvailableLines_CellDoubleClick;
        }

        private async void Frm_FarmerInvoiceSourceDialog_Load(object sender, EventArgs e)
        {
            try
            {
                if (dgv_AvailableLines.Columns.Contains("Col_ActualPrice"))
                    dgv_AvailableLines.Columns["Col_ActualPrice"].DefaultCellStyle.Format = SystemSettingsHelper.GetGridFormat(NumericCategory.SalesPrice);

                _allLines = await _repo.GetAvailableEvaluatedLineDtosAsync(_farmerId) ?? new List<AvailableEvaluatedLineDto>();

                if (_allLines.Count == 0)
                {
                    dgv_AvailableLines.Rows.Clear();
                    MessageBox.Show(
                        "لا توجد حمولات مقيّمة وجاهزة للفوترة لهذا المزارع.",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                PopulateItemFilter();
                RenderGroupedGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء جلب السطور: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateItemFilter()
        {
            _isLoadingFilters = true;
            try
            {
                var items = new List<CodeNameLookupDto>
                {
                    new CodeNameLookupDto { Code = string.Empty, Name = "-- جميع الأصناف --" }
                };
                items.AddRange(_allLines
                    .GroupBy(x => x.Item_ID)
                    .Select(g => new CodeNameLookupDto { Code = g.Key.ToString(), Name = g.First().Item_Name })
                    .OrderBy(x => x.Name));

                cmb_ItemFilter.DataSource = items;
                cmb_ItemFilter.DisplayMember = "Name";
                cmb_ItemFilter.ValueMember = "Code";
                cmb_ItemFilter.SelectedValue = string.Empty;
            }
            finally
            {
                _isLoadingFilters = false;
            }
        }

        private List<AvailableEvaluatedLineDto> GetFilteredLines()
        {
            IEnumerable<AvailableEvaluatedLineDto> q = _allLines;

            string itemStr = cmb_ItemFilter.SelectedValue?.ToString() ?? string.Empty;
            if (int.TryParse(itemStr, out int itemId) && itemId > 0)
                q = q.Where(x => x.Item_ID == itemId);

            if (chk_UseDateFilter.Checked)
            {
                DateTime from = dtp_FromDate.DateValue.Date;
                DateTime to = dtp_ToDate.DateValue.Date;
                if (to < from) to = from;
                q = q.Where(x => x.Receipt_Date.Date >= from && x.Receipt_Date.Date <= to);
            }

            return q.ToList();
        }

        private GroupMode GetGroupMode()
        {
            string val = cmb_GroupBy.SelectedValue?.ToString() ?? GroupMode.ByShipment.ToString();
            return Enum.TryParse(val, out GroupMode mode) ? mode : GroupMode.ByShipment;
        }

        private void RenderGroupedGrid()
        {
            _isUpdatingChecks = true;
            try
            {
                dgv_AvailableLines.Rows.Clear();
                var filtered = GetFilteredLines();
                var mode = GetGroupMode();

                if (mode == GroupMode.None)
                {
                    foreach (var line in filtered)
                        AddDetailRow(line, string.Empty);
                }
                else
                {
                    IEnumerable<IGrouping<string, AvailableEvaluatedLineDto>> groups;
                    switch (mode)
                    {
                        case GroupMode.ByDate:
                            groups = filtered.GroupBy(x => x.Receipt_Date.ToString("yyyy/MM/dd"));
                            break;
                        case GroupMode.ByItem:
                            groups = filtered.GroupBy(x => x.Item_Name).OrderBy(g => g.Key);
                            break;
                        default:
                            groups = filtered.GroupBy(x => x.Shipment_Code);
                            break;
                    }

                    string modeTitle = mode == GroupMode.ByDate ? "التاريخ" : (mode == GroupMode.ByItem ? "الصنف" : "الحمولة");

                    foreach (var grp in groups)
                    {
                        int hdrIdx = dgv_AvailableLines.Rows.Add();
                        var hdrRow = dgv_AvailableLines.Rows[hdrIdx];
                        bool allChecked = grp.All(l => _selectedDetailIds.Contains(l.Source_Shipment_Detail_ID));

                        hdrRow.Cells["Col_Select"].Value = allChecked;
                        hdrRow.Cells["Col_SourceDetailID"].Value = -1;
                        hdrRow.Cells["Col_ShipmentCode"].Value = $"[{modeTitle}]";
                        hdrRow.Cells["Col_ReceiptDate"].Value = grp.Key;
                        hdrRow.Cells["Col_Driver"].Value = $"تحديد الكل للمجموعة ({grp.Count()} سطر)";
                        hdrRow.Cells["Col_Quantity"].Value = grp.Sum(x => x.Quantity);
                        hdrRow.Cells["Col_Discount"].Value = grp.Sum(x => x.Count_Discount);
                        hdrRow.Cells["Col_Expense"].Value = grp.Sum(x => x.Zakat_Amount);
                        hdrRow.Cells["Col_Net"].Value = grp.Sum(x => x.Net_Amount);
                        hdrRow.Tag = new GroupHeaderTag { GroupKey = grp.Key };

                        hdrRow.DefaultCellStyle.BackColor = Color.FromArgb(224, 231, 255);
                        hdrRow.DefaultCellStyle.ForeColor = Color.FromArgb(30, 58, 138);
                        hdrRow.DefaultCellStyle.Font = new Font(dgv_AvailableLines.Font, FontStyle.Bold);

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

        private void AddDetailRow(AvailableEvaluatedLineDto line, string groupKey)
        {
            int rowIndex = dgv_AvailableLines.Rows.Add();
            var gridRow = dgv_AvailableLines.Rows[rowIndex];

            gridRow.Cells["Col_Select"].Value = _selectedDetailIds.Contains(line.Source_Shipment_Detail_ID);
            gridRow.Cells["Col_SourceDetailID"].Value = line.Source_Shipment_Detail_ID;
            gridRow.Cells["Col_ShipmentCode"].Value = line.Shipment_Code ?? string.Empty;
            gridRow.Cells["Col_ReceiptDate"].Value = line.Receipt_Date.ToString("yyyy/MM/dd");
            gridRow.Cells["Col_Driver"].Value = line.Driver_Name ?? string.Empty;
            gridRow.Cells["Col_Vehicle"].Value = line.Vehicle_Number ?? string.Empty;
            gridRow.Cells["Col_ItemID"].Value = line.Item_ID;
            gridRow.Cells["Col_ItemName"].Value = line.Item_Name ?? string.Empty;
            gridRow.Cells["Col_UnitID"].Value = line.Unit_ID;
            gridRow.Cells["Col_UnitName"].Value = line.Unit_Name ?? string.Empty;
            gridRow.Cells["Col_Quantity"].Value = line.Quantity;
            gridRow.Cells["Col_ActualPrice"].Value = line.Actual_Price;
            gridRow.Cells["Col_Discount"].Value = line.Count_Discount;
            gridRow.Cells["Col_Expense"].Value = line.Zakat_Amount;
            gridRow.Cells["Col_Net"].Value = line.Net_Amount;

            gridRow.Tag = new FarmerInvoiceDetailDto
            {
                Source_Shipment_Detail_ID = line.Source_Shipment_Detail_ID,
                Item_ID = line.Item_ID,
                Item_Name = line.Item_Name ?? string.Empty,
                Unit_ID = line.Unit_ID,
                Unit_Name = line.Unit_Name ?? string.Empty,
                Quantity = line.Quantity,
                Count_Discount = line.Count_Discount,
                Discount_Numeric = line.Count_Discount,
                Actual_Price = line.Actual_Price,
                Line_Gross_Amount = line.Line_Gross_Amount,
                Agency_Discount_Amount = line.Agency_Discount_Amount,
                Zakat_Amount = line.Zakat_Amount,
                Extra_Expense = line.Zakat_Amount,
                Net_Amount = line.Net_Amount,
                Driver_Name = line.Driver_Name ?? string.Empty,
                Vehicle_Number = line.Vehicle_Number ?? string.Empty,
                Notes = groupKey
            };
        }

        private string GetRowGroupKey(DataGridViewRow row)
        {
            if (row.Tag is GroupHeaderTag gh) return gh.GroupKey;
            if (row.Tag is FarmerInvoiceDetailDto dto) return dto.Notes ?? string.Empty;
            return string.Empty;
        }

        private void Dgv_AvailableLines_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_isUpdatingChecks || e.RowIndex < 0 || e.ColumnIndex != Col_Select.Index) return;
            var row = dgv_AvailableLines.Rows[e.RowIndex];
            bool isChecked = row.Cells["Col_Select"].Value is bool b && b;

            _isUpdatingChecks = true;
            try
            {
                if (row.Tag is GroupHeaderTag gh)
                {
                    foreach (DataGridViewRow r in dgv_AvailableLines.Rows)
                    {
                        if (r.Tag is FarmerInvoiceDetailDto dto && GetRowGroupKey(r) == gh.GroupKey)
                        {
                            r.Cells["Col_Select"].Value = isChecked;
                            if (dto.Source_Shipment_Detail_ID.HasValue)
                            {
                                if (isChecked) _selectedDetailIds.Add(dto.Source_Shipment_Detail_ID.Value);
                                else _selectedDetailIds.Remove(dto.Source_Shipment_Detail_ID.Value);
                            }
                        }
                    }
                }
                else if (row.Tag is FarmerInvoiceDetailDto dto)
                {
                    if (dto.Source_Shipment_Detail_ID.HasValue)
                    {
                        if (isChecked) _selectedDetailIds.Add(dto.Source_Shipment_Detail_ID.Value);
                        else _selectedDetailIds.Remove(dto.Source_Shipment_Detail_ID.Value);
                    }

                    string gKey = GetRowGroupKey(row);
                    if (!string.IsNullOrEmpty(gKey))
                        SyncGroupHeaderCheckBox(gKey);
                }

                SyncGlobalSelectAllCheckBox();
                UpdateSummary();
            }
            finally
            {
                _isUpdatingChecks = false;
            }
        }

        private void Dgv_AvailableLines_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv_AvailableLines.Rows[e.RowIndex];
            bool cur = row.Cells["Col_Select"].Value is bool b && b;
            row.Cells["Col_Select"].Value = !cur;
        }

        private void SyncGroupHeaderCheckBox(string groupKey)
        {
            DataGridViewRow hdrRow = null;
            bool anyChild = false;
            bool allChecked = true;

            foreach (DataGridViewRow r in dgv_AvailableLines.Rows)
            {
                if (r.Tag is GroupHeaderTag gh && gh.GroupKey == groupKey)
                    hdrRow = r;
                else if (r.Tag is FarmerInvoiceDetailDto && GetRowGroupKey(r) == groupKey)
                {
                    anyChild = true;
                    if (!(r.Cells["Col_Select"].Value is bool cb && cb))
                        allChecked = false;
                }
            }

            if (hdrRow != null)
                hdrRow.Cells["Col_Select"].Value = anyChild && allChecked;
        }

        private void SyncGlobalSelectAllCheckBox()
        {
            bool anyDetail = false;
            bool allChecked = true;
            foreach (DataGridViewRow r in dgv_AvailableLines.Rows)
            {
                if (r.Tag is FarmerInvoiceDetailDto)
                {
                    anyDetail = true;
                    if (!(r.Cells["Col_Select"].Value is bool cb && cb))
                    {
                        allChecked = false;
                        break;
                    }
                }
            }
            chk_SelectAll.Checked = anyDetail && allChecked;
        }

        private void UpdateSummary()
        {
            var chosen = _allLines.Where(x => _selectedDetailIds.Contains(x.Source_Shipment_Detail_ID)).ToList();
            decimal qty = chosen.Sum(x => x.Quantity);
            decimal net = chosen.Sum(x => x.Net_Amount);
            lbl_Summary.Text = $"المحدد: {chosen.Count} سطر | الكمية: {SystemSettingsHelper.Format(qty, NumericCategory.SalesQuantity)} | الصافي: {SystemSettingsHelper.Format(net, NumericCategory.AccountingAmount)}";
        }

        private void chk_SelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (_isUpdatingChecks) return;
            bool isChecked = chk_SelectAll.Checked;
            _isUpdatingChecks = true;
            try
            {
                foreach (DataGridViewRow row in dgv_AvailableLines.Rows)
                {
                    if (row.IsNewRow) continue;
                    row.Cells["Col_Select"].Value = isChecked;
                    if (row.Tag is FarmerInvoiceDetailDto dto && dto.Source_Shipment_Detail_ID.HasValue)
                    {
                        if (isChecked) _selectedDetailIds.Add(dto.Source_Shipment_Detail_ID.Value);
                        else _selectedDetailIds.Remove(dto.Source_Shipment_Detail_ID.Value);
                    }
                }
                UpdateSummary();
            }
            finally
            {
                _isUpdatingChecks = false;
            }
        }

        private void btn_OK_Click(object sender, EventArgs e)
        {
            dgv_AvailableLines.EndEdit();
            SelectedLines.Clear();

            var chosen = _allLines.Where(x => _selectedDetailIds.Contains(x.Source_Shipment_Detail_ID)).ToList();
            foreach (var line in chosen)
            {
                if (line.Actual_Price <= 0m && line.Line_Gross_Amount <= 0m && line.Net_Amount <= 0m)
                    continue;

                SelectedLines.Add(new FarmerInvoiceDetailDto
                {
                    Source_Shipment_Detail_ID = line.Source_Shipment_Detail_ID,
                    Item_ID = line.Item_ID,
                    Item_Name = line.Item_Name ?? string.Empty,
                    Unit_ID = line.Unit_ID,
                    Unit_Name = line.Unit_Name ?? string.Empty,
                    Quantity = line.Quantity,
                    Count_Discount = line.Count_Discount,
                    Discount_Numeric = line.Count_Discount,
                    Actual_Price = line.Actual_Price,
                    Line_Gross_Amount = line.Line_Gross_Amount,
                    Agency_Discount_Amount = line.Agency_Discount_Amount,
                    Zakat_Amount = line.Zakat_Amount,
                    Extra_Expense = line.Zakat_Amount,
                    Net_Amount = line.Net_Amount,
                    Driver_Name = line.Driver_Name ?? string.Empty,
                    Vehicle_Number = line.Vehicle_Number ?? string.Empty,
                    Notes = line.Notes ?? string.Empty
                });
            }

            if (SelectedLines.Count == 0)
            {
                MessageBox.Show("يرجى اختيار سطر واحد على الأقل لاعتماده.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
