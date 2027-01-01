using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models;
using AlRowad_ERP.Reports.Form;
using AlRowad_ERP.Services;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

using AlRowad_ERP.Core.Security;

namespace AlRowad_ERP.Forms
{
    [ScreenPermission("نظام إدارة الوكلاء", "تقييم الحمولات", SortOrder = 440)]
    public partial class ShipmentEvaluationForm : BaseMasterDetailForm
    {
        private readonly ShipmentEvaluationRepository _evalRepo;
        private AgencyDeductionDefaultsDto _agencyDefaults = new AgencyDeductionDefaultsDto();

        private int _loadedShipmentId = 0;
        private byte[] _currentRowVersion;
        private string _computedStatusCode = "ESTIMATED";
        private string _originalAuditSummary = string.Empty;
        private string _lastSavedAuditSummary = string.Empty;

        private bool _isHandlingGridCalculation = false;
        private bool _isBusy = false;
        private Color _originalGridColor = Color.Empty;

        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;

        private sealed class EvaluationRowMeta
        {
            public int DetailId { get; set; }
            public bool IsInvoiced { get; set; }
            public decimal GrossTotal { get; set; }
        }

        private readonly int _initialShipmentId = 0;

        public ShipmentEvaluationForm()
        {
            InitializeComponent();
            PrimaryIdFieldName = "txt_Shipment_ID";
            MainTableName = SystemConstants.Tables.Shipment_Receipt_Headers;
            _evalRepo = new ShipmentEvaluationRepository();
            this.MainDetailsGrid = this.dgv_Details;

            if (txt_Notes != null) txt_Notes.MaxLength = 300;
        }

