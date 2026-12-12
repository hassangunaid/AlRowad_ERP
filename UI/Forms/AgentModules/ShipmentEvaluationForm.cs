using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
using AlRowad_ERP.Reports.Form;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    public partial class ShipmentEvaluationForm : BaseMasterDetailForm
    {
        // ملاحظة: سنقوم بإنشاء ShipmentEvaluationRepository لاحقاً للتعامل مع التقييم
        private readonly ShipmentEvaluationRepository _evalRepo;
        private bool isHandlingGridCalculation = false;
        // 🌟 إضافة قاموس لحفظ اللون الأصلي للجريد لمنع كسر التصميم
        private System.Drawing.Color _originalGridColor = System.Drawing.Color.Empty;
        public ShipmentEvaluationForm()
        {
            InitializeComponent();
            PrimaryIdFieldName = "txt_Shipment_ID";
            MainTableName = SystemConstants.Tables.Shipment_Receipt_Headers;
            _evalRepo = new ShipmentEvaluationRepository();
            this.MainDetailsGrid = this.dgv_Details;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try
            {
                dgv_Details.CellValueChanged -= dgv_Details_CellValueChanged;
                dgv_Details.CellValueChanged += dgv_Details_CellValueChanged;

                dgv_Details.RowsRemoved -= Dgv_Details_RowsRemoved;
                dgv_Details.RowsRemoved += Dgv_Details_RowsRemoved;

                txt_Driver_Name.ReadOnly = true;
                txt_Vehicle_Number.ReadOnly = true;
                txt_Driver_Phone.ReadOnly = true;
                dtp_Receipt_Date.Enabled = false;

                dgv_Details.AutoGenerateColumns = false;

                if (!dgv_Details.Columns.Contains("Col_Is_Invoiced_To_Farmer"))
                {
                    dgv_Details.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Col_Is_Invoiced_To_Farmer",
                        Visible = false
                    });
                }

                string[] numericCols = { "Col_Quantity", "Col_Estimated_Price", "Col_Actual_Price", "Col_Discount_Value", "Col_Extra_Expense", "Col_Net_Amount" };
                foreach (string col in numericCols)
                {
                    if (dgv_Details.Columns.Contains(col))
                    {
                        dgv_Details.Columns[col].DefaultCellStyle.Format = "N2";
                        dgv_Details.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgv_Details.Columns[col].ValueType = typeof(decimal);
                    }
                }

                CustomizeToolbarForEvaluation();
                await LoadShipmentStatusesAsync();
                ChangeFormMode(FormMode.View);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentEvaluationForm_OnLoad");
            }
        }

        private async Task LoadShipmentDataAsync(int shipmentId)
        {
            try
            {
                ShipmentReceiptHeaderDto header = await _evalRepo.GetShipmentHeaderDtoAsync(shipmentId);
                if (header == null)
                {
                    MessageBox.Show("لم يتم العثور على بيانات الحمولة المحددة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                txt_Shipment_ID.Text = header.Shipment_ID.ToString();
                txt_Shipment_Code.Text = header.Shipment_Code;
                dtp_Receipt_Date.DateValue = header.Shipment_Date;
                txt_Driver_Name.Text = header.Driver_Name;
                txt_Vehicle_Number.Text = header.Vehicle_Number;
                txt_Driver_Phone.Text = header.Driver_Phone;
                txt_Notes.Text = header.Notes;
                Total_Actual_Value.Text = header.Total_Actual_Value.ToString("N2");

                List<ShipmentEvaluationDetailDto> details = await _evalRepo.GetShipmentEvaluationDetailsDtoAsync(shipmentId);

                isHandlingGridCalculation = true;

                if (Status_Code != null && Status_Code.DataSource != null && !string.IsNullOrWhiteSpace(header.Status_Code))
                {
                    Status_Code.SelectedValue = header.Status_Code;
                }

                try
                {
                    dgv_Details.Rows.Clear();

                    foreach (var item in details)
                    {
                        int rowIndex = dgv_Details.Rows.Add();
                        var gridRow = dgv_Details.Rows[rowIndex];

                        gridRow.Cells["Col_Farmer_ID"].Value = item.Farmer_ID;
                        gridRow.Cells["Col_Farmer_Name"].Value = item.Farmer_Name;
                        gridRow.Cells["Col_Item_ID"].Value = item.Item_ID > 0 ? item.Item_ID.ToString() : string.Empty;
                        gridRow.Cells["Col_Item_Name"].Value = item.Item_Name;

                        if (item.Unit_ID > 0)
                        {
                            gridRow.Cells["Col_Unit_ID"].Value = item.Unit_ID.ToString();
                        }
                        if (dgv_Details.Columns.Contains("Col_Unit_Name"))
                        {
                            gridRow.Cells["Col_Unit_Name"].Value = item.Unit_Name;
                        }

                        gridRow.Cells["Col_Quantity"].Value = item.Quantity;
                        gridRow.Cells["Col_Estimated_Price"].Value = item.Estimated_Price;

                        gridRow.Cells["Col_Actual_Price"].Value = item.Actual_Price;
                        gridRow.Cells["Col_Discount_Value"].Value = item.Discount_Numeric;
                        gridRow.Cells["Col_Extra_Expense"].Value = item.Extra_Expense;
                        gridRow.Cells["Col_Net_Amount"].Value = item.Net_Amount;
                        gridRow.Cells["Col_Notes"].Value = item.Notes;

                        if (dgv_Details.Columns.Contains("Col_Is_Invoiced_To_Farmer"))
                            gridRow.Cells["Col_Is_Invoiced_To_Farmer"].Value = item.Is_Invoiced_To_Farmer;
                    }
                }
                finally
                {
                    isHandlingGridCalculation = false;
                }

                CalculateGridTotals();
                ChangeFormMode(FormMode.RecordSelected);
                ApplyShipmentRowVisualState(dgv_Details);
            }
            catch (Exception ex)
            {
                isHandlingGridCalculation = false;
                GlobalExceptionHandler.LogError(ex, "LoadShipmentDataAsync");
                MessageBox.Show($"حدث خطأ أثناء تحميل بيانات التقييم: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction trans)
        {
            try
            {
                int.TryParse(txt_Shipment_ID.Text, out int shipmentId);
                decimal.TryParse(Total_Actual_Value?.Text, out decimal totalActual);

                var detailsList = GetEvaluationDetailsListFromGrid();

                if (detailsList.Count == 0)
                {
                    MessageBox.Show("لا يوجد تفاصيل للحمولة لتقييمها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                string computedStatusCode = await _evalRepo.SaveEvaluationDetailsAsync(shipmentId, detailsList, trans);

                var headerDto = new ShipmentReceiptHeaderDto
                {
                    Shipment_ID = shipmentId,
                    Total_Actual_Value = totalActual,
                    Updated_By = this.CurrentUserId,
                    Status_Code = computedStatusCode
                };

                await _evalRepo.SaveEvaluationHeaderAsync(headerDto, trans);

                if (computedStatusCode == "UNDER_EVALUATION")
                {
                    MessageBox.Show("تنبيه: يوجد أسطر لم يتم إدخال التقييم الفعلي لها.\nتم حفظ المستند كمسودة (تحت التقييم) حتى يتم استكمال تقييم كافة الأسطر.", "تقييم جزئي", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                if (Status_Code != null && Status_Code.DataSource != null)
                {
                    Status_Code.SelectedValue = computedStatusCode;
                }

                ApplyShipmentRowVisualState(dgv_Details);
                return true;
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentEvaluationForm_ExecuteSave");
                MessageBox.Show($"حدث خطأ أثناء الحفظ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void ApplyShipmentRowVisualState(DataGridView grid)
        {
            if (grid == null) return;

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;

                bool isInvoiced = false;
                if (grid.Columns.Contains("Col_Is_Invoiced_To_Farmer") && row.Cells["Col_Is_Invoiced_To_Farmer"].Value != null)
                {
                    bool.TryParse(row.Cells["Col_Is_Invoiced_To_Farmer"].Value.ToString(), out isInvoiced);
                }

                decimal actualPrice = 0m;
                if (grid.Columns.Contains("Col_Actual_Price") && row.Cells["Col_Actual_Price"].Value != null)
                {
                    decimal.TryParse(row.Cells["Col_Actual_Price"].Value.ToString(), out actualPrice);
                }

                decimal estimatedPrice = 0m;
                if (grid.Columns.Contains("Col_Estimated_Price") && row.Cells["Col_Estimated_Price"].Value != null)
                {
                    decimal.TryParse(row.Cells["Col_Estimated_Price"].Value.ToString(), out estimatedPrice);
                }

                if (isInvoiced)
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(220, 247, 229);
                    row.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(20, 83, 45);
                }
                else if (actualPrice > 0m)
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(224, 242, 254);
                    row.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(12, 74, 110);
                }
                else if (estimatedPrice > 0m)
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(254, 249, 195);
                    row.DefaultCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.White;
                    row.DefaultCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
                }
            }
        }

        protected new void ChangeFormMode(FormMode mode)
        {
            base.ChangeFormMode(mode); // السماح للأب بتحديث حالة الشاشة الأساسية

            // إعادة التأكيد على إخفاء/تعطيل الأزرار غير المسموح بها في التقييم
            if (MainToolBar != null)
            {
                if (MainToolBar.btn_New != null)
                {
                    MainToolBar.btn_New.Enabled = false;
                    MainToolBar.btn_New.Visible = false;
                }

                if (MainToolBar.btn_Delete != null)
                {
                    MainToolBar.btn_Delete.Enabled = false;
                    MainToolBar.btn_Delete.Visible = false;
                }

                if (MainToolBar.btn_AddFrom != null)
                {
                    MainToolBar.btn_AddFrom.Enabled = false;
                    MainToolBar.btn_AddFrom.Visible = false;
                }
            }
        }
        protected override async void OnPrint()
        {
            if (CurrentMode == FormMode.New ||
                string.IsNullOrWhiteSpace(txt_Shipment_ID.Text) ||
                !int.TryParse(txt_Shipment_ID.Text.Trim(), out int shipmentId) ||
                shipmentId <= 0)
            {
                MessageBox.Show("يرجى استدعاء حمولة محفوظة أولاً لطباعة كشفها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // استخدام الـ DTO الخاص بالتقييم الفعلي وليس الاستلام
                List<ShipmentEvaluationReportDto> reportData = await _evalRepo.GetShipmentEvaluationReportDataAsync(shipmentId);

                if (reportData == null || reportData.Count == 0)
                {
                    MessageBox.Show("لا توجد سطور تفاصيل في هذه الحمولة لطباعتها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string officialTitle = "كشف التقييم الفعلي للحمولة";
                string tabTitle = $"تقييم حمولة: {txt_Shipment_Code.Text.Trim()}";

                var extraParams = new Dictionary<string, string>
                {
                    ["ShipmentCode"] = txt_Shipment_Code.Text.Trim() ?? string.Empty,
                    ["ReceiptDate"] = dtp_Receipt_Date.DateValue.ToString("yyyy/MM/dd") ?? string.Empty,
                    ["StatusName"] = Status_Code?.Text ?? string.Empty,
                    ["DriverName"] = txt_Driver_Name.Text.Trim() ?? string.Empty,
                    ["VehicleNumber"] = txt_Vehicle_Number.Text.Trim() ?? string.Empty,
                    ["DriverPhone"] = txt_Driver_Phone.Text.Trim() ?? string.Empty,
                    ["Notes"] = txt_Notes.Text.Trim() ?? string.Empty,
                    ["TabTitle"] = tabTitle
                };

                // استخدام المحرك المركزي لدمج التقرير الفرعي مع قالب الـ Master
                // استدعاء نقطة الدخول الساكنة التي تدير النسخة الحية من العارض المركزي
                await Frm_ReportViewer.OpenDynamicMasterReportTabAsync(
                    "Rpt_ShipmentEvaluationContent.rdlc", // اسم التقرير الفرعي للتقييم
                    "Rpt_ShipmentEvaluation",            // اسم الـ DataSet داخل التقرير
                    reportData,
                    officialTitle,
                    extraParams);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentEvaluationForm_OnPrint");
                MessageBox.Show($"حدث خطأ أثناء فتح تقرير التقييم: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async Task LoadShipmentStatusesAsync()
        {
            if (Status_Code == null) return;

            DataTable dtStatuses = await _evalRepo.GetShipmentStatusesAsync();
            if (dtStatuses != null && dtStatuses.Rows.Count > 0)
            {
                Status_Code.DataSource = dtStatuses;
                Status_Code.DisplayMember = "Status_Name_Ar";
                Status_Code.ValueMember = "Status_Code";
                Status_Code.DropDownStyle = ComboBoxStyle.DropDownList;
            }
        }
        private void CustomizeToolbarForEvaluation()
        {
            if (MainToolBar != null)
            {
                // إخفاء أزرار "جديد"، "الإضافة من"، و "حذف" تماماً من واجهة هذه الشاشة
                if (MainToolBar.btn_New != null) MainToolBar.btn_New.Visible = false;
                if (MainToolBar.btn_Delete != null) MainToolBar.btn_Delete.Visible = false;
                if (MainToolBar.btn_AddFrom != null) MainToolBar.btn_AddFrom.Visible = false;
            }
        }



        private void Dgv_Details_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            CalculateGridTotals();
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            // استدعاء الدالة الأساسية لتجميد حقول الرأس (TextBoxes, ComboBoxes, etc.)
            base.LockControls(parent, isReadOnly);

            if (dgv_Details != null)
            {
                // حفظ اللون الأصلي للجريد في أول مرة يتم فيها استدعاء الدالة
                if (_originalGridColor == System.Drawing.Color.Empty)
                {
                    _originalGridColor = dgv_Details.DefaultCellStyle.BackColor;
                }

                // 🌟 تطبيق التكنيك البصري (إبهات أو إحياء الجريد)
                dgv_Details.DefaultCellStyle.BackColor = isReadOnly
                    ? System.Drawing.SystemColors.Control // لون باهت (رمادي) في وضع العرض
                    : _originalGridColor;                 // اللون الأصلي (عادة أبيض) في وضع التعديل

                // قفل كافة الأعمدة برمجياً أولاً
                foreach (DataGridViewColumn col in dgv_Details.Columns)
                {
                    col.ReadOnly = true;
                }

                // فتح أعمدة التقييم الفعلي فقط إذا كنا في وضع التعديل (isReadOnly == false)
                if (!isReadOnly)
                {
                    if (dgv_Details.Columns.Contains("Col_Actual_Price")) dgv_Details.Columns["Col_Actual_Price"].ReadOnly = false;
                    if (dgv_Details.Columns.Contains("Col_Discount_Value")) dgv_Details.Columns["Col_Discount_Value"].ReadOnly = false;
                    if (dgv_Details.Columns.Contains("Col_Extra_Expense")) dgv_Details.Columns["Col_Extra_Expense"].ReadOnly = false;
                    if (dgv_Details.Columns.Contains("Col_Notes")) dgv_Details.Columns["Col_Notes"].ReadOnly = false;
                }
            }

            // ضمان بقاء الترويسة مقفلة لأن التقييم يختص بالتفاصيل والأموال
            if (txt_Shipment_Code != null) txt_Shipment_Code.ReadOnly = true;
            if (txt_Driver_Name != null) txt_Driver_Name.ReadOnly = true;
        }

        public override void OnNew()
        {
            // المنع المعماري: لا يتم إنشاء حمولة جديدة من شاشة التقييم
            MessageBox.Show("لا يمكن إنشاء حمولة جديدة من شاشة التقييم.\nيرجى استخدام زر البحث (العدسة) لاستدعاء حمولة محفوظة لتقييمها.", "تنبيه نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ChangeFormMode(FormMode.View);
        }

        private void dgv_Details_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || CurrentMode == FormMode.View) return;

            string colName = dgv_Details.Columns[e.ColumnIndex].Name;
            var row = dgv_Details.Rows[e.RowIndex];

            if (!isHandlingGridCalculation && (colName == "Col_Actual_Price" || colName == "Col_Discount_Value" || colName == "Col_Extra_Expense"))
            {
                decimal.TryParse(row.Cells["Col_Quantity"].Value?.ToString(), out decimal qty);
                decimal.TryParse(row.Cells["Col_Actual_Price"].Value?.ToString(), out decimal actPrice);
                decimal.TryParse(row.Cells["Col_Discount_Value"].Value?.ToString(), out decimal discount);
                decimal.TryParse(row.Cells["Col_Extra_Expense"].Value?.ToString(), out decimal expense);

                try
                {
                    isHandlingGridCalculation = true;
                    // معادلة الصافي: (الكمية * السعر الفعلي) - الخصم - المصاريف
                    decimal netAmount = (qty * actPrice) - discount - expense;
                    row.Cells["Col_Net_Amount"].Value = netAmount > 0 ? netAmount : 0m;
                }
                finally
                {
                    isHandlingGridCalculation = false;
                }
                CalculateGridTotals();
            }
        }

        private void CalculateGridTotals()
        {
            if (isHandlingGridCalculation) return;

            decimal total = 0;
            foreach (DataGridViewRow row in dgv_Details.Rows)
            {
                if (row.IsNewRow) continue;
                decimal.TryParse(row.Cells["Col_Net_Amount"].Value?.ToString(), out decimal lineNet);
                total += lineNet;
            }
            if (Total_Actual_Value != null) Total_Actual_Value.Text = total.ToString("N2");
        }

        private bool isSearching = false;

        public override void OnSearch()
        {
            if (isSearching) return;

            try
            {
                isSearching = true;
                // يجب أن نجلب الحمولات التي حالتها ESTIMATED أو EVALUATED فقط
                string query = _evalRepo.GetShipmentsForEvaluationSearchQuery();

                using (var search = new AlRowad_ERP.HelpForms.UniversalSearchForm("بحث عن حمولات جاهزة للتقييم", query))
                {
                    if (search.ShowDialog() == DialogResult.OK)
                    {
                        string selectedId = search.المعرف_المختار;
                        if (!string.IsNullOrEmpty(selectedId))
                        {
                            _ = LoadShipmentDataAsync(Convert.ToInt32(selectedId));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentEvaluationForm_OnSearch");
            }
            finally
            {
                isSearching = false;
            }
        }


        private List<ShipmentEvaluationDetailDto> GetEvaluationDetailsListFromGrid()
        {
            var details = new List<ShipmentEvaluationDetailDto>();
            foreach (DataGridViewRow row in dgv_Details.Rows)
            {
                if (row.IsNewRow || row.Cells["Col_Farmer_ID"].Value == null) continue;

                details.Add(new ShipmentEvaluationDetailDto
                {
                    Farmer_ID = row.Cells["Col_Farmer_ID"].Value.ToString(),
                    Item_ID = Convert.ToInt32(row.Cells["Col_Item_ID"].Value),
                    Actual_Price = row.Cells["Col_Actual_Price"].Value != null ? Convert.ToDecimal(row.Cells["Col_Actual_Price"].Value) : 0m,
                    Discount_Numeric = row.Cells["Col_Discount_Value"].Value != null ? Convert.ToDecimal(row.Cells["Col_Discount_Value"].Value) : 0m,
                    Extra_Expense = row.Cells["Col_Extra_Expense"].Value != null ? Convert.ToDecimal(row.Cells["Col_Extra_Expense"].Value) : 0m,
                    Net_Amount = row.Cells["Col_Net_Amount"].Value != null ? Convert.ToDecimal(row.Cells["Col_Net_Amount"].Value) : 0m,
                    Notes = row.Cells["Col_Notes"].Value?.ToString() ?? ""
                });
            }
            return details;
        }

        private string _computedStatusCode = "ESTIMATED";

        protected override async Task<bool> SaveDetailsAsync(int headerId, SqlTransaction trans)
        {
            var detailsList = GetEvaluationDetailsListFromGrid();
            if (detailsList.Count > 0)
            {
                // الدالة الآن ترجع الحالة (EVALUATED أو UNDER_EVALUATION)
                _computedStatusCode = await _evalRepo.SaveEvaluationDetailsAsync(headerId, detailsList, trans);

                // إظهار التنبيه للمستخدم إذا كان التقييم جزئياً
                if (_computedStatusCode == "UNDER_EVALUATION")
                {
                    MessageBox.Show("تنبيه: يوجد أسطر لم يتم إدخال التقييم الفعلي لها.\nسيتم حفظ المستند كمسودة (تحت التقييم) حتى استكمال باقي الأسطر.", "تقييم جزئي", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                return true;
            }
            return true;
        }
    
        protected override async Task<int> SaveHeaderAsync(SqlTransaction trans)
        {
            int.TryParse(txt_Shipment_ID.Text, out int shipmentId);
            decimal.TryParse(Total_Actual_Value?.Text, out decimal totalActual);

            // نحدث الإجمالي الفعلي والحالة التي تم استنتاجها من التفاصيل
            var headerDto = new ShipmentReceiptHeaderDto
            {
                Shipment_ID = shipmentId,
                Total_Actual_Value = totalActual,
                Updated_By = this.CurrentUserId,
                Status_Code = _computedStatusCode
            };

            return await _evalRepo.SaveEvaluationHeaderAsync(headerDto, trans);
        }
    }
}