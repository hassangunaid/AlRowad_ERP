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
    [ScreenPermission("إدارة الوكيل الوسيط", "تجميع الحراجات", SortOrder = 31)]
    public partial class AuctionSalesDetails : BaseEntryForm
    {
        private readonly AuctionReceiptRepository _receiptRepo = new AuctionReceiptRepository();
        private readonly AuctionBuyerInvoiceRepository _invoiceRepo = new AuctionBuyerInvoiceRepository();
        private readonly DirectLookupRepository _lookupRepo = new DirectLookupRepository();

        private AuctionPolicyDefaultsDto _defaults = new AuctionPolicyDefaultsDto();
        private List<AuctionAvailableSaleLineDto> _gridLines = new List<AuctionAvailableSaleLineDto>();

        private int _currentInvoiceId;
        private byte[] _currentRowVersion;
        private bool _currentIsJournalPosted;
        private bool _isRecalculating;
        private bool _isValidatingLookup;
        private string _lastVerifiedBuyerId = string.Empty;
        private string _lastVerifiedBuyerName = string.Empty;

        public AuctionSalesDetails()
        {
            InitializeComponent();
            MainTableName = SystemConstants.Tables.Auction_Buyer_Invoices_Header;
            WireEvents();
        }

        protected override bool EnableCentralizedAuditLog => false;

        protected override string GetCurrentRecordIdForAudit() =>
            _currentInvoiceId > 0 ? _currentInvoiceId.ToString() : string.Empty;

        protected override string GetCurrentRecordIdForLock() =>
            _currentInvoiceId > 0 ? _currentInvoiceId.ToString() : string.Empty;

        private void WireEvents()
        {
            Load += AuctionSalesDetails_Load;

            txtBuyerId.Leave += async (s, e) => await ValidateBuyerFieldAsync(txtBuyerId);
            txtBuyerName.Leave += async (s, e) => await ValidateBuyerFieldAsync(txtBuyerName);
            txtBuyerId.KeyDown += BuyerTextBox_KeyDown;
            txtBuyerName.KeyDown += BuyerTextBox_KeyDown;
            txtBuyerId.DoubleClick += (s, e) => OpenBuyerSearch(txtBuyerId.Text.Trim());
            txtBuyerName.DoubleClick += (s, e) => OpenBuyerSearch(txtBuyerName.Text.Trim());

            btnLoadUnbilled.Click += async (s, e) => await LoadUnbilledLinesAsync();
            dgvAvailable.CellValueChanged += (s, e) =>
            {
                if (!_isRecalculating && e.RowIndex >= 0 && e.ColumnIndex == colSelect.Index)
                    RecalculateSelectedTotals(overrideBuyerFee: false);
            };
            numBuyerFee.TextChanged += (s, e) =>
            {
                if (!_isRecalculating && _defaults != null && _defaults.AllowOverrideInInvoice)
                    RecalculateSelectedTotals(overrideBuyerFee: true);
            };
            numExtraCharges.TextChanged += (s, e) =>
            {
                if (!_isRecalculating)
                    RecalculateSelectedTotals(overrideBuyerFee: _defaults != null && _defaults.AllowOverrideInInvoice);
            };
            dgvAvailable.DataError += (s, e) =>
            {
                e.ThrowException = false;
                if (e.Exception != null)
                    GlobalExceptionHandler.LogError(e.Exception, "AuctionSalesDetails.dgvAvailable");
            };
        }

        private async void AuctionSalesDetails_Load(object sender, EventArgs e)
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
            colFarmerCommission.DefaultCellStyle.Format = amtFmt;
            colHandlingFee.DefaultCellStyle.Format = amtFmt;
            colNetToFarmer.DefaultCellStyle.Format = amtFmt;

            txtTotalAmount.ApplyFormatting();
            numBuyerFee.ApplyFormatting();
            numExtraCharges.ApplyFormatting();
            txtFinalNetAmount.ApplyFormatting();
        }

        private async Task LoadPolicyAsync()
        {
            try
            {
                _defaults = await _receiptRepo.GetAuctionPolicyDefaultsAsync();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionSalesDetails.LoadPolicyAsync");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(ErrorCatalog.Resolve(ex)), "تنبيه تحميل", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #region الكتابة المباشرة + الفحص الفوري + F9 للمشتري

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9 && (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit))
            {
                if (txtBuyerId.Focused || txtBuyerName.Focused)
                {
                    OpenBuyerSearch(txtBuyerName.Focused ? txtBuyerName.Text.Trim() : txtBuyerId.Text.Trim());
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private async void BuyerTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (await ValidateBuyerFieldAsync(sender as TextBox))
                    btnLoadUnbilled.Focus();
            }
        }

        private void OpenBuyerSearch(string filterText)
        {
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit) return;
            bool onlyAuction = !chkShowAllCustomers.Checked;
            string title = onlyAuction ? "دليل مشتري الحراج (F9)" : "دليل العملاء (F9)";
            using (var search = new UniversalSearchForm(title, _lookupRepo.GetBuyersSearchQuery(onlyAuction, filterText)))
            {
                if (search.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                {
                    SetVerifiedBuyer(search.المعرف_المختار.Trim(), search.الاسم_المختار?.Trim() ?? string.Empty);
                }
            }
        }

        private void SetVerifiedBuyer(string id, string name)
        {
            _lastVerifiedBuyerId = id;
            _lastVerifiedBuyerName = name;
            txtBuyerId.Text = id;
            txtBuyerName.Text = name;
        }

        private bool ShouldSkipLeaveValidation()
        {
            if (_isValidatingLookup || (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit))
                return true;
            if (MainToolBar != null && MainToolBar.ContainsFocus)
                return true;
            return false;
        }

        private async Task<bool> ValidateBuyerFieldAsync(TextBox sourceBox)
        {
            if (ShouldSkipLeaveValidation() || sourceBox == null) return true;
            string entered = sourceBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(entered))
            {
                _lastVerifiedBuyerId = string.Empty;
                _lastVerifiedBuyerName = string.Empty;
                txtBuyerId.Clear();
                txtBuyerName.Clear();
                return true;
            }

            if (sourceBox == txtBuyerId && string.Equals(entered, _lastVerifiedBuyerId, StringComparison.OrdinalIgnoreCase))
                return true;
            if (sourceBox == txtBuyerName && string.Equals(entered, _lastVerifiedBuyerName, StringComparison.OrdinalIgnoreCase))
                return true;

            _isValidatingLookup = true;
            try
            {
                var match = await _lookupRepo.ResolveBuyerAsync(entered, !chkShowAllCustomers.Checked);
                if (match.Status == LookupMatchStatus.ExactMatch)
                {
                    SetVerifiedBuyer(match.Code, match.Name);
                    return true;
                }
                if (match.Status == LookupMatchStatus.Ambiguous)
                {
                    OpenBuyerSearch(entered);
                    return !string.IsNullOrWhiteSpace(_lastVerifiedBuyerId);
                }

                _lastVerifiedBuyerId = string.Empty;
                _lastVerifiedBuyerName = string.Empty;
                txtBuyerId.Clear();
                txtBuyerName.Clear();
                return FailValidation(sourceBox, match.WarningMessage, "تحقق من المشتري");
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionSalesDetails.ValidateBuyerFieldAsync");
                return false;
            }
            finally
            {
                _isValidatingLookup = false;
            }
        }

        #endregion

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);

            txtInvoiceCode.ReadOnly = true;
            txtTotalAmount.ReadOnly = true;
            txtFinalNetAmount.ReadOnly = true;
            txtCreatedBy.ReadOnly = true;
            txtCreatedAt.ReadOnly = true;
            txtUpdatedBy.ReadOnly = true;
            txtUpdatedAt.ReadOnly = true;

            Color roBack = Color.FromArgb(245, 247, 250);
            txtInvoiceCode.BackColor = roBack;
            txtTotalAmount.BackColor = roBack;
            txtFinalNetAmount.BackColor = Color.FromArgb(236, 253, 245);
            txtCreatedBy.BackColor = roBack;
            txtCreatedAt.BackColor = roBack;
            txtUpdatedBy.BackColor = roBack;
            txtUpdatedAt.BackColor = roBack;

            bool editing = CurrentMode == FormMode.New || CurrentMode == FormMode.Edit;
            bool allowBuyerFeeOverride = editing && _defaults != null && _defaults.AllowOverrideInInvoice;

            txtBuyerId.ReadOnly = !editing;
            txtBuyerName.ReadOnly = !editing;
            chkShowAllCustomers.Enabled = true;
            btnLoadUnbilled.Enabled = editing;
            numBuyerFee.ReadOnly = !allowBuyerFeeOverride;
            numBuyerFee.BackColor = allowBuyerFeeOverride ? SystemColors.Window : SystemColors.Control;
            numExtraCharges.ReadOnly = !editing;
            numExtraCharges.BackColor = editing ? SystemColors.Window : SystemColors.Control;

            dgvAvailable.Enabled = true;
            dgvAvailable.ReadOnly = !editing;
            dgvAvailable.AllowUserToAddRows = false;
            dgvAvailable.AllowUserToDeleteRows = false;
            if (editing)
            {
                foreach (DataGridViewColumn col in dgvAvailable.Columns)
                    col.ReadOnly = col.Index != colSelect.Index;
            }
        }

        public override async void OnNew()
        {
            base.OnNew();
            if (CurrentMode != FormMode.New) return;

            _currentInvoiceId = 0;
            _currentRowVersion = null;
            _currentIsJournalPosted = false;
            _lastVerifiedBuyerId = string.Empty;
            _lastVerifiedBuyerName = string.Empty;
            CurrentDocumentStatus = DocumentStatus.Draft;

            _gridLines.Clear();
            dgvAvailable.Rows.Clear();
            txtBuyerId.Clear();
            txtBuyerName.Clear();
            dtpInvoiceDate.DateValue = DateTime.Today;
            txtNotes.Clear();
            ClearAuditFields();

            _isRecalculating = true;
            numBuyerFee.Text = SystemSettingsHelper.Format(0m, NumericCategory.AccountingAmount);
            numExtraCharges.Text = SystemSettingsHelper.Format(0m, NumericCategory.AccountingAmount);
            txtTotalAmount.Text = SystemSettingsHelper.Format(0m, NumericCategory.AccountingAmount);
            txtFinalNetAmount.Text = SystemSettingsHelper.Format(0m, NumericCategory.AccountingAmount);
            _isRecalculating = false;

            lblJournalInfo.Text = "القيد المحاسبي: يُنشأ مسوّدة (Is_Posted = 0) عند الحفظ";
            lblJournalInfo.ForeColor = Color.FromArgb(30, 58, 95);
            lblModeWarning.Text = "اضغط «تحميل السطور غير المفوترة» لتجميع الحراجات حسب التاريخ أو المشتري أو الصنف.";
            lblModeWarning.ForeColor = Color.FromArgb(71, 85, 105);

            try
            {
                _defaults = await _receiptRepo.GetAuctionPolicyDefaultsAsync();
                txtInvoiceCode.Text = await _invoiceRepo.GetNextInvoiceCodeAsync();
                LockControls(this, false);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionSalesDetails.OnNew");
            }

            txtBuyerId.Focus();
        }

        public override async void OnEdit()
        {
            if (_currentInvoiceId <= 0)
            {
                MessageBox.Show("يرجى البحث واختيار فاتورة تجميع أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_currentIsJournalPosted)
            {
                MessageBox.Show("لا يمكن تعديل فاتورة مرتبطة بقيد مُرحّل. فك الترحيل أولاً.", "حظر رقابي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (!HasScreenPermission(PermissionAction.Edit))
            {
                MessageBox.Show("عذراً، لا تملك صلاحية التعديل في هذه الشاشة.", "صلاحية غير متاحة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            await AppendAvailableLinesForCurrentBuyerAsync();
            base.OnEdit();
        }

        public override void OnSearch()
        {
            try
            {
                using (var search = new UniversalSearchForm("بحث فواتير تجميع الحراجات", _invoiceRepo.GetInvoicesSearchQuery()))
                {
                    if (search.ShowDialog(this) == DialogResult.OK && int.TryParse(search.المعرف_المختار, out int id))
                    {
                        _ = LoadInvoiceAsync(id);
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionSalesDetails.OnSearch");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(ErrorCatalog.Resolve(ex)), "خطأ بحث", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Task LoadUnbilledLinesAsync()
        {
            try
            {
                var existingIds = _gridLines.Select(g => g.DetailId).ToList();
                using (var picker = new AuctionUnbilledLinesPickerForm(_lastVerifiedBuyerId, chkShowAllCustomers.Checked, existingIds))
                {
                    if (picker.ShowDialog(this) != DialogResult.OK || picker.SelectedLines == null || picker.SelectedLines.Count == 0)
                        return Task.CompletedTask;

                    if (string.IsNullOrWhiteSpace(_lastVerifiedBuyerId) && !string.IsNullOrWhiteSpace(picker.SelectedBuyerId))
                        SetVerifiedBuyer(picker.SelectedBuyerId, picker.SelectedBuyerName);

                    var existingSet = new HashSet<int>(existingIds);
                    foreach (var line in picker.SelectedLines)
                    {
                        if (!existingSet.Contains(line.DetailId))
                        {
                            line.IsSelected = true;
                            _gridLines.Add(line);
                        }
                    }

                    RenderGridLines();
                    RecalculateSelectedTotals(overrideBuyerFee: false);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionSalesDetails.LoadUnbilledLinesAsync");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(ErrorCatalog.Resolve(ex)), "خطأ تحميل", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return Task.CompletedTask;
        }

        private async Task AppendAvailableLinesForCurrentBuyerAsync()
        {
            if (string.IsNullOrWhiteSpace(_lastVerifiedBuyerId)) return;
            try
            {
                var available = await _invoiceRepo.GetAvailableSaleLinesAsync(_lastVerifiedBuyerId, false);
                var existingIds = new HashSet<int>(_gridLines.Select(g => g.DetailId));
                foreach (var item in available)
                {
                    if (!existingIds.Contains(item.DetailId))
                        _gridLines.Add(item);
                }
                RenderGridLines();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionSalesDetails.AppendAvailableLinesForCurrentBuyerAsync");
            }
        }

        protected override string NavigationOrderColumn => "Invoice_ID";
        protected override string NavigationWhereClause => "ISNULL(Is_Deleted, 0) = 0";
        protected override string CurrentNavigationRecordId => _currentInvoiceId > 0 ? _currentInvoiceId.ToString() : string.Empty;

        protected override async Task<bool> LoadRecordByIdAsync(object recordId)
        {
            if (recordId == null || !int.TryParse(recordId.ToString(), out int id) || id <= 0)
                return false;
            await LoadInvoiceAsync(id);
            return true;
        }

        private async Task LoadInvoiceAsync(int invoiceId)
        {
            try
            {
                var dto = await _invoiceRepo.GetInvoiceDetailsAsync(invoiceId);
                if (dto == null)
                {
                    MessageBox.Show("الفاتورة غير موجودة أو محذوفة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _currentInvoiceId = dto.InvoiceId;
                _currentRowVersion = dto.RowVersion;
                _currentIsJournalPosted = dto.IsJournalPosted;
                CurrentDocumentStatus = dto.IsJournalPosted ? DocumentStatus.Posted : DocumentStatus.Draft;

                txtInvoiceCode.Text = dto.InvoiceCode;
                dtpInvoiceDate.DateValue = dto.InvoiceDate;
                SetVerifiedBuyer(dto.BuyerId, dto.BuyerName);
                txtNotes.Text = dto.Notes;

                _gridLines = dto.Details.Select(d => new AuctionAvailableSaleLineDto
                {
                    IsSelected = true,
                    DetailId = d.SourceAuctionDetailId,
                    ReceiptId = d.SourceReceiptId,
                    ReceiptCode = d.ReceiptCode,
                    ReceiptDate = dto.InvoiceDate,
                    SettlementMode = d.SettlementMode,
                    IsSettledToFarmer = d.IsSettledToFarmer,
                    FarmerId = d.FarmerId,
                    FarmerName = d.FarmerName,
                    BuyerId = dto.BuyerId,
                    BuyerName = dto.BuyerName,
                    ItemId = d.ItemId,
                    ItemName = d.ItemName,
                    UnitId = d.UnitId,
                    UnitName = d.UnitName,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    TotalAmount = d.TotalAmount,
                    CommissionAmount = d.CommissionAmount,
                    HandlingFee = d.HandlingFee,
                    NetToFarmer = d.NetToFarmer
                }).ToList();

                RenderGridLines();

                _isRecalculating = true;
                txtTotalAmount.Text = SystemSettingsHelper.Format(dto.TotalAmount, NumericCategory.AccountingAmount);
                numBuyerFee.Text = SystemSettingsHelper.Format(dto.CommissionAmount, NumericCategory.AccountingAmount);
                numExtraCharges.Text = SystemSettingsHelper.Format(dto.ExtraCharges, NumericCategory.AccountingAmount);
                txtFinalNetAmount.Text = SystemSettingsHelper.Format(dto.FinalNetAmount, NumericCategory.AccountingAmount);
                _isRecalculating = false;

                txtCreatedBy.Text = dto.CreatedByName ?? string.Empty;
                txtCreatedAt.Text = dto.CreatedAt.HasValue ? dto.CreatedAt.Value.ToString("dd/MM/yyyy HH:mm") : string.Empty;
                txtUpdatedBy.Text = dto.UpdatedByName ?? string.Empty;
                txtUpdatedAt.Text = dto.UpdatedAt.HasValue ? dto.UpdatedAt.Value.ToString("dd/MM/yyyy HH:mm") : string.Empty;

                lblJournalInfo.Text = dto.LedgerJournalId.HasValue
                    ? $"قيد رقم #{dto.LedgerJournalId} ({(dto.IsJournalPosted ? "مرحّل" : "مسوّدة")})"
                    : "القيد المحاسبي: غير مرتبط";
                lblJournalInfo.ForeColor = dto.IsJournalPosted ? Color.FromArgb(21, 128, 61) : Color.FromArgb(180, 83, 9);

                ChangeFormMode(FormMode.RecordSelected);
            }
            catch (Exception ex)
            {
                _isRecalculating = false;
                GlobalExceptionHandler.LogError(ex, "AuctionSalesDetails.LoadInvoiceAsync");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(ErrorCatalog.Resolve(ex)), "خطأ تحميل", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderGridLines()
        {
            _isRecalculating = true;
            dgvAvailable.Rows.Clear();
            foreach (var line in _gridLines)
            {
                int idx = dgvAvailable.Rows.Add();
                var row = dgvAvailable.Rows[idx];
                row.Cells[colSelect.Index].Value = line.IsSelected;
                row.Cells[colDetailId.Index].Value = line.DetailId;
                row.Cells[colReceiptCode.Index].Value = line.ReceiptCode;
                row.Cells[colReceiptDate.Index].Value = line.ReceiptDate.ToString("dd/MM/yyyy");
                row.Cells[colMode.Index].Value = string.Equals(line.SettlementMode, AuctionSettlementModes.Separate, StringComparison.OrdinalIgnoreCase)
                    ? "منفصل"
                    : "مجمّع";
                row.Cells[colSettled.Index].Value = line.IsSettledToFarmer ? "مسوّى" : "غير مسوّى";
                row.Cells[colFarmer.Index].Value = line.FarmerName;
                row.Cells[colItem.Index].Value = line.ItemName;
                row.Cells[colUnit.Index].Value = line.UnitName;
                row.Cells[colQuantity.Index].Value = line.Quantity;
                row.Cells[colUnitPrice.Index].Value = line.UnitPrice;
                row.Cells[colTotalAmount.Index].Value = line.TotalAmount;
                row.Cells[colFarmerCommission.Index].Value = line.CommissionAmount;
                row.Cells[colHandlingFee.Index].Value = line.HandlingFee;
                row.Cells[colNetToFarmer.Index].Value = line.NetToFarmer;

                if (string.Equals(line.SettlementMode, AuctionSettlementModes.Separate, StringComparison.OrdinalIgnoreCase) && !line.IsSettledToFarmer)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);
                }
            }
            _isRecalculating = false;
        }

        private List<AuctionAvailableSaleLineDto> GetSelectedLines()
        {
            var selected = new List<AuctionAvailableSaleLineDto>();
            foreach (DataGridViewRow row in dgvAvailable.Rows)
            {
                if (row.IsNewRow) continue;
                bool isChecked = row.Cells[colSelect.Index].Value is bool b && b;
                if (!isChecked) continue;
                int detailId = Convert.ToInt32(row.Cells[colDetailId.Index].Value);
                var dto = _gridLines.FirstOrDefault(x => x.DetailId == detailId);
                if (dto != null) selected.Add(dto);
            }
            return selected;
        }

        private void RecalculateSelectedTotals(bool overrideBuyerFee)
        {
            var selected = GetSelectedLines();
            lblModeWarning.Text = selected.Count > 0
                ? $"السطور المختارة: {selected.Count} | القيد: إقفال وسيط الحراجات"
                : "اختر سطوراً للتجميع وإقفال وسيط الحراجات";
            lblModeWarning.ForeColor = Color.FromArgb(21, 128, 61);

            decimal gross = selected.Sum(s => s.TotalAmount);
            decimal totalQty = selected.Sum(s => s.Quantity);
            var totals = AuctionPricingEngine.CalculateBuyerTotals(
                gross,
                numExtraCharges.DecimalValue,
                _defaults,
                overrideBuyerFee: overrideBuyerFee,
                manualBuyerFee: numBuyerFee.DecimalValue,
                totalQuantity: totalQty);

            _isRecalculating = true;
            txtTotalAmount.Text = SystemSettingsHelper.Format(totals.TotalAmount, NumericCategory.AccountingAmount);
            if (!overrideBuyerFee)
                numBuyerFee.Text = SystemSettingsHelper.Format(totals.BuyerFeeAmount, NumericCategory.AccountingAmount);
            txtFinalNetAmount.Text = SystemSettingsHelper.Format(totals.FinalNetAmount, NumericCategory.AccountingAmount);
            _isRecalculating = false;
        }

        protected override bool ValidateFields(Control parent)
        {
            if (string.IsNullOrWhiteSpace(_lastVerifiedBuyerId))
                return FailValidation(txtBuyerId, "يرجى إدخال أو اختيار المشتري عبر الكتابة المباشرة أو (F9).");

            var selected = GetSelectedLines();
            if (selected.Count == 0)
                return FailValidation(dgvAvailable.Rows.Count > 0 ? (Control)dgvAvailable : btnLoadUnbilled, "يرجى اختيار سطر حراج واحد على الأقل للتجميع.");

            return ValidateFinancialPeriodBeforeSave(dtpInvoiceDate.DateValue);
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
            var selected = GetSelectedLines();
            var model = new AuctionBuyerInvoiceSaveModel
            {
                InvoiceId = _currentInvoiceId,
                InvoiceCode = txtInvoiceCode.Text.Trim(),
                InvoiceDate = dtpInvoiceDate.DateValue,
                BuyerId = _lastVerifiedBuyerId,
                CommissionAmount = numBuyerFee.DecimalValue,
                ExtraCharges = numExtraCharges.DecimalValue,
                Notes = txtNotes.Text.Trim(),
                UserId = GetEffectiveUserId(),
                RowVersion = _currentRowVersion,
                Details = selected.Select(s => new AuctionBuyerInvoiceDetailDto
                {
                    SourceAuctionDetailId = s.DetailId,
                    SourceReceiptId = s.ReceiptId
                }).ToList()
            };

            bool isNew = CurrentMode == FormMode.New || _currentInvoiceId <= 0;
            var result = await _invoiceRepo.SaveInvoiceTransactionAsync(model, isNew, transaction);
            _currentInvoiceId = result.InvoiceId;
            txtInvoiceCode.Text = result.InvoiceCode;
            return true;
        }

        protected override async void RefreshData()
        {
            if (_currentInvoiceId > 0)
                await LoadInvoiceAsync(_currentInvoiceId);
        }

        protected override async void OnPrint()
        {
            if (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit)
            {
                MessageBox.Show("يرجى حفظ فاتورة المشتري أو التراجع عن التعديلات أولاً قبل الطباعة.", "تنبيه الطباعة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_currentInvoiceId <= 0)
            {
                MessageBox.Show("يرجى استدعاء فاتورة تجميع حراجات محفوظة أولاً لطباعتها.", "تنبيه الطباعة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UseWaitCursor = true;
            try
            {
                var reportData = await _invoiceRepo.GetInvoiceReportDataAsync(_currentInvoiceId);
                if (reportData == null || reportData.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات متاحة لطباعة هذه الفاتورة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                await AlRowad_ERP.Reports.Form.Frm_ReportViewer.OpenDynamicMasterReportTabAsync(
                    "RPT16_AuctionBuyerInvoiceContent.rdlc",
                    "Rpt_AuctionBuyerInvoiceContent",
                    reportData,
                    $"فاتورة تجميع حراجات - {reportData[0].Invoice_Code}");
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionSalesDetails.OnPrint");
                MessageBox.Show($"حدث خطأ أثناء فتح تقرير تجميع الحراجات: {ex.Message}", "خطأ الطباعة", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        protected override async Task<bool> ExecuteDeleteFromDatabaseAsync(SqlTransaction transaction)
        {
            if (_currentInvoiceId <= 0) return false;
            await _invoiceRepo.SoftDeleteInvoiceTransactionAsync(_currentInvoiceId, _currentRowVersion, GetEffectiveUserId(), transaction);
            return true;
        }

        protected override async Task OnAfterDeleteAsync()
        {
            _currentInvoiceId = 0;
            _currentRowVersion = null;
            _currentIsJournalPosted = false;
            _lastVerifiedBuyerId = string.Empty;
            _lastVerifiedBuyerName = string.Empty;
            _gridLines.Clear();
            dgvAvailable.Rows.Clear();
            ClearAuditFields();
            lblJournalInfo.Text = "القيد المحاسبي: غير مرتبط بعد";
            await base.OnAfterDeleteAsync();
        }

        private void ClearAuditFields()
        {
            txtCreatedBy.Clear();
            txtCreatedAt.Clear();
            txtUpdatedBy.Clear();
            txtUpdatedAt.Clear();
        }
    }
}
