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
    public partial class ShipmentReceiptForm : BaseMasterDetailForm
    {
        private readonly ShipmentReceiptRepository _shipmentRepo;
        private bool isHandlingGridCalculation = false;

        public ShipmentReceiptForm()
        {
            InitializeComponent();
            PrimaryIdFieldName = "txt_Shipment_ID";
            MainTableName = SystemConstants.Tables.Shipment_Receipt_Headers;
            _shipmentRepo = new ShipmentReceiptRepository();
            this.MainDetailsGrid = this.dgv_Details;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try
            {
                dgv_Details.OnF9Pressed -= Dgv_Details_OnF9Pressed;
                dgv_Details.OnF9Pressed += Dgv_Details_OnF9Pressed;

                dgv_Details.CellValueChanged -= dgv_Details_CellValueChanged;
                dgv_Details.CellValueChanged += dgv_Details_CellValueChanged;

                dgv_Details.RowsRemoved -= Dgv_Details_RowsRemoved;
                dgv_Details.RowsRemoved += Dgv_Details_RowsRemoved;

                if (txt_Driver_Name != null)
                {
                    txt_Driver_Name.DoubleClick -= txt_Driver_Name_DoubleClick;
                    txt_Driver_Name.DoubleClick += txt_Driver_Name_DoubleClick;
                    txt_Driver_Name.ReadOnly = true;
                }

                if (dgv_Details != null)
                {
                    dgv_Details.CellDoubleClick -= dgv_Details_CellDoubleClick;
                    dgv_Details.CellDoubleClick += dgv_Details_CellDoubleClick;
                }

                dgv_Details.AutoGenerateColumns = false;

                // أعمدة مخفية لتتبع حالة التقييم الفعلي والفوترة لكل سطر
                if (!dgv_Details.Columns.Contains("Col_Actual_Price"))
                {
                    dgv_Details.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Col_Actual_Price",
                        Visible = false
                    });
                }

                if (!dgv_Details.Columns.Contains("Col_Is_Invoiced_To_Farmer"))
                {
                    dgv_Details.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "Col_Is_Invoiced_To_Farmer",
                        Visible = false
                    });
                }

                if (dgv_Details.Columns.Contains("Col_Farmer_Name")) dgv_Details.Columns["Col_Farmer_Name"].ReadOnly = false;
                if (dgv_Details.Columns.Contains("Col_Item_Name")) dgv_Details.Columns["Col_Item_Name"].ReadOnly = false;
                if (dgv_Details.Columns.Contains("Col_Unit_Name")) dgv_Details.Columns["Col_Unit_Name"].ReadOnly = false;

                string[] numericCols = { "Col_Quantity", "Col_Estimated_Discount", "Col_Estimated_Price", "Col_Estimated_Total" };
                foreach (string col in numericCols)
                {
                    if (dgv_Details.Columns.Contains(col))
                    {
                        dgv_Details.Columns[col].DefaultCellStyle.Format = "N2";
                        dgv_Details.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgv_Details.Columns[col].ValueType = typeof(decimal);
                    }
                }

                await LoadShipmentStatusesAsync();
                ChangeFormMode(FormMode.View);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentReceiptForm_OnLoad");
            }
        }

       private async Task LoadShipmentStatusesAsync()
        {
            if (Status_Code == null || _shipmentRepo == null) return;

            DataTable dtStatuses = await _shipmentRepo.GetShipmentStatusesAsync();
            if (dtStatuses != null && dtStatuses.Rows.Count > 0)
            {
                Status_Code.DataSource = dtStatuses;
                Status_Code.DisplayMember = "Status_Name_Ar";
                Status_Code.ValueMember = "Status_Code";
                Status_Code.DropDownStyle = ComboBoxStyle.DropDownList;
            }
        }         
        private async Task LoadShipmentDataAsync(int shipmentId)
        {
            try
            {
                ShipmentReceiptHeaderDto header = await _shipmentRepo.GetShipmentHeaderDtoAsync(shipmentId);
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
                txt_Total_Estimated.Text = header.Total_Estimated.ToString("N2");

                List<ShipmentReceiptDetailDto> details = await _shipmentRepo.GetShipmentDetailsDtoAsync(shipmentId);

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
                        gridRow.Cells["Col_Estimated_Discount"].Value = item.Estimated_Discount;
                        gridRow.Cells["Col_Estimated_Price"].Value = item.Estimated_Price;
                        gridRow.Cells["Col_Estimated_Total"].Value = item.Estimated_Total;
                        gridRow.Cells["Col_Notes"].Value = item.Notes;

                        if (dgv_Details.Columns.Contains("Col_Actual_Price"))
                            gridRow.Cells["Col_Actual_Price"].Value = item.Actual_Price;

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
                MessageBox.Show($"حدث خطأ أثناء تحميل بيانات الحمولة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void Dgv_Details_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            CalculateGridTotals();
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);
            if (dgv_Details != null && !isReadOnly)
            {
                if (dgv_Details.Columns.Contains("Col_Farmer_Name")) dgv_Details.Columns["Col_Farmer_Name"].ReadOnly = false;
                if (dgv_Details.Columns.Contains("Col_Item_Name")) dgv_Details.Columns["Col_Item_Name"].ReadOnly = false;
                if (dgv_Details.Columns.Contains("Col_Unit_Name")) dgv_Details.Columns["Col_Unit_Name"].ReadOnly = false;
            }
        }

        public override async void OnNew()
        {
            base.OnNew();
            txt_Shipment_Code.Text = await _shipmentRepo.GenerateNextShipmentCodeAsync();
            int expectedId = await _shipmentRepo.GetNextExpectedShipmentIdAsync();
            txt_Shipment_ID.Text = expectedId.ToString();
            dtp_Receipt_Date.DateValue = DateTime.Now;
            if (txt_Total_Estimated != null) txt_Total_Estimated.Text = "0.00";
            txt_Driver_Name.Focus();
            if (Status_Code != null && Status_Code.DataSource != null)
            {
                Status_Code.SelectedValue = "ESTIMATED";
            }
        }

        protected override bool ValidateMasterData()
        {
            if (string.IsNullOrWhiteSpace(txt_Driver_Name.Text))
            {
                MessageBox.Show("يجب إدخال اسم السائق.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_Driver_Name.Focus();
                return false;
            }
            return true;
        }

        private List<ShipmentReceiptDetailDto> GetDetailsListFromGrid()
        {
            var details = new List<ShipmentReceiptDetailDto>();
            foreach (DataGridViewRow row in dgv_Details.Rows)
            {
                if (row.IsNewRow || row.Cells["Col_Farmer_ID"].Value == null || row.Cells["Col_Item_ID"].Value == null) continue;

                details.Add(new ShipmentReceiptDetailDto
                {
                    Farmer_ID = row.Cells["Col_Farmer_ID"].Value.ToString(),
                    Item_ID = Convert.ToInt32(row.Cells["Col_Item_ID"].Value),
                    Unit_ID = row.Cells["Col_Unit_ID"].Value != null && !string.IsNullOrWhiteSpace(row.Cells["Col_Unit_ID"].Value.ToString())
                              ? Convert.ToInt32(row.Cells["Col_Unit_ID"].Value)
                              : 0,
                    Quantity = row.Cells["Col_Quantity"].Value != null ? Convert.ToDecimal(row.Cells["Col_Quantity"].Value) : 0m,
                    Estimated_Discount = row.Cells["Col_Estimated_Discount"].Value != null ? Convert.ToDecimal(row.Cells["Col_Estimated_Discount"].Value) : 0m,
                    Estimated_Price = row.Cells["Col_Estimated_Price"].Value != null ? Convert.ToDecimal(row.Cells["Col_Estimated_Price"].Value) : 0m,
                    Notes = row.Cells["Col_Notes"].Value?.ToString() ?? ""
                });
            }
            return details;
        }

        protected override async Task<int> SaveHeaderAsync(SqlTransaction trans)
        {
            int.TryParse(txt_Shipment_ID.Text, out int shipmentId);
            decimal.TryParse(txt_Total_Estimated?.Text, out decimal totalEst);

            var headerDto = new ShipmentReceiptHeaderDto
            {
                Shipment_ID = shipmentId,
                Shipment_Code = txt_Shipment_Code.Text,
                Shipment_Date = dtp_Receipt_Date.DateValue,
                Driver_Name = txt_Driver_Name.Text.Trim(),
                Vehicle_Number = txt_Vehicle_Number.Text?.Trim() ?? string.Empty,
                Driver_Phone = txt_Driver_Phone.Text?.Trim() ?? string.Empty,
                Notes = txt_Notes.Text?.Trim() ?? string.Empty,
                Total_Estimated = totalEst,
                Created_By = this.CurrentUserId,
                Updated_By = this.CurrentUserId,
                Status_Code = Status_Code?.SelectedValue?.ToString() ?? "ESTIMATED"
            }; 

            int savedId = await _shipmentRepo.SaveHeaderAsync(headerDto, CurrentMode == FormMode.New, trans);
            if (savedId > 0)
            {
                txt_Shipment_ID.Text = savedId.ToString();
            }
            return savedId;
        }

        protected override async Task<bool> SaveDetailsAsync(int headerId, SqlTransaction trans)
        {
            var detailsList = GetDetailsListFromGrid();
            if (detailsList.Count > 0)
            {
                return await _shipmentRepo.SaveDetailsAsync(headerId, detailsList, CurrentMode == FormMode.New, trans);
            }
            return true;
        }

        private void dgv_Details_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || CurrentMode == FormMode.View) return;

            string colName = dgv_Details.Columns[e.ColumnIndex].Name;
            var row = dgv_Details.Rows[e.RowIndex];

            if (!isHandlingGridCalculation && (colName == "Col_Quantity" || colName == "Col_Estimated_Price" || colName == "Col_Estimated_Discount"))
            {
                decimal.TryParse(row.Cells["Col_Quantity"].Value?.ToString(), out decimal qty);
                decimal.TryParse(row.Cells["Col_Estimated_Discount"].Value?.ToString(), out decimal qtyDiscount);
                decimal.TryParse(row.Cells["Col_Estimated_Price"].Value?.ToString(), out decimal estPrice);

                try
                {
                    isHandlingGridCalculation = true;
                    decimal netQuantity = Math.Max(0, qty - qtyDiscount);
                    decimal lineTotal = netQuantity * estPrice;
                    row.Cells["Col_Estimated_Total"].Value = lineTotal;
                }
                finally
                {
                    isHandlingGridCalculation = false;
                }
                CalculateGridTotals();
            }

            if (colName == "Col_Item_ID" || colName == "Col_Item_Name")
            {
                row.Cells["Col_Unit_ID"].Value = DBNull.Value;
                if (dgv_Details.Columns.Contains("Col_Unit_Name"))
                    row.Cells["Col_Unit_Name"].Value = string.Empty;
            }
        }

        private void CalculateGridTotals()
        {
            if (isHandlingGridCalculation) return;

            decimal total = 0;
            foreach (DataGridViewRow row in dgv_Details.Rows)
            {
                if (row.IsNewRow) continue;
                decimal.TryParse(row.Cells["Col_Estimated_Total"].Value?.ToString(), out decimal lineTotal);
                total += lineTotal;
            }
            if (txt_Total_Estimated != null) txt_Total_Estimated.Text = total.ToString("N2");
        }

        internal override void OnF9Pressed()
        {
            if (CurrentMode == FormMode.View) return;

            if (txt_Driver_Name != null && txt_Driver_Name.Focused)
            {
                OpenDriverSearch();
            }
        }

        private void Dgv_Details_OnF9Pressed(object sender, DataGridViewCellEventArgs e)
        {
            if (CurrentMode == FormMode.View || e.RowIndex < 0) return;
            string colName = dgv_Details.Columns[e.ColumnIndex].Name;

            string searchText = "";
            if (dgv_Details.IsCurrentCellInEditMode && dgv_Details.EditingControl != null)
            {
                searchText = dgv_Details.EditingControl.Text.Trim();
                dgv_Details.EndEdit();
            }
            else if (dgv_Details.CurrentCell.Value != null)
            {
                searchText = dgv_Details.CurrentCell.Value.ToString().Trim();
            }

            if (colName == "Col_Farmer_ID" || colName == "Col_Farmer_Name")
                OpenFarmerSearch(e.RowIndex, searchText);
            else if (colName == "Col_Item_ID" || colName == "Col_Item_Name")
                OpenItemSearch(e.RowIndex, searchText);
            else if (colName == "Col_Unit_ID" || colName == "Col_Unit_Name")
                OpenUnitSearch(e.RowIndex, searchText);
        }

        private void OpenDriverSearch()
        {
            string query = _shipmentRepo.GetDriversSearchQuery();
            using (var search = new AlRowad_ERP.HelpForms.UniversalSearchForm("دليل السائقين (F9)", query))
            {
                if (search.ShowDialog() == DialogResult.OK)
                {
                    txt_Driver_Name.Text = search.الاسم_المختار;
                    if (txt_Driver_Phone != null)
                    {
                        txt_Driver_Phone.Clear();
                        txt_Driver_Phone.Focus();
                    }
                }
            }
        }

        private void txt_Driver_Name_DoubleClick(object sender, EventArgs e)
        {
            if (CurrentMode != FormMode.View) OpenDriverSearch();
        }

        private void dgv_Details_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Dgv_Details_OnF9Pressed(sender, e);
        }

        private void OpenFarmerSearch(int rowIndex, string searchText)
        {
            string query = _shipmentRepo.GetFarmersSearchQuery(searchText);
            using (var search = new AlRowad_ERP.HelpForms.UniversalSearchForm("دليل المزارعين (F9)", query))
            {
                if (search.ShowDialog() == DialogResult.OK)
                {
                    dgv_Details.Rows[rowIndex].Cells["Col_Farmer_ID"].Value = search.المعرف_المختار;
                    dgv_Details.Rows[rowIndex].Cells["Col_Farmer_Name"].Value = search.الاسم_المختار;
                }
            }
        }

        private void OpenItemSearch(int rowIndex, string searchText)
        {
            string query = _shipmentRepo.GetItemsSearchQuery(searchText);
            using (var search = new AlRowad_ERP.HelpForms.UniversalSearchForm("دليل الأصناف (F9)", query))
            {
                if (search.ShowDialog() == DialogResult.OK)
                {
                    dgv_Details.Rows[rowIndex].Cells["Col_Item_ID"].Value = search.المعرف_المختار;
                    dgv_Details.Rows[rowIndex].Cells["Col_Item_Name"].Value = search.الاسم_المختار;
                }
            }
        }

        private void OpenUnitSearch(int rowIndex, string searchText)
        {
            var itemIdObj = dgv_Details.Rows[rowIndex].Cells["Col_Item_ID"].Value;

            if (itemIdObj == null || string.IsNullOrWhiteSpace(itemIdObj.ToString()))
            {
                MessageBox.Show("يرجى اختيار الصنف أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int itemId = Convert.ToInt32(itemIdObj);
            string query = _shipmentRepo.GetItemUnitsSearchQuery(itemId, searchText);

            using (var search = new AlRowad_ERP.HelpForms.UniversalSearchForm("دليل وحدات الصنف (F9)", query))
            {
                if (search.ShowDialog() == DialogResult.OK)
                {
                    dgv_Details.Rows[rowIndex].Cells["Col_Unit_ID"].Value = search.المعرف_المختار;
                    if (dgv_Details.Columns.Contains("Col_Unit_Name"))
                    {
                        dgv_Details.Rows[rowIndex].Cells["Col_Unit_Name"].Value = search.الاسم_المختار;
                    }
                }
            }
        }

        private bool isSearching = false;

        public override void OnSearch()
        {
            if (isSearching) return;

            try
            {
                isSearching = true;
                string query = _shipmentRepo.GetShipmentsSearchQuery();

                using (var search = new AlRowad_ERP.HelpForms.UniversalSearchForm("بحث في بيانات الحمولات", query))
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
                GlobalExceptionHandler.LogError(ex, "ShipmentReceiptForm_OnSearch");
            }
            finally
            {
                isSearching = false;
            }
        }
        public override void OnCancel()
        {
            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من إلغاء كافة التغييرات الحالية والتراجع؟",
                "تأكيد التراجع",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.No)
                return;

            if (CurrentMode == FormMode.Edit &&
                txt_Shipment_ID != null &&
                int.TryParse(txt_Shipment_ID.Text.Trim(), out int shipmentId) &&
                shipmentId > 0)
            {
                ChangeFormMode(FormMode.RecordSelected);
                _ = LoadShipmentDataAsync(shipmentId);
                return;
            }

            if (dgv_Details != null)
                dgv_Details.Rows.Clear();

            if (txt_Total_Estimated != null)
                txt_Total_Estimated.Text = "0.00";

            ChangeFormMode(FormMode.View);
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
                List<ShipmentReceiptReportDto> reportData = await _shipmentRepo.GetShipmentReportDataAsync(shipmentId);
                if (reportData == null || reportData.Count == 0)
                {
                    MessageBox.Show("لا توجد سطور تفاصيل في هذه الحمولة لطباعتها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string officialTitle = "كشف تحميل الحمولة";
                string tabTitle = $"حمولة رقم: {txt_Shipment_Code.Text.Trim()}";

                var extraParams = new Dictionary<string, string>
                {
                    // تأكد من تمرير النص الفارغ إذا كان Null لتجنب خطأ Missing Value
                    ["ShipmentCode"] = txt_Shipment_Code.Text.Trim() ?? string.Empty,
                    ["ReceiptDate"] = dtp_Receipt_Date.DateValue.ToString("yyyy/MM/dd") ?? string.Empty,
                    ["StatusName"] = Status_Code?.Text ?? string.Empty,
                    ["DriverName"] = txt_Driver_Name.Text.Trim() ?? string.Empty,
                    ["VehicleNumber"] = txt_Vehicle_Number.Text.Trim() ?? string.Empty,
                    ["DriverPhone"] = txt_Driver_Phone.Text.Trim() ?? string.Empty,
                    ["Notes"] = txt_Notes.Text.Trim() ?? string.Empty,

                    // تمرير عنوان التبويب إذا رغبت في استخدامه في التقرير
                    ["TabTitle"] = tabTitle
                };

                // التعديل هنا: استدعاء LoadDynamicMasterReportAsync بدلاً من OpenReportTabAsync
                // نمرر اسم التقرير الفرعي (Rpt_ShipmentContent.rdlc) الذي يحتوي على الجدول فقط
                // استدعاء نقطة الدخول الساكنة بدلاً من الدالة النسخية
                await Frm_ReportViewer.OpenDynamicMasterReportTabAsync(
                    "Rpt_ShipmentContent.rdlc",
                    "Rpt_ShipmentReceipt",
                    reportData,
                    officialTitle,
                    extraParams);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentReceiptForm_OnPrint");
                MessageBox.Show($"حدث خطأ أثناء فتح تقرير الحمولة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}