        public ShipmentEvaluationForm(int initialShipmentId) : this()
        {
            _initialShipmentId = initialShipmentId;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (IsInDesignMode) return;

            try
            {
                _agencyDefaults = await _evalRepo.GetAgencyDeductionDefaultsAsync();
                ConfigureEvaluationGrid();

                await LoadShipmentStatusesAsync();
                if (_initialShipmentId > 0)
                    await LoadShipmentDataAsync(_initialShipmentId);
                else
                    ChangeFormMode(FormMode.View);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentEvaluationForm_OnLoad");
                MessageBox.Show($"خطأ أثناء تهيئة شاشة التقييم الفعلي: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureEvaluationGrid()
        {
            if (dgv_Details == null) return;

            dgv_Details.AutoGenerateColumns = false;
            dgv_Details.AllowUserToAddRows = false;
            dgv_Details.AllowUserToDeleteRows = false;

            dgv_Details.CellValueChanged -= dgv_Details_CellValueChanged;
            dgv_Details.CellValueChanged += dgv_Details_CellValueChanged;

            dgv_Details.CellBeginEdit -= Dgv_Details_CellBeginEdit;
            dgv_Details.CellBeginEdit += Dgv_Details_CellBeginEdit;

            dgv_Details.EditingControlShowing -= Dgv_Details_EditingControlShowing;
            dgv_Details.EditingControlShowing += Dgv_Details_EditingControlShowing;

            dgv_Details.RowsRemoved -= Dgv_Details_RowsRemoved;
            dgv_Details.RowsRemoved += Dgv_Details_RowsRemoved;

            dgv_Details.DataError -= Dgv_Details_DataError;
            dgv_Details.DataError += Dgv_Details_DataError;

            string[] numericCols =
            {
                "Col_Quantity",
                "Col_Estimated_Price",
                "Col_Actual_Price",
                "Col_Actual_Total",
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

        private async Task LoadShipmentStatusesAsync()
        {
            if (Status_Code == null) return;

            List<ShipmentStatusLookupDto> statuses = await _evalRepo.GetShipmentStatusLookupsAsync();
            if (statuses != null && statuses.Count > 0)
            {
                Status_Code.DataSource = statuses;
                Status_Code.DisplayMember = nameof(ShipmentStatusLookupDto.Status_Name_Ar);
                Status_Code.ValueMember = nameof(ShipmentStatusLookupDto.Status_Code);
                Status_Code.DropDownStyle = ComboBoxStyle.DropDownList;
            }
        }

        #region إدارة الحالة وشريط الأدوات والألوان والتقييد الرقمي

        private void ApplyEvaluationToolbarPolicy()
        {
            var toolBar = this.MainToolBar ?? this.AlRowadToolBar;
            if (toolBar == null) return;

            if (toolBar.btn_New != null) { toolBar.btn_New.Visible = false; toolBar.btn_New.Enabled = false; }
            if (toolBar.btn_Delete != null) { toolBar.btn_Delete.Visible = false; toolBar.btn_Delete.Enabled = false; }
            if (toolBar.btn_AddFrom != null) { toolBar.btn_AddFrom.Visible = false; toolBar.btn_AddFrom.Enabled = false; }
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);

            if (txt_Shipment_ID != null) txt_Shipment_ID.ReadOnly = true;
            if (txt_Shipment_Code != null) txt_Shipment_Code.ReadOnly = true;
            if (txt_Driver_Name != null) txt_Driver_Name.ReadOnly = true;
            if (txt_Vehicle_Number != null) txt_Vehicle_Number.ReadOnly = true;
            if (txt_Driver_Phone != null) txt_Driver_Phone.ReadOnly = true;
            if (Total_Actual_Value != null) Total_Actual_Value.ReadOnly = true;
            if (dtp_Receipt_Date != null) dtp_Receipt_Date.Enabled = false;
            if (Status_Code != null) Status_Code.Enabled = false;

            if (txt_CreatedBy != null) txt_CreatedBy.ReadOnly = true;
            if (txt_CreatedAt != null) txt_CreatedAt.ReadOnly = true;
            if (txt_UpdatedBy != null) txt_UpdatedBy.ReadOnly = true;
            if (txt_UpdatedAt != null) txt_UpdatedAt.ReadOnly = true;

            if (dgv_Details != null)
            {
                if (_originalGridColor == Color.Empty)
                    _originalGridColor = dgv_Details.DefaultCellStyle.BackColor;

                dgv_Details.Enabled = true;
                dgv_Details.ReadOnly = isReadOnly;
                dgv_Details.AllowUserToAddRows = false;
                dgv_Details.AllowUserToDeleteRows = false;
                dgv_Details.DefaultCellStyle.BackColor = isReadOnly ? SystemColors.Control : _originalGridColor;

                foreach (DataGridViewColumn col in dgv_Details.Columns)
                    col.ReadOnly = true;

                if (!isReadOnly)
                {
                    if (dgv_Details.Columns.Contains("Col_Actual_Price")) dgv_Details.Columns["Col_Actual_Price"].ReadOnly = false;
                    if (dgv_Details.Columns.Contains("Col_Actual_Total")) dgv_Details.Columns["Col_Actual_Total"].ReadOnly = false;
                    if (dgv_Details.Columns.Contains("Col_Discount_Value")) dgv_Details.Columns["Col_Discount_Value"].ReadOnly = false;
                    if (dgv_Details.Columns.Contains("Col_Agency_Discount")) dgv_Details.Columns["Col_Agency_Discount"].ReadOnly = false;
                    if (dgv_Details.Columns.Contains("Col_Zakat_Amount")) dgv_Details.Columns["Col_Zakat_Amount"].ReadOnly = false;
                    if (dgv_Details.Columns.Contains("Col_Net_Amount")) dgv_Details.Columns["Col_Net_Amount"].ReadOnly = false;
                    if (dgv_Details.Columns.Contains("Col_Notes")) dgv_Details.Columns["Col_Notes"].ReadOnly = false;
                }

                ApplyShipmentRowVisualState(dgv_Details);
            }

            ApplyEvaluationToolbarPolicy();
        }

        private static EvaluationRowMeta GetRowMeta(DataGridViewRow row)
        {
            return row?.Tag as EvaluationRowMeta ?? new EvaluationRowMeta();
        }

        private void Dgv_Details_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex < 0 || dgv_Details == null) return;

            if (CurrentMode != FormMode.Edit)
            {
                e.Cancel = true;
                return;
            }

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

        private void Dgv_Details_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgv_Details?.CurrentCell == null || !(e.Control is TextBox tb))
                return;

            tb.KeyPress -= GridNumericCell_KeyPress;

            string colName = dgv_Details.Columns[dgv_Details.CurrentCell.ColumnIndex].Name;
            if (colName == "Col_Actual_Price" ||
                colName == "Col_Actual_Total" ||
                colName == "Col_Discount_Value" ||
                colName == "Col_Agency_Discount" ||
                colName == "Col_Zakat_Amount" ||
                colName == "Col_Net_Amount")
            {
                tb.KeyPress += GridNumericCell_KeyPress;
            }
        }

        private void GridNumericCell_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;

            if (sender is TextBox tb && e.KeyChar == '.' && tb.Text.IndexOf('.') > -1)
                e.Handled = true;
        }

        private void Dgv_Details_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            MessageBox.Show("يرجى إدخال قيمة رقمية صحيحة.", "تنبيه إدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                decimal actualTotal = grid.Columns.Contains("Col_Actual_Total")
                    ? ParseDecimal(row.Cells["Col_Actual_Total"].Value?.ToString())
                    : 0m;
                decimal netAmount = grid.Columns.Contains("Col_Net_Amount")
                    ? ParseDecimal(row.Cells["Col_Net_Amount"].Value?.ToString())
                    : 0m;
                decimal estimatedPrice = grid.Columns.Contains("Col_Estimated_Price")
                    ? ParseDecimal(row.Cells["Col_Estimated_Price"].Value?.ToString())
                    : 0m;

                if (isInvoiced)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(220, 247, 229);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(20, 83, 45);
                }
                else if (actualPrice > 0m || actualTotal > 0m || netAmount > 0m)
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

        #endregion

        #region جلب الحمولة والحسابات اللحظية (دعم السعر واللفة بالإجمالي واللفة بالصافي)

        private void ResetToViewMode()
        {
            _loadedShipmentId = 0;
            _currentRowVersion = null;
            _computedStatusCode = "ESTIMATED";
            _originalAuditSummary = string.Empty;
            _lastSavedAuditSummary = string.Empty;

            ClearFormFields(this);
            if (dgv_Details != null) dgv_Details.Rows.Clear();
            if (Total_Actual_Value != null) Total_Actual_Value.Text = "0.00";
            ChangeFormMode(FormMode.View);
        }

