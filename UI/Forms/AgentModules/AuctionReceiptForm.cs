using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Data;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models;
using AlRowad_ERP.Services;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    [ScreenPermission("إدارة الوكيل الوسيط", "فاتورة الحراج الفوري", SortOrder = 30)]
    public partial class AuctionReceiptForm : BaseEntryForm
    {
        private readonly AuctionReceiptRepository _repo = new AuctionReceiptRepository();
        private readonly ShipmentReceiptRepository _shipmentRepo = new ShipmentReceiptRepository();
        private readonly DirectLookupRepository _lookupRepo = new DirectLookupRepository();
        private AuctionPolicyDefaultsDto _defaults = new AuctionPolicyDefaultsDto();

        private int _currentReceiptId;
        private byte[] _currentRowVersion;
        private bool _currentIsSettled;
        private bool _currentHasBilledLines;
        private bool _hasSettlementColumns;
        private bool _isRecalculating;
        private bool _isValidatingLookup;
        private string _lastVerifiedFarmerId = string.Empty;
        private string _lastVerifiedFarmerName = string.Empty;

        public AuctionReceiptForm()
        {
            InitializeComponent();
            MainTableName = SystemConstants.Tables.Auction_Receipt_Headers;
            WireEvents();
            BindSettlementModes();
        }

        protected override bool EnableCentralizedAuditLog => false;

        protected override string GetCurrentRecordIdForAudit() =>
            _currentReceiptId > 0 ? _currentReceiptId.ToString() : string.Empty;

        protected override string GetCurrentRecordIdForLock() =>
            _currentReceiptId > 0 ? _currentReceiptId.ToString() : string.Empty;

        private void WireEvents()
        {
            Load += AuctionReceiptForm_Load;

            txtFarmerId.Leave += async (s, e) => await ValidateFarmerFieldAsync(txtFarmerId);
            txtFarmerName.Leave += async (s, e) => await ValidateFarmerFieldAsync(txtFarmerName);
            txtFarmerId.KeyDown += FarmerTextBox_KeyDown;
            txtFarmerName.KeyDown += FarmerTextBox_KeyDown;
            txtFarmerId.DoubleClick += (s, e) => OpenHeaderFarmerSearch(txtFarmerId.Text.Trim());
            txtFarmerName.DoubleClick += (s, e) => OpenHeaderFarmerSearch(txtFarmerName.Text.Trim());
            txtTotalHandling.Leave += (s, e) =>
            {
                if (!_isRecalculating && (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit))
                    UpdateFooterTotals(useManualHeaderHandling: true);
            };

            dataGridViewCellStyle3.CellValueChanged += DgvLines_CellValueChanged;
            dataGridViewCellStyle3.CellBeginEdit += DgvLines_CellBeginEdit;
            dataGridViewCellStyle3.CellEndEdit += DgvLines_CellEndEdit;
            dataGridViewCellStyle3.CellDoubleClick += DgvLines_CellDoubleClick;
            dataGridViewCellStyle3.OnF9Pressed += DgvLines_OnF9Pressed;
            dataGridViewCellStyle3.DefaultValuesNeeded += DgvLines_DefaultValuesNeeded;
            dataGridViewCellStyle3.UserDeletingRow += DgvLines_UserDeletingRow;
            dataGridViewCellStyle3.RowsRemoved += (s, e) => UpdateFooterTotals();
            dataGridViewCellStyle3.OnDuplicateRecordRequested += DgvLines_OnDuplicateRecordRequested;
            dataGridViewCellStyle3.DataError += (s, e) =>
            {
                e.ThrowException = false;
                if (e.Exception != null)
                    GlobalExceptionHandler.LogError(e.Exception, "AuctionReceiptForm.dgvLines");
            };
        }

        private void BindSettlementModes()
        {
            var modes = new List<CodeNameLookupDto>
            {
                new CodeNameLookupDto { Code = AuctionSettlementModes.Separate, Name = "وسيط الحراجات (تلقائي)" }
            };
            cmbSettlementMode.DataSource = modes;
            cmbSettlementMode.DisplayMember = "Name";
            cmbSettlementMode.ValueMember = "Code";
            cmbSettlementMode.SelectedValue = AuctionSettlementModes.Separate;
            cmbSettlementMode.Visible = false;
            lblSettlementMode.Visible = false;
        }

        private async void AuctionReceiptForm_Load(object sender, EventArgs e)
        {
            ApplyNumericFormats();
            await LoadPolicyAsync();
            ChangeFormMode(FormMode.View);
        }

        private void ApplyNumericFormats()
        {
            string amtFmt = SystemSettingsHelper.GetGridFormat(NumericCategory.AccountingAmount);
            string qtyFmt = SystemSettingsHelper.GetGridFormat(NumericCategory.SalesQuantity);
            string priceFmt = SystemSettingsHelper.GetGridFormat(NumericCategory.SalesPrice);

            colQuantity.DefaultCellStyle.Format = qtyFmt;
            colUnitPrice.DefaultCellStyle.Format = priceFmt;
            colTotalAmount.DefaultCellStyle.Format = amtFmt;
            colCommissionAmount.DefaultCellStyle.Format = amtFmt;
            colZakatAmount.DefaultCellStyle.Format = amtFmt;
            colNetToFarmer.DefaultCellStyle.Format = amtFmt;
        }

        private async Task LoadPolicyAsync()
        {
            try
            {
                _hasSettlementColumns = await _repo.HasSettlementColumnsAsync();
                _defaults = await _repo.GetAuctionPolicyDefaultsAsync();
                ApplyOverridePolicyToGrid();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionReceiptForm.LoadPolicyAsync");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(ErrorCatalog.Resolve(ex)), "تنبيه تحميل البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ApplyOverridePolicyToGrid()
        {
            bool allowOverride = _defaults != null && _defaults.AllowOverrideInInvoice;
            colCommissionAmount.ReadOnly = !allowOverride;
            colZakatAmount.ReadOnly = !allowOverride;

            string commText = _defaults != null && _defaults.FarmerCommissionValue > 0m
                ? $"{_defaults.FarmerCommissionValue:N2}{(_defaults.FarmerCommissionType == "PERCENT" ? "%" : " ثابت")}"
                : "0";
            string zakatText = _defaults != null && _defaults.ZakatValue > 0m
                ? $"{_defaults.ZakatValue:N2}{(_defaults.ZakatType == "PERCENT" ? "%" : " ثابت")}"
                : "0";
            string handText = _defaults != null && _defaults.HandlingFeeValue > 0m
                ? $"{_defaults.HandlingFeeValue:N2}{(_defaults.HandlingFeeType == "PERCENT" ? "%" : " ثابت")}"
                : "0";
            lblPolicyHint.Text = $"وكالة الرعوي ({commText}) | الزكاة ({zakatText}) | الخصم الإضافي للإجمالي ({handText}) • كتابة مباشرة أو (F9) • الحذف والتكرار بالزر الأيمن.";
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);

            bool editing = CurrentMode == FormMode.New || CurrentMode == FormMode.Edit;
            bool allowOverride = _defaults != null && _defaults.AllowOverrideInInvoice;

            txtReceiptCode.ReadOnly = true;
            txtTotalGross.ReadOnly = true;
            txtTotalCommission.ReadOnly = true;
            txtTotalZakat.ReadOnly = true;
            txtTotalHandling.ReadOnly = !(editing && allowOverride);
            txtNetPayable.ReadOnly = true;
            txtCreatedBy.ReadOnly = true;
            txtCreatedAt.ReadOnly = true;
            txtUpdatedBy.ReadOnly = true;
            txtUpdatedAt.ReadOnly = true;

            Color roBack = Color.FromArgb(245, 247, 250);
            txtReceiptCode.BackColor = roBack;
            txtTotalGross.BackColor = roBack;
            txtTotalCommission.BackColor = roBack;
            txtTotalZakat.BackColor = roBack;
            txtTotalHandling.BackColor = (editing && allowOverride) ? Color.White : roBack;
            txtNetPayable.BackColor = Color.FromArgb(236, 253, 245);
            txtCreatedBy.BackColor = roBack;
            txtCreatedAt.BackColor = roBack;
            txtUpdatedBy.BackColor = roBack;
            txtUpdatedAt.BackColor = roBack;

            bool lockHeaderForPartialBilling = editing && _currentHasBilledLines;
            txtFarmerId.ReadOnly = !editing || lockHeaderForPartialBilling;
            txtFarmerName.ReadOnly = !editing || lockHeaderForPartialBilling;
            dtpReceiptDate.Enabled = editing && !lockHeaderForPartialBilling;
            chkShowAllCustomers.Enabled = true;
            cmbSettlementMode.Enabled = editing && _hasSettlementColumns && !lockHeaderForPartialBilling;

            dataGridViewCellStyle3.Enabled = true;
            dataGridViewCellStyle3.ReadOnly = !editing;
            dataGridViewCellStyle3.AllowUserToAddRows = editing;
            dataGridViewCellStyle3.AllowUserToDeleteRows = editing;
            dataGridViewCellStyle3.DefaultCellStyle.BackColor = editing ? Color.White : SystemColors.Control;

            if (editing)
            {
                Col_Serial.ReadOnly = true;
                Col_Item_Name.ReadOnly = false;
                Col_Unit_Name.ReadOnly = false;
                Col_Buyer_Name.ReadOnly = false;
                colTotalAmount.ReadOnly = true;
                colNetToFarmer.ReadOnly = true;
                colRowStatus.ReadOnly = true;
                ApplyOverridePolicyToGrid();
            }
        }

        #region الكتابة المباشرة + الفحص الفوري + F9 (المزارع / الصنف / الوحدة / المشتري)

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9 && (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit))
            {
                if (txtFarmerId.Focused || txtFarmerName.Focused)
                {
                    OpenHeaderFarmerSearch(txtFarmerName.Focused ? txtFarmerName.Text.Trim() : txtFarmerId.Text.Trim());
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private async void FarmerTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (await ValidateFarmerFieldAsync(sender as TextBox))
                    txtVehicle.Focus();
            }
        }

        private void OpenHeaderFarmerSearch(string filterText)
        {
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit) return;
            using (var search = new UniversalSearchForm("دليل المزارعين (F9)", _lookupRepo.GetSuppliersSearchQuery(filterText)))
            {
                if (search.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                {
                    SetVerifiedFarmer(search.المعرف_المختار.Trim(), search.الاسم_المختار?.Trim() ?? string.Empty);
                }
            }
        }

        private void SetVerifiedFarmer(string id, string name)
        {
            _lastVerifiedFarmerId = id;
            _lastVerifiedFarmerName = name;
            txtFarmerId.Text = id;
            txtFarmerName.Text = name;
        }

        private bool ShouldSkipLeaveValidation()
        {
            if (_isValidatingLookup || (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit))
                return true;
            if (MainToolBar != null && MainToolBar.ContainsFocus)
                return true;
            return false;
        }

        private async Task<bool> ValidateFarmerFieldAsync(TextBox sourceBox)
        {
            if (ShouldSkipLeaveValidation() || sourceBox == null) return true;
            string entered = sourceBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(entered))
            {
                _lastVerifiedFarmerId = string.Empty;
                _lastVerifiedFarmerName = string.Empty;
                txtFarmerId.Clear();
                txtFarmerName.Clear();
                return true;
            }

            if (sourceBox == txtFarmerId && string.Equals(entered, _lastVerifiedFarmerId, StringComparison.OrdinalIgnoreCase))
                return true;
            if (sourceBox == txtFarmerName && string.Equals(entered, _lastVerifiedFarmerName, StringComparison.OrdinalIgnoreCase))
                return true;

            _isValidatingLookup = true;
            try
            {
                var match = await _lookupRepo.ResolveFarmerAsync(entered, requireIsFarmerFlag: false);
                if (match.Status == LookupMatchStatus.ExactMatch)
                {
                    SetVerifiedFarmer(match.Code, match.Name);
                    return true;
                }
                if (match.Status == LookupMatchStatus.Ambiguous)
                {
                    OpenHeaderFarmerSearch(entered);
                    return !string.IsNullOrWhiteSpace(_lastVerifiedFarmerId);
                }

                _lastVerifiedFarmerId = string.Empty;
                _lastVerifiedFarmerName = string.Empty;
                txtFarmerId.Clear();
                txtFarmerName.Clear();
                return FailValidation(sourceBox, match.WarningMessage, "تحقق من المزارع");
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionReceiptForm.ValidateFarmerFieldAsync");
                return false;
            }
            finally
            {
                _isValidatingLookup = false;
            }
        }

        private void DgvLines_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DgvLines_OnF9Pressed(sender, e);
        }

        private void DgvLines_OnF9Pressed(object sender, DataGridViewCellEventArgs e)
        {
            if ((CurrentMode != FormMode.New && CurrentMode != FormMode.Edit) || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var row = dataGridViewCellStyle3.Rows[e.RowIndex];
            if (row.Tag is bool isLocked && isLocked) return;

            string colName = dataGridViewCellStyle3.Columns[e.ColumnIndex].Name;
            string text = dataGridViewCellStyle3.IsCurrentCellInEditMode && dataGridViewCellStyle3.EditingControl != null
                ? dataGridViewCellStyle3.EditingControl.Text.Trim()
                : (row.Cells[e.ColumnIndex].Value?.ToString()?.Trim() ?? string.Empty);

            if (dataGridViewCellStyle3.IsCurrentCellInEditMode) dataGridViewCellStyle3.EndEdit();

            if (colName == "Col_Item_Name")
                OpenGridItemSearch(e.RowIndex, text);
            else if (colName == "Col_Unit_Name")
                OpenGridUnitSearch(e.RowIndex, text);
            else if (colName == "Col_Buyer_Name")
                OpenGridBuyerSearch(e.RowIndex, text);
        }

        private void OpenGridItemSearch(int rowIndex, string filter)
        {
            using (var search = new UniversalSearchForm("دليل الأصناف (F9)", _shipmentRepo.GetItemsSearchQuery(filter)))
            {
                if (search.ShowDialog(this) == DialogResult.OK && int.TryParse(search.المعرف_المختار, out int itemId))
                {
                    ApplyGridItem(dataGridViewCellStyle3.Rows[rowIndex], itemId, search.الاسم_المختار?.Trim() ?? string.Empty);
                }
            }
        }

        private void OpenGridUnitSearch(int rowIndex, string filter)
        {
            var row = dataGridViewCellStyle3.Rows[rowIndex];
            if (!int.TryParse(row.Cells[Col_Item_ID.Index].Value?.ToString(), out int itemId) || itemId <= 0)
            {
                FailGridValidation(dataGridViewCellStyle3, rowIndex, "Col_Item_Name", "يرجى اختيار الصنف أولاً قبل اختيار الوحدة.");
                return;
            }
            using (var search = new UniversalSearchForm("دليل وحدات الصنف (F9)", _shipmentRepo.GetItemUnitsSearchQuery(itemId, filter)))
            {
                if (search.ShowDialog(this) == DialogResult.OK && int.TryParse(search.المعرف_المختار, out int unitId))
                {
                    row.Cells[Col_Unit_ID.Index].Value = unitId;
                    row.Cells[Col_Unit_Name.Index].Value = search.الاسم_المختار?.Trim() ?? string.Empty;
                }
            }
        }

        private void OpenGridBuyerSearch(int rowIndex, string filter)
        {
            bool onlyAuction = !chkShowAllCustomers.Checked;
            string title = onlyAuction ? "دليل مشتري الحراج (F9)" : "دليل العملاء (F9)";
            using (var search = new UniversalSearchForm(title, _lookupRepo.GetBuyersSearchQuery(onlyAuction, filter)))
            {
                if (search.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                {
                    var row = dataGridViewCellStyle3.Rows[rowIndex];
                    row.Cells[Col_Buyer_ID.Index].Value = search.المعرف_المختار.Trim();
                    row.Cells[Col_Buyer_Name.Index].Value = search.الاسم_المختار?.Trim() ?? string.Empty;
                }
            }
        }

        private void ApplyGridItem(DataGridViewRow row, int itemId, string itemName)
        {
            int.TryParse(row.Cells[Col_Item_ID.Index].Value?.ToString(), out int oldItemId);
            _isRecalculating = true;
            row.Cells[Col_Item_ID.Index].Value = itemId;
            row.Cells[Col_Item_Name.Index].Value = itemName;
            if (oldItemId != itemId)
            {
                row.Cells[Col_Unit_ID.Index].Value = null;
                row.Cells[Col_Unit_Name.Index].Value = string.Empty;
            }
            _isRecalculating = false;
        }

        private async void DgvLines_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (_isRecalculating || _isValidatingLookup || e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit) return;

            var row = dataGridViewCellStyle3.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            string colName = dataGridViewCellStyle3.Columns[e.ColumnIndex].Name;
            if (colName != "Col_Item_Name" && colName != "Col_Unit_Name" && colName != "Col_Buyer_Name")
                return;

            string entered = row.Cells[e.ColumnIndex].Value?.ToString()?.Trim() ?? string.Empty;
            _isValidatingLookup = true;
            try
            {
                if (colName == "Col_Item_Name")
                {
                    if (string.IsNullOrWhiteSpace(entered))
                    {
                        row.Cells[Col_Item_ID.Index].Value = null;
                        row.Cells[Col_Unit_ID.Index].Value = null;
                        row.Cells[Col_Unit_Name.Index].Value = string.Empty;
                        return;
                    }
                    var match = await _lookupRepo.ResolveItemAsync(entered);
                    if (match.Status == LookupMatchStatus.ExactMatch)
                    {
                        ApplyGridItem(row, match.NumericId, match.Name);
                    }
                    else if (match.Status == LookupMatchStatus.Ambiguous)
                    {
                        OpenGridItemSearch(e.RowIndex, entered);
                    }
                    else
                    {
                        row.Cells[Col_Item_ID.Index].Value = null;
                        row.Cells[Col_Item_Name.Index].Value = string.Empty;
                        FailGridValidation(dataGridViewCellStyle3, e.RowIndex, "Col_Item_Name", match.WarningMessage, "تحقق من الصنف");
                    }
                }
                else if (colName == "Col_Unit_Name")
                {
                    if (string.IsNullOrWhiteSpace(entered))
                    {
                        row.Cells[Col_Unit_ID.Index].Value = null;
                        return;
                    }
                    int.TryParse(row.Cells[Col_Item_ID.Index].Value?.ToString(), out int itemId);
                    var match = await _lookupRepo.ResolveUnitAsync(itemId, entered);
                    if (match.Status == LookupMatchStatus.ExactMatch)
                    {
                        row.Cells[Col_Unit_ID.Index].Value = match.NumericId;
                        row.Cells[Col_Unit_Name.Index].Value = match.Name;
                    }
                    else if (match.Status == LookupMatchStatus.Ambiguous)
                    {
                        OpenGridUnitSearch(e.RowIndex, entered);
                    }
                    else
                    {
                        row.Cells[Col_Unit_ID.Index].Value = null;
                        row.Cells[Col_Unit_Name.Index].Value = string.Empty;
                        string targetCol = itemId <= 0 ? "Col_Item_Name" : "Col_Unit_Name";
                        FailGridValidation(dataGridViewCellStyle3, e.RowIndex, targetCol, match.WarningMessage, "تحقق من الوحدة");
                    }
                }
                else if (colName == "Col_Buyer_Name")
                {
                    if (string.IsNullOrWhiteSpace(entered))
                    {
                        row.Cells[Col_Buyer_ID.Index].Value = string.Empty;
                        return;
                    }
                    var match = await _lookupRepo.ResolveBuyerAsync(entered, !chkShowAllCustomers.Checked);
                    if (match.Status == LookupMatchStatus.ExactMatch)
                    {
                        row.Cells[Col_Buyer_ID.Index].Value = match.Code;
                        row.Cells[Col_Buyer_Name.Index].Value = match.Name;
                    }
                    else if (match.Status == LookupMatchStatus.Ambiguous)
                    {
                        OpenGridBuyerSearch(e.RowIndex, entered);
                    }
                    else
                    {
                        row.Cells[Col_Buyer_ID.Index].Value = string.Empty;
                        row.Cells[Col_Buyer_Name.Index].Value = string.Empty;
                        FailGridValidation(dataGridViewCellStyle3, e.RowIndex, "Col_Buyer_Name", match.WarningMessage, "تحقق من المشتري");
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionReceiptForm.DgvLines_CellEndEdit");
            }
            finally
            {
                _isValidatingLookup = false;
            }
        }

        #endregion

        public override async void OnNew()
        {
            base.OnNew();
            if (CurrentMode != FormMode.New) return;

            _currentReceiptId = 0;
            _currentRowVersion = null;
            _currentIsSettled = false;
            _currentHasBilledLines = false;
            _lastVerifiedFarmerId = string.Empty;
            _lastVerifiedFarmerName = string.Empty;
            CurrentDocumentStatus = DocumentStatus.Draft;

            dataGridViewCellStyle3.Rows.Clear();
            txtFarmerId.Clear();
            txtFarmerName.Clear();
            cmbSettlementMode.SelectedValue = AuctionSettlementModes.Aggregated;
            dtpReceiptDate.DateValue = DateTime.Today;
            txtVehicle.Clear();
            txtDriver.Clear();
            txtNotes.Clear();
            txtTotalHandling.Text = SystemSettingsHelper.Format(0m, NumericCategory.AccountingAmount);
            ClearAuditFields();
            UpdateStatusBadge("جديد (لم يُحفظ بعد)", Color.FromArgb(30, 58, 95));
            UpdateFooterTotals();

            try
            {
                _defaults = await _repo.GetAuctionPolicyDefaultsAsync();
                txtReceiptCode.Text = await _repo.GetNextReceiptCodeAsync();
                ApplyOverridePolicyToGrid();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionReceiptForm.OnNew");
            }

            txtFarmerId.Focus();
        }

        public override void OnEdit()
        {
            if (_currentReceiptId <= 0)
            {
                MessageBox.Show("يرجى البحث واختيار فاتورة حراج أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (CurrentDocumentStatus == DocumentStatus.Posted)
            {
                MessageBox.Show("لا يمكن تعديل فاتورة حراج قيدها مُرحّل. يرجى فك ترحيل القيد أولاً.", "حظر رقابي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (_currentHasBilledLines &&
                !UserSession.HasPermission(SystemConstants.Permissions.AuctionEditAfterPartialBilling, PermissionAction.Edit))
            {
                MessageBox.Show(
                    "لا يمكن تعديل فاتورة حراج تحتوي سطوراً تم تجميعها في فاتورة مشتري.\nتتطلب هذه العملية صلاحية «السماح بتعديل فاتورة الحراج بعد الإنزال منها (الأسطر غير المنزّلة فقط)».",
                    "حظر رقابي",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                return;
            }
            base.OnEdit();
        }

        public override void OnSearch()
        {
            try
            {
                using (var search = new UniversalSearchForm("بحث فواتير الحراج الفوري", _repo.GetReceiptsSearchQuery()))
                {
                    if (search.ShowDialog(this) == DialogResult.OK && int.TryParse(search.المعرف_المختار, out int id))
                    {
                        _ = LoadReceiptAsync(id);
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionReceiptForm.OnSearch");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(ErrorCatalog.Resolve(ex)), "خطأ بحث", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override string NavigationOrderColumn => "Receipt_ID";
        protected override string NavigationWhereClause => "ISNULL(Is_Deleted, 0) = 0";
        protected override string CurrentNavigationRecordId => _currentReceiptId > 0 ? _currentReceiptId.ToString() : string.Empty;

        protected override async Task<bool> LoadRecordByIdAsync(object recordId)
        {
            if (recordId == null || !int.TryParse(recordId.ToString(), out int id) || id <= 0)
                return false;
            await LoadReceiptAsync(id);
            return true;
        }

        private async Task LoadReceiptAsync(int receiptId)
        {
            try
            {
                var dto = await _repo.GetReceiptDetailsAsync(receiptId);
                if (dto == null)
                {
                    MessageBox.Show("فاتورة الحراج غير موجودة أو محذوفة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _currentReceiptId = dto.ReceiptId;
                _currentRowVersion = dto.RowVersion;
                _currentIsSettled = dto.IsSettled;
                _currentHasBilledLines = dto.Lines.Any(l => l.IsBilledToBuyer);
                CurrentDocumentStatus = dto.IsJournalPosted ? DocumentStatus.Posted : DocumentStatus.Draft;

                txtReceiptCode.Text = dto.ReceiptCode;
                dtpReceiptDate.DateValue = dto.ReceiptDate;
                SetVerifiedFarmer(dto.FarmerId, dto.FarmerName);
                cmbSettlementMode.SelectedValue = AuctionSettlementModes.Separate;
                txtVehicle.Text = dto.VehicleNumber;
                txtDriver.Text = dto.DriverName;
                txtNotes.Text = dto.Notes;

                _isRecalculating = true;
                dataGridViewCellStyle3.Rows.Clear();
                foreach (var line in dto.Lines)
                {
                    int idx = dataGridViewCellStyle3.Rows.Add();
                    var row = dataGridViewCellStyle3.Rows[idx];
                    row.Cells[Col_Item_ID.Index].Value = line.ItemId;
                    row.Cells[Col_Item_Name.Index].Value = line.ItemName;
                    row.Cells[Col_Unit_ID.Index].Value = line.UnitId;
                    row.Cells[Col_Unit_Name.Index].Value = line.UnitName;
                    row.Cells[Col_Buyer_ID.Index].Value = line.BuyerId;
                    row.Cells[Col_Buyer_Name.Index].Value = line.BuyerName;
                    row.Cells[colQuantity.Index].Value = line.Quantity;
                    row.Cells[colUnitPrice.Index].Value = line.UnitPrice;
                    row.Cells[colTotalAmount.Index].Value = line.TotalAmount;
                    row.Cells[colCommissionAmount.Index].Value = line.CommissionAmount;
                    row.Cells[colZakatAmount.Index].Value = line.ZakatAmount;
                    row.Cells[colNetToFarmer.Index].Value = line.NetToFarmer;
                    row.Cells[colRowStatus.Index].Value = line.IsBilledToBuyer ? "مجمّع لمشتري" : "مفتوح";
                    bool rowLocked = line.IsBilledToBuyer;
                    row.Tag = rowLocked;
                    if (rowLocked)
                    {
                        row.ReadOnly = true;
                        row.DefaultCellStyle.BackColor = Color.FromArgb(243, 244, 246);
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(107, 114, 128);
                    }
                }
                _isRecalculating = false;

                txtTotalHandling.Text = SystemSettingsHelper.Format(dto.TotalHandlingFee, NumericCategory.AccountingAmount);
                txtCreatedBy.Text = dto.CreatedByName ?? string.Empty;
                txtCreatedAt.Text = dto.CreatedAt.HasValue ? dto.CreatedAt.Value.ToString("dd/MM/yyyy HH:mm") : string.Empty;
                txtUpdatedBy.Text = dto.UpdatedByName ?? string.Empty;
                txtUpdatedAt.Text = dto.UpdatedAt.HasValue ? dto.UpdatedAt.Value.ToString("dd/MM/yyyy HH:mm") : string.Empty;

                UpdateFooterTotals(useManualHeaderHandling: true);
                string statusText = dto.IsSettled
                    ? $"مسوّى للمزارع{(dto.LedgerJournalId.HasValue ? $" | قيد #{dto.LedgerJournalId}" : string.Empty)}{(dto.IsJournalPosted ? " (مرحّل)" : " (مسوّدة)")}"
                    : (_currentHasBilledLines ? "مجمّع لمشتري" : "مفتوح (غير مسوّى)");
                Color statusColor = dto.IsSettled ? Color.FromArgb(21, 128, 61) : Color.FromArgb(180, 83, 9);
                UpdateStatusBadge(statusText, statusColor);

                ChangeFormMode(FormMode.RecordSelected);
            }
            catch (Exception ex)
            {
                _isRecalculating = false;
                GlobalExceptionHandler.LogError(ex, "AuctionReceiptForm.LoadReceiptAsync");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(ErrorCatalog.Resolve(ex)), "خطأ تحميل", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvLines_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            e.Row.Cells[colQuantity.Index].Value = 0m;
            e.Row.Cells[colUnitPrice.Index].Value = 0m;
            e.Row.Cells[colTotalAmount.Index].Value = 0m;
            e.Row.Cells[colCommissionAmount.Index].Value = 0m;
            e.Row.Cells[colZakatAmount.Index].Value = 0m;
            e.Row.Cells[colNetToFarmer.Index].Value = 0m;
            e.Row.Cells[colRowStatus.Index].Value = "جديد";
            e.Row.Tag = false;
        }

        private void DgvLines_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridViewCellStyle3.Rows.Count) return;
            var row = dataGridViewCellStyle3.Rows[e.RowIndex];
            if (row.Tag is bool isLocked && isLocked)
                e.Cancel = true;
        }

        private void DgvLines_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit)
            {
                e.Cancel = true;
                return;
            }
            if (e.Row?.Tag is bool isLocked && isLocked)
            {
                e.Cancel = true;
                MessageBox.Show("لا يمكن حذف سطر مسوّى للمزارع أو مجمّع في فاتورة مشتري.", "سطر مقفل", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void DgvLines_OnDuplicateRecordRequested(object sender, DataGridViewRowEventArgs e)
        {
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit) return;
            if (e?.Row == null || e.Row.IsNewRow) return;

            var src = e.Row;
            int insertIndex = Math.Min(src.Index + 1, dataGridViewCellStyle3.AllowUserToAddRows ? Math.Max(0, dataGridViewCellStyle3.Rows.Count - 1) : dataGridViewCellStyle3.Rows.Count);

            _isRecalculating = true;
            try
            {
                dataGridViewCellStyle3.Rows.Insert(insertIndex, 1);
                var copy = dataGridViewCellStyle3.Rows[insertIndex];
                copy.Cells[Col_Item_ID.Index].Value = src.Cells[Col_Item_ID.Index].Value;
                copy.Cells[Col_Item_Name.Index].Value = src.Cells[Col_Item_Name.Index].Value;
                copy.Cells[Col_Unit_ID.Index].Value = src.Cells[Col_Unit_ID.Index].Value;
                copy.Cells[Col_Unit_Name.Index].Value = src.Cells[Col_Unit_Name.Index].Value;
                copy.Cells[Col_Buyer_ID.Index].Value = src.Cells[Col_Buyer_ID.Index].Value;
                copy.Cells[Col_Buyer_Name.Index].Value = src.Cells[Col_Buyer_Name.Index].Value;
                copy.Cells[colQuantity.Index].Value = src.Cells[colQuantity.Index].Value;
                copy.Cells[colUnitPrice.Index].Value = src.Cells[colUnitPrice.Index].Value;
                copy.Cells[colTotalAmount.Index].Value = src.Cells[colTotalAmount.Index].Value;
                copy.Cells[colCommissionAmount.Index].Value = src.Cells[colCommissionAmount.Index].Value;
                copy.Cells[colZakatAmount.Index].Value = src.Cells[colZakatAmount.Index].Value;
                copy.Cells[colNetToFarmer.Index].Value = src.Cells[colNetToFarmer.Index].Value;
                copy.Cells[colRowStatus.Index].Value = "جديد";
                copy.Tag = false;
            }
            finally
            {
                _isRecalculating = false;
            }

            UpdateFooterTotals();
        }

        private void DgvLines_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_isRecalculating || e.RowIndex < 0) return;
            if (e.ColumnIndex != colQuantity.Index &&
                e.ColumnIndex != colUnitPrice.Index &&
                e.ColumnIndex != colCommissionAmount.Index &&
                e.ColumnIndex != colZakatAmount.Index)
                return;

            var row = dataGridViewCellStyle3.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            decimal qty = ParseDec(row.Cells[colQuantity.Index].Value);
            decimal price = ParseDec(row.Cells[colUnitPrice.Index].Value);
            bool manualEdit = (e.ColumnIndex == colCommissionAmount.Index || e.ColumnIndex == colZakatAmount.Index)
                              && _defaults != null && _defaults.AllowOverrideInInvoice;

            try
            {
                var priced = AuctionPricingEngine.CalculateSaleLine(
                    qty,
                    price,
                    _defaults,
                    overrideAmounts: manualEdit,
                    manualCommission: ParseDec(row.Cells[colCommissionAmount.Index].Value),
                    manualHandlingFee: 0m,
                    manualZakat: ParseDec(row.Cells[colZakatAmount.Index].Value));

                _isRecalculating = true;
                row.Cells[colTotalAmount.Index].Value = priced.GrossTotal;
                row.Cells[colCommissionAmount.Index].Value = priced.CommissionAmount;
                row.Cells[colZakatAmount.Index].Value = priced.ZakatAmount;
                row.Cells[colNetToFarmer.Index].Value = priced.NetToFarmer;
                _isRecalculating = false;
                UpdateFooterTotals();
            }
            catch (InvalidOperationException ex)
            {
                _isRecalculating = false;
                FailGridValidation(dataGridViewCellStyle3, e.RowIndex, dataGridViewCellStyle3.Columns[e.ColumnIndex].Name, ex.Message, "تنبيه تسعير");
            }
        }

        private void UpdateFooterTotals(bool useManualHeaderHandling = false)
        {
            decimal gross = 0m, comm = 0m, zakat = 0m;
            foreach (DataGridViewRow row in dataGridViewCellStyle3.Rows)
            {
                if (row.IsNewRow) continue;
                gross += ParseDec(row.Cells[colTotalAmount.Index].Value);
                comm += ParseDec(row.Cells[colCommissionAmount.Index].Value);
                zakat += ParseDec(row.Cells[colZakatAmount.Index].Value);
            }

            decimal headerHandling;
            if (useManualHeaderHandling || (_defaults != null && _defaults.AllowOverrideInInvoice && ParseDec(txtTotalHandling.Text) > 0m))
            {
                headerHandling = Math.Max(0m, ParseDec(txtTotalHandling.Text));
            }
            else
            {
                headerHandling = _defaults != null
                    ? AuctionPricingEngine.CalculateConfiguredAmount(gross, _defaults.HandlingFeeValue, _defaults.HandlingFeeType)
                    : 0m;
            }

            decimal net = gross - comm - zakat - headerHandling;

            _isRecalculating = true;
            txtTotalGross.Text = SystemSettingsHelper.Format(gross, NumericCategory.AccountingAmount);
            txtTotalCommission.Text = SystemSettingsHelper.Format(comm, NumericCategory.AccountingAmount);
            txtTotalZakat.Text = SystemSettingsHelper.Format(zakat, NumericCategory.AccountingAmount);
            txtTotalHandling.Text = SystemSettingsHelper.Format(headerHandling, NumericCategory.AccountingAmount);
            txtNetPayable.Text = SystemSettingsHelper.Format(net, NumericCategory.AccountingAmount);
            _isRecalculating = false;
        }

        private void ClearAuditFields()
        {
            txtCreatedBy.Clear();
            txtCreatedAt.Clear();
            txtUpdatedBy.Clear();
            txtUpdatedAt.Clear();
        }

        private void UpdateStatusBadge(string text, Color foreColor)
        {
            lblStatusBadge.Text = $"الحالة: {text}";
            lblStatusBadge.ForeColor = foreColor;
        }

        protected override bool ValidateFields(Control parent)
        {
            this.Validate();
            dataGridViewCellStyle3.EndEdit();

            if (string.IsNullOrWhiteSpace(_lastVerifiedFarmerId))
                return FailValidation(txtFarmerId, "يرجى إدخال أو اختيار المزارع (الرعوي) عبر الكتابة المباشرة أو (F9).");

            int validLines = 0;
            int lockedLines = 0;
            for (int i = 0; i < dataGridViewCellStyle3.Rows.Count; i++)
            {
                var row = dataGridViewCellStyle3.Rows[i];
                if (row.IsNewRow) continue;
                if (row.Tag is bool isLocked && isLocked)
                {
                    lockedLines++;
                    continue;
                }

                int.TryParse(row.Cells[Col_Item_ID.Index].Value?.ToString(), out int itemId);
                string itemName = row.Cells[Col_Item_Name.Index].Value?.ToString()?.Trim() ?? string.Empty;
                int.TryParse(row.Cells[Col_Unit_ID.Index].Value?.ToString(), out int unitId);
                string unitName = row.Cells[Col_Unit_Name.Index].Value?.ToString()?.Trim() ?? string.Empty;
                string buyerId = row.Cells[Col_Buyer_ID.Index].Value?.ToString()?.Trim() ?? string.Empty;
                string buyerName = row.Cells[Col_Buyer_Name.Index].Value?.ToString()?.Trim() ?? string.Empty;
                decimal qty = ParseDec(row.Cells[colQuantity.Index].Value);
                decimal price = ParseDec(row.Cells[colUnitPrice.Index].Value);

                bool isCompletelyBlank = itemId <= 0 && string.IsNullOrWhiteSpace(itemName)
                    && unitId <= 0 && string.IsNullOrWhiteSpace(unitName)
                    && string.IsNullOrWhiteSpace(buyerId) && string.IsNullOrWhiteSpace(buyerName)
                    && qty <= 0m && price <= 0m;
                if (isCompletelyBlank) continue;

                int rowNum = i + 1;
                string itemLabel = !string.IsNullOrWhiteSpace(itemName) ? $" (الصنف: {itemName})" : string.Empty;
                if (itemId <= 0) return FailGridValidation(dataGridViewCellStyle3, i, "Col_Item_Name", $"السطر ({rowNum}){itemLabel}: يرجى إدخال أو اختيار الصنف (F9).");
                if (unitId <= 0) return FailGridValidation(dataGridViewCellStyle3, i, "Col_Unit_Name", $"السطر ({rowNum}){itemLabel}: يرجى إدخال أو اختيار الوحدة (F9).");
                if (string.IsNullOrWhiteSpace(buyerId)) return FailGridValidation(dataGridViewCellStyle3, i, "Col_Buyer_Name", $"السطر ({rowNum}){itemLabel}: يرجى إدخال أو اختيار المشتري (F9).");
                if (qty <= 0m) return FailGridValidation(dataGridViewCellStyle3, i, "colQuantity", $"السطر ({rowNum}){itemLabel}: الكمية غير مدخلة أو تساوي صفراً.");
                if (price <= 0m) return FailGridValidation(dataGridViewCellStyle3, i, "colUnitPrice", $"السطر ({rowNum}){itemLabel}: سعر الوحدة غير مدخل أو يساوي صفراً.");
                validLines++;
            }

            if (validLines + lockedLines == 0)
            {
                MessageBox.Show("يرجى إدخال سطر بيع واحد على الأقل في الجدول.", "بيانات ناقصة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefocusGridCellAsync(dataGridViewCellStyle3, 0, "Col_Item_Name");
                return false;
            }

            return ValidateFinancialPeriodBeforeSave(dtpReceiptDate.DateValue);
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
            var lines = new List<AuctionSaleLineDto>();
            foreach (DataGridViewRow row in dataGridViewCellStyle3.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Tag is bool isLocked && isLocked) continue;

                int.TryParse(row.Cells[Col_Item_ID.Index].Value?.ToString(), out int itemId);
                string buyerId = row.Cells[Col_Buyer_ID.Index].Value?.ToString()?.Trim() ?? string.Empty;
                if (itemId <= 0 && string.IsNullOrWhiteSpace(buyerId)) continue;

                lines.Add(new AuctionSaleLineDto
                {
                    ItemId = itemId,
                    UnitId = row.Cells[Col_Unit_ID.Index].Value != null ? Convert.ToInt32(row.Cells[Col_Unit_ID.Index].Value) : 0,
                    BuyerId = buyerId,
                    Quantity = ParseDec(row.Cells[colQuantity.Index].Value),
                    UnitPrice = ParseDec(row.Cells[colUnitPrice.Index].Value),
                    CommissionAmount = ParseDec(row.Cells[colCommissionAmount.Index].Value),
                    ZakatAmount = ParseDec(row.Cells[colZakatAmount.Index].Value),
                    HandlingFee = 0m
                });
            }

            var model = new AuctionReceiptSaveModel
            {
                ReceiptId = _currentReceiptId,
                ReceiptCode = txtReceiptCode.Text.Trim(),
                ReceiptDate = dtpReceiptDate.DateValue,
                FarmerId = _lastVerifiedFarmerId,
                VehicleNumber = txtVehicle.Text.Trim(),
                DriverName = txtDriver.Text.Trim(),
                SettlementMode = cmbSettlementMode.SelectedValue?.ToString() ?? AuctionSettlementModes.Aggregated,
                TotalHandlingFee = Math.Max(0m, ParseDec(txtTotalHandling.Text)),
                Notes = txtNotes.Text.Trim(),
                UserId = GetEffectiveUserId(),
                RowVersion = _currentRowVersion,
                Lines = lines
            };

            bool isNew = CurrentMode == FormMode.New || _currentReceiptId <= 0;
            bool allowPartialEdit = UserSession.HasPermission(SystemConstants.Permissions.AuctionEditAfterPartialBilling, PermissionAction.Edit);
            var result = await _repo.SaveReceiptTransactionAsync(model, isNew, transaction, allowPartialEdit);
            _currentReceiptId = result.ReceiptId;
            txtReceiptCode.Text = result.ReceiptCode;
            return true;
        }

        protected override async void RefreshData()
        {
            if (_currentReceiptId > 0)
                await LoadReceiptAsync(_currentReceiptId);
        }

        protected override async void OnPrint()
        {
            if (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit)
            {
                MessageBox.Show("يرجى حفظ فاتورة الحراج أو التراجع عن التعديلات أولاً قبل الطباعة.", "تنبيه الطباعة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_currentReceiptId <= 0)
            {
                MessageBox.Show("يرجى استدعاء فاتورة حراج محفوظة أولاً لطباعتها.", "تنبيه الطباعة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UseWaitCursor = true;
            try
            {
                var reportData = await _repo.GetReceiptReportDataAsync(_currentReceiptId);
                if (reportData == null || reportData.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات متاحة لطباعة هذه الفاتورة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                await AlRowad_ERP.Reports.Form.Frm_ReportViewer.OpenDynamicMasterReportTabAsync(
                    "RPT15_AuctionReceiptContent.rdlc",
                    "Rpt_AuctionReceiptContent",
                    reportData,
                    $"فاتورة حراج فوري - {reportData[0].Receipt_Code}");
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionReceiptForm.OnPrint");
                MessageBox.Show($"حدث خطأ أثناء فتح تقرير فاتورة الحراج: {ex.Message}", "خطأ الطباعة", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        protected override async Task<bool> ExecuteDeleteFromDatabaseAsync(SqlTransaction transaction)
        {
            if (_currentReceiptId <= 0) return false;
            await _repo.SoftDeleteReceiptTransactionAsync(_currentReceiptId, _currentRowVersion, GetEffectiveUserId(), transaction);
            return true;
        }

        protected override async Task OnAfterDeleteAsync()
        {
            _currentReceiptId = 0;
            _currentRowVersion = null;
            _currentIsSettled = false;
            _currentHasBilledLines = false;
            _lastVerifiedFarmerId = string.Empty;
            _lastVerifiedFarmerName = string.Empty;
            dataGridViewCellStyle3.Rows.Clear();
            txtTotalHandling.Text = SystemSettingsHelper.Format(0m, NumericCategory.AccountingAmount);
            ClearAuditFields();
            UpdateFooterTotals();
            UpdateStatusBadge("عرض", Color.FromArgb(30, 58, 95));
            await base.OnAfterDeleteAsync();
        }

        private static decimal ParseDec(object value)
        {
            if (value == null) return 0m;
            if (value is decimal d) return d;
            return decimal.TryParse(value.ToString(), out decimal parsed) ? parsed : 0m;
        }
    }
}
