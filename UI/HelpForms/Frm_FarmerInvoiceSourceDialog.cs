using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    public partial class Frm_FarmerInvoiceSourceDialog : Form
    {
        private readonly string _farmerId;
        private readonly FarmerInvoiceRepository _repo;

        public List<FarmerInvoiceDetailDto> SelectedLines { get; private set; }

        public Frm_FarmerInvoiceSourceDialog(string farmerId)
        {
            InitializeComponent();
            _farmerId = farmerId;
            _repo = new FarmerInvoiceRepository();
            SelectedLines = new List<FarmerInvoiceDetailDto>();
        }

        private async void Frm_FarmerInvoiceSourceDialog_Load(object sender, EventArgs e)
        {
            try
            {
                if (dgv_AvailableLines.Columns.Contains("Col_ActualPrice"))
                    dgv_AvailableLines.Columns["Col_ActualPrice"].DefaultCellStyle.Format = "#,##0.####";

                List<AvailableEvaluatedLineDto> availableLines = await _repo.GetAvailableEvaluatedLineDtosAsync(_farmerId);

                dgv_AvailableLines.Rows.Clear();

                if (availableLines == null || availableLines.Count == 0)
                {
                    MessageBox.Show(
                        "لا توجد حمولات مقيّمة وجاهزة للفوترة لهذا المزارع.",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                foreach (AvailableEvaluatedLineDto line in availableLines)
                {
                    int rowIndex = dgv_AvailableLines.Rows.Add();
                    var gridRow = dgv_AvailableLines.Rows[rowIndex];

                    gridRow.Cells["Col_Select"].Value = false;
                    gridRow.Cells["Col_SourceDetailID"].Value = line.Source_Shipment_Detail_ID;
                    gridRow.Cells["Col_ShipmentCode"].Value = line.Shipment_Code ?? string.Empty;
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
                        Notes = line.Notes ?? string.Empty
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء جلب السطور: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chk_SelectAll_CheckedChanged(object sender, EventArgs e)
        {
            bool isChecked = chk_SelectAll.Checked;
            foreach (DataGridViewRow row in dgv_AvailableLines.Rows)
            {
                if (row.IsNewRow) continue;
                row.Cells["Col_Select"].Value = isChecked;
            }
        }

        private void btn_OK_Click(object sender, EventArgs e)
        {
            dgv_AvailableLines.EndEdit();
            SelectedLines.Clear();

            foreach (DataGridViewRow row in dgv_AvailableLines.Rows)
            {
                if (row.IsNewRow) continue;

                bool isChecked = row.Cells["Col_Select"].Value != null &&
                                 Convert.ToBoolean(row.Cells["Col_Select"].Value);
                if (!isChecked) continue;

                var cached = row.Tag as FarmerInvoiceDetailDto;

                decimal actualPrice = row.Cells["Col_ActualPrice"].Value != null
                    ? Convert.ToDecimal(row.Cells["Col_ActualPrice"].Value)
                    : (cached?.Actual_Price ?? 0m);
                decimal netAmount = row.Cells["Col_Net"].Value != null
                    ? Convert.ToDecimal(row.Cells["Col_Net"].Value)
                    : (cached?.Net_Amount ?? 0m);
                decimal agencyDisc = cached?.Agency_Discount_Amount ?? 0m;
                decimal zakatAmt = row.Cells["Col_Expense"].Value != null
                    ? Convert.ToDecimal(row.Cells["Col_Expense"].Value)
                    : (cached?.Zakat_Amount ?? 0m);
                decimal lineGross = cached?.Line_Gross_Amount ?? 0m;

                if (lineGross <= 0m && (netAmount > 0m || agencyDisc > 0m || zakatAmt > 0m))
                    lineGross = Math.Round(netAmount + agencyDisc + zakatAmt, 2, MidpointRounding.AwayFromZero);

                // استبعاد أي سطر غير مقيّم فعلياً قبل الإضافة
                if (actualPrice <= 0m && lineGross <= 0m && netAmount <= 0m)
                    continue;

                int sourceDetailId = row.Cells["Col_SourceDetailID"].Value != null
                    ? Convert.ToInt32(row.Cells["Col_SourceDetailID"].Value)
                    : (cached?.Source_Shipment_Detail_ID ?? 0);

                int itemId = row.Cells["Col_ItemID"].Value != null
                    ? Convert.ToInt32(row.Cells["Col_ItemID"].Value)
                    : (cached?.Item_ID ?? 0);

                int unitId = row.Cells["Col_UnitID"].Value != null
                    ? Convert.ToInt32(row.Cells["Col_UnitID"].Value)
                    : (cached?.Unit_ID ?? 0);

                decimal qty = row.Cells["Col_Quantity"].Value != null
                    ? Convert.ToDecimal(row.Cells["Col_Quantity"].Value)
                    : (cached?.Quantity ?? 0m);

                decimal countDisc = row.Cells["Col_Discount"].Value != null
                    ? Convert.ToDecimal(row.Cells["Col_Discount"].Value)
                    : (cached?.Count_Discount ?? 0m);

                SelectedLines.Add(new FarmerInvoiceDetailDto
                {
                    Source_Shipment_Detail_ID = sourceDetailId,
                    Item_ID = itemId,
                    Item_Name = row.Cells["Col_ItemName"].Value?.ToString() ?? (cached?.Item_Name ?? string.Empty),
                    Unit_ID = unitId,
                    Unit_Name = row.Cells["Col_UnitName"].Value?.ToString() ?? (cached?.Unit_Name ?? string.Empty),
                    Quantity = qty,
                    Count_Discount = countDisc,
                    Discount_Numeric = countDisc,
                    Actual_Price = actualPrice,
                    Line_Gross_Amount = lineGross,
                    Agency_Discount_Amount = agencyDisc,
                    Zakat_Amount = zakatAmt,
                    Extra_Expense = zakatAmt,
                    Net_Amount = netAmount,
                    Driver_Name = row.Cells["Col_Driver"].Value?.ToString() ?? (cached?.Driver_Name ?? string.Empty),
                    Vehicle_Number = row.Cells["Col_Vehicle"].Value?.ToString() ?? (cached?.Vehicle_Number ?? string.Empty),
                    Notes = cached?.Notes ?? string.Empty
                });
            }

            if (SelectedLines.Count == 0)
            {
                MessageBox.Show(
                    "يرجى تحديد سطر واحد مقيّم على الأقل لفوترته.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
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