        protected override string NavigationOrderColumn => "Shipment_ID";
        protected override string NavigationWhereClause => "ISNULL(Is_Deleted, 0) = 0";
        protected override string CurrentNavigationRecordId => _loadedShipmentId > 0 ? _loadedShipmentId.ToString() : string.Empty;

        protected override async Task<bool> LoadRecordByIdAsync(object recordId)
        {
            if (recordId == null || !int.TryParse(recordId.ToString(), out int id) || id <= 0)
                return false;
            await LoadShipmentDataAsync(id);
            return true;
        }

        private async Task LoadShipmentDataAsync(int shipmentId)
        {
            if (shipmentId <= 0) return;

            _isBusy = true;
            try
            {
                _agencyDefaults = await _evalRepo.GetAgencyDeductionDefaultsAsync();

                ShipmentEvaluationHeaderSnapshot snapshot = await _evalRepo.GetShipmentHeaderSnapshotAsync(shipmentId);
                if (snapshot == null || snapshot.Header == null)
                {
                    MessageBox.Show(
                        "هذه الحمولة لم تعد موجودة في قاعدة البيانات (ربما تم حذفها من شاشة أخرى).\nسيتم إرجاع الشاشة لوضع العرض.",
                        "سجل غير موجود",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    ResetToViewMode();
                    return;
                }

                var header = snapshot.Header;
                _loadedShipmentId = header.Shipment_ID;
                _currentRowVersion = snapshot.RowVersion;
                _computedStatusCode = string.IsNullOrWhiteSpace(header.Status_Code) ? "ESTIMATED" : header.Status_Code;

                if (txt_Shipment_ID != null) txt_Shipment_ID.Text = header.Shipment_ID.ToString();
                if (txt_Shipment_Code != null) txt_Shipment_Code.Text = header.Shipment_Code;
                if (dtp_Receipt_Date != null) dtp_Receipt_Date.DateValue = header.Shipment_Date;
                if (txt_Driver_Name != null) txt_Driver_Name.Text = header.Driver_Name;
                if (txt_Vehicle_Number != null) txt_Vehicle_Number.Text = header.Vehicle_Number;
                if (txt_Driver_Phone != null) txt_Driver_Phone.Text = header.Driver_Phone;
                if (txt_Notes != null) txt_Notes.Text = header.Notes;
                if (Total_Actual_Value != null) Total_Actual_Value.Text = header.Total_Actual_Value.ToString("N2");

                if (txt_CreatedBy != null) txt_CreatedBy.Text = FormatUserInfo(snapshot.CreatedBy, snapshot.CreatedByName);
                if (txt_CreatedAt != null) txt_CreatedAt.Text = snapshot.CreatedAt.HasValue ? snapshot.CreatedAt.Value.ToString("yyyy/MM/dd  hh:mm tt") : string.Empty;
                if (txt_UpdatedBy != null) txt_UpdatedBy.Text = FormatUserInfo(snapshot.UpdatedBy, snapshot.UpdatedByName);
                if (txt_UpdatedAt != null) txt_UpdatedAt.Text = snapshot.UpdatedAt.HasValue ? snapshot.UpdatedAt.Value.ToString("yyyy/MM/dd  hh:mm tt") : string.Empty;

                List<ShipmentEvaluationDetailDto> details = await _evalRepo.GetShipmentEvaluationDetailsDtoAsync(shipmentId);

                _isHandlingGridCalculation = true;
                try
                {
                    if (Status_Code != null && Status_Code.DataSource != null && !string.IsNullOrWhiteSpace(header.Status_Code))
                        Status_Code.SelectedValue = header.Status_Code;

                    if (dgv_Details != null)
                    {
                        dgv_Details.Rows.Clear();

                        int serial = 1;
                        foreach (var item in details)
                        {
                            int rowIndex = dgv_Details.Rows.Add();
                            var gridRow = dgv_Details.Rows[rowIndex];

                            decimal grossTotal = item.Actual_Total > 0m
                                ? item.Actual_Total
                                : (item.Net_Amount > 0m
                                    ? Math.Round(item.Net_Amount + item.Agency_Discount_Amount + item.Zakat_Amount, 2, MidpointRounding.AwayFromZero)
                                    : Math.Round(Math.Max(0m, item.Quantity - item.Discount_Numeric) * item.Actual_Price, 2, MidpointRounding.AwayFromZero));

                            gridRow.Tag = new EvaluationRowMeta
                            {
                                DetailId = item.Detail_ID,
                                IsInvoiced = item.Is_Invoiced_To_Farmer,
                                GrossTotal = grossTotal
                            };

                            if (dgv_Details.Columns.Contains("Col_Serial")) gridRow.Cells["Col_Serial"].Value = serial++;
                            if (dgv_Details.Columns.Contains("Col_Farmer_ID")) gridRow.Cells["Col_Farmer_ID"].Value = item.Farmer_ID;
                            if (dgv_Details.Columns.Contains("Col_Farmer_Name")) gridRow.Cells["Col_Farmer_Name"].Value = item.Farmer_Name;
                            if (dgv_Details.Columns.Contains("Col_Item_ID")) gridRow.Cells["Col_Item_ID"].Value = item.Item_ID > 0 ? item.Item_ID.ToString() : string.Empty;
                            if (dgv_Details.Columns.Contains("Col_Item_Name")) gridRow.Cells["Col_Item_Name"].Value = item.Item_Name;
                            if (dgv_Details.Columns.Contains("Col_Unit_ID")) gridRow.Cells["Col_Unit_ID"].Value = item.Unit_ID > 0 ? item.Unit_ID.ToString() : string.Empty;
                            if (dgv_Details.Columns.Contains("Col_Unit_Name")) gridRow.Cells["Col_Unit_Name"].Value = item.Unit_Name;
                            if (dgv_Details.Columns.Contains("Col_Quantity")) gridRow.Cells["Col_Quantity"].Value = item.Quantity;
                            if (dgv_Details.Columns.Contains("Col_Estimated_Price")) gridRow.Cells["Col_Estimated_Price"].Value = item.Estimated_Price;
                            if (dgv_Details.Columns.Contains("Col_Actual_Price")) gridRow.Cells["Col_Actual_Price"].Value = item.Actual_Price;
                            if (dgv_Details.Columns.Contains("Col_Actual_Total")) gridRow.Cells["Col_Actual_Total"].Value = grossTotal;
                            if (dgv_Details.Columns.Contains("Col_Discount_Value")) gridRow.Cells["Col_Discount_Value"].Value = item.Discount_Numeric;
                            if (dgv_Details.Columns.Contains("Col_Agency_Discount")) gridRow.Cells["Col_Agency_Discount"].Value = item.Agency_Discount_Amount;
                            if (dgv_Details.Columns.Contains("Col_Zakat_Amount")) gridRow.Cells["Col_Zakat_Amount"].Value = item.Zakat_Amount;
                            if (dgv_Details.Columns.Contains("Col_Net_Amount")) gridRow.Cells["Col_Net_Amount"].Value = item.Net_Amount;
                            if (dgv_Details.Columns.Contains("Col_Notes")) gridRow.Cells["Col_Notes"].Value = item.Notes;
                        }
                    }
                }
                finally
                {
                    _isHandlingGridCalculation = false;
                }

                CalculateGridTotals();

                _originalAuditSummary = ShipmentEvaluationRepository.BuildEvaluationAuditSummary(
                    header.Shipment_Code,
                    _computedStatusCode,
                    ParseDecimal(Total_Actual_Value?.Text),
                    header.Notes,
                    details);
                _lastSavedAuditSummary = string.Empty;

                ChangeFormMode(FormMode.RecordSelected);
            }
            catch (Exception ex)
            {
                _isHandlingGridCalculation = false;
                GlobalExceptionHandler.LogError(ex, "ShipmentEvaluationForm.LoadShipmentDataAsync");
                MessageBox.Show($"حدث خطأ أثناء تحميل بيانات التقييم: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBusy = false;
            }
        }

        private void dgv_Details_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_isHandlingGridCalculation || e.RowIndex < 0 || dgv_Details == null)
                return;

            if (CurrentMode != FormMode.Edit)
                return;

            string colName = dgv_Details.Columns[e.ColumnIndex].Name;
            var row = dgv_Details.Rows[e.RowIndex];
            var meta = GetRowMeta(row);
            row.Tag = meta;

            bool hasGrossCol = dgv_Details.Columns.Contains("Col_Actual_Total");
            bool isQtyOrDiscChanged = colName == "Col_Quantity" || colName == "Col_Discount_Value";
            bool isPriceChanged = colName == "Col_Actual_Price";
            bool isGrossChanged = hasGrossCol && colName == "Col_Actual_Total";
            bool isNetChanged = colName == "Col_Net_Amount";
            bool isManualDeductionChanged = colName == "Col_Agency_Discount" || colName == "Col_Zakat_Amount";

            if (!isQtyOrDiscChanged && !isPriceChanged && !isGrossChanged && !isNetChanged && !isManualDeductionChanged)
                return;

            decimal rawQty = dgv_Details.Columns.Contains("Col_Quantity") ? ParseDecimal(row.Cells["Col_Quantity"].Value?.ToString()) : 0m;
            decimal countDisc = dgv_Details.Columns.Contains("Col_Discount_Value") ? ParseDecimal(row.Cells["Col_Discount_Value"].Value?.ToString()) : 0m;
            decimal actPrice = dgv_Details.Columns.Contains("Col_Actual_Price") ? ParseDecimal(row.Cells["Col_Actual_Price"].Value?.ToString()) : 0m;
            decimal grossVal = hasGrossCol ? ParseDecimal(row.Cells["Col_Actual_Total"].Value?.ToString()) : meta.GrossTotal;
            decimal agencyDisc = dgv_Details.Columns.Contains("Col_Agency_Discount") ? ParseDecimal(row.Cells["Col_Agency_Discount"].Value?.ToString()) : 0m;
            decimal zakatAmt = dgv_Details.Columns.Contains("Col_Zakat_Amount") ? ParseDecimal(row.Cells["Col_Zakat_Amount"].Value?.ToString()) : 0m;
            decimal netAmt = dgv_Details.Columns.Contains("Col_Net_Amount") ? ParseDecimal(row.Cells["Col_Net_Amount"].Value?.ToString()) : 0m;

            string pendingAlertMessage = null;
            string pendingAlertTitle = null;
            MessageBoxIcon pendingAlertIcon = MessageBoxIcon.Information;

            _isHandlingGridCalculation = true;
            try
            {
                if (isQtyOrDiscChanged)
                {
                    MarketerLinePricingEngine.CalculateNetQuantity(rawQty, countDisc, out decimal cleanDisc);
                    if (colName == "Col_Discount_Value" && dgv_Details.Columns.Contains("Col_Discount_Value"))
                        row.Cells["Col_Discount_Value"].Value = cleanDisc;

                    // إذا كان السطر مُسعّراً مسبقاً -> تصفير حقول السعر والإجمالي والخصومات والصافي وتنبيه المستخدم
                    if (actPrice > 0m || grossVal > 0m || netAmt > 0m || meta.GrossTotal > 0m)
                    {
                        meta.GrossTotal = 0m;
                        if (dgv_Details.Columns.Contains("Col_Actual_Price")) row.Cells["Col_Actual_Price"].Value = 0m;
                        if (hasGrossCol) row.Cells["Col_Actual_Total"].Value = 0m;
                        if (dgv_Details.Columns.Contains("Col_Agency_Discount")) row.Cells["Col_Agency_Discount"].Value = 0m;
                        if (dgv_Details.Columns.Contains("Col_Zakat_Amount")) row.Cells["Col_Zakat_Amount"].Value = 0m;
                        if (dgv_Details.Columns.Contains("Col_Net_Amount")) row.Cells["Col_Net_Amount"].Value = 0m;

                        pendingAlertTitle = "إعادة تسعير السطر";
                        pendingAlertMessage = "تم تعديل الكمية أو خصم العدد لسطر مُسعّر مسبقاً.\nتم تصفير حقول السعر والإجمالي والخصومات والصافي؛ يرجى إعادة التسعير.";
                        pendingAlertIcon = MessageBoxIcon.Information;
                    }
                }
                else if (isPriceChanged)
                {
                    var res = MarketerLinePricingEngine.CalculateFromUnitPrice(rawQty, countDisc, actPrice, _agencyDefaults);
                    ApplyPricingResultToRow(row, meta, res, hasGrossCol);
                }
                else if (isGrossChanged)
                {
                    var res = MarketerLinePricingEngine.CalculateFromGrossTotal(rawQty, countDisc, grossVal, _agencyDefaults);
                    ApplyPricingResultToRow(row, meta, res, hasGrossCol);

                    if (res.NetQuantity <= 0m && grossVal > 0m)
                    {
                        pendingAlertTitle = "تنبيه تسعير";
                        pendingAlertMessage = "الكمية الصافية تساوي صفراً؛ لا يمكن احتساب السعر من الإجمالي.";
                        pendingAlertIcon = MessageBoxIcon.Warning;
                    }
                }
                else if (isNetChanged)
                {
                    bool reverseDefaults = (actPrice <= 0m && agencyDisc == 0m && zakatAmt == 0m);
                    var res = MarketerLinePricingEngine.CalculateFromNetAmount(
                        rawQty, countDisc, netAmt, agencyDisc, zakatAmt, reverseDefaults, _agencyDefaults);
                    ApplyPricingResultToRow(row, meta, res, hasGrossCol);

                    if (res.NetQuantity <= 0m && netAmt > 0m)
                    {
                        pendingAlertTitle = "تنبيه تسعير";
                        pendingAlertMessage = "الكمية الصافية تساوي صفراً؛ لا يمكن احتساب السعر من الصافي.";
                        pendingAlertIcon = MessageBoxIcon.Warning;
                    }
                }
                else if (isManualDeductionChanged)
                {
                    decimal effectiveGross = grossVal > 0m ? grossVal : meta.GrossTotal;
                    var res = MarketerLinePricingEngine.RecalculateNetWithManualDeductions(
                        rawQty, countDisc, actPrice, effectiveGross, agencyDisc, zakatAmt);
                    ApplyPricingResultToRow(row, meta, res, hasGrossCol);
                }
            }
            finally
            {
                _isHandlingGridCalculation = false;
            }

            ApplyShipmentRowVisualState(dgv_Details);
            CalculateGridTotals();

            if (!string.IsNullOrEmpty(pendingAlertMessage))
            {
                MessageBox.Show(pendingAlertMessage, pendingAlertTitle, MessageBoxButtons.OK, pendingAlertIcon);
            }
        }

