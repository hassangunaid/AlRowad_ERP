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
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    public partial class ShipmentEvaluationForm : BaseMasterDetailForm
    {
        private readonly ShipmentEvaluationRepository _evalRepo;
        private AgencyDeductionDefaultsDto _agencyDefaults = new AgencyDeductionDefaultsDto();
        private bool isHandlingGridCalculation = false;
        private Color _originalGridColor = Color.Empty;
        private bool isSearching = false;
        private string _computedStatusCode = "ESTIMATED";

        private sealed class EvaluationRowMeta
        {
            public int DetailId { get; set; }
            public bool IsInvoiced { get; set; }
        }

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
                _agencyDefaults = await _evalRepo.GetAgencyDeductionDefaultsAsync();

                if (dgv_Details != null)
                {
                    dgv_Details.AutoGenerateColumns = false;

                    dgv_Details.CellValueChanged -= dgv_Details_CellValueChanged;
                    dgv_Details.CellValueChanged += dgv_Details_CellValueChanged;

                    dgv_Details.CellBeginEdit -= Dgv_Details_CellBeginEdit;
                    dgv_Details.CellBeginEdit += Dgv_Details_CellBeginEdit;

                    dgv_Details.RowsRemoved -= Dgv_Details_RowsRemoved;
                    dgv_Details.RowsRemoved += Dgv_Details_RowsRemoved;

                    dgv_Details.DataError -= Dgv_Details_DataError;
                    dgv_Details.DataError += Dgv_Details_DataError;

                    string[] numericCols =
                    {
                        "Col_Quantity",
                        "Col_Estimated_Price",
                        "Col_Actual_Price",
                        "Col_Discount_Value",
                        "Col_Agency_Discount",
                        "Col_Zakat_Amount",
                        "Col_Net_Amount"
                    };

                    foreach (string col in numericCols)
                    {
                        if (dgv_Details.Columns.Contains(col))
                        {
                            dgv_Details.Columns[col].DefaultCellStyle.Format = "N2";
                            dgv_Details.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            dgv_Details.Columns[col].ValueType = typeof(decimal);
                        }
                    }
                }

                if (txt_Driver_Name != null) txt_Driver_Name.ReadOnly = true;
                if (txt_Vehicle_Number != null) txt_Vehicle_Number.ReadOnly = true;
                if (txt_Driver_Phone != null) txt_Driver_Phone.ReadOnly = true;
                if (dtp_Receipt_Date != null) dtp_Receipt_Date.Enabled = false;

                CustomizeToolbarForEvaluation();
                await LoadShipmentStatusesAsync();
                ChangeFormMode(FormMode.View);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentEvaluationForm_OnLoad");
            }
        }

        private static EvaluationRowMeta GetRowMeta(DataGridViewRow row)
        {
            return row?.Tag as EvaluationRowMeta ?? new EvaluationRowMeta();
        }

        private void Dgv_Details_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex < 0 || dgv_Details == null) return;

            var row = dgv_Details.Rows[e.RowIndex];
            if (GetRowMeta(row).IsInvoiced)
            {
                e.Cancel = true;
                MessageBox.Show(
                    "هذا السطر تم إنزاله في فاتورة شراء مزارع ولا يمكن تعديله من شاشة التقييم.",
                    "سطر مفوتر ومقفل",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void Dgv_Details_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            MessageBox.Show("يرجى إدخال قيمة رقمية صحيحة.", "تنبيه إدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private async Task LoadShipmentDataAsync(int shipmentId)
        {
            try
            {
                _agencyDefaults = await _evalRepo.GetAgencyDeductionDefaultsAsync();

                ShipmentReceiptHeaderDto header = await _evalRepo.GetShipmentHeaderDtoAsync(shipmentId);
                if (header == null)
                {
                    MessageBox.Show("لم يتم العثور على بيانات الحمولة المحددة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (txt_Shipment_ID != null) txt_Shipment_ID.Text = header.Shipment_ID.ToString();
                if (txt_Shipment_Code != null) txt_Shipment_Code.Text = header.Shipment_Code;
                if (dtp_Receipt_Date != null) dtp_Receipt_Date.DateValue = header.Shipment_Date;
                if (txt_Driver_Name != null) txt_Driver_Name.Text = header.Driver_Name;
                if (txt_Vehicle_Number != null) txt_Vehicle_Number.Text = header.Vehicle_Number;
                if (txt_Driver_Phone != null) txt_Driver_Phone.Text = header.Driver_Phone;
                if (txt_Notes != null) txt_Notes.Text = header.Notes;
                if (Total_Actual_Value != null) Total_Actual_Value.Text = header.Total_Actual_Value.ToString("N2");

                List<ShipmentEvaluationDetailDto> details = await _evalRepo.GetShipmentEvaluationDetailsDtoAsync(shipmentId);

                isHandlingGridCalculation = true;
                try
                {
                    if (Status_Code != null && Status_Code.DataSource != null && !string.IsNullOrWhiteSpace(header.Status_Code))
                    {
                        Status_Code.SelectedValue = header.Status_Code;
                    }

                    if (dgv_Details != null)
                    {
                        dgv_Details.Rows.Clear();

                        int serial = 1;
                        foreach (var item in details)
                        {
                            int rowIndex = dgv_Details.Rows.Add();
                            var gridRow = dgv_Details.Rows[rowIndex];

                            gridRow.Tag = new EvaluationRowMeta
                            {
                                DetailId = item.Detail_ID,
                                IsInvoiced = item.Is_Invoiced_To_Farmer
                            };

                            if (dgv_Details.Columns.Contains("Col_Serial"))
                                gridRow.Cells["Col_Serial"].Value = serial++;

                            if (dgv_Details.Columns.Contains("Col_Farmer_ID"))
                                gridRow.Cells["Col_Farmer_ID"].Value = item.Farmer_ID;

                            if (dgv_Details.Columns.Contains("Col_Farmer_Name"))
                                gridRow.Cells["Col_Farmer_Name"].Value = item.Farmer_Name;

                            if (dgv_Details.Columns.Contains("Col_Item_ID"))
                                gridRow.Cells["Col_Item_ID"].Value = item.Item_ID > 0 ? item.Item_ID.ToString() : string.Empty;

                            if (dgv_Details.Columns.Contains("Col_Item_Name"))
                                gridRow.Cells["Col_Item_Name"].Value = item.Item_Name;

                            if (dgv_Details.Columns.Contains("Col_Unit_ID"))
                                gridRow.Cells["Col_Unit_ID"].Value = item.Unit_ID > 0 ? item.Unit_ID.ToString() : string.Empty;

                            if (dgv_Details.Columns.Contains("Col_Unit_Name"))
                                gridRow.Cells["Col_Unit_Name"].Value = item.Unit_Name;

                            if (dgv_Details.Columns.Contains("Col_Quantity"))
                                gridRow.Cells["Col_Quantity"].Value = item.Quantity;

                            if (dgv_Details.Columns.Contains("Col_Estimated_Price"))
                                gridRow.Cells["Col_Estimated_Price"].Value = item.Estimated_Price;

                            if (dgv_Details.Columns.Contains("Col_Actual_Price"))
                                gridRow.Cells["Col_Actual_Price"].Value = item.Actual_Price;

                            if (dgv_Details.Columns.Contains("Col_Discount_Value"))
                                gridRow.Cells["Col_Discount_Value"].Value = item.Discount_Numeric;

                            if (dgv_Details.Columns.Contains("Col_Agency_Discount"))
                                gridRow.Cells["Col_Agency_Discount"].Value = item.Agency_Discount_Amount;

                            if (dgv_Details.Columns.Contains("Col_Zakat_Amount"))
                                gridRow.Cells["Col_Zakat_Amount"].Value = item.Zakat_Amount;

                            if (dgv_Details.Columns.Contains("Col_Net_Amount"))
                                gridRow.Cells["Col_Net_Amount"].Value = item.Net_Amount;

                            if (dgv_Details.Columns.Contains("Col_Notes"))
                                gridRow.Cells["Col_Notes"].Value = item.Notes;
                        }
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
                dgv_Details?.EndEdit();

                int.TryParse(txt_Shipment_ID?.Text, out int shipmentId);
                if (shipmentId <= 0)
                {
                    MessageBox.Show("يرجى اختيار حمولة صالحة قبل الحفظ.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                CalculateGridTotals();
                decimal totalActual = ParseDecimal(Total_Actual_Value?.Text);

                var detailsList = GetEvaluationDetailsListFromGrid();
                if (detailsList.Count == 0)
                {
                    MessageBox.Show("لا توجد تفاصيل للحمولة لتقييمها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                _computedStatusCode = await _evalRepo.SaveEvaluationDetailsAsync(shipmentId, detailsList, trans);

                var headerDto = new ShipmentReceiptHeaderDto
                {
                    Shipment_ID = shipmentId,
                    Total_Actual_Value = totalActual,
                    Updated_By = this.CurrentUserId,
                    Status_Code = _computedStatusCode
                };

                await _evalRepo.SaveEvaluationHeaderAsync(headerDto, trans);

                if (_computedStatusCode == "UNDER_EVALUATION")
                {
                    MessageBox.Show(
                        "تنبيه: يوجد أسطر لم يتم إدخال التقييم الفعلي لها.\nتم حفظ المستند كمسودة (تحت التقييم) حتى يتم استكمال تقييم كافة الأسطر.",
                        "تقييم جزئي",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                if (Status_Code != null && Status_Code.DataSource != null)
                {
                    Status_Code.SelectedValue = _computedStatusCode;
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

                bool isInvoiced = GetRowMeta(row).IsInvoiced;
                decimal actualPrice = grid.Columns.Contains("Col_Actual_Price")
                    ? ParseDecimal(row.Cells["Col_Actual_Price"].Value?.ToString())
                    : 0m;
                decimal estimatedPrice = grid.Columns.Contains("Col_Estimated_Price")
                    ? ParseDecimal(row.Cells["Col_Estimated_Price"].Value?.ToString())
                    : 0m;

                if (isInvoiced)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(220, 247, 229);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(20, 83, 45);
                }
                else if (actualPrice > 0m)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(224, 242, 254);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(12, 74, 110);
                }
                else if (estimatedPrice > 0m)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195);
                    row.DefaultCellStyle.ForeColor = SystemColors.ControlText;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = SystemColors.ControlText;
                }
            }
        }

        protected new void ChangeFormMode(FormMode mode)
        {
            base.ChangeFormMode(mode);

            if (MainToolBar != null)
            {
                if (MainToolBar.btn_New != null) { MainToolBar.btn_New.Enabled = false; MainToolBar.btn_New.Visible = false; }
                if (MainToolBar.btn_Delete != null) { MainToolBar.btn_Delete.Enabled = false; MainToolBar.btn_Delete.Visible = false; }
                if (MainToolBar.btn_AddFrom != null) { MainToolBar.btn_AddFrom.Enabled = false; MainToolBar.btn_AddFrom.Visible = false; }
            }
        }

        protected override async void OnPrint()
        {
            if (CurrentMode == FormMode.New ||
                txt_Shipment_ID == null ||
                string.IsNullOrWhiteSpace(txt_Shipment_ID.Text) ||
                !int.TryParse(txt_Shipment_ID.Text.Trim(), out int shipmentId) ||
                shipmentId <= 0)
            {
                MessageBox.Show("يرجى استدعاء حمولة محفوظة أولاً لطباعة كشفها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                List<ShipmentEvaluationReportDto> reportData = await _evalRepo.GetShipmentEvaluationReportDataAsync(shipmentId);

                if (reportData == null || reportData.Count == 0)
                {
                    MessageBox.Show("لا توجد سطور تفاصيل في هذه الحمولة لطباعتها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string officialTitle = "كشف التقييم الفعلي للحمولة";
                string tabTitle = $"تقييم حمولة: {txt_Shipment_Code?.Text?.Trim() ?? string.Empty}";

                var extraParams = new Dictionary<string, string>
                {
                    ["ShipmentCode"] = txt_Shipment_Code?.Text?.Trim() ?? string.Empty,
                    ["ReceiptDate"] = dtp_Receipt_Date != null ? dtp_Receipt_Date.DateValue.ToString("yyyy/MM/dd") : string.Empty,
                    ["StatusName"] = Status_Code?.Text ?? string.Empty,
                    ["DriverName"] = txt_Driver_Name?.Text?.Trim() ?? string.Empty,
                    ["VehicleNumber"] = txt_Vehicle_Number?.Text?.Trim() ?? string.Empty,
                    ["DriverPhone"] = txt_Driver_Phone?.Text?.Trim() ?? string.Empty,
                    ["Notes"] = txt_Notes?.Text?.Trim() ?? string.Empty,
                    ["TabTitle"] = tabTitle
                };

                await Frm_ReportViewer.OpenDynamicMasterReportTabAsync(
                    "Rpt_ShipmentEvaluationContent.rdlc",
                    "Rpt_ShipmentEvaluation",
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
            base.LockControls(parent, isReadOnly);

            if (dgv_Details != null)
            {
                if (_originalGridColor == Color.Empty)
                    _originalGridColor = dgv_Details.DefaultCellStyle.BackColor;

                dgv_Details.DefaultCellStyle.BackColor = isReadOnly ? SystemColors.Control : _originalGridColor;
                dgv_Details.AllowUserToAddRows = false;
                dgv_Details.AllowUserToDeleteRows = false;

                foreach (DataGridViewColumn col in dgv_Details.Columns)
                {
                    col.ReadOnly = true;
                }

                if (!isReadOnly)
                {
                    if (dgv_Details.Columns.Contains("Col_Actual_Price")) dgv_Details.Columns["Col_Actual_Price"].ReadOnly = false;
                    if (dgv_Details.Columns.Contains("Col_Discount_Value")) dgv_Details.Columns["Col_Discount_Value"].ReadOnly = false;
                    if (dgv_Details.Columns.Contains("Col_Agency_Discount")) dgv_Details.Columns["Col_Agency_Discount"].ReadOnly = false;
                    if (dgv_Details.Columns.Contains("Col_Zakat_Amount")) dgv_Details.Columns["Col_Zakat_Amount"].ReadOnly = false;
                    if (dgv_Details.Columns.Contains("Col_Notes")) dgv_Details.Columns["Col_Notes"].ReadOnly = false;
                }
            }

            if (txt_Shipment_Code != null) txt_Shipment_Code.ReadOnly = true;
            if (txt_Driver_Name != null) txt_Driver_Name.ReadOnly = true;
            if (txt_Vehicle_Number != null) txt_Vehicle_Number.ReadOnly = true;
            if (txt_Driver_Phone != null) txt_Driver_Phone.ReadOnly = true;
        }

        public override void OnNew()
        {
            MessageBox.Show(
                "لا يمكن إنشاء حمولة جديدة من شاشة التقييم.\nيرجى استخدام زر البحث (العدسة) لاستدعاء حمولة محفوظة لتقييمها.",
                "تنبيه نظام الرواد",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            ChangeFormMode(FormMode.View);
        }

        private void dgv_Details_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (isHandlingGridCalculation || e.RowIndex < 0 || dgv_Details == null)
                return;

            if (CurrentMode != FormMode.Edit && CurrentMode != FormMode.New)
                return;

            string colName = dgv_Details.Columns[e.ColumnIndex].Name;
            var row = dgv_Details.Rows[e.RowIndex];

            bool isQtyOrPriceOrCountDiscChanged =
                colName == "Col_Quantity" ||
                colName == "Col_Actual_Price" ||
                colName == "Col_Discount_Value";

            bool isManualDeductionChanged =
                colName == "Col_Agency_Discount" ||
                colName == "Col_Zakat_Amount";

            if (!isQtyOrPriceOrCountDiscChanged && !isManualDeductionChanged)
                return;

            decimal rawQty = dgv_Details.Columns.Contains("Col_Quantity")
                ? ParseDecimal(row.Cells["Col_Quantity"].Value?.ToString())
                : 0m;

            decimal countDisc = dgv_Details.Columns.Contains("Col_Discount_Value")
                ? ParseDecimal(row.Cells["Col_Discount_Value"].Value?.ToString())
                : 0m;

            if (countDisc < 0m) countDisc = 0m;
            if (countDisc > rawQty) countDisc = rawQty;

            // 1. خصم العدد من الكمية أولاً: (الكمية - خصم[فعلي])
            decimal netQty = Math.Round(rawQty - countDisc, 2, MidpointRounding.AwayFromZero);

            decimal actPrice = dgv_Details.Columns.Contains("Col_Actual_Price")
                ? ParseDecimal(row.Cells["Col_Actual_Price"].Value?.ToString())
                : 0m;

            // 2. الإجمالي بعد خصم العدد: الكمية الصافية * السعر [الفعلي]
            decimal lineGross = Math.Round(netQty * actPrice, 2, MidpointRounding.AwayFromZero);

            try
            {
                isHandlingGridCalculation = true;

                if (colName == "Col_Discount_Value" && dgv_Details.Columns.Contains("Col_Discount_Value"))
                    row.Cells["Col_Discount_Value"].Value = countDisc;

                decimal agencyDisc = dgv_Details.Columns.Contains("Col_Agency_Discount")
                    ? ParseDecimal(row.Cells["Col_Agency_Discount"].Value?.ToString())
                    : 0m;

                decimal zakatAmt = dgv_Details.Columns.Contains("Col_Zakat_Amount")
                    ? ParseDecimal(row.Cells["Col_Zakat_Amount"].Value?.ToString())
                    : 0m;

                // عند تعديل الكمية أو السعر الفعلي أو خصم العدد: تُحدَّث الوكالة والزكاة افتراضياً من الإعدادات
                // وعند تعديل الوكالة أو الزكاة يدوياً: يُحفظ تعديل المستخدم ويُعاد احتساب الصافي فقط
                if (isQtyOrPriceOrCountDiscChanged && _agencyDefaults != null)
                {
                    agencyDisc = ShipmentEvaluationRepository.CalculateConfiguredAmount(
                        lineGross,
                        _agencyDefaults.AgencyDiscountValue,
                        _agencyDefaults.AgencyDiscountType);

                    zakatAmt = ShipmentEvaluationRepository.CalculateConfiguredAmount(
                        lineGross,
                        _agencyDefaults.ZakatValue,
                        _agencyDefaults.ZakatType);

                    if (dgv_Details.Columns.Contains("Col_Agency_Discount"))
                        row.Cells["Col_Agency_Discount"].Value = agencyDisc;

                    if (dgv_Details.Columns.Contains("Col_Zakat_Amount"))
                        row.Cells["Col_Zakat_Amount"].Value = zakatAmt;
                }

                // 3. الصافي = الإجمالي - الوكالة - الزكاة
                decimal netAmount = Math.Round(lineGross - agencyDisc - zakatAmt, 2, MidpointRounding.AwayFromZero);

                if (dgv_Details.Columns.Contains("Col_Net_Amount"))
                    row.Cells["Col_Net_Amount"].Value = netAmount > 0m ? netAmount : 0m;
            }
            finally
            {
                isHandlingGridCalculation = false;
            }

            CalculateGridTotals();
        }

        private void CalculateGridTotals()
        {
            if (isHandlingGridCalculation || dgv_Details == null) return;

            decimal total = 0m;
            foreach (DataGridViewRow row in dgv_Details.Rows)
            {
                if (row.IsNewRow) continue;
                if (dgv_Details.Columns.Contains("Col_Net_Amount"))
                {
                    total += ParseDecimal(row.Cells["Col_Net_Amount"].Value?.ToString());
                }
            }

            if (Total_Actual_Value != null)
                Total_Actual_Value.Text = total.ToString("N2");
        }

        public override void OnSearch()
        {
            if (isSearching) return;

            try
            {
                isSearching = true;
                string query = _evalRepo.GetShipmentsForEvaluationSearchQuery();

                using (var search = new AlRowad_ERP.HelpForms.UniversalSearchForm("بحث عن حمولات جاهزة للتقييم", query))
                {
                    if (search.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(search.المعرف_المختار))
                    {
                        _ = LoadShipmentDataAsync(Convert.ToInt32(search.المعرف_المختار));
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
            if (dgv_Details == null) return details;

            foreach (DataGridViewRow row in dgv_Details.Rows)
            {
                if (row.IsNewRow) continue;

                string farmerId = dgv_Details.Columns.Contains("Col_Farmer_ID")
                    ? (row.Cells["Col_Farmer_ID"].Value?.ToString() ?? string.Empty)
                    : string.Empty;

                if (string.IsNullOrWhiteSpace(farmerId)) continue;

                var meta = GetRowMeta(row);
                int itemId = dgv_Details.Columns.Contains("Col_Item_ID") &&
                             int.TryParse(row.Cells["Col_Item_ID"].Value?.ToString(), out int iId)
                    ? iId
                    : 0;

                details.Add(new ShipmentEvaluationDetailDto
                {
                    Detail_ID = meta.DetailId,
                    Farmer_ID = farmerId,
                    Item_ID = itemId,
                    Actual_Price = dgv_Details.Columns.Contains("Col_Actual_Price")
                        ? ParseDecimal(row.Cells["Col_Actual_Price"].Value?.ToString())
                        : 0m,
                    Discount_Numeric = dgv_Details.Columns.Contains("Col_Discount_Value")
                        ? ParseDecimal(row.Cells["Col_Discount_Value"].Value?.ToString())
                        : 0m,
                    Agency_Discount_Amount = dgv_Details.Columns.Contains("Col_Agency_Discount")
                        ? ParseDecimal(row.Cells["Col_Agency_Discount"].Value?.ToString())
                        : 0m,
                    Zakat_Amount = dgv_Details.Columns.Contains("Col_Zakat_Amount")
                        ? ParseDecimal(row.Cells["Col_Zakat_Amount"].Value?.ToString())
                        : 0m,
                    Net_Amount = dgv_Details.Columns.Contains("Col_Net_Amount")
                        ? ParseDecimal(row.Cells["Col_Net_Amount"].Value?.ToString())
                        : 0m,
                    Is_Invoiced_To_Farmer = meta.IsInvoiced,
                    Notes = dgv_Details.Columns.Contains("Col_Notes")
                        ? (row.Cells["Col_Notes"].Value?.ToString() ?? string.Empty)
                        : string.Empty
                });
            }
            return details;
        }

        protected override async Task<bool> SaveDetailsAsync(int headerId, SqlTransaction trans)
        {
            var detailsList = GetEvaluationDetailsListFromGrid();
            if (detailsList.Count > 0)
            {
                _computedStatusCode = await _evalRepo.SaveEvaluationDetailsAsync(headerId, detailsList, trans);
                if (_computedStatusCode == "UNDER_EVALUATION")
                {
                    MessageBox.Show(
                        "تنبيه: يوجد أسطر لم يتم إدخال التقييم الفعلي لها.\nسيتم حفظ المستند كمسودة (تحت التقييم) حتى استكمال باقي الأسطر.",
                        "تقييم جزئي",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            return true;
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

            if (Total_Actual_Value != null)
                Total_Actual_Value.Text = "0.00";

            ChangeFormMode(FormMode.View);
        }

        protected override async Task<int> SaveHeaderAsync(SqlTransaction trans)
        {
            int.TryParse(txt_Shipment_ID?.Text, out int shipmentId);
            decimal totalActual = ParseDecimal(Total_Actual_Value?.Text);

            var headerDto = new ShipmentReceiptHeaderDto
            {
                Shipment_ID = shipmentId,
                Total_Actual_Value = totalActual,
                Updated_By = this.CurrentUserId,
                Status_Code = _computedStatusCode
            };

            return await _evalRepo.SaveEvaluationHeaderAsync(headerDto, trans);
        }

        private static decimal ParseDecimal(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0m;
            return decimal.TryParse(text.Trim(), out decimal val) ? val : 0m;
        }
    }
}
