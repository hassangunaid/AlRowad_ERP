using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    public partial class Frm_FarmerInvoiceSourceDialog : Form
    {
        private readonly string _farmerId;
        private readonly FarmerInvoiceRepository _repo;

        // القائمة التي ستحتوي على السطور التي اختارها المستخدم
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
                DataTable dtAvailable = await _repo.GetAvailableEvaluatedLinesAsync(_farmerId);

                dgv_AvailableLines.Rows.Clear();

                if (dtAvailable == null || dtAvailable.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد حمولات مقيّمة وجاهزة للفوترة لهذا المزارع.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                foreach (DataRow row in dtAvailable.Rows)
                {
                    int rowIndex = dgv_AvailableLines.Rows.Add();
                    var gridRow = dgv_AvailableLines.Rows[rowIndex];

                    gridRow.Cells["Col_Select"].Value = false;
                    gridRow.Cells["Col_SourceDetailID"].Value = row["Source_Shipment_Detail_ID"];
                    gridRow.Cells["Col_ShipmentCode"].Value = row["رقم الحمولة"]?.ToString() ?? "";
                    gridRow.Cells["Col_Driver"].Value = row["اسم السائق"]?.ToString() ?? "";
                    gridRow.Cells["Col_Vehicle"].Value = row["رقم المركبة"]?.ToString() ?? "";

                    gridRow.Cells["Col_ItemID"].Value = row["Item_ID"];
                    gridRow.Cells["Col_ItemName"].Value = row["الصنف"]?.ToString() ?? "";
                    gridRow.Cells["Col_UnitID"].Value = row["Unit_ID"];
                    gridRow.Cells["Col_UnitName"].Value = row["الوحدة"]?.ToString() ?? "";

                    gridRow.Cells["Col_Quantity"].Value = row["الكمية"] != DBNull.Value ? Convert.ToDecimal(row["الكمية"]) : 0m;
                    gridRow.Cells["Col_ActualPrice"].Value = row["السعر الفعلي"] != DBNull.Value ? Convert.ToDecimal(row["السعر الفعلي"]) : 0m;
                    gridRow.Cells["Col_Discount"].Value = row["الخصم"] != DBNull.Value ? Convert.ToDecimal(row["الخصم"]) : 0m;
                    gridRow.Cells["Col_Expense"].Value = row["مصاريف"] != DBNull.Value ? Convert.ToDecimal(row["مصاريف"]) : 0m;
                    gridRow.Cells["Col_Net"].Value = row["الصافي"] != DBNull.Value ? Convert.ToDecimal(row["الصافي"]) : 0m;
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

                // إذا كان السطر محدداً (Checked)
                if (row.Cells["Col_Select"].Value != null && Convert.ToBoolean(row.Cells["Col_Select"].Value))
                {
                    decimal actualPrice = row.Cells["Col_ActualPrice"].Value != null ? Convert.ToDecimal(row.Cells["Col_ActualPrice"].Value) : 0m;
                    decimal netAmount = row.Cells["Col_Net"].Value != null ? Convert.ToDecimal(row.Cells["Col_Net"].Value) : 0m;

                    // استبعاد أي سطر غير مقيّم فعلياً قبل الإضافة
                    if (actualPrice <= 0m && netAmount <= 0m)
                        continue;

                    SelectedLines.Add(new FarmerInvoiceDetailDto
                    {
                        Source_Shipment_Detail_ID = Convert.ToInt32(row.Cells["Col_SourceDetailID"].Value),
                        Item_ID = Convert.ToInt32(row.Cells["Col_ItemID"].Value),
                        Unit_ID = Convert.ToInt32(row.Cells["Col_UnitID"].Value),
                        Quantity = Convert.ToDecimal(row.Cells["Col_Quantity"].Value),
                        Actual_Price = actualPrice,
                        Discount_Numeric = Convert.ToDecimal(row.Cells["Col_Discount"].Value),
                        Extra_Expense = Convert.ToDecimal(row.Cells["Col_Expense"].Value),
                        Net_Amount = netAmount,
                        Driver_Name = row.Cells["Col_Driver"].Value?.ToString() ?? string.Empty,
                        Vehicle_Number = row.Cells["Col_Vehicle"].Value?.ToString() ?? string.Empty
                    });
                }
            }

            if (SelectedLines.Count == 0)
            {
                MessageBox.Show("يرجى تحديد سطر واحد مقيّم على الأقل لفوترته.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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