        private void ApplyPricingResultToRow(DataGridViewRow row, EvaluationRowMeta meta, LinePricingResult res, bool hasGrossCol)
        {
            meta.GrossTotal = res.GrossTotal;
            if (dgv_Details.Columns.Contains("Col_Actual_Price")) row.Cells["Col_Actual_Price"].Value = res.UnitPrice;
            if (hasGrossCol) row.Cells["Col_Actual_Total"].Value = res.GrossTotal;
            if (dgv_Details.Columns.Contains("Col_Agency_Discount")) row.Cells["Col_Agency_Discount"].Value = res.AgencyDiscount;
            if (dgv_Details.Columns.Contains("Col_Zakat_Amount")) row.Cells["Col_Zakat_Amount"].Value = res.ZakatAmount;
            if (dgv_Details.Columns.Contains("Col_Net_Amount")) row.Cells["Col_Net_Amount"].Value = res.NetAmount;
        }

        private void Dgv_Details_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            CalculateGridTotals();
        }

        private void CalculateGridTotals()
        {
            if (_isHandlingGridCalculation || dgv_Details == null) return;

            decimal total = 0m;
            foreach (DataGridViewRow row in dgv_Details.Rows)
            {
                if (row.IsNewRow) continue;
                if (dgv_Details.Columns.Contains("Col_Net_Amount"))
                    total += ParseDecimal(row.Cells["Col_Net_Amount"].Value?.ToString());
            }

            if (Total_Actual_Value != null)
                Total_Actual_Value.Text = total.ToString("N2");
        }

