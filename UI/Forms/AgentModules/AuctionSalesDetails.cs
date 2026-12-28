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

        private AuctionPolicyDefaultsDto _defaults = new AuctionPolicyDefaultsDto();
        private List<CodeNameLookupDto> _buyers = new List<CodeNameLookupDto>();
        private List<AuctionAvailableSaleLineDto> _gridLines = new List<AuctionAvailableSaleLineDto>();

        private int _currentInvoiceId;
        private byte[] _currentRowVersion;
        private bool _currentIsJournalPosted;
        private bool _isLoadingLookups;
        private bool _isRecalculating;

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
            chkShowAllCustomers.CheckedChanged += async (s, e) => await ReloadBuyersAsync();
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
            await LoadReferenceDataAsync();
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

        private async Task LoadReferenceDataAsync()
        {
            if (_isLoadingLookups) return;
            _isLoadingLookups = true;
            try
            {
                _defaults = await _receiptRepo.GetAuctionPolicyDefaultsAsync();
                _buyers = await _receiptRepo.GetBuyersLookupAsync(!chkShowAllCustomers.Checked);
                BindBuyerCombo(null);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionSalesDetails.LoadReferenceDataAsync");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(ErrorCatalog.Resolve(ex)), "تنبيه تحميل", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _isLoadingLookups = false;
            }
        }

        private void BindBuyerCombo(string preserveBuyerId)
        {
            cmbBuyer.DataSource = null;
            cmbBuyer.DataSource = _buyers;
            cmbBuyer.DisplayMember = "Name";
            cmbBuyer.ValueMember = "Code";
            if (!string.IsNullOrWhiteSpace(preserveBuyerId) &&
                _buyers.Any(b => string.Equals(b.Code, preserveBuyerId, StringComparison.OrdinalIgnoreCase)))
            {
                cmbBuyer.SelectedValue = preserveBuyerId;
            }
            else
            {
                cmbBuyer.SelectedIndex = -1;
            }
        }

        private async Task ReloadBuyersAsync()
        {
            if (_isLoadingLookups) return;
            string current = cmbBuyer.SelectedValue?.ToString();
            try
            {
                var fetched = await _receiptRepo.GetBuyersLookupAsync(!chkShowAllCustomers.Checked);
                if (!string.IsNullOrWhiteSpace(current) &&
                    !fetched.Any(b => string.Equals(b.Code, current, StringComparison.OrdinalIgnoreCase)))
                {
                    var old = _buyers.FirstOrDefault(b => string.Equals(b.Code, current, StringComparison.OrdinalIgnoreCase));
                    fetched.Add(old ?? new CodeNameLookupDto { Code = current, Name = current });
                }
                _buyers = fetched;
                BindBuyerCombo(current);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionSalesDetails.ReloadBuyersAsync");
            }
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);

            txtInvoiceCode.ReadOnly = true;
            txtTotalAmount.ReadOnly = true;
            txtFinalNetAmount.ReadOnly = true;
            txtInvoiceCode.BackColor = Color.FromArgb(245, 247, 250);
            txtTotalAmount.BackColor = Color.FromArgb(245, 247, 250);
            txtFinalNetAmount.BackColor = Color.FromArgb(236, 253, 245);

            bool editing = CurrentMode == FormMode.New || CurrentMode == FormMode.Edit;
            bool allowBuyerFeeOverride = editing && _defaults != null && _defaults.AllowOverrideInInvoice;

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
            CurrentDocumentStatus = DocumentStatus.Draft;

            _gridLines.Clear();
            dgvAvailable.Rows.Clear();
            cmbBuyer.SelectedIndex = -1;
            dtpInvoiceDate.DateValue = DateTime.Today;
            txtNotes.Clear();

            _isRecalculating = true;
            numBuyerFee.Text = SystemSettingsHelper.Format(0m, NumericCategory.AccountingAmount);
            numExtraCharges.Text = SystemSettingsHelper.Format(0m, NumericCategory.AccountingAmount);
            txtTotalAmount.Text = SystemSettingsHelper.Format(0m, NumericCategory.AccountingAmount);
            txtFinalNetAmount.Text = SystemSettingsHelper.Format(0m, NumericCategory.AccountingAmount);
            _isRecalculating = false;

            lblJournalInfo.Text = "القيد المحاسبي: يُنشأ مسوّدة (Is_Posted = 0) عند الحفظ";
            lblJournalInfo.ForeColor = Color.FromArgb(30, 58, 95);
            lblModeWarning.Text = "ملاحظة: لا يُسمح بخلط سطور مجمّعة ومنفصلة.";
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

        private async Task LoadUnbilledLinesAsync()
        {
            string buyerId = cmbBuyer.SelectedValue?.ToString();
            if (string.IsNullOrWhiteSpace(buyerId))
            {
                MessageBox.Show("يرجى اختيار المشتري أولاً ثم النقر على تحميل السطور.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var available = await _invoiceRepo.GetAvailableSaleLinesAsync(buyerId, !chkShowAllCustomers.Checked);
                _gridLines = available;
                RenderGridLines();
                RecalculateSelectedTotals(overrideBuyerFee: false);

                if (available.Count == 0)
                    MessageBox.Show("لا توجد سطور حراج غير مفوترة لهذا المشتري حالياً.", "لا توجد نتائج", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionSalesDetails.LoadUnbilledLinesAsync");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(ErrorCatalog.Resolve(ex)), "خطأ تحميل", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task AppendAvailableLinesForCurrentBuyerAsync()
        {
            string buyerId = cmbBuyer.SelectedValue?.ToString();
            if (string.IsNullOrWhiteSpace(buyerId)) return;
            try
            {
                var available = await _invoiceRepo.GetAvailableSaleLinesAsync(buyerId, false);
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

                if (!_buyers.Any(b => string.Equals(b.Code, dto.BuyerId, StringComparison.OrdinalIgnoreCase)))
                {
                    _buyers.Add(new CodeNameLookupDto { Code = dto.BuyerId, Name = string.IsNullOrWhiteSpace(dto.BuyerName) ? dto.BuyerId : dto.BuyerName });
                    BindBuyerCombo(dto.BuyerId);
                }

                _currentInvoiceId = dto.InvoiceId;
                _currentRowVersion = dto.RowVersion;
                _currentIsJournalPosted = dto.IsJournalPosted;
                CurrentDocumentStatus = dto.IsJournalPosted ? DocumentStatus.Posted : DocumentStatus.Draft;

                txtInvoiceCode.Text = dto.InvoiceCode;
                dtpInvoiceDate.DateValue = dto.InvoiceDate;
                cmbBuyer.SelectedValue = dto.BuyerId;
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
            var modes = new HashSet<string>(selected.Select(s => s.SettlementMode ?? AuctionSettlementModes.Aggregated), StringComparer.OrdinalIgnoreCase);
            bool hasUnsettledSeparate = selected.Any(s =>
                string.Equals(s.SettlementMode, AuctionSettlementModes.Separate, StringComparison.OrdinalIgnoreCase) && !s.IsSettledToFarmer);

            if (modes.Count > 1)
            {
                lblModeWarning.Text = "⚠ لا يمكن خلط سطور مجمّعة (AGGREGATED) مع منفصلة (SEPARATE).";
                lblModeWarning.ForeColor = Color.FromArgb(185, 28, 28);
            }
            else if (hasUnsettledSeparate)
            {
                lblModeWarning.Text = "⚠ توجد سطور منفصلة لم تُسوَّ للمزارع بعد — سوّها أولاً.";
                lblModeWarning.ForeColor = Color.FromArgb(185, 28, 28);
            }
            else
            {
                string modeLabel = modes.Count == 1
                    ? (modes.First() == AuctionSettlementModes.Separate ? "منفصل (إقفال وسيط الحراجات)" : "مجمّع (قيد واحد)")
                    : "اختر سطوراً للتجميع";
                lblModeWarning.Text = $"السطور المختارة: {selected.Count} | النمط: {modeLabel}";
                lblModeWarning.ForeColor = Color.FromArgb(21, 128, 61);
            }

            decimal gross = selected.Sum(s => s.TotalAmount);
            var totals = AuctionPricingEngine.CalculateBuyerTotals(
                gross,
                numExtraCharges.DecimalValue,
                _defaults,
                overrideBuyerFee: overrideBuyerFee,
                manualBuyerFee: numBuyerFee.DecimalValue);

            _isRecalculating = true;
            txtTotalAmount.Text = SystemSettingsHelper.Format(totals.TotalAmount, NumericCategory.AccountingAmount);
            if (!overrideBuyerFee)
                numBuyerFee.Text = SystemSettingsHelper.Format(totals.BuyerFeeAmount, NumericCategory.AccountingAmount);
            txtFinalNetAmount.Text = SystemSettingsHelper.Format(totals.FinalNetAmount, NumericCategory.AccountingAmount);
            _isRecalculating = false;
        }

        protected override bool ValidateFields(Control parent)
        {
            if (cmbBuyer.SelectedValue == null || string.IsNullOrWhiteSpace(cmbBuyer.SelectedValue.ToString()))
            {
                MessageBox.Show("يرجى اختيار المشتري أولاً.", "بيانات ناقصة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            var selected = GetSelectedLines();
            if (selected.Count == 0)
            {
                MessageBox.Show("يرجى اختيار سطر حراج واحد على الأقل.", "بيانات ناقصة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            var modes = new HashSet<string>(selected.Select(s => s.SettlementMode ?? AuctionSettlementModes.Aggregated), StringComparer.OrdinalIgnoreCase);
            if (modes.Count > 1)
            {
                MessageBox.Show("لا يمكن خلط سطور من الوضع المجمّع (AGGREGATED) مع سطور من الوضع المنفصل (SEPARATE) في نفس فاتورة المشتري.", "قيد رقابي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            if (selected.Any(s => string.Equals(s.SettlementMode, AuctionSettlementModes.Separate, StringComparison.OrdinalIgnoreCase) && !s.IsSettledToFarmer))
            {
                MessageBox.Show("توجد سطور في الوضع المنفصل لم تتم تسويتها للمزارع بعد. يرجى تسويتها أولاً من شاشة تسوية المزارعين.", "قيد رقابي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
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
                BuyerId = cmbBuyer.SelectedValue?.ToString() ?? string.Empty,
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
            _gridLines.Clear();
            dgvAvailable.Rows.Clear();
            lblJournalInfo.Text = "القيد المحاسبي: غير مرتبط بعد";
            await base.OnAfterDeleteAsync();
        }
    }
}
