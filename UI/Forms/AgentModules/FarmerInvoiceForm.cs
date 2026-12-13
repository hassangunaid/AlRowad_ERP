using AlRowad_ERP.Core;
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
    public partial class FarmerInvoiceForm : BaseMasterDetailForm
    {
        private readonly FarmerInvoiceRepository _invoiceRepo;
        private readonly ShipmentReceiptRepository _shipmentRepo;
        private readonly ShipmentEvaluationRepository _evalRepo;
        private AgencyDeductionDefaultsDto _agencyDefaults = new AgencyDeductionDefaultsDto();
        private bool _isCalculatingTotals = false;
        private Color _originalGridColor = Color.Empty;
        private bool _isCurrentInvoicePosted = false;
        private bool _isSearchingInvoice = false;

        private sealed class InvoiceLineMeta
        {
            public int? SourceShipmentDetailId { get; set; }
            public bool IsImportedFromEvaluation { get; set; }
            public int DetailId { get; set; }
            public int ItemId { get; set; }
            public int UnitId { get; set; }
        }

        public FarmerInvoiceForm()
        {
            InitializeComponent();
            PrimaryIdFieldName = "txt_Invoice_ID";
            MainTableName = "Farmer_Invoices_Header";
            _invoiceRepo = new FarmerInvoiceRepository();
            _shipmentRepo = new ShipmentReceiptRepository();
            _evalRepo = new ShipmentEvaluationRepository();
            this.MainDetailsGrid = this.dgv_InvoiceDetails;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try
            {
                _agencyDefaults = await _evalRepo.GetAgencyDeductionDefaultsAsync();

                if (dgv_InvoiceDetails != null)
                {
                    dgv_InvoiceDetails.AutoGenerateColumns = false;

                    dgv_InvoiceDetails.CellValueChanged -= Dgv_InvoiceDetails_CellValueChanged;
                    dgv_InvoiceDetails.CellValueChanged += Dgv_InvoiceDetails_CellValueChanged;

                    dgv_InvoiceDetails.RowsRemoved -= Dgv_Details_RowsRemoved;
                    dgv_InvoiceDetails.RowsRemoved += Dgv_Details_RowsRemoved;

                    dgv_InvoiceDetails.DataError -= Dgv_InvoiceDetails_DataError;
                    dgv_InvoiceDetails.DataError += Dgv_InvoiceDetails_DataError;

                    string[] numericCols =
                    {
                        "Col_Quantity",
                        "Col_Discount_Value",
                        "Col_Actual_Price",
                        "Col_Agency_Discount",
                        "Col_Zakat_Amount",
                        "Col_Net_Amount"
                    };

                    foreach (string colName in numericCols)
                    {
                        if (dgv_InvoiceDetails.Columns.Contains(colName))
                        {
                            dgv_InvoiceDetails.Columns[colName].DefaultCellStyle.Format = "N2";
                            dgv_InvoiceDetails.Columns[colName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            dgv_InvoiceDetails.Columns[colName].ValueType = typeof(decimal);
                        }
                    }
                }

                if (txt_Farmer_ID != null)
                {
                    txt_Farmer_ID.ReadOnly = false;
                    txt_Farmer_ID.DoubleClick -= txt_Farmer_Name_DoubleClick;
                    txt_Farmer_ID.DoubleClick += txt_Farmer_Name_DoubleClick;

                    txt_Farmer_ID.Leave -= Txt_Farmer_ID_Leave;
                    txt_Farmer_ID.Leave += Txt_Farmer_ID_Leave;

                    txt_Farmer_ID.KeyDown -= Txt_Farmer_ID_KeyDown;
                    txt_Farmer_ID.KeyDown += Txt_Farmer_ID_KeyDown;
                }

                if (txt_Farmer_Name != null)
                {
                    txt_Farmer_Name.ReadOnly = true;
                    txt_Farmer_Name.DoubleClick -= txt_Farmer_Name_DoubleClick;
                    txt_Farmer_Name.DoubleClick += txt_Farmer_Name_DoubleClick;
                }

                if (txt_Import_Shipment != null)
                {
                    txt_Import_Shipment.ReadOnly = true;
                    txt_Import_Shipment.DoubleClick -= txt_Import_Shipment_DoubleClick;
                    txt_Import_Shipment.DoubleClick += txt_Import_Shipment_DoubleClick;
                }

                if (txt_Office_Discount != null)
                {
                    txt_Office_Discount.TextChanged -= HeaderDeductionBox_TextChanged;
                    txt_Office_Discount.TextChanged += HeaderDeductionBox_TextChanged;
                }

                if (txt_Other_Discount != null)
                {
                    txt_Other_Discount.TextChanged -= HeaderDeductionBox_TextChanged;
                    txt_Other_Discount.TextChanged += HeaderDeductionBox_TextChanged;
                }

                if (txt_Ledger_Journal_ID != null) txt_Ledger_Journal_ID.ReadOnly = true;

                ChangeFormMode(FormMode.View);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "FarmerInvoiceForm_OnLoad");
            }
        }

        private bool HasActualGridRows()
        {
            if (dgv_InvoiceDetails == null) return false;
            foreach (DataGridViewRow row in dgv_InvoiceDetails.Rows)
            {
                if (!row.IsNewRow)
                    return true;
            }
            return false;
        }

        private static InvoiceLineMeta GetLineMeta(DataGridViewRow row)
        {
            if (row?.Tag is InvoiceLineMeta meta)
                return meta;

            int? srcId = null;
            if (row != null && row.Cells["Col_Source_Shipment_Detail_ID"].Value != null &&
                int.TryParse(row.Cells["Col_Source_Shipment_Detail_ID"].Value.ToString(), out int parsed) &&
                parsed > 0)
            {
                srcId = parsed;
            }

            return new InvoiceLineMeta
            {
                SourceShipmentDetailId = srcId,
                IsImportedFromEvaluation = srcId.HasValue
            };
        }

        private void Dgv_InvoiceDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            MessageBox.Show("يرجى إدخال قيمة رقمية صحيحة.", "تنبيه إدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void HeaderDeductionBox_TextChanged(object sender, EventArgs e)
        {
            if (_isCalculatingTotals || (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit))
                return;

            CalculateInvoiceTotals();
        }

        private async Task<string> ResolveCurrentUserDisplayNameAsync()
        {
            if (this.CurrentUserId <= 0)
                return string.Empty;

            try
            {
                string sql = @"
                    SELECT TOP 1 ISNULL(NULLIF(LTRIM(RTRIM(Full_Name)), N''), Username)
                    FROM dbo.Users
                    WHERE User_ID = @UserId";

                SqlParameter[] prms =
                {
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = this.CurrentUserId }
                };

                DataTable dt = await DatabaseHelper.ExecuteQueryAsync(sql, prms);
                if (dt != null && dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                {
                    string name = dt.Rows[0][0].ToString()?.Trim();
                    if (!string.IsNullOrWhiteSpace(name))
                        return name;
                }
            }
            catch
            {
                // نكتفي بالمعرف الرقمي عند تعذر قراءة الاسم
            }

            return this.CurrentUserId.ToString();
        }

        private async Task<(string ItemName, string UnitName)> ResolveItemAndUnitNamesAsync(int itemId, int unitId)
        {
            string itemName = itemId > 0 ? itemId.ToString() : string.Empty;
            string unitName = unitId > 0 ? unitId.ToString() : string.Empty;

            try
            {
                if (itemId > 0)
                {
                    DataTable dtItem = await DatabaseHelper.ExecuteQueryAsync(
                        "SELECT TOP 1 Item_Name FROM dbo.Items WHERE Item_ID = @Id",
                        new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = itemId } });

                    if (dtItem != null && dtItem.Rows.Count > 0 && dtItem.Rows[0]["Item_Name"] != DBNull.Value)
                    {
                        string val = dtItem.Rows[0]["Item_Name"].ToString()?.Trim();
                        if (!string.IsNullOrWhiteSpace(val)) itemName = val;
                    }
                }

                if (unitId > 0)
                {
                    DataTable dtUnit = await DatabaseHelper.ExecuteQueryAsync(
                        "SELECT TOP 1 Unit_Name FROM dbo.Units WHERE Unit_ID = @Id",
                        new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = unitId } });

                    if (dtUnit != null && dtUnit.Rows.Count > 0 && dtUnit.Rows[0]["Unit_Name"] != DBNull.Value)
                    {
                        string val = dtUnit.Rows[0]["Unit_Name"].ToString()?.Trim();
                        if (!string.IsNullOrWhiteSpace(val)) unitName = val;
                    }
                }
            }
            catch
            {
                // نبقي القيم المتاحة دون تعطيل التحميل
            }

            return (itemName, unitName);
        }

        private void SetRowItemAndUnitDisplay(DataGridViewRow gridRow, int itemId, string itemName, int unitId, string unitName)
        {
            if (gridRow == null || dgv_InvoiceDetails == null) return;

            var meta = GetLineMeta(gridRow);
            meta.ItemId = itemId;
            meta.UnitId = unitId;
            gridRow.Tag = meta;

            if (dgv_InvoiceDetails.Columns.Contains("Col_Item_ID"))
                gridRow.Cells["Col_Item_ID"].Value = !string.IsNullOrWhiteSpace(itemName) ? itemName : itemId.ToString();

            if (dgv_InvoiceDetails.Columns.Contains("Col_Unit_ID"))
                gridRow.Cells["Col_Unit_ID"].Value = !string.IsNullOrWhiteSpace(unitName) ? unitName : unitId.ToString();
        }

        public override async void OnNew()
        {
            base.OnNew();
            try
            {
                _isCurrentInvoicePosted = false;
                _agencyDefaults = await _evalRepo.GetAgencyDeductionDefaultsAsync();
                string currentUserDisplay = await ResolveCurrentUserDisplayNameAsync();

                if (txt_Invoice_ID != null) txt_Invoice_ID.Text = "تلقائي";
                if (txt_Invoice_Code != null) txt_Invoice_Code.Text = await _invoiceRepo.GetNextInvoiceNumberAsync();
                if (dtp_Invoice_Date != null) dtp_Invoice_Date.DateValue = DateTime.Now;
                if (txt_Farmer_ID != null) txt_Farmer_ID.Clear();
                if (txt_Farmer_Name != null) txt_Farmer_Name.Clear();
                if (txt_Import_Shipment != null) txt_Import_Shipment.Clear();
                if (txt_Ledger_Journal_ID != null) txt_Ledger_Journal_ID.Clear();
                if (txt_Notes != null) txt_Notes.Clear();

                if (txt_CreatedBy != null) txt_CreatedBy.Text = currentUserDisplay;
                if (txt_CreatedAt != null) txt_CreatedAt.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm");
                if (txt_UpdatedBy != null) txt_UpdatedBy.Clear();
                if (txt_UpdatedAt != null) txt_UpdatedAt.Clear();

                if (dgv_InvoiceDetails != null) dgv_InvoiceDetails.Rows.Clear();

                ResetTotalsDisplay();

                if (txt_Farmer_ID != null)
                {
                    txt_Farmer_ID.ReadOnly = false;
                    txt_Farmer_ID.Focus();
                }
                else
                {
                    txt_Farmer_Name?.Focus();
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "FarmerInvoiceForm_OnNew");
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
                txt_Invoice_ID != null &&
                int.TryParse(txt_Invoice_ID.Text.Trim(), out int invoiceId) &&
                invoiceId > 0)
            {
                ChangeFormMode(FormMode.RecordSelected);
                _ = LoadInvoiceDataAsync(invoiceId);
                return;
            }

            _isCurrentInvoicePosted = false;
            if (txt_Invoice_ID != null) txt_Invoice_ID.Clear();
            if (txt_Invoice_Code != null) txt_Invoice_Code.Clear();
            if (txt_Farmer_ID != null) txt_Farmer_ID.Clear();
            if (txt_Farmer_Name != null) txt_Farmer_Name.Clear();
            if (txt_Import_Shipment != null) txt_Import_Shipment.Clear();
            if (txt_Ledger_Journal_ID != null) txt_Ledger_Journal_ID.Clear();
            if (txt_Notes != null) txt_Notes.Clear();
            if (txt_CreatedBy != null) txt_CreatedBy.Clear();
            if (txt_CreatedAt != null) txt_CreatedAt.Clear();
            if (txt_UpdatedBy != null) txt_UpdatedBy.Clear();
            if (txt_UpdatedAt != null) txt_UpdatedAt.Clear();

            if (dgv_InvoiceDetails != null)
                dgv_InvoiceDetails.Rows.Clear();

            ResetTotalsDisplay();
            ChangeFormMode(FormMode.View);
        }

        public override void OnSearch()
        {
            if (_isSearchingInvoice) return;

            if (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit)
            {
                MessageBox.Show(
                    "يرجى إنهاء عملية الإضافة أو التعديل (حفظ أو تراجع) قبل البحث عن فاتورة أخرى.",
                    "تنبيه النظام",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                _isSearchingInvoice = true;

                string query = @"
                    SELECT 
                        H.Invoice_ID AS [المعرف],
                        H.Invoice_Code AS [رقم الفاتورة],
                        H.Invoice_Date AS [التاريخ],
                        S.Supp_Name AS [اسم المزارع],
                        H.Net_Payable_Amount AS [صافي المستحق],
                        H.Ledger_Journal_ID AS [رقم القيد]
                    FROM dbo.Farmer_Invoices_Header H
                    LEFT JOIN dbo.Suppliers S ON H.Farmer_ID = S.Supp_ID
                    WHERE ISNULL(H.Is_Deleted, 0) = 0
                    ORDER BY H.Invoice_ID DESC";

                using (var search = new AlRowad_ERP.HelpForms.UniversalSearchForm("بحث في فواتير شراء المزارع", query))
                {
                    if (search.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                    {
                        if (int.TryParse(search.المعرف_المختار, out int invoiceId) && invoiceId > 0)
                        {
                            _ = LoadInvoiceDataAsync(invoiceId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "FarmerInvoiceForm_OnSearch");
            }
            finally
            {
                _isSearchingInvoice = false;
            }
        }

        protected override void OnAddFrom()
        {
            base.OnAddFrom();
            OpenShipmentImportDialog();
        }

        private async void OpenShipmentImportDialog()
        {
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit)
            {
                MessageBox.Show("يرجى بدء فاتورة جديدة أو فتحها للتعديل أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!string.IsNullOrWhiteSpace(txt_Farmer_ID?.Text))
            {
                await ValidateAndAdoptFarmerByIdAsync(showNotFoundDialog: true);
            }

            string farmerId = txt_Farmer_ID?.Text?.Trim();
            if (string.IsNullOrWhiteSpace(farmerId))
            {
                MessageBox.Show("يرجى اختيار المزارع أولاً قبل إنزال الحمولات المقيمة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                OpenFarmerSearch();
                farmerId = txt_Farmer_ID?.Text?.Trim();
                if (string.IsNullOrWhiteSpace(farmerId))
                    return;
            }

            using (var dialog = new Frm_FarmerInvoiceSourceDialog(farmerId))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK && dialog.SelectedLines.Count > 0)
                {
                    await AppendShipmentLinesToGridAsync(dialog.SelectedLines);
                    CalculateInvoiceTotals();
                }
            }
        }

        private async Task AppendShipmentLinesToGridAsync(List<FarmerInvoiceDetailDto> lines)
        {
            if (dgv_InvoiceDetails == null || lines == null) return;

            HashSet<int> existingSourceIds = new HashSet<int>();
            foreach (DataGridViewRow row in dgv_InvoiceDetails.Rows)
            {
                if (row.IsNewRow) continue;
                var meta = GetLineMeta(row);
                if (meta.SourceShipmentDetailId.HasValue && meta.SourceShipmentDetailId.Value > 0)
                {
                    existingSourceIds.Add(meta.SourceShipmentDetailId.Value);
                }
            }

            _isCalculatingTotals = true;
            try
            {
                foreach (var line in lines)
                {
                    if (line.Source_Shipment_Detail_ID.HasValue && line.Source_Shipment_Detail_ID.Value > 0 &&
                        existingSourceIds.Contains(line.Source_Shipment_Detail_ID.Value))
                    {
                        continue;
                    }

                    string itemName = line.Item_Name;
                    string unitName = line.Unit_Name;
                    if (string.IsNullOrWhiteSpace(itemName) || string.IsNullOrWhiteSpace(unitName))
                    {
                        var resolved = await ResolveItemAndUnitNamesAsync(line.Item_ID, line.Unit_ID);
                        if (string.IsNullOrWhiteSpace(itemName)) itemName = resolved.ItemName;
                        if (string.IsNullOrWhiteSpace(unitName)) unitName = resolved.UnitName;
                    }

                    int rowIndex = dgv_InvoiceDetails.Rows.Add();
                    var gridRow = dgv_InvoiceDetails.Rows[rowIndex];

                    bool isImported = line.Source_Shipment_Detail_ID.HasValue && line.Source_Shipment_Detail_ID.Value > 0;
                    gridRow.Tag = new InvoiceLineMeta
                    {
                        SourceShipmentDetailId = isImported ? line.Source_Shipment_Detail_ID : (int?)null,
                        IsImportedFromEvaluation = isImported,
                        ItemId = line.Item_ID,
                        UnitId = line.Unit_ID
                    };

                    if (dgv_InvoiceDetails.Columns.Contains("Col_Source_Shipment_Detail_ID"))
                        gridRow.Cells["Col_Source_Shipment_Detail_ID"].Value = isImported ? (object)line.Source_Shipment_Detail_ID.Value : DBNull.Value;

                    SetRowItemAndUnitDisplay(gridRow, line.Item_ID, itemName, line.Unit_ID, unitName);

                    if (dgv_InvoiceDetails.Columns.Contains("Col_Driver_Name"))
                        gridRow.Cells["Col_Driver_Name"].Value = line.Driver_Name ?? string.Empty;

                    if (dgv_InvoiceDetails.Columns.Contains("Col_Vehicle_Number"))
                        gridRow.Cells["Col_Vehicle_Number"].Value = line.Vehicle_Number ?? string.Empty;

                    if (dgv_InvoiceDetails.Columns.Contains("Col_Quantity"))
                        gridRow.Cells["Col_Quantity"].Value = line.Quantity;

                    decimal countDisc = line.Count_Discount > 0m ? line.Count_Discount : line.Discount_Numeric;
                    if (dgv_InvoiceDetails.Columns.Contains("Col_Discount_Value"))
                        gridRow.Cells["Col_Discount_Value"].Value = countDisc;

                    if (dgv_InvoiceDetails.Columns.Contains("Col_Actual_Price"))
                        gridRow.Cells["Col_Actual_Price"].Value = line.Actual_Price;

                    if (dgv_InvoiceDetails.Columns.Contains("Col_Agency_Discount"))
                        gridRow.Cells["Col_Agency_Discount"].Value = line.Agency_Discount_Amount;

                    decimal zakatAmt = line.Zakat_Amount > 0m ? line.Zakat_Amount : line.Extra_Expense;
                    if (dgv_InvoiceDetails.Columns.Contains("Col_Zakat_Amount"))
                        gridRow.Cells["Col_Zakat_Amount"].Value = zakatAmt;

                    if (dgv_InvoiceDetails.Columns.Contains("Col_Net_Amount"))
                        gridRow.Cells["Col_Net_Amount"].Value = line.Net_Amount;

                    if (dgv_InvoiceDetails.Columns.Contains("Col_Notes"))
                        gridRow.Cells["Col_Notes"].Value = line.Notes ?? string.Empty;
                }
            }
            finally
            {
                _isCalculatingTotals = false;
            }
        }

        private void Dgv_Details_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            CalculateInvoiceTotals();
        }

        private void Dgv_InvoiceDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_isCalculatingTotals || e.RowIndex < 0 || dgv_InvoiceDetails == null)
                return;

            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit)
                return;

            string colName = dgv_InvoiceDetails.Columns[e.ColumnIndex].Name;
            var row = dgv_InvoiceDetails.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            var meta = GetLineMeta(row);

            if (meta.IsImportedFromEvaluation)
            {
                CalculateInvoiceTotals();
                return;
            }

            bool isQtyOrPriceOrCountDiscChanged =
                colName == "Col_Quantity" ||
                colName == "Col_Actual_Price" ||
                colName == "Col_Discount_Value";

            bool isManualAgencyOrZakatChanged =
                colName == "Col_Agency_Discount" ||
                colName == "Col_Zakat_Amount";

            if (!isQtyOrPriceOrCountDiscChanged && !isManualAgencyOrZakatChanged)
                return;

            decimal rawQty = dgv_InvoiceDetails.Columns.Contains("Col_Quantity")
                ? ParseDecimal(row.Cells["Col_Quantity"].Value?.ToString())
                : 0m;

            decimal countDisc = dgv_InvoiceDetails.Columns.Contains("Col_Discount_Value")
                ? ParseDecimal(row.Cells["Col_Discount_Value"].Value?.ToString())
                : 0m;

            if (countDisc < 0m) countDisc = 0m;
            if (countDisc > rawQty) countDisc = rawQty;

            decimal netQty = Math.Round(rawQty - countDisc, 2, MidpointRounding.AwayFromZero);
            decimal actPrice = dgv_InvoiceDetails.Columns.Contains("Col_Actual_Price")
                ? ParseDecimal(row.Cells["Col_Actual_Price"].Value?.ToString())
                : 0m;

            decimal lineGross = Math.Round(netQty * actPrice, 2, MidpointRounding.AwayFromZero);

            _isCalculatingTotals = true;
            try
            {
                if (colName == "Col_Discount_Value" && dgv_InvoiceDetails.Columns.Contains("Col_Discount_Value"))
                    row.Cells["Col_Discount_Value"].Value = countDisc;

                decimal agencyDisc = dgv_InvoiceDetails.Columns.Contains("Col_Agency_Discount")
                    ? ParseDecimal(row.Cells["Col_Agency_Discount"].Value?.ToString())
                    : 0m;

                decimal zakatAmt = dgv_InvoiceDetails.Columns.Contains("Col_Zakat_Amount")
                    ? ParseDecimal(row.Cells["Col_Zakat_Amount"].Value?.ToString())
                    : 0m;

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

                    if (dgv_InvoiceDetails.Columns.Contains("Col_Agency_Discount"))
                        row.Cells["Col_Agency_Discount"].Value = agencyDisc;

                    if (dgv_InvoiceDetails.Columns.Contains("Col_Zakat_Amount"))
                        row.Cells["Col_Zakat_Amount"].Value = zakatAmt;
                }

                decimal lineNet = Math.Round(lineGross - agencyDisc - zakatAmt, 2, MidpointRounding.AwayFromZero);
                if (dgv_InvoiceDetails.Columns.Contains("Col_Net_Amount"))
                    row.Cells["Col_Net_Amount"].Value = lineNet > 0m ? lineNet : 0m;
            }
            finally
            {
                _isCalculatingTotals = false;
            }

            CalculateInvoiceTotals();
        }

        private void CalculateInvoiceTotals()
        {
            if (_isCalculatingTotals || dgv_InvoiceDetails == null) return;

            decimal grossTotal = 0m;
            decimal agencyTotal = 0m;
            decimal zakatTotal = 0m;
            decimal linesNetTotal = 0m;

            foreach (DataGridViewRow row in dgv_InvoiceDetails.Rows)
            {
                if (row.IsNewRow) continue;

                var meta = GetLineMeta(row);

                decimal qty = dgv_InvoiceDetails.Columns.Contains("Col_Quantity")
                    ? ParseDecimal(row.Cells["Col_Quantity"].Value?.ToString())
                    : 0m;

                decimal countDisc = dgv_InvoiceDetails.Columns.Contains("Col_Discount_Value")
                    ? ParseDecimal(row.Cells["Col_Discount_Value"].Value?.ToString())
                    : 0m;

                decimal netQty = Math.Max(0m, qty - countDisc);

                decimal price = dgv_InvoiceDetails.Columns.Contains("Col_Actual_Price")
                    ? ParseDecimal(row.Cells["Col_Actual_Price"].Value?.ToString())
                    : 0m;

                decimal lineGross = Math.Round(netQty * price, 2, MidpointRounding.AwayFromZero);

                decimal agencyDisc = dgv_InvoiceDetails.Columns.Contains("Col_Agency_Discount")
                    ? ParseDecimal(row.Cells["Col_Agency_Discount"].Value?.ToString())
                    : 0m;

                decimal zakatAmt = dgv_InvoiceDetails.Columns.Contains("Col_Zakat_Amount")
                    ? ParseDecimal(row.Cells["Col_Zakat_Amount"].Value?.ToString())
                    : 0m;

                decimal lineNet;
                if (meta.IsImportedFromEvaluation)
                {
                    lineNet = dgv_InvoiceDetails.Columns.Contains("Col_Net_Amount")
                        ? ParseDecimal(row.Cells["Col_Net_Amount"].Value?.ToString())
                        : Math.Max(0m, Math.Round(lineGross - agencyDisc - zakatAmt, 2, MidpointRounding.AwayFromZero));
                }
                else
                {
                    lineNet = Math.Max(0m, Math.Round(lineGross - agencyDisc - zakatAmt, 2, MidpointRounding.AwayFromZero));
                    if (dgv_InvoiceDetails.Columns.Contains("Col_Net_Amount"))
                        row.Cells["Col_Net_Amount"].Value = lineNet;
                }

                grossTotal += lineGross;
                agencyTotal += agencyDisc;
                zakatTotal += zakatAmt;
                linesNetTotal += lineNet;
            }

            decimal officeDisc = ParseDecimal(txt_Office_Discount?.Text);
            decimal otherDisc = ParseDecimal(txt_Other_Discount?.Text);
            decimal netPayable = Math.Max(0m, Math.Round(linesNetTotal - officeDisc - otherDisc, 2, MidpointRounding.AwayFromZero));

            if (txt_Total_Gross != null) txt_Total_Gross.Text = grossTotal.ToString("N2");
            if (txt_Total_Discounts != null) txt_Total_Discounts.Text = agencyTotal.ToString("N2");
            if (txt_Total_Expenses != null) txt_Total_Expenses.Text = zakatTotal.ToString("N2");
            if (txt_Net_Payable != null) txt_Net_Payable.Text = netPayable.ToString("N2");
        }

        private async Task LoadInvoiceDataAsync(int invoiceId)
        {
            try
            {
                DataTable dtHeader = await _invoiceRepo.GetInvoiceHeaderByIdAsync(invoiceId);
                if (dtHeader == null || dtHeader.Rows.Count == 0)
                {
                    MessageBox.Show("لم يتم العثور على بيانات الفاتورة المحددة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DataRow hRow = dtHeader.Rows[0];
                _isCurrentInvoicePosted = hRow.Table.Columns.Contains("Is_Posted") &&
                                          hRow["Is_Posted"] != DBNull.Value &&
                                          Convert.ToBoolean(hRow["Is_Posted"]);

                _isCalculatingTotals = true;
                try
                {
                    if (txt_Invoice_ID != null) txt_Invoice_ID.Text = hRow["Invoice_ID"].ToString();
                    if (txt_Invoice_Code != null) txt_Invoice_Code.Text = hRow["Invoice_Code"]?.ToString() ?? string.Empty;
                    if (dtp_Invoice_Date != null && hRow["Invoice_Date"] != DBNull.Value)
                        dtp_Invoice_Date.DateValue = Convert.ToDateTime(hRow["Invoice_Date"]);
                    if (txt_Farmer_ID != null) txt_Farmer_ID.Text = hRow["Farmer_ID"]?.ToString() ?? string.Empty;
                    if (txt_Farmer_Name != null) txt_Farmer_Name.Text = hRow["Farmer_Name"]?.ToString() ?? string.Empty;
                    if (txt_Ledger_Journal_ID != null)
                        txt_Ledger_Journal_ID.Text = hRow["Ledger_Journal_ID"] != DBNull.Value ? hRow["Ledger_Journal_ID"].ToString() : string.Empty;
                    if (txt_Notes != null) txt_Notes.Text = hRow["Notes"]?.ToString() ?? string.Empty;

                    if (txt_Total_Gross != null)
                        txt_Total_Gross.Text = (hRow["Total_Gross_Amount"] != DBNull.Value ? Convert.ToDecimal(hRow["Total_Gross_Amount"]) : 0m).ToString("N2");

                    decimal agencyVal = hRow.Table.Columns.Contains("Agency_Discount_Amount") && hRow["Agency_Discount_Amount"] != DBNull.Value
                        ? Convert.ToDecimal(hRow["Agency_Discount_Amount"])
                        : (hRow["Total_Discounts"] != DBNull.Value ? Convert.ToDecimal(hRow["Total_Discounts"]) : 0m);

                    decimal zakatVal = hRow.Table.Columns.Contains("Zakat_Amount") && hRow["Zakat_Amount"] != DBNull.Value
                        ? Convert.ToDecimal(hRow["Zakat_Amount"])
                        : (hRow["Total_Extra_Expenses"] != DBNull.Value ? Convert.ToDecimal(hRow["Total_Extra_Expenses"]) : 0m);

                    decimal officeVal = hRow.Table.Columns.Contains("Office_Discount_Amount") && hRow["Office_Discount_Amount"] != DBNull.Value
                        ? Convert.ToDecimal(hRow["Office_Discount_Amount"])
                        : 0m;

                    decimal otherVal = hRow.Table.Columns.Contains("Other_Discount_Amount") && hRow["Other_Discount_Amount"] != DBNull.Value
                        ? Convert.ToDecimal(hRow["Other_Discount_Amount"])
                        : 0m;

                    if (txt_Total_Discounts != null) txt_Total_Discounts.Text = agencyVal.ToString("N2");
                    if (txt_Total_Expenses != null) txt_Total_Expenses.Text = zakatVal.ToString("N2");
                    if (txt_Office_Discount != null) txt_Office_Discount.Text = officeVal.ToString("N2");
                    if (txt_Other_Discount != null) txt_Other_Discount.Text = otherVal.ToString("N2");

                    if (txt_Net_Payable != null)
                        txt_Net_Payable.Text = (hRow["Net_Payable_Amount"] != DBNull.Value ? Convert.ToDecimal(hRow["Net_Payable_Amount"]) : 0m).ToString("N2");

                    if (txt_CreatedBy != null)
                    {
                        string cName = hRow.Table.Columns.Contains("Created_By_Name") ? hRow["Created_By_Name"]?.ToString()?.Trim() : string.Empty;
                        string cId = hRow.Table.Columns.Contains("Created_By") && hRow["Created_By"] != DBNull.Value ? hRow["Created_By"].ToString().Trim() : string.Empty;
                        txt_CreatedBy.Text = !string.IsNullOrWhiteSpace(cName) ? cName : cId;
                    }

                    if (txt_CreatedAt != null && hRow.Table.Columns.Contains("Created_At") && hRow["Created_At"] != DBNull.Value)
                        txt_CreatedAt.Text = Convert.ToDateTime(hRow["Created_At"]).ToString("yyyy/MM/dd HH:mm");

                    if (txt_UpdatedBy != null)
                    {
                        string uName = hRow.Table.Columns.Contains("Updated_By_Name") ? hRow["Updated_By_Name"]?.ToString()?.Trim() : string.Empty;
                        string uId = hRow.Table.Columns.Contains("Updated_By") && hRow["Updated_By"] != DBNull.Value ? hRow["Updated_By"].ToString().Trim() : string.Empty;
                        txt_UpdatedBy.Text = !string.IsNullOrWhiteSpace(uName) ? uName : uId;
                    }

                    if (txt_UpdatedAt != null && hRow.Table.Columns.Contains("Updated_At") && hRow["Updated_At"] != DBNull.Value)
                        txt_UpdatedAt.Text = Convert.ToDateTime(hRow["Updated_At"]).ToString("yyyy/MM/dd HH:mm");

                    DataTable dtDetails = await _invoiceRepo.GetInvoiceDetailsByIdAsync(invoiceId);

                    if (dgv_InvoiceDetails != null)
                    {
                        dgv_InvoiceDetails.Rows.Clear();
                        foreach (DataRow dRow in dtDetails.Rows)
                        {
                            int? srcId = null;
                            if (dRow.Table.Columns.Contains("Source_Shipment_Detail_ID") &&
                                dRow["Source_Shipment_Detail_ID"] != DBNull.Value &&
                                int.TryParse(dRow["Source_Shipment_Detail_ID"].ToString(), out int parsedSrc) &&
                                parsedSrc > 0)
                            {
                                srcId = parsedSrc;
                            }

                            int detailId = dRow.Table.Columns.Contains("Detail_ID") && dRow["Detail_ID"] != DBNull.Value
                                ? Convert.ToInt32(dRow["Detail_ID"])
                                : 0;

                            int itemId = dRow["Item_ID"] != DBNull.Value ? Convert.ToInt32(dRow["Item_ID"]) : 0;
                            int unitId = dRow["Unit_ID"] != DBNull.Value ? Convert.ToInt32(dRow["Unit_ID"]) : 0;

                            string itemName = dRow.Table.Columns.Contains("Item_Name") ? dRow["Item_Name"]?.ToString()?.Trim() : string.Empty;
                            string unitName = dRow.Table.Columns.Contains("Unit_Name") ? dRow["Unit_Name"]?.ToString()?.Trim() : string.Empty;

                            if (string.IsNullOrWhiteSpace(itemName) || string.IsNullOrWhiteSpace(unitName))
                            {
                                var resolved = await ResolveItemAndUnitNamesAsync(itemId, unitId);
                                if (string.IsNullOrWhiteSpace(itemName)) itemName = resolved.ItemName;
                                if (string.IsNullOrWhiteSpace(unitName)) unitName = resolved.UnitName;
                            }

                            int idx = dgv_InvoiceDetails.Rows.Add();
                            var gRow = dgv_InvoiceDetails.Rows[idx];

                            gRow.Tag = new InvoiceLineMeta
                            {
                                DetailId = detailId,
                                SourceShipmentDetailId = srcId,
                                IsImportedFromEvaluation = srcId.HasValue,
                                ItemId = itemId,
                                UnitId = unitId
                            };

                            if (dgv_InvoiceDetails.Columns.Contains("Col_Source_Shipment_Detail_ID"))
                                gRow.Cells["Col_Source_Shipment_Detail_ID"].Value = srcId.HasValue ? (object)srcId.Value : DBNull.Value;

                            SetRowItemAndUnitDisplay(gRow, itemId, itemName, unitId, unitName);

                            if (dgv_InvoiceDetails.Columns.Contains("Col_Driver_Name") && dRow.Table.Columns.Contains("Driver_Name"))
                                gRow.Cells["Col_Driver_Name"].Value = dRow["Driver_Name"]?.ToString() ?? string.Empty;

                            if (dgv_InvoiceDetails.Columns.Contains("Col_Vehicle_Number") && dRow.Table.Columns.Contains("Vehicle_Number"))
                                gRow.Cells["Col_Vehicle_Number"].Value = dRow["Vehicle_Number"]?.ToString() ?? string.Empty;

                            if (dgv_InvoiceDetails.Columns.Contains("Col_Quantity"))
                                gRow.Cells["Col_Quantity"].Value = dRow["Quantity"] != DBNull.Value ? Convert.ToDecimal(dRow["Quantity"]) : 0m;

                            decimal lineCountDisc = dRow.Table.Columns.Contains("Count_Discount") && dRow["Count_Discount"] != DBNull.Value
                                ? Convert.ToDecimal(dRow["Count_Discount"])
                                : (dRow.Table.Columns.Contains("Discount_Numeric") && dRow["Discount_Numeric"] != DBNull.Value ? Convert.ToDecimal(dRow["Discount_Numeric"]) : 0m);

                            if (dgv_InvoiceDetails.Columns.Contains("Col_Discount_Value"))
                                gRow.Cells["Col_Discount_Value"].Value = lineCountDisc;

                            if (dgv_InvoiceDetails.Columns.Contains("Col_Actual_Price"))
                                gRow.Cells["Col_Actual_Price"].Value = dRow["Actual_Price"] != DBNull.Value ? Convert.ToDecimal(dRow["Actual_Price"]) : 0m;

                            decimal lineAgency = dRow.Table.Columns.Contains("Agency_Discount_Amount") && dRow["Agency_Discount_Amount"] != DBNull.Value
                                ? Convert.ToDecimal(dRow["Agency_Discount_Amount"])
                                : 0m;

                            if (dgv_InvoiceDetails.Columns.Contains("Col_Agency_Discount"))
                                gRow.Cells["Col_Agency_Discount"].Value = lineAgency;

                            decimal lineZakat = dRow.Table.Columns.Contains("Zakat_Amount") && dRow["Zakat_Amount"] != DBNull.Value
                                ? Convert.ToDecimal(dRow["Zakat_Amount"])
                                : (dRow.Table.Columns.Contains("Extra_Expense") && dRow["Extra_Expense"] != DBNull.Value ? Convert.ToDecimal(dRow["Extra_Expense"]) : 0m);

                            if (dgv_InvoiceDetails.Columns.Contains("Col_Zakat_Amount"))
                                gRow.Cells["Col_Zakat_Amount"].Value = lineZakat;

                            if (dgv_InvoiceDetails.Columns.Contains("Col_Net_Amount"))
                                gRow.Cells["Col_Net_Amount"].Value = dRow["Net_Amount"] != DBNull.Value ? Convert.ToDecimal(dRow["Net_Amount"]) : 0m;

                            if (dgv_InvoiceDetails.Columns.Contains("Col_Notes") && dRow.Table.Columns.Contains("Notes"))
                                gRow.Cells["Col_Notes"].Value = dRow["Notes"]?.ToString() ?? string.Empty;
                        }
                    }
                }
                finally
                {
                    _isCalculatingTotals = false;
                }

                ChangeFormMode(FormMode.RecordSelected);
            }
            catch (Exception ex)
            {
                _isCalculatingTotals = false;
                GlobalExceptionHandler.LogError(ex, "FarmerInvoiceForm_LoadInvoiceDataAsync");
                MessageBox.Show($"حدث خطأ أثناء تحميل الفاتورة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public override void OnEdit()
        {
            if (_isCurrentInvoicePosted)
            {
                MessageBox.Show(
                    "لا يمكن تعديل هذه الفاتورة لأن قيدها المحاسبي مُرحّل. يجب فك ترحيل القيد أولاً.",
                    "قيد مُرحّل",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                return;
            }
            base.OnEdit();
        }

        private void ResetTotalsDisplay()
        {
            if (txt_Total_Gross != null) txt_Total_Gross.Text = "0.00";
            if (txt_Total_Discounts != null) txt_Total_Discounts.Text = "0.00";
            if (txt_Total_Expenses != null) txt_Total_Expenses.Text = "0.00";
            if (txt_Office_Discount != null) txt_Office_Discount.Text = "0.00";
            if (txt_Other_Discount != null) txt_Other_Discount.Text = "0.00";
            if (txt_Net_Payable != null) txt_Net_Payable.Text = "0.00";
        }

        private void txt_Farmer_Name_DoubleClick(object sender, EventArgs e)
        {
            if (CurrentMode != FormMode.View) OpenFarmerSearch();
        }

        private void txt_Import_Shipment_DoubleClick(object sender, EventArgs e)
        {
            if (CurrentMode != FormMode.View) OpenShipmentImportDialog();
        }

        private async void Txt_Farmer_ID_Leave(object sender, EventArgs e)
        {
            await ValidateAndAdoptFarmerByIdAsync(showNotFoundDialog: false);
        }

        private async void Txt_Farmer_ID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (await ValidateAndAdoptFarmerByIdAsync(showNotFoundDialog: true))
                {
                    txt_Import_Shipment?.Focus();
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9 && CurrentMode != FormMode.View)
            {
                if ((txt_Farmer_ID != null && txt_Farmer_ID.Focused) ||
                    (txt_Farmer_Name != null && txt_Farmer_Name.Focused))
                {
                    OpenFarmerSearch();
                    return true;
                }

                if (txt_Import_Shipment != null && txt_Import_Shipment.Focused)
                {
                    OpenShipmentImportDialog();
                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OpenFarmerSearch()
        {
            if (HasActualGridRows())
            {
                MessageBox.Show(
                    "لا يمكن تغيير المزارع بعد إنزال أو إضافة سطور في الفاتورة. يرجى تفريغ الشبكة أولاً.",
                    "حماية البيانات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string filterText = txt_Farmer_Name?.Text?.Trim();
            if (string.IsNullOrWhiteSpace(filterText))
                filterText = txt_Farmer_ID?.Text?.Trim() ?? string.Empty;

            string query = _shipmentRepo.GetFarmersSearchQuery(filterText);
            using (var search = new AlRowad_ERP.HelpForms.UniversalSearchForm("دليل المزارعين (F9)", query))
            {
                if (search.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                {
                    if (txt_Farmer_ID != null) txt_Farmer_ID.Text = search.المعرف_المختار.Trim();
                    if (txt_Farmer_Name != null) txt_Farmer_Name.Text = search.الاسم_المختار?.Trim() ?? string.Empty;
                    txt_Import_Shipment?.Focus();
                }
            }
        }

        private async Task<bool> ValidateAndAdoptFarmerByIdAsync(bool showNotFoundDialog)
        {
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit)
                return false;

            string enteredId = txt_Farmer_ID?.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(enteredId))
            {
                if (txt_Farmer_Name != null) txt_Farmer_Name.Clear();
                return false;
            }

            if (HasActualGridRows())
            {
                MessageBox.Show(
                    "لا يمكن تغيير المزارع بعد إنزال أو إضافة سطور في الفاتورة. يرجى تفريغ الشبكة أولاً.",
                    "حماية البيانات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            string sql = @"
                SELECT TOP 1 Supp_ID, Supp_Name
                FROM dbo.Suppliers
                WHERE Supp_ID = @SuppId
                  AND ISNULL(Is_Deleted, 0) = 0";

            SqlParameter[] prms =
            {
                new SqlParameter("@SuppId", SqlDbType.NVarChar, 100) { Value = enteredId }
            };

            DataTable dt = await DatabaseHelper.ExecuteQueryAsync(sql, prms);
            if (dt != null && dt.Rows.Count > 0)
            {
                if (txt_Farmer_ID != null) txt_Farmer_ID.Text = dt.Rows[0]["Supp_ID"]?.ToString()?.Trim() ?? enteredId;
                if (txt_Farmer_Name != null) txt_Farmer_Name.Text = dt.Rows[0]["Supp_Name"]?.ToString()?.Trim() ?? string.Empty;
                return true;
            }

            if (txt_Farmer_Name != null) txt_Farmer_Name.Clear();

            if (showNotFoundDialog)
            {
                MessageBox.Show(
                    $"رقم المزارع [{enteredId}] غير موجود في دليل المزارعين. يمكنك الضغط على (F9) للبحث.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txt_Farmer_ID?.Focus();
                txt_Farmer_ID?.SelectAll();
            }

            return false;
        }

        internal override void OnF9Pressed()
        {
            if (CurrentMode == FormMode.View) return;

            if ((txt_Farmer_ID != null && txt_Farmer_ID.Focused) ||
                (txt_Farmer_Name != null && txt_Farmer_Name.Focused))
            {
                OpenFarmerSearch();
                return;
            }

            if (txt_Import_Shipment != null && txt_Import_Shipment.Focused)
            {
                OpenShipmentImportDialog();
            }
        }

        protected override bool ValidateMasterData()
        {
            if (string.IsNullOrWhiteSpace(txt_Farmer_ID?.Text))
            {
                MessageBox.Show("يجب اختيار المزارع أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                OpenFarmerSearch();
                return false;
            }

            var details = GetInvoiceDetailsFromGrid();
            if (details.Count == 0)
            {
                MessageBox.Show("يجب إدخال أو إنزال سطر واحد على الأقل للفاتورة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private List<FarmerInvoiceDetailDto> GetInvoiceDetailsFromGrid()
        {
            var list = new List<FarmerInvoiceDetailDto>();
            if (dgv_InvoiceDetails == null) return list;

            foreach (DataGridViewRow row in dgv_InvoiceDetails.Rows)
            {
                if (row.IsNewRow) continue;

                var meta = GetLineMeta(row);

                int itemId = meta.ItemId > 0
                    ? meta.ItemId
                    : (dgv_InvoiceDetails.Columns.Contains("Col_Item_ID") &&
                       int.TryParse(row.Cells["Col_Item_ID"].Value?.ToString(), out int iId)
                        ? iId
                        : 0);

                int unitId = meta.UnitId > 0
                    ? meta.UnitId
                    : (dgv_InvoiceDetails.Columns.Contains("Col_Unit_ID") &&
                       int.TryParse(row.Cells["Col_Unit_ID"].Value?.ToString(), out int uId)
                        ? uId
                        : 0);

                decimal qty = dgv_InvoiceDetails.Columns.Contains("Col_Quantity")
                    ? ParseDecimal(row.Cells["Col_Quantity"].Value?.ToString())
                    : 0m;

                decimal countDisc = dgv_InvoiceDetails.Columns.Contains("Col_Discount_Value")
                    ? ParseDecimal(row.Cells["Col_Discount_Value"].Value?.ToString())
                    : 0m;

                decimal price = dgv_InvoiceDetails.Columns.Contains("Col_Actual_Price")
                    ? ParseDecimal(row.Cells["Col_Actual_Price"].Value?.ToString())
                    : 0m;

                decimal agencyDisc = dgv_InvoiceDetails.Columns.Contains("Col_Agency_Discount")
                    ? ParseDecimal(row.Cells["Col_Agency_Discount"].Value?.ToString())
                    : 0m;

                decimal zakatAmt = dgv_InvoiceDetails.Columns.Contains("Col_Zakat_Amount")
                    ? ParseDecimal(row.Cells["Col_Zakat_Amount"].Value?.ToString())
                    : 0m;

                decimal net = dgv_InvoiceDetails.Columns.Contains("Col_Net_Amount")
                    ? ParseDecimal(row.Cells["Col_Net_Amount"].Value?.ToString())
                    : 0m;

                if (itemId <= 0 || qty <= 0m) continue;

                list.Add(new FarmerInvoiceDetailDto
                {
                    Detail_ID = meta.DetailId,
                    Source_Shipment_Detail_ID = meta.SourceShipmentDetailId,
                    Item_ID = itemId,
                    Item_Name = dgv_InvoiceDetails.Columns.Contains("Col_Item_ID")
                        ? (row.Cells["Col_Item_ID"].Value?.ToString() ?? string.Empty)
                        : string.Empty,
                    Unit_ID = unitId,
                    Unit_Name = dgv_InvoiceDetails.Columns.Contains("Col_Unit_ID")
                        ? (row.Cells["Col_Unit_ID"].Value?.ToString() ?? string.Empty)
                        : string.Empty,
                    Quantity = qty,
                    Count_Discount = countDisc,
                    Discount_Numeric = countDisc,
                    Actual_Price = price,
                    Agency_Discount_Amount = agencyDisc,
                    Zakat_Amount = zakatAmt,
                    Extra_Expense = zakatAmt,
                    Net_Amount = net,
                    Driver_Name = dgv_InvoiceDetails.Columns.Contains("Col_Driver_Name")
                        ? (row.Cells["Col_Driver_Name"].Value?.ToString() ?? string.Empty)
                        : string.Empty,
                    Vehicle_Number = dgv_InvoiceDetails.Columns.Contains("Col_Vehicle_Number")
                        ? (row.Cells["Col_Vehicle_Number"].Value?.ToString() ?? string.Empty)
                        : string.Empty,
                    Notes = dgv_InvoiceDetails.Columns.Contains("Col_Notes")
                        ? (row.Cells["Col_Notes"].Value?.ToString() ?? string.Empty)
                        : string.Empty
                });
            }

            return list;
        }

        protected override async void OnPrint()
        {
            if (CurrentMode == FormMode.New ||
                txt_Invoice_ID == null ||
                !int.TryParse(txt_Invoice_ID.Text.Trim(), out int invoiceId) ||
                invoiceId <= 0)
            {
                MessageBox.Show(
                    "يرجى استدعاء فاتورة شراء مزارع محفوظة أولاً لطباعتها.",
                    "تنبيه الطباعة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                List<FarmerInvoiceReportDto> reportData = await _invoiceRepo.GetFarmerInvoiceReportDataAsync(invoiceId);
                if (reportData == null || reportData.Count == 0)
                {
                    MessageBox.Show(
                        "لا توجد بيانات تفاصيل متاحة لطباعة هذه الفاتورة.",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                string invoiceCode = txt_Invoice_Code?.Text?.Trim();
                if (string.IsNullOrWhiteSpace(invoiceCode))
                    invoiceCode = reportData[0].Invoice_Code;

                string officialTitle = "فاتورة شراء مزارع";
                string tabTitle = $"فاتورة مزارع: {invoiceCode}";

                var extraParams = new Dictionary<string, string>
                {
                    ["InvoiceCode"] = invoiceCode ?? string.Empty,
                    ["InvoiceDate"] = dtp_Invoice_Date != null ? dtp_Invoice_Date.DateValue.ToString("yyyy/MM/dd") : reportData[0].Invoice_Date.ToString("yyyy/MM/dd"),
                    ["FarmerId"] = txt_Farmer_ID?.Text?.Trim() ?? reportData[0].Farmer_ID,
                    ["FarmerName"] = txt_Farmer_Name?.Text?.Trim() ?? reportData[0].Farmer_Name,
                    ["JournalId"] = txt_Ledger_Journal_ID?.Text?.Trim() ?? (reportData[0].Ledger_Journal_ID?.ToString() ?? string.Empty),
                    ["Notes"] = txt_Notes?.Text?.Trim() ?? reportData[0].Header_Notes
                };

                await Frm_ReportViewer.OpenDynamicMasterReportTabAsync(
                    "Rpt_FarmerInvoiceContent.rdlc",
                    "Rpt_FarmerInvoiceContent",
                    reportData,
                    officialTitle,
                    extraParams);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "FarmerInvoiceForm_OnPrint");
                MessageBox.Show(
                    $"حدث خطأ أثناء فتح تقرير فاتورة المزارع: {ex.Message}",
                    "خطأ الطباعة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        protected override async Task<int> SaveHeaderAsync(SqlTransaction trans)
        {
            dgv_InvoiceDetails?.EndEdit();
            CalculateInvoiceTotals();

            int.TryParse(txt_Invoice_ID?.Text, out int invoiceId);
            decimal gross = ParseDecimal(txt_Total_Gross?.Text);
            decimal agencyDisc = ParseDecimal(txt_Total_Discounts?.Text);
            decimal zakatAmt = ParseDecimal(txt_Total_Expenses?.Text);
            decimal officeDisc = ParseDecimal(txt_Office_Discount?.Text);
            decimal otherDisc = ParseDecimal(txt_Other_Discount?.Text);
            decimal net = ParseDecimal(txt_Net_Payable?.Text);

            var headerDto = new FarmerInvoiceHeaderDto
            {
                Invoice_ID = invoiceId,
                Invoice_Code = txt_Invoice_Code?.Text?.Trim() ?? string.Empty,
                Invoice_Date = dtp_Invoice_Date != null ? dtp_Invoice_Date.DateValue : DateTime.Now,
                Farmer_ID = txt_Farmer_ID?.Text?.Trim() ?? string.Empty,
                Total_Gross_Amount = gross,
                Total_Discounts = agencyDisc,
                Total_Extra_Expenses = zakatAmt,
                Agency_Discount_Amount = agencyDisc,
                Zakat_Amount = zakatAmt,
                Office_Discount_Amount = officeDisc,
                Other_Discount_Amount = otherDisc,
                Net_Payable_Amount = net,
                Notes = txt_Notes?.Text?.Trim() ?? string.Empty,
                Created_By = this.CurrentUserId,
                Updated_By = this.CurrentUserId
            };

            int savedId = await _invoiceRepo.SaveInvoiceHeaderAsync(headerDto, CurrentMode == FormMode.New, trans);
            if (savedId > 0 && txt_Invoice_ID != null)
            {
                txt_Invoice_ID.Text = savedId.ToString();
            }
            return savedId;
        }

        protected override async Task<bool> SaveDetailsAsync(int headerId, SqlTransaction trans)
        {
            var details = GetInvoiceDetailsFromGrid();
            if (details.Count == 0) return false;

            string farmerId = txt_Farmer_ID?.Text?.Trim() ?? string.Empty;

            bool detailsSaved = await _invoiceRepo.SaveInvoiceDetailsAsync(headerId, farmerId, details, trans);
            if (!detailsSaved) return false;

            decimal grossAmount = ParseDecimal(txt_Total_Gross?.Text);
            decimal agencyDisc = ParseDecimal(txt_Total_Discounts?.Text);
            decimal zakatAmt = ParseDecimal(txt_Total_Expenses?.Text);
            decimal officeDisc = ParseDecimal(txt_Office_Discount?.Text);
            decimal otherDisc = ParseDecimal(txt_Other_Discount?.Text);
            decimal netPayable = ParseDecimal(txt_Net_Payable?.Text);

            int journalId = await _invoiceRepo.LinkJournalEntryToInvoiceAsync(
                invoiceId: headerId,
                invoiceCode: txt_Invoice_Code?.Text?.Trim() ?? string.Empty,
                invoiceDate: dtp_Invoice_Date != null ? dtp_Invoice_Date.DateValue : DateTime.Now,
                farmerId: farmerId,
                grossAmount: grossAmount,
                agencyDiscountAmount: agencyDisc,
                zakatAmount: zakatAmt,
                officeDiscountAmount: officeDisc,
                otherDiscountAmount: otherDisc,
                netPayableAmount: netPayable,
                userId: this.CurrentUserId,
                trans: trans);

            if (txt_Ledger_Journal_ID != null)
            {
                txt_Ledger_Journal_ID.Text = journalId.ToString();
            }

            await _invoiceRepo.WriteAuditLogAsync(
                tableName: "Farmer_Invoices_Header",
                recordId: headerId.ToString(),
                actionType: CurrentMode == FormMode.New ? "INSERT" : "UPDATE",
                userId: this.CurrentUserId,
                oldValues: CurrentMode == FormMode.New ? null : $"Invoice_ID={headerId}",
                newValues: $"Code={txt_Invoice_Code?.Text?.Trim()}; Farmer={farmerId}; Gross={grossAmount}; Agency={agencyDisc}; Zakat={zakatAmt}; Office={officeDisc}; Other={otherDisc}; Net={netPayable}; Journal_ID={journalId}; LinesCount={details.Count}",
                notes: "حفظ فاتورة شراء مزارع وإقفال سطور الحمولة وربط القيد المحاسبي",
                trans: trans);

            return true;
        }

        public async Task<bool> DeleteCurrentInvoiceAsync()
        {
            if (txt_Invoice_ID == null || !int.TryParse(txt_Invoice_ID.Text.Trim(), out int invoiceId) || invoiceId <= 0)
            {
                MessageBox.Show("يرجى تحديد فاتورة محفوظة أولاً لعكسها أو حذفها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var confirm = MessageBox.Show(
                "سيتم حذف الفاتورة وإلغاء قيدها غير المرحّل وإعادة فتح سطور الحمولة المرتبطة بها. هل تريد المتابعة؟",
                "تأكيد الحذف العكسي",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return false;

            try
            {
                bool deleted = false;

                await DatabaseHelper.ExecuteTransactionAsync(async (trans) =>
                {
                    deleted = await _invoiceRepo.DeleteInvoiceReverseAsync(invoiceId, this.CurrentUserId, trans);
                    if (!deleted)
                    {
                        throw new InvalidOperationException("لم يتم العثور على الفاتورة أو تم حذفها مسبقاً.");
                    }
                });

                OnNew();
                ChangeFormMode(FormMode.View);
                MessageBox.Show("تم عكس الفاتورة وإعادة سطور الحمولة بنجاح.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "FarmerInvoiceForm_DeleteCurrentInvoiceAsync");
                MessageBox.Show(ex.Message, "تعذر تنفيذ الحذف العكسي", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);

            if (dgv_InvoiceDetails != null)
            {
                if (_originalGridColor == Color.Empty)
                {
                    _originalGridColor = dgv_InvoiceDetails.DefaultCellStyle.BackColor;
                }

                dgv_InvoiceDetails.DefaultCellStyle.BackColor = isReadOnly
                    ? SystemColors.Control
                    : _originalGridColor;

                dgv_InvoiceDetails.AllowUserToAddRows = !isReadOnly;
                dgv_InvoiceDetails.AllowUserToDeleteRows = !isReadOnly;

                foreach (DataGridViewColumn col in dgv_InvoiceDetails.Columns)
                {
                    col.ReadOnly = true;
                }

                if (!isReadOnly)
                {
                    string[] editableCols =
                    {
                        "Col_Item_ID",
                        "Col_Unit_ID",
                        "Col_Quantity",
                        "Col_Discount_Value",
                        "Col_Actual_Price",
                        "Col_Agency_Discount",
                        "Col_Zakat_Amount",
                        "Col_Notes"
                    };

                    foreach (string colName in editableCols)
                    {
                        if (dgv_InvoiceDetails.Columns.Contains(colName))
                        {
                            dgv_InvoiceDetails.Columns[colName].ReadOnly = false;
                        }
                    }
                }
            }

            if (txt_Invoice_ID != null) txt_Invoice_ID.ReadOnly = true;
            if (txt_Farmer_ID != null) txt_Farmer_ID.ReadOnly = isReadOnly;
            if (txt_Farmer_Name != null) txt_Farmer_Name.ReadOnly = true;
            if (txt_Ledger_Journal_ID != null) txt_Ledger_Journal_ID.ReadOnly = true;
            if (txt_Total_Gross != null) txt_Total_Gross.ReadOnly = true;
            if (txt_Total_Discounts != null) txt_Total_Discounts.ReadOnly = true;
            if (txt_Total_Expenses != null) txt_Total_Expenses.ReadOnly = true;
            if (txt_Net_Payable != null) txt_Net_Payable.ReadOnly = true;
            if (txt_Import_Shipment != null) txt_Import_Shipment.ReadOnly = true;

            if (txt_Office_Discount != null) txt_Office_Discount.ReadOnly = isReadOnly;
            if (txt_Other_Discount != null) txt_Other_Discount.ReadOnly = isReadOnly;
        }

        private static decimal ParseDecimal(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0m;
            return decimal.TryParse(text.Trim(), out decimal val) ? val : 0m;
        }
    }
}