        private List<ShipmentEvaluationDetailDto> GetEvaluationDetailsListFromGrid()
        {
            var details = new List<ShipmentEvaluationDetailDto>();
            if (dgv_Details == null) return details;

            bool hasGrossCol = dgv_Details.Columns.Contains("Col_Actual_Total");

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

                decimal qty = dgv_Details.Columns.Contains("Col_Quantity") ? ParseDecimal(row.Cells["Col_Quantity"].Value?.ToString()) : 0m;
                decimal disc = dgv_Details.Columns.Contains("Col_Discount_Value") ? ParseDecimal(row.Cells["Col_Discount_Value"].Value?.ToString()) : 0m;
                decimal actPrice = dgv_Details.Columns.Contains("Col_Actual_Price") ? ParseDecimal(row.Cells["Col_Actual_Price"].Value?.ToString()) : 0m;
                decimal agency = dgv_Details.Columns.Contains("Col_Agency_Discount") ? ParseDecimal(row.Cells["Col_Agency_Discount"].Value?.ToString()) : 0m;
                decimal zakat = dgv_Details.Columns.Contains("Col_Zakat_Amount") ? ParseDecimal(row.Cells["Col_Zakat_Amount"].Value?.ToString()) : 0m;
                decimal net = dgv_Details.Columns.Contains("Col_Net_Amount") ? ParseDecimal(row.Cells["Col_Net_Amount"].Value?.ToString()) : 0m;
                decimal gross = hasGrossCol
                    ? ParseDecimal(row.Cells["Col_Actual_Total"].Value?.ToString())
                    : meta.GrossTotal;

                if (gross <= 0m && (net > 0m || agency > 0m || zakat > 0m))
                    gross = Math.Round(net + agency + zakat, 2, MidpointRounding.AwayFromZero);

                details.Add(new ShipmentEvaluationDetailDto
                {
                    Detail_ID = meta.DetailId,
                    Shipment_ID = _loadedShipmentId,
                    Farmer_ID = farmerId,
                    Item_ID = itemId,
                    Quantity = qty,
                    Actual_Price = actPrice,
                    Actual_Total = gross,
                    Discount_Numeric = disc,
                    Agency_Discount_Amount = agency,
                    Zakat_Amount = zakat,
                    Net_Amount = net,
                    Is_Invoiced_To_Farmer = meta.IsInvoiced,
                    Notes = dgv_Details.Columns.Contains("Col_Notes") ? (row.Cells["Col_Notes"].Value?.ToString() ?? string.Empty) : string.Empty
                });
            }
            return details;
        }

        #endregion

        #region العمليات السيادية والقفل النشط والتدقيق المركزي والطباعة

        protected override string GetCurrentRecordIdForLock()
        {
            return _loadedShipmentId > 0 ? _loadedShipmentId.ToString() : string.Empty;
        }

        protected override string GetCurrentRecordIdForAudit()
        {
            return _loadedShipmentId > 0 ? _loadedShipmentId.ToString() : string.Empty;
        }

        protected override string BuildAuditOldValues()
        {
            return !string.IsNullOrWhiteSpace(_originalAuditSummary)
                ? _originalAuditSummary
                : base.BuildAuditOldValues();
        }

        protected override string BuildAuditNewValues()
        {
            return !string.IsNullOrWhiteSpace(_lastSavedAuditSummary)
                ? _lastSavedAuditSummary
                : base.BuildAuditNewValues();
        }

        protected override string GetAuditActionNotes(string actionType)
        {
            if (actionType == "UPDATE") return "اعتماد/تعديل التقييم الفعلي للحمولة";
            return base.GetAuditActionNotes(actionType);
        }

        public override void OnNew()
        {
            MessageBox.Show(
                "لا يمكن إنشاء حمولة جديدة من شاشة التقييم.\nيرجى استخدام زر البحث (F9 / العدسة) لاستدعاء حمولة محفوظة لتقييمها.",
                "تنبيه نظام الرواد",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        protected override void OnAddFrom()
        {
            MessageBox.Show("لا يمكن نسخ حمولة من شاشة التقييم الفعلي.", "تنبيه نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public override void OnDelete()
        {
            MessageBox.Show("لا يمكن حذف الحمولة من شاشة التقييم الفعلي.", "حظر رقابي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }

        public override async void OnEdit()
        {
            if (_isBusy) return;

            try
            {
                if (_loadedShipmentId <= 0)
                {
                    MessageBox.Show("يرجى استدعاء الحمولة المراد تقييمها عبر البحث أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!await TryAcquireEditLockAsync())
                    return;

                var state = await _evalRepo.GetShipmentConcurrencyStateAsync(_loadedShipmentId);
                if (!state.Exists)
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show(
                        "لا يمكن التعديل: تم حذف هذه الحمولة مسبقاً من شاشة أخرى.\nسيتم إرجاع الشاشة لوضع العرض.",
                        "حمولة محذوفة",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    ResetToViewMode();
                    return;
                }

                if (string.Equals(state.StatusCode, "CANCELLED", StringComparison.OrdinalIgnoreCase))
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show("لا يمكن تقييم حمولة ملغاة.", "حظر رقابي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                if (state.TotalRows > 0 && state.InvoicedRows >= state.TotalRows)
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show(
                        "كافة سطور هذه الحمولة تم إنزالها في فواتير شراء مزارعين ومقفلة بالكامل؛ لا يمكن تعديل تقييمها.",
                        "حمولة مفوترة بالكامل",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    if (!ShipmentEvaluationRepository.AreRowVersionsEqual(_currentRowVersion, state.RowVersion))
                        await LoadShipmentDataAsync(_loadedShipmentId);
                    return;
                }

                if (!ShipmentEvaluationRepository.AreRowVersionsEqual(_currentRowVersion, state.RowVersion))
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show(
                        "تنبيه تزامن: تم تعديل هذه الحمولة أو فوترة بعض سطورها من قِبل مستخدم آخر أثناء استعراضك لها.\nتم تحديث الشاشة بأحدث بيانات؛ يرجى مراجعتها ثم النقر على «تعديل» مجدداً.",
                        "تحديث البيانات",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    await LoadShipmentDataAsync(_loadedShipmentId);
                    return;
                }

                ChangeFormMode(FormMode.Edit);
                dgv_Details?.Focus();
            }
            catch (Exception ex)
            {
                await ReleaseActiveLockAsync();
                GlobalExceptionHandler.LogError(ex, "ShipmentEvaluationForm.OnEdit");
                MessageBox.Show($"خطأ أثناء فتح التقييم للتعديل: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public override async void OnCancel()
        {
            try
            {
                if (MessageBox.Show(
                    "هل أنت متأكد من إلغاء كافة التغييرات الحالية والتراجع؟",
                    "تأكيد التراجع",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;
                }

                await ReleaseActiveLockAsync();

                if (_loadedShipmentId > 0)
                    await LoadShipmentDataAsync(_loadedShipmentId);
                else
                    ResetToViewMode();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentEvaluationForm.OnCancel");
                MessageBox.Show($"حدث خطأ أثناء التراجع: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override bool ValidateFields(Control parent)
        {
            this.Validate();
            dgv_Details?.EndEdit();

            if (_loadedShipmentId <= 0)
            {
                MessageBox.Show("يرجى اختيار حمولة صالحة قبل الحفظ.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dgv_Details == null || dgv_Details.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد تفاصيل للحمولة لتقييمها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            bool hasGrossCol = dgv_Details.Columns.Contains("Col_Actual_Total");

            for (int i = 0; i < dgv_Details.Rows.Count; i++)
            {
                var row = dgv_Details.Rows[i];
                if (row.IsNewRow || GetRowMeta(row).IsInvoiced) continue;

                int rowNum = i + 1;
                var meta = GetRowMeta(row);
                decimal qty = ParseDecimal(row.Cells["Col_Quantity"].Value?.ToString());
                decimal countDisc = ParseDecimal(row.Cells["Col_Discount_Value"].Value?.ToString());
                decimal actPrice = ParseDecimal(row.Cells["Col_Actual_Price"].Value?.ToString());
                decimal agencyDisc = ParseDecimal(row.Cells["Col_Agency_Discount"].Value?.ToString());
                decimal zakatAmt = ParseDecimal(row.Cells["Col_Zakat_Amount"].Value?.ToString());
                decimal netAmt = ParseDecimal(row.Cells["Col_Net_Amount"].Value?.ToString());
                decimal actualTotal = hasGrossCol
                    ? ParseDecimal(row.Cells["Col_Actual_Total"].Value?.ToString())
                    : meta.GrossTotal;

                if (actPrice < 0m || actualTotal < 0m || netAmt < 0m)
                    return FailGridValidation(dgv_Details, i, "Col_Actual_Price", $"السطر ({rowNum}): السعر أو الإجمالي أو الصافي لا يمكن أن يكون سالباً.", "تحقق من السطر");

                if (countDisc < 0m || countDisc > qty)
                    return FailGridValidation(dgv_Details, i, "Col_Discount_Value", $"السطر ({rowNum}): خصم العدد ({countDisc:N2}) يجب أن يكون بين 0 والكمية ({qty:N2}).", "تحقق من السطر");

                if (agencyDisc < 0m || zakatAmt < 0m)
                    return FailGridValidation(dgv_Details, i, agencyDisc < 0m ? "Col_Agency_Discount" : "Col_Zakat_Amount", $"السطر ({rowNum}): لا يمكن إدخال قيم سالبة للوكالة أو الزكاة.", "تحقق من السطر");

                decimal netQty = Math.Round(qty - countDisc, 2, MidpointRounding.AwayFromZero);
                decimal effectiveGross = actualTotal > 0m
                    ? actualTotal
                    : Math.Round(netQty * actPrice, 2, MidpointRounding.AwayFromZero);

                if (netQty <= 0m && (actualTotal > 0m || netAmt > 0m))
                    return FailGridValidation(dgv_Details, i, "Col_Discount_Value", $"السطر ({rowNum}): لا يمكن إدخال إجمالي أو صافي عندما تكون الكمية الصافية صفراً.", "تحقق من السطر");

                if (effectiveGross == 0m && (agencyDisc > 0m || zakatAmt > 0m))
                    return FailGridValidation(dgv_Details, i, "Col_Actual_Price", $"السطر ({rowNum}): لا يمكن إدخال خصم وكالة أو زكاة دون إدخال السعر الفعلي أو الإجمالي.", "تحقق من السطر");

                if (effectiveGross > 0m && (agencyDisc + zakatAmt) > effectiveGross)
                    return FailGridValidation(dgv_Details, i, "Col_Agency_Discount", $"السطر ({rowNum}): مجموع الوكالة والزكاة ({(agencyDisc + zakatAmt):N2}) يتجاوز إجمالي السطر ({effectiveGross:N2}).", "تحقق من السطر");
            }

            return true;
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction trans)
        {
            this.Validate();
            dgv_Details?.EndEdit();

            try
            {
                var detailsList = GetEvaluationDetailsListFromGrid();
                if (detailsList.Count == 0)
                {
                    MessageBox.Show("لا توجد تفاصيل للحمولة لتقييمها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                var result = await _evalRepo.SaveEvaluationTransactionAsync(
                    _loadedShipmentId,
                    txt_Notes?.Text?.Trim() ?? string.Empty,
                    _currentRowVersion,
                    GetEffectiveUserId(),
                    detailsList,
                    trans);

                _computedStatusCode = result.StatusCode;

                if (Total_Actual_Value != null)
                    Total_Actual_Value.Text = result.TotalActualValue.ToString("N2");

                if (Status_Code != null && Status_Code.DataSource != null)
                    Status_Code.SelectedValue = _computedStatusCode;

                _lastSavedAuditSummary = ShipmentEvaluationRepository.BuildEvaluationAuditSummary(
                    txt_Shipment_Code?.Text?.Trim() ?? string.Empty,
                    _computedStatusCode,
                    result.TotalActualValue,
                    txt_Notes?.Text?.Trim() ?? string.Empty,
                    detailsList);

                if (_computedStatusCode == "UNDER_EVALUATION")
                {
                    MessageBox.Show(
                        "تنبيه: يوجد أسطر لم يتم إدخال التقييم الفعلي لها.\nتم حفظ المستند بحالة (تحت التقييم) حتى يتم استكمال تقييم كافة الأسطر.",
                        "تقييم جزئي",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                return true;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "حماية التقييم الفعلي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"حدث خطأ أثناء حفظ التقييم الفعلي: {ex.Message}");
            }
        }

        protected override async void RefreshData()
        {
            try
            {
                await ReleaseActiveLockAsync();
                if (_loadedShipmentId > 0)
                    await LoadShipmentDataAsync(_loadedShipmentId);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentEvaluationForm.RefreshData");
            }
        }

        public override async void OnSearch()
        {
            if (_isBusy) return;

            try
            {
                string query = _evalRepo.GetShipmentsForEvaluationSearchQuery();

                using (var search = new UniversalSearchForm("بحث عن حمولات للتقييم الفعلي (F9)", query))
                {
                    if (search.ShowDialog(this) == DialogResult.OK &&
                        int.TryParse(search.المعرف_المختار, out int selectedId))
                    {
                        await LoadShipmentDataAsync(selectedId);
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentEvaluationForm.OnSearch");
                MessageBox.Show($"خطأ أثناء البحث عن الحمولات: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override async void OnPrint()
        {
            if (_isBusy) return;

            if (CurrentMode == FormMode.Edit || CurrentMode == FormMode.New)
            {
                MessageBox.Show("يرجى حفظ التعديلات أو التراجع عنها أولاً قبل طباعة كشف التقييم.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_loadedShipmentId <= 0)
            {
                MessageBox.Show("يرجى استدعاء حمولة محفوظة أولاً لطباعة كشفها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isBusy = true;
            this.UseWaitCursor = true;
            try
            {
                List<ShipmentEvaluationReportDto> reportData = await _evalRepo.GetShipmentEvaluationReportDataAsync(_loadedShipmentId);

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
                    "RPT08_ShipmentEvaluationContent.rdlc",
                    "Rpt_ShipmentEvaluation",
                    reportData,
                    officialTitle,
                    extraParams);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentEvaluationForm.OnPrint");
                MessageBox.Show($"حدث خطأ أثناء فتح تقرير التقييم: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.UseWaitCursor = false;
                _isBusy = false;
            }
        }

        // توافق مع عقود BaseMasterDetailForm (التنفيذ الفعلي موحّد داخل ExecuteSaveToDatabaseAsync)
        protected override Task<int> SaveHeaderAsync(SqlTransaction trans) => Task.FromResult(_loadedShipmentId);
        protected override Task<bool> SaveDetailsAsync(int headerId, SqlTransaction trans) => Task.FromResult(true);

        private static decimal ParseDecimal(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0m;
            return decimal.TryParse(text.Trim(), out decimal val) ? val : 0m;
        }

        #endregion
    }
}