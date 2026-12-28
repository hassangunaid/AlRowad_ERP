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
    public partial class FarmerInvoiceForm
    {
        #region البحث (F9 والبحث العام) والطباعة الرسمية RDLC

        private void txt_Farmer_Name_DoubleClick(object sender, EventArgs e)
        {
            if (!_isBusy && (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit))
                OpenFarmerSearch();
        }

        private void txt_Import_Shipment_DoubleClick(object sender, EventArgs e)
        {
            if (!_isBusy && (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit))
                OpenShipmentImportDialog();
        }

        private async void Txt_Farmer_ID_Leave(object sender, EventArgs e)
        {
            if (!_isBusy && !_isValidatingLookup && (MainToolBar == null || !MainToolBar.ContainsFocus))
                await ValidateAndAdoptFarmerByIdAsync(showNotFoundDialog: true);
        }

        private async void Txt_Farmer_ID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (await ValidateAndAdoptFarmerByIdAsync(showNotFoundDialog: true))
                    txt_Import_Shipment?.Focus();
            }
        }

        private async void Txt_Farmer_Name_Leave(object sender, EventArgs e)
        {
            if (!_isBusy && !_isValidatingLookup && (MainToolBar == null || !MainToolBar.ContainsFocus))
                await ValidateAndAdoptFarmerByNameAsync();
        }

        private async void Txt_Farmer_Name_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (await ValidateAndAdoptFarmerByNameAsync())
                    txt_Import_Shipment?.Focus();
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9 && !_isBusy && (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit))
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

        internal override void OnF9Pressed()
        {
            if (_isBusy || (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit)) return;

            if ((txt_Farmer_ID != null && txt_Farmer_ID.Focused) ||
                (txt_Farmer_Name != null && txt_Farmer_Name.Focused))
            {
                OpenFarmerSearch();
                return;
            }

            if (txt_Import_Shipment != null && txt_Import_Shipment.Focused)
                OpenShipmentImportDialog();
        }

        private void OpenFarmerSearch()
        {
            if (HasActualGridRows())
            {
                MessageBox.Show("لا يمكن تغيير المزارع بعد إنزال أو إضافة سطور في الفاتورة. يرجى تفريغ الشبكة أولاً.", "حماية البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string filterText = txt_Farmer_Name?.Text?.Trim();
            if (string.IsNullOrWhiteSpace(filterText))
                filterText = txt_Farmer_ID?.Text?.Trim() ?? string.Empty;

            using (var search = new UniversalSearchForm("دليل المزارعين (F9)", _shipmentRepo.GetFarmersSearchQuery(filterText)))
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
            if (_isValidatingLookup || (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit))
                return false;

            string enteredId = txt_Farmer_ID?.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(enteredId))
            {
                if (txt_Farmer_Name != null) txt_Farmer_Name.Clear();
                return false;
            }

            if (HasActualGridRows())
                return true;

            _isValidatingLookup = true;
            try
            {
                var match = await _lookupRepo.ResolveFarmerAsync(enteredId, requireIsFarmerFlag: true);
                if (match.Status == LookupMatchStatus.ExactMatch)
                {
                    txt_Farmer_ID.Text = match.Code;
                    if (txt_Farmer_Name != null) txt_Farmer_Name.Text = match.Name;
                    return true;
                }
                if (match.Status == LookupMatchStatus.Ambiguous)
                {
                    OpenFarmerSearch();
                    return !string.IsNullOrWhiteSpace(txt_Farmer_ID?.Text);
                }

                if (txt_Farmer_ID != null) txt_Farmer_ID.Clear();
                if (txt_Farmer_Name != null) txt_Farmer_Name.Clear();

                if (showNotFoundDialog)
                    return FailValidation(txt_Farmer_ID, match.WarningMessage, "تحقق من المزارع");

                return false;
            }
            finally
            {
                _isValidatingLookup = false;
            }
        }

        private async Task<bool> ValidateAndAdoptFarmerByNameAsync()
        {
            if (_isValidatingLookup || (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit))
                return false;

            string enteredName = txt_Farmer_Name?.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(enteredName))
            {
                if (txt_Farmer_ID != null) txt_Farmer_ID.Clear();
                return false;
            }

            if (HasActualGridRows())
                return true;

            _isValidatingLookup = true;
            try
            {
                var match = await _lookupRepo.ResolveFarmerAsync(enteredName, requireIsFarmerFlag: true);
                if (match.Status == LookupMatchStatus.ExactMatch)
                {
                    if (txt_Farmer_ID != null) txt_Farmer_ID.Text = match.Code;
                    if (txt_Farmer_Name != null) txt_Farmer_Name.Text = match.Name;
                    return true;
                }
                if (match.Status == LookupMatchStatus.Ambiguous)
                {
                    OpenFarmerSearch();
                    return !string.IsNullOrWhiteSpace(txt_Farmer_ID?.Text);
                }

                if (txt_Farmer_ID != null) txt_Farmer_ID.Clear();
                if (txt_Farmer_Name != null) txt_Farmer_Name.Clear();
                return FailValidation(txt_Farmer_Name, match.WarningMessage, "تحقق من المزارع");
            }
            finally
            {
                _isValidatingLookup = false;
            }
        }

        private async void Dgv_InvoiceDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (_isBusy || _isCalculatingTotals || _isValidatingLookup || e.RowIndex < 0 || e.ColumnIndex < 0 || dgv_InvoiceDetails == null)
                return;
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit)
                return;

            var row = dgv_InvoiceDetails.Rows[e.RowIndex];
            var meta = GetLineMeta(row);
            if (row.IsNewRow || meta.IsImportedFromEvaluation) return;

            string colName = dgv_InvoiceDetails.Columns[e.ColumnIndex].Name;
            if (colName != "Col_Item_ID" && colName != "Col_Unit_ID")
                return;

            string entered = row.Cells[e.ColumnIndex].Value?.ToString()?.Trim() ?? string.Empty;
            _isValidatingLookup = true;
            try
            {
                if (colName == "Col_Item_ID")
                {
                    if (string.IsNullOrWhiteSpace(entered))
                    {
                        _isCalculatingTotals = true;
                        SetRowItemAndUnitDisplay(row, 0, string.Empty, 0, string.Empty);
                        _isCalculatingTotals = false;
                        return;
                    }
                    var match = await _lookupRepo.ResolveItemAsync(entered);
                    if (match.Status == LookupMatchStatus.ExactMatch)
                    {
                        _isCalculatingTotals = true;
                        bool changed = meta.ItemId != match.NumericId;
                        SetRowItemAndUnitDisplay(row, match.NumericId, match.Name, changed ? 0 : meta.UnitId, changed ? string.Empty : row.Cells["Col_Unit_ID"].Value?.ToString());
                        _isCalculatingTotals = false;
                    }
                    else if (match.Status == LookupMatchStatus.Ambiguous)
                    {
                        Dgv_InvoiceDetails_OnF9Pressed(sender, e);
                    }
                    else
                    {
                        _isCalculatingTotals = true;
                        SetRowItemAndUnitDisplay(row, 0, string.Empty, 0, string.Empty);
                        _isCalculatingTotals = false;
                        FailGridValidation(dgv_InvoiceDetails, e.RowIndex, "Col_Item_ID", match.WarningMessage, "تحقق من الصنف");
                    }
                }
                else if (colName == "Col_Unit_ID")
                {
                    if (string.IsNullOrWhiteSpace(entered))
                    {
                        _isCalculatingTotals = true;
                        SetRowItemAndUnitDisplay(row, meta.ItemId, row.Cells["Col_Item_ID"].Value?.ToString(), 0, string.Empty);
                        _isCalculatingTotals = false;
                        return;
                    }
                    var match = await _lookupRepo.ResolveUnitAsync(meta.ItemId, entered);
                    if (match.Status == LookupMatchStatus.ExactMatch)
                    {
                        _isCalculatingTotals = true;
                        SetRowItemAndUnitDisplay(row, meta.ItemId, row.Cells["Col_Item_ID"].Value?.ToString(), match.NumericId, match.Name);
                        _isCalculatingTotals = false;
                    }
                    else if (match.Status == LookupMatchStatus.Ambiguous)
                    {
                        Dgv_InvoiceDetails_OnF9Pressed(sender, e);
                    }
                    else
                    {
                        _isCalculatingTotals = true;
                        SetRowItemAndUnitDisplay(row, meta.ItemId, row.Cells["Col_Item_ID"].Value?.ToString(), 0, string.Empty);
                        _isCalculatingTotals = false;
                        string targetCol = meta.ItemId <= 0 ? "Col_Item_ID" : "Col_Unit_ID";
                        FailGridValidation(dgv_InvoiceDetails, e.RowIndex, targetCol, match.WarningMessage, "تحقق من الوحدة");
                    }
                }
            }
            catch (Exception ex)
            {
                _isCalculatingTotals = false;
                GlobalExceptionHandler.LogError(ex, "FarmerInvoiceForm.Dgv_InvoiceDetails_CellEndEdit");
            }
            finally
            {
                _isValidatingLookup = false;
            }
        }

        private void Dgv_InvoiceDetails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Dgv_InvoiceDetails_OnF9Pressed(sender, e);
        }

        private void Dgv_InvoiceDetails_OnF9Pressed(object sender, DataGridViewCellEventArgs e)
        {
            if (_isBusy || (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit) || e.RowIndex < 0 || dgv_InvoiceDetails == null)
                return;

            var row = dgv_InvoiceDetails.Rows[e.RowIndex];
            var meta = GetLineMeta(row);
            if (meta.IsImportedFromEvaluation)
                return;

            string colName = dgv_InvoiceDetails.Columns[e.ColumnIndex].Name;
            string searchText = string.Empty;
            if (dgv_InvoiceDetails.IsCurrentCellInEditMode && dgv_InvoiceDetails.EditingControl != null)
            {
                searchText = dgv_InvoiceDetails.EditingControl.Text.Trim();
                dgv_InvoiceDetails.EndEdit();
            }

            bool hasGrossCol = dgv_InvoiceDetails.Columns.Contains("Col_Line_Gross");

            if (colName == "Col_Item_ID")
            {
                using (var search = new UniversalSearchForm("دليل الأصناف (F9)", _shipmentRepo.GetItemsSearchQuery(searchText)))
                {
                    if (search.ShowDialog(this) == DialogResult.OK && int.TryParse(search.المعرف_المختار, out int itemId))
                    {
                        bool itemChanged = (meta.ItemId != itemId);
                        bool notifyReprice = false;

                        _isCalculatingTotals = true;
                        try
                        {
                            SetRowItemAndUnitDisplay(row, itemId, search.الاسم_المختار?.Trim(), 0, string.Empty);
                            if (itemChanged)
                                notifyReprice = ClearDirectRowPricing(row, meta, hasGrossCol);
                        }
                        finally
                        {
                            _isCalculatingTotals = false;
                        }

                        if (itemChanged)
                        {
                            ApplyImportedRowVisualState();
                            CalculateInvoiceTotals();

                            if (notifyReprice)
                            {
                                MessageBox.Show(
                                    "تم تغيير الصنف لسطر مُسعّر مسبقاً.\nتم تصفير الوحدة وحقول السعر والإجمالي؛ يرجى إعادة الاختيار والتسعير.",
                                    "إعادة تسعير السطر",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            else if (colName == "Col_Unit_ID")
            {
                if (meta.ItemId <= 0)
                {
                    MessageBox.Show("يرجى اختيار الصنف أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var search = new UniversalSearchForm("دليل وحدات الصنف (F9)", _shipmentRepo.GetItemUnitsSearchQuery(meta.ItemId, searchText)))
                {
                    if (search.ShowDialog(this) == DialogResult.OK && int.TryParse(search.المعرف_المختار, out int unitId))
                    {
                        bool unitChanged = (meta.UnitId != unitId);
                        bool notifyReprice = false;

                        _isCalculatingTotals = true;
                        try
                        {
                            SetRowItemAndUnitDisplay(row, meta.ItemId, row.Cells["Col_Item_ID"].Value?.ToString(), unitId, search.الاسم_المختار?.Trim());
                            if (unitChanged)
                                notifyReprice = ClearDirectRowPricing(row, meta, hasGrossCol);
                        }
                        finally
                        {
                            _isCalculatingTotals = false;
                        }

                        if (unitChanged)
                        {
                            ApplyImportedRowVisualState();
                            CalculateInvoiceTotals();

                            if (notifyReprice)
                            {
                                MessageBox.Show(
                                    "تم تغيير الوحدة لسطر مُسعّر مسبقاً.\nتم تصفير حقول السعر والإجمالي؛ يرجى إعادة التسعير وفق الوحدة الجديدة.",
                                    "إعادة تسعير السطر",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
        }

        public override async void OnSearch()
        {
            if (_isBusy) return;

            if (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit)
            {
                MessageBox.Show("يرجى إنهاء عملية الإضافة أو التعديل (حفظ أو تراجع) قبل البحث عن فاتورة أخرى.", "تنبيه النظام", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (var search = new UniversalSearchForm("بحث في فواتير شراء المزارع (F9)", _invoiceRepo.GetInvoicesSearchQuery()))
                {
                    if (search.ShowDialog(this) == DialogResult.OK &&
                        int.TryParse(search.المعرف_المختار, out int invoiceId) && invoiceId > 0)
                    {
                        await LoadInvoiceDataAsync(invoiceId);
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "FarmerInvoiceForm.OnSearch");
                MessageBox.Show($"خطأ أثناء البحث في فواتير المزارع: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override async void OnPrint()
        {
            if (_isBusy) return;

            if (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit)
            {
                MessageBox.Show("يرجى حفظ الفاتورة أو التراجع عن التعديلات أولاً قبل الطباعة.", "تنبيه الطباعة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_loadedInvoiceId <= 0)
            {
                MessageBox.Show("يرجى استدعاء فاتورة شراء مزارع محفوظة أولاً لطباعتها.", "تنبيه الطباعة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isBusy = true;
            this.UseWaitCursor = true;
            try
            {
                List<FarmerInvoiceReportDto> reportData = await _invoiceRepo.GetFarmerInvoiceReportDataAsync(_loadedInvoiceId);
                if (reportData == null || reportData.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات تفاصيل متاحة لطباعة هذه الفاتورة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string invoiceCode = !string.IsNullOrWhiteSpace(txt_Invoice_Code?.Text)
                    ? txt_Invoice_Code.Text.Trim()
                    : reportData[0].Invoice_Code;

                string officialTitle = "فاتورة شراء مزارع";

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
                    "RPT09_FarmerInvoiceContent.rdlc",
                    "Rpt_FarmerInvoiceContent",
                    reportData,
                    officialTitle,
                    extraParams);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "FarmerInvoiceForm.OnPrint");
                MessageBox.Show($"حدث خطأ أثناء فتح تقرير فاتورة المزارع: {ex.Message}", "خطأ الطباعة", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.UseWaitCursor = false;
                _isBusy = false;
            }
        }

        private static decimal ParseDecimal(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0m;
            return decimal.TryParse(text.Trim(), out decimal val) ? val : 0m;
        }

        #endregion
    }
}
