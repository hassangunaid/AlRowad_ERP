using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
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
        private bool _isCalculatingTotals = false;
        private Color _originalGridColor = Color.Empty;
        private bool _isCurrentInvoicePosted = false;

        public FarmerInvoiceForm()
        {
            InitializeComponent();
            PrimaryIdFieldName = "txt_Invoice_ID";
            MainTableName = "Farmer_Invoices_Header";
            _invoiceRepo = new FarmerInvoiceRepository();
            _shipmentRepo = new ShipmentReceiptRepository();
            this.MainDetailsGrid = this.dgv_InvoiceDetails;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try
            {
                if (dgv_InvoiceDetails != null)
                {
                    dgv_InvoiceDetails.AutoGenerateColumns = false;
                    dgv_InvoiceDetails.RowsRemoved -= Dgv_InvoiceDetails_RowsRemoved;
                    dgv_InvoiceDetails.RowsRemoved += Dgv_InvoiceDetails_RowsRemoved;

                    string[] numericCols =
                    {
                        "Col_Quantity",
                        "Col_Actual_Price",
                        "Col_Discount_Numeric",
                        "Col_Extra_Expense",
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

                if (txt_Farmer_ID != null) txt_Farmer_ID.ReadOnly = true;
                if (txt_Ledger_Journal_ID != null) txt_Ledger_Journal_ID.ReadOnly = true;

                ChangeFormMode(FormMode.View);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "FarmerInvoiceForm_OnLoad");
            }
        }

        public override async void OnNew()
        {
            base.OnNew();
            try
            {
                if (txt_Invoice_ID != null) txt_Invoice_ID.Text = "تلقائي";
                if (txt_Invoice_Code != null) txt_Invoice_Code.Text = await _invoiceRepo.GetNextInvoiceNumberAsync();
                if (dtp_Invoice_Date != null) dtp_Invoice_Date.DateValue = DateTime.Now;
                if (txt_Farmer_ID != null) txt_Farmer_ID.Clear();
                if (txt_Farmer_Name != null) txt_Farmer_Name.Clear();
                if (txt_Ledger_Journal_ID != null) txt_Ledger_Journal_ID.Clear();
                if (txt_Notes != null) txt_Notes.Clear();

                if (dgv_InvoiceDetails != null) dgv_InvoiceDetails.Rows.Clear();

                ResetTotalsDisplay();
                txt_Farmer_Name?.Focus();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "FarmerInvoiceForm_OnNew");
            }
        }

        private bool _isSearchingInvoice = false;

        public override void OnSearch()
        {
            if (_isSearchingInvoice) return;

            if (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit)
            {
                MessageBox.Show("يرجى إنهاء عملية الإضافة أو التعديل (حفظ أو تراجع) قبل البحث عن فاتورة أخرى.", "تنبيه النظام", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    FROM Farmer_Invoices_Header H
                    LEFT JOIN Suppliers S ON H.Farmer_ID = S.Supp_ID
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


        // ==========================================
        // جلب الرقم التسلسلي العادي القادم (1, 2, 3...)
        // ==========================================
        public async Task<string> GetNextInvoiceNumberAsync()
        {
            string query = @"
                SELECT ISNULL(MAX(
                    CASE 
                        WHEN TRY_CAST(Invoice_Code AS BIGINT) IS NOT NULL 
                        THEN TRY_CAST(Invoice_Code AS BIGINT) 
                        ELSE 0 
                    END
                ), 0) + 1
                FROM Farmer_Invoices_Header";

            object result = await DatabaseHelper.ExecuteScalarAsync(query, null);
            long nextNum = (result != null && result != DBNull.Value) ? Convert.ToInt64(result) : 1L;
            return nextNum.ToString();
        }
        protected override void OnAddFrom()
        {
            base.OnAddFrom();
        }

        private void OpenShipmentImportDialog()
        {
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit)
            {
                MessageBox.Show("يرجى بدء فاتورة جديدة أو فتحها للتعديل أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string farmerId = txt_Farmer_ID?.Text?.Trim();
            if (string.IsNullOrWhiteSpace(farmerId))
            {
                MessageBox.Show("يرجى اختيار المزارع أولاً قبل إنزال الحمولات المقيمة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                OpenFarmerSearch();
                return;
            }

            using (var dialog = new Frm_FarmerInvoiceSourceDialog(farmerId))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK && dialog.SelectedLines.Count > 0)
                {
                    AppendShipmentLinesToGrid(dialog.SelectedLines);
                    CalculateInvoiceTotals();
                }
            }
        }

        private void AppendShipmentLinesToGrid(List<FarmerInvoiceDetailDto> lines)
        {
            if (dgv_InvoiceDetails == null || lines == null) return;

            HashSet<int> existingSourceIds = new HashSet<int>();
            foreach (DataGridViewRow row in dgv_InvoiceDetails.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["Col_Source_Shipment_Detail_ID"].Value != null &&
                    int.TryParse(row.Cells["Col_Source_Shipment_Detail_ID"].Value.ToString(), out int srcId))
                {
                    existingSourceIds.Add(srcId);
                }
            }

            _isCalculatingTotals = true;
            try
            {
                foreach (var line in lines)
                {
                    if (existingSourceIds.Contains(line.Source_Shipment_Detail_ID))
                        continue;

                    int rowIndex = dgv_InvoiceDetails.Rows.Add();
                    var gridRow = dgv_InvoiceDetails.Rows[rowIndex];

                    gridRow.Cells["Col_Source_Shipment_Detail_ID"].Value = line.Source_Shipment_Detail_ID;
                    gridRow.Cells["Col_Item_ID"].Value = line.Item_ID;
                    gridRow.Cells["Col_Unit_ID"].Value = line.Unit_ID;
                    gridRow.Cells["Col_Quantity"].Value = line.Quantity;
                    gridRow.Cells["Col_Actual_Price"].Value = line.Actual_Price;
                    gridRow.Cells["Col_Discount_Numeric"].Value = line.Discount_Numeric;
                    gridRow.Cells["Col_Extra_Expense"].Value = line.Extra_Expense;
                    gridRow.Cells["Col_Net_Amount"].Value = line.Net_Amount;

                    if (dgv_InvoiceDetails.Columns.Contains("Col_Driver_Name"))
                        gridRow.Cells["Col_Driver_Name"].Value = line.Driver_Name ?? string.Empty;
                    if (dgv_InvoiceDetails.Columns.Contains("Col_Vehicle_Number"))
                        gridRow.Cells["Col_Vehicle_Number"].Value = line.Vehicle_Number ?? string.Empty;
                }
            }
            finally
            {
                _isCalculatingTotals = false;
            }
        }

        private void Dgv_InvoiceDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            CalculateInvoiceTotals();
        }

        private void CalculateInvoiceTotals()
        {
            if (_isCalculatingTotals || dgv_InvoiceDetails == null) return;

            decimal grossTotal = 0m;
            decimal discountsTotal = 0m;
            decimal expensesTotal = 0m;
            decimal netPayable = 0m;

            foreach (DataGridViewRow row in dgv_InvoiceDetails.Rows)
            {
                if (row.IsNewRow) continue;

                decimal.TryParse(row.Cells["Col_Quantity"].Value?.ToString(), out decimal qty);
                decimal.TryParse(row.Cells["Col_Actual_Price"].Value?.ToString(), out decimal price);
                decimal.TryParse(row.Cells["Col_Discount_Numeric"].Value?.ToString(), out decimal disc);
                decimal.TryParse(row.Cells["Col_Extra_Expense"].Value?.ToString(), out decimal exp);

                decimal lineGross = qty * price;
                // إعادة احتساب الصافي رياضياً بدقة لمنع أي تلاعب أو خطأ تقريب
                decimal lineNet = lineGross - disc + exp;
                row.Cells["Col_Net_Amount"].Value = lineNet;

                grossTotal += lineGross;
                discountsTotal += disc;
                expensesTotal += exp;
                netPayable += lineNet;
            }

            if (txt_Total_Gross != null) txt_Total_Gross.Text = grossTotal.ToString("N2");
            if (txt_Total_Discounts != null) txt_Total_Discounts.Text = discountsTotal.ToString("N2");
            if (txt_Total_Expenses != null) txt_Total_Expenses.Text = expensesTotal.ToString("N2");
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
                if (txt_Total_Discounts != null)
                    txt_Total_Discounts.Text = (hRow["Total_Discounts"] != DBNull.Value ? Convert.ToDecimal(hRow["Total_Discounts"]) : 0m).ToString("N2");
                if (txt_Total_Expenses != null)
                    txt_Total_Expenses.Text = (hRow["Total_Extra_Expenses"] != DBNull.Value ? Convert.ToDecimal(hRow["Total_Extra_Expenses"]) : 0m).ToString("N2");
                if (txt_Net_Payable != null)
                    txt_Net_Payable.Text = (hRow["Net_Payable_Amount"] != DBNull.Value ? Convert.ToDecimal(hRow["Net_Payable_Amount"]) : 0m).ToString("N2");

                DataTable dtDetails = await _invoiceRepo.GetInvoiceDetailsByIdAsync(invoiceId);

                _isCalculatingTotals = true;
                try
                {
                    if (dgv_InvoiceDetails != null)
                    {
                        dgv_InvoiceDetails.Rows.Clear();
                        foreach (DataRow dRow in dtDetails.Rows)
                        {
                            int idx = dgv_InvoiceDetails.Rows.Add();
                            var gRow = dgv_InvoiceDetails.Rows[idx];

                            gRow.Cells["Col_Source_Shipment_Detail_ID"].Value = dRow["Source_Shipment_Detail_ID"];
                            gRow.Cells["Col_Item_ID"].Value = dRow["Item_ID"];
                            gRow.Cells["Col_Unit_ID"].Value = dRow["Unit_ID"];
                            gRow.Cells["Col_Quantity"].Value = dRow["Quantity"] != DBNull.Value ? Convert.ToDecimal(dRow["Quantity"]) : 0m;
                            gRow.Cells["Col_Actual_Price"].Value = dRow["Actual_Price"] != DBNull.Value ? Convert.ToDecimal(dRow["Actual_Price"]) : 0m;
                            gRow.Cells["Col_Discount_Numeric"].Value = dRow["Discount_Numeric"] != DBNull.Value ? Convert.ToDecimal(dRow["Discount_Numeric"]) : 0m;
                            gRow.Cells["Col_Extra_Expense"].Value = dRow["Extra_Expense"] != DBNull.Value ? Convert.ToDecimal(dRow["Extra_Expense"]) : 0m;
                            gRow.Cells["Col_Net_Amount"].Value = dRow["Net_Amount"] != DBNull.Value ? Convert.ToDecimal(dRow["Net_Amount"]) : 0m;

                            if (dgv_InvoiceDetails.Columns.Contains("Col_Item_Name") && dRow.Table.Columns.Contains("Item_Name"))
                                gRow.Cells["Col_Item_Name"].Value = dRow["Item_Name"]?.ToString() ?? string.Empty;
                            if (dgv_InvoiceDetails.Columns.Contains("Col_Unit_Name") && dRow.Table.Columns.Contains("Unit_Name"))
                                gRow.Cells["Col_Unit_Name"].Value = dRow["Unit_Name"]?.ToString() ?? string.Empty;
                            if (dgv_InvoiceDetails.Columns.Contains("Col_Driver_Name") && dRow.Table.Columns.Contains("Driver_Name"))
                                gRow.Cells["Col_Driver_Name"].Value = dRow["Driver_Name"]?.ToString() ?? string.Empty;
                            if (dgv_InvoiceDetails.Columns.Contains("Col_Vehicle_Number") && dRow.Table.Columns.Contains("Vehicle_Number"))
                                gRow.Cells["Col_Vehicle_Number"].Value = dRow["Vehicle_Number"]?.ToString() ?? string.Empty;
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
                MessageBox.Show("لا يمكن تعديل هذه الفاتورة لأن قيدها المحاسبي مُرحّل. يجب فك ترحيل القيد أولاً.", "قيد مُرحّل", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            base.OnEdit();
        }
        private void ResetTotalsDisplay()
        {
            if (txt_Total_Gross != null) txt_Total_Gross.Text = "0.00";
            if (txt_Total_Discounts != null) txt_Total_Discounts.Text = "0.00";
            if (txt_Total_Expenses != null) txt_Total_Expenses.Text = "0.00";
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

        private void OpenFarmerSearch()
        {
            // حماية: منع تغيير المزارع إذا كانت الشبكة تحتوي على سطور منزّلة لمزارع آخر
            if (dgv_InvoiceDetails != null && dgv_InvoiceDetails.Rows.Count > 0)
            {
                MessageBox.Show("لا يمكن تغيير المزارع بعد إنزال سطور حمولة في الفاتورة. يرجى تفريغ الشبكة أولاً.", "حماية البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = _shipmentRepo.GetFarmersSearchQuery(txt_Farmer_Name?.Text?.Trim() ?? string.Empty);
            using (var search = new AlRowad_ERP.HelpForms.UniversalSearchForm("دليل المزارعين (F9)", query))
            {
                if (search.ShowDialog(this) == DialogResult.OK)
                {
                    if (txt_Farmer_ID != null) txt_Farmer_ID.Text = search.المعرف_المختار;
                    if (txt_Farmer_Name != null) txt_Farmer_Name.Text = search.الاسم_المختار;
                    txt_Import_Shipment?.Focus();
                }
            }
        }

        internal override void OnF9Pressed()
        {
            if (CurrentMode == FormMode.View) return;

            if (txt_Farmer_Name != null && txt_Farmer_Name.Focused)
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

            if (dgv_InvoiceDetails == null || dgv_InvoiceDetails.Rows.Count == 0)
            {
                MessageBox.Show("يجب إنزال سطر حمولة مقيّم واحد على الأقل للفاتورة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private List<FarmerInvoiceDetailDto> GetInvoiceDetailsFromGrid()
        {
            var list = new List<FarmerInvoiceDetailDto>();
            foreach (DataGridViewRow row in dgv_InvoiceDetails.Rows)
            {
                if (row.IsNewRow || row.Cells["Col_Source_Shipment_Detail_ID"].Value == null) continue;

                int.TryParse(row.Cells["Col_Source_Shipment_Detail_ID"].Value.ToString(), out int sourceDetailId);
                int.TryParse(row.Cells["Col_Item_ID"].Value?.ToString(), out int itemId);
                int.TryParse(row.Cells["Col_Unit_ID"].Value?.ToString(), out int unitId);

                decimal.TryParse(row.Cells["Col_Quantity"].Value?.ToString(), out decimal qty);
                decimal.TryParse(row.Cells["Col_Actual_Price"].Value?.ToString(), out decimal price);
                decimal.TryParse(row.Cells["Col_Discount_Numeric"].Value?.ToString(), out decimal disc);
                decimal.TryParse(row.Cells["Col_Extra_Expense"].Value?.ToString(), out decimal exp);
                decimal.TryParse(row.Cells["Col_Net_Amount"].Value?.ToString(), out decimal net);

                if (sourceDetailId <= 0 || itemId <= 0) continue;

                list.Add(new FarmerInvoiceDetailDto
                {
                    Source_Shipment_Detail_ID = sourceDetailId,
                    Item_ID = itemId,
                    Unit_ID = unitId,
                    Quantity = qty,
                    Actual_Price = price,
                    Discount_Numeric = disc,
                    Extra_Expense = exp,
                    Net_Amount = net,
                    Driver_Name = dgv_InvoiceDetails.Columns.Contains("Col_Driver_Name") ? (row.Cells["Col_Driver_Name"].Value?.ToString() ?? string.Empty) : string.Empty,
                    Vehicle_Number = dgv_InvoiceDetails.Columns.Contains("Col_Vehicle_Number") ? (row.Cells["Col_Vehicle_Number"].Value?.ToString() ?? string.Empty) : string.Empty
                });
            }
            return list;
        }

        protected override async Task<int> SaveHeaderAsync(SqlTransaction trans)
        {
            int.TryParse(txt_Invoice_ID?.Text, out int invoiceId);
            decimal.TryParse(txt_Total_Gross?.Text, out decimal gross);
            decimal.TryParse(txt_Total_Discounts?.Text, out decimal disc);
            decimal.TryParse(txt_Total_Expenses?.Text, out decimal exp);
            decimal.TryParse(txt_Net_Payable?.Text, out decimal net);

            var headerDto = new FarmerInvoiceHeaderDto
            {
                Invoice_ID = invoiceId,
                Invoice_Code = txt_Invoice_Code?.Text?.Trim() ?? string.Empty,
                Invoice_Date = dtp_Invoice_Date != null ? dtp_Invoice_Date.DateValue : DateTime.Now,
                Farmer_ID = txt_Farmer_ID?.Text?.Trim() ?? string.Empty,
                Total_Gross_Amount = gross,
                Total_Discounts = disc,
                Total_Extra_Expenses = exp,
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

            decimal.TryParse(txt_Net_Payable?.Text, out decimal netPayable);
            int journalId = await _invoiceRepo.LinkJournalEntryToInvoiceAsync(
                invoiceId: headerId,
                invoiceCode: txt_Invoice_Code?.Text?.Trim() ?? string.Empty,
                invoiceDate: dtp_Invoice_Date != null ? dtp_Invoice_Date.DateValue : DateTime.Now,
                farmerId: farmerId,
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
                newValues: $"Code={txt_Invoice_Code?.Text?.Trim()}; Farmer={farmerId}; Net={netPayable}; Journal_ID={journalId}; LinesCount={details.Count}",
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

                dgv_InvoiceDetails.ReadOnly = true;
                dgv_InvoiceDetails.AllowUserToAddRows = false;
                dgv_InvoiceDetails.AllowUserToDeleteRows = !isReadOnly;
            }

            if (txt_Invoice_ID != null) txt_Invoice_ID.ReadOnly = true;
            if (txt_Farmer_ID != null) txt_Farmer_ID.ReadOnly = true;
            if (txt_Farmer_Name != null) txt_Farmer_Name.ReadOnly = true;
            if (txt_Ledger_Journal_ID != null) txt_Ledger_Journal_ID.ReadOnly = true;
            if (txt_Total_Gross != null) txt_Total_Gross.ReadOnly = true;
            if (txt_Total_Discounts != null) txt_Total_Discounts.ReadOnly = true;
            if (txt_Total_Expenses != null) txt_Total_Expenses.ReadOnly = true;
            if (txt_Net_Payable != null) txt_Net_Payable.ReadOnly = true;
            if (txt_Import_Shipment != null) txt_Import_Shipment.ReadOnly = true;
        }
    }
}