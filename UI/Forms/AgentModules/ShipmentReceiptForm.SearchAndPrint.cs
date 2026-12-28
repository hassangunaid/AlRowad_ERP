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
    public partial class ShipmentReceiptForm
    {
        #region البحث (F9 والبحث العام والطباعة RDLC)

        internal override void OnF9Pressed()
        {
            if (_isBusy || (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit)) return;

            if (txt_Driver_Name != null && txt_Driver_Name.Focused)
            {
                _ = OpenDriverSearchAsync();
            }
        }

        private void txt_Driver_Name_DoubleClick(object sender, EventArgs e)
        {
            if (!_isBusy && (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit))
                _ = OpenDriverSearchAsync();
        }

        private async Task OpenDriverSearchAsync()
        {
            try
            {
                using (var search = new UniversalSearchForm("دليل السائقين (F9)", _shipmentRepo.GetDriversSearchQuery()))
                {
                    if (search.ShowDialog(this) == DialogResult.OK &&
                        int.TryParse(search.المعرف_المختار, out int driverId))
                    {
                        var info = await _shipmentRepo.GetDriverQuickInfoAsync(driverId);
                        txt_Driver_Name.Text = !string.IsNullOrWhiteSpace(info.DriverName) ? info.DriverName : search.الاسم_المختار;
                        if (txt_Driver_Phone != null && !string.IsNullOrWhiteSpace(info.PhoneNumber))
                            txt_Driver_Phone.Text = info.PhoneNumber;

                        txt_Vehicle_Number?.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentReceiptForm.OpenDriverSearchAsync");
            }
        }

        private void dgv_Details_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Dgv_Details_OnF9Pressed(sender, e);
        }

        private void Dgv_Details_OnF9Pressed(object sender, DataGridViewCellEventArgs e)
        {
            if (_isBusy || (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit) || e.RowIndex < 0 || dgv_Details == null)
                return;

            var row = dgv_Details.Rows[e.RowIndex];
            if (GetRowMeta(row).IsInvoiced)
            {
                MessageBox.Show("هذا السطر مفوتر ومقفل ولا يمكن تغييره.", "سطر مفوتر", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string colName = dgv_Details.Columns[e.ColumnIndex].Name;

            string searchText = string.Empty;
            if (dgv_Details.IsCurrentCellInEditMode && dgv_Details.EditingControl != null)
            {
                searchText = dgv_Details.EditingControl.Text.Trim();
                dgv_Details.EndEdit();
            }
            else if (dgv_Details.CurrentCell?.Value != null)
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

        private async void Dgv_Details_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (_isBusy || _isHandlingGridCalculation || _isValidatingLookup || e.RowIndex < 0 || e.ColumnIndex < 0 || dgv_Details == null)
                return;
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit)
                return;

            var row = dgv_Details.Rows[e.RowIndex];
            if (row.IsNewRow || GetRowMeta(row).IsInvoiced) return;

            string colName = dgv_Details.Columns[e.ColumnIndex].Name;
            if (colName != "Col_Farmer_Name" && colName != "Col_Item_Name" && colName != "Col_Unit_Name")
                return;

            string entered = row.Cells[e.ColumnIndex].Value?.ToString()?.Trim() ?? string.Empty;
            _isValidatingLookup = true;
            try
            {
                if (colName == "Col_Farmer_Name")
                {
                    if (string.IsNullOrWhiteSpace(entered))
                    {
                        row.Cells["Col_Farmer_ID"].Value = string.Empty;
                        return;
                    }
                    var match = await _lookupRepo.ResolveFarmerAsync(entered, requireIsFarmerFlag: true);
                    if (match.Status == LookupMatchStatus.ExactMatch)
                    {
                        _isHandlingGridCalculation = true;
                        row.Cells["Col_Farmer_ID"].Value = match.Code;
                        row.Cells["Col_Farmer_Name"].Value = match.Name;
                        _isHandlingGridCalculation = false;
                    }
                    else if (match.Status == LookupMatchStatus.Ambiguous)
                    {
                        OpenFarmerSearch(e.RowIndex, entered);
                    }
                    else
                    {
                        _isHandlingGridCalculation = true;
                        row.Cells["Col_Farmer_ID"].Value = string.Empty;
                        row.Cells["Col_Farmer_Name"].Value = string.Empty;
                        _isHandlingGridCalculation = false;
                        FailGridValidation(dgv_Details, e.RowIndex, "Col_Farmer_Name", match.WarningMessage, "تحقق من المزارع");
                    }
                }
                else if (colName == "Col_Item_Name")
                {
                    if (string.IsNullOrWhiteSpace(entered))
                    {
                        row.Cells["Col_Item_ID"].Value = null;
                        row.Cells["Col_Unit_ID"].Value = null;
                        if (dgv_Details.Columns.Contains("Col_Unit_Name"))
                            row.Cells["Col_Unit_Name"].Value = string.Empty;
                        return;
                    }
                    var match = await _lookupRepo.ResolveItemAsync(entered);
                    if (match.Status == LookupMatchStatus.ExactMatch)
                    {
                        string oldItemId = row.Cells["Col_Item_ID"].Value?.ToString()?.Trim() ?? string.Empty;
                        _isHandlingGridCalculation = true;
                        row.Cells["Col_Item_ID"].Value = match.NumericId;
                        row.Cells["Col_Item_Name"].Value = match.Name;
                        if (!string.Equals(oldItemId, match.NumericId.ToString(), StringComparison.OrdinalIgnoreCase))
                        {
                            row.Cells["Col_Unit_ID"].Value = null;
                            if (dgv_Details.Columns.Contains("Col_Unit_Name"))
                                row.Cells["Col_Unit_Name"].Value = string.Empty;
                        }
                        _isHandlingGridCalculation = false;
                    }
                    else if (match.Status == LookupMatchStatus.Ambiguous)
                    {
                        OpenItemSearch(e.RowIndex, entered);
                    }
                    else
                    {
                        _isHandlingGridCalculation = true;
                        row.Cells["Col_Item_ID"].Value = null;
                        row.Cells["Col_Item_Name"].Value = string.Empty;
                        _isHandlingGridCalculation = false;
                        FailGridValidation(dgv_Details, e.RowIndex, "Col_Item_Name", match.WarningMessage, "تحقق من الصنف");
                    }
                }
                else if (colName == "Col_Unit_Name")
                {
                    if (string.IsNullOrWhiteSpace(entered))
                    {
                        row.Cells["Col_Unit_ID"].Value = null;
                        return;
                    }
                    int.TryParse(row.Cells["Col_Item_ID"].Value?.ToString(), out int itemId);
                    var match = await _lookupRepo.ResolveUnitAsync(itemId, entered);
                    if (match.Status == LookupMatchStatus.ExactMatch)
                    {
                        _isHandlingGridCalculation = true;
                        row.Cells["Col_Unit_ID"].Value = match.NumericId;
                        row.Cells["Col_Unit_Name"].Value = match.Name;
                        _isHandlingGridCalculation = false;
                    }
                    else if (match.Status == LookupMatchStatus.Ambiguous)
                    {
                        OpenUnitSearch(e.RowIndex, entered);
                    }
                    else
                    {
                        _isHandlingGridCalculation = true;
                        row.Cells["Col_Unit_ID"].Value = null;
                        row.Cells["Col_Unit_Name"].Value = string.Empty;
                        _isHandlingGridCalculation = false;
                        string targetCol = itemId <= 0 ? "Col_Item_Name" : "Col_Unit_Name";
                        FailGridValidation(dgv_Details, e.RowIndex, targetCol, match.WarningMessage, "تحقق من الوحدة");
                    }
                }
            }
            catch (Exception ex)
            {
                _isHandlingGridCalculation = false;
                GlobalExceptionHandler.LogError(ex, "ShipmentReceiptForm.Dgv_Details_CellEndEdit");
            }
            finally
            {
                _isValidatingLookup = false;
            }
        }

        private void OpenFarmerSearch(int rowIndex, string searchText)
        {
            using (var search = new UniversalSearchForm("دليل المزارعين (F9)", _shipmentRepo.GetFarmersSearchQuery(searchText)))
            {
                if (search.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                {
                    _isHandlingGridCalculation = true;
                    try
                    {
                        dgv_Details.Rows[rowIndex].Cells["Col_Farmer_ID"].Value = search.المعرف_المختار.Trim();
                        dgv_Details.Rows[rowIndex].Cells["Col_Farmer_Name"].Value = search.الاسم_المختار?.Trim() ?? string.Empty;
                    }
                    finally
                    {
                        _isHandlingGridCalculation = false;
                    }
                }
            }
        }

        private void OpenItemSearch(int rowIndex, string searchText)
        {
            using (var search = new UniversalSearchForm("دليل الأصناف (F9)", _shipmentRepo.GetItemsSearchQuery(searchText)))
            {
                if (search.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                {
                    var row = dgv_Details.Rows[rowIndex];
                    string oldItemId = row.Cells["Col_Item_ID"].Value?.ToString()?.Trim() ?? string.Empty;
                    string newItemId = search.المعرف_المختار.Trim();
                    bool itemChanged = !string.Equals(oldItemId, newItemId, StringComparison.OrdinalIgnoreCase);
                    bool notifyReprice = false;

                    _isHandlingGridCalculation = true;
                    try
                    {
                        row.Cells["Col_Item_ID"].Value = newItemId;
                        row.Cells["Col_Item_Name"].Value = search.الاسم_المختار?.Trim() ?? string.Empty;

                        if (itemChanged)
                        {
                            row.Cells["Col_Unit_ID"].Value = null;
                            if (dgv_Details.Columns.Contains("Col_Unit_Name"))
                                row.Cells["Col_Unit_Name"].Value = string.Empty;

                            notifyReprice = ClearPricingIfPriced(row);
                        }
                    }
                    finally
                    {
                        _isHandlingGridCalculation = false;
                    }

                    if (itemChanged)
                    {
                        ApplyShipmentRowVisualState(dgv_Details);
                        CalculateGridTotals();

                        if (notifyReprice)
                        {
                            MessageBox.Show(
                                "تم تغيير الصنف لسطر مُسعّر مسبقاً.\nتم تصفير الوحدة وحقلي السعر والإجمالي؛ يرجى إعادة الاختيار والتسعير.",
                                "إعادة تسعير السطر",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                    }
                }
            }
        }

        private void OpenUnitSearch(int rowIndex, string searchText)
        {
            var row = dgv_Details.Rows[rowIndex];
            var itemIdObj = row.Cells["Col_Item_ID"].Value;
            if (itemIdObj == null || !int.TryParse(itemIdObj.ToString(), out int itemId) || itemId <= 0)
            {
                MessageBox.Show("يرجى اختيار الصنف أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var search = new UniversalSearchForm("دليل وحدات الصنف (F9)", _shipmentRepo.GetItemUnitsSearchQuery(itemId, searchText)))
            {
                if (search.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                {
                    string oldUnitId = row.Cells["Col_Unit_ID"].Value?.ToString()?.Trim() ?? string.Empty;
                    string newUnitId = search.المعرف_المختار.Trim();
                    bool unitChanged = !string.Equals(oldUnitId, newUnitId, StringComparison.OrdinalIgnoreCase);
                    bool notifyReprice = false;

                    _isHandlingGridCalculation = true;
                    try
                    {
                        row.Cells["Col_Unit_ID"].Value = newUnitId;
                        if (dgv_Details.Columns.Contains("Col_Unit_Name"))
                            row.Cells["Col_Unit_Name"].Value = search.الاسم_المختار?.Trim() ?? string.Empty;

                        if (unitChanged)
                            notifyReprice = ClearPricingIfPriced(row);
                    }
                    finally
                    {
                        _isHandlingGridCalculation = false;
                    }

                    if (unitChanged)
                    {
                        ApplyShipmentRowVisualState(dgv_Details);
                        CalculateGridTotals();

                        if (notifyReprice)
                        {
                            MessageBox.Show(
                                "تم تغيير الوحدة لسطر مُسعّر مسبقاً.\nتم تصفير حقلي السعر والإجمالي؛ يرجى إعادة التسعير وفق الوحدة الجديدة.",
                                "إعادة تسعير السطر",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                    }
                }
            }
        }

        public override async void OnSearch()
        {
            if (_isBusy) return;

            try
            {
                using (var search = new UniversalSearchForm("بحث في بيانات الحمولات (F9)", _shipmentRepo.GetShipmentsSearchQuery()))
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
                GlobalExceptionHandler.LogError(ex, "ShipmentReceiptForm.OnSearch");
                MessageBox.Show($"خطأ أثناء البحث في الحمولات: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override async void OnPrint()
        {
            if (_isBusy) return;

            if (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit)
            {
                MessageBox.Show("يرجى حفظ الحمولة أو التراجع عن التعديلات أولاً قبل الطباعة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                List<ShipmentReceiptReportDto> reportData = await _shipmentRepo.GetShipmentReportDataAsync(_loadedShipmentId);
                if (reportData == null || reportData.Count == 0)
                {
                    MessageBox.Show("لا توجد سطور تفاصيل في هذه الحمولة لطباعتها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string officialTitle = "كشف تحميل الحمولة";
                string tabTitle = $"حمولة رقم: {txt_Shipment_Code.Text.Trim()}";

                var extraParams = new Dictionary<string, string>
                {
                    ["ShipmentCode"] = txt_Shipment_Code.Text?.Trim() ?? string.Empty,
                    ["ReceiptDate"] = dtp_Receipt_Date != null ? dtp_Receipt_Date.DateValue.ToString("yyyy/MM/dd") : string.Empty,
                    ["StatusName"] = Status_Code?.Text ?? string.Empty,
                    ["DriverName"] = txt_Driver_Name.Text?.Trim() ?? string.Empty,
                    ["VehicleNumber"] = txt_Vehicle_Number.Text?.Trim() ?? string.Empty,
                    ["DriverPhone"] = txt_Driver_Phone.Text?.Trim() ?? string.Empty,
                    ["Notes"] = txt_Notes.Text?.Trim() ?? string.Empty,
                    ["TabTitle"] = tabTitle
                };

                await Frm_ReportViewer.OpenDynamicMasterReportTabAsync(
                    "RPT07_ShipmentContent.rdlc",
                    "Rpt_ShipmentReceipt",
                    reportData,
                    officialTitle,
                    extraParams);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentReceiptForm.OnPrint");
                MessageBox.Show($"حدث خطأ أثناء فتح تقرير الحمولة: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void ApplyReceiptToolbarPolicy()
        {
            var toolBar = this.MainToolBar ?? this.AlRowadToolBar;
            if (toolBar == null) return;

            if (toolBar.btn_Delete != null)
            {
                toolBar.btn_Delete.Visible = false;
                toolBar.btn_Delete.Enabled = false;
            }
        }

        #endregion
    }
}
