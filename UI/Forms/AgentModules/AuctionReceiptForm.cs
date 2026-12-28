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
        private AuctionPolicyDefaultsDto _defaults = new AuctionPolicyDefaultsDto();
        private List<CodeNameLookupDto> _farmers = new List<CodeNameLookupDto>();
        private List<CodeNameLookupDto> _buyers = new List<CodeNameLookupDto>();
        private List<IntNameLookupDto> _items = new List<IntNameLookupDto>();
        private List<IntNameLookupDto> _units = new List<IntNameLookupDto>();

        private int _currentReceiptId;
        private byte[] _currentRowVersion;
        private bool _currentIsSettled;
        private bool _currentHasBilledLines;
        private bool _hasSettlementColumns;
        private bool _isLoadingLookups;
        private bool _isRecalculating;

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
            chkShowAllCustomers.CheckedChanged += async (s, e) => await ReloadBuyersAsync();
            dgvLines.CellValueChanged += DgvLines_CellValueChanged;
            dgvLines.DefaultValuesNeeded += DgvLines_DefaultValuesNeeded;
            dgvLines.UserDeletingRow += DgvLines_UserDeletingRow;
            dgvLines.RowsRemoved += (s, e) => UpdateFooterTotals();
            dgvLines.OnDuplicateRecordRequested += DgvLines_OnDuplicateRecordRequested;
            dgvLines.DataError += (s, e) =>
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
                new CodeNameLookupDto { Code = AuctionSettlementModes.Aggregated, Name = "مجمّع عند التجميع (الافتراضي)" },
                new CodeNameLookupDto { Code = AuctionSettlementModes.Separate, Name = "منفصل — تسوية فورية للمزارع" }
            };
            cmbSettlementMode.DataSource = modes;
            cmbSettlementMode.DisplayMember = "Name";
            cmbSettlementMode.ValueMember = "Code";
            cmbSettlementMode.SelectedValue = AuctionSettlementModes.Aggregated;
        }

        private async void AuctionReceiptForm_Load(object sender, EventArgs e)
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
            colCommissionAmount.DefaultCellStyle.Format = amtFmt;
            colHandlingFee.DefaultCellStyle.Format = amtFmt;
            colNetToFarmer.DefaultCellStyle.Format = amtFmt;
        }

        private async Task LoadReferenceDataAsync()
        {
            if (_isLoadingLookups) return;
            _isLoadingLookups = true;
            try
            {
                _hasSettlementColumns = await _repo.HasSettlementColumnsAsync();
                _defaults = await _repo.GetAuctionPolicyDefaultsAsync();
                _farmers = await _repo.GetFarmersLookupAsync();
                _items = await _repo.GetItemsLookupAsync();
                _units = await _repo.GetUnitsLookupAsync();
                _buyers = await _repo.GetBuyersLookupAsync(!chkShowAllCustomers.Checked);

                cmbFarmer.DataSource = _farmers;
                cmbFarmer.DisplayMember = "Name";
                cmbFarmer.ValueMember = "Code";
                cmbFarmer.SelectedIndex = -1;

                colItem.DataSource = _items;
                colItem.DisplayMember = "Name";
                colItem.ValueMember = "Id";

                colUnit.DataSource = _units;
                colUnit.DisplayMember = "Name";
                colUnit.ValueMember = "Id";

                BindBuyerColumn();
                ApplyOverridePolicyToGrid();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionReceiptForm.LoadReferenceDataAsync");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(ErrorCatalog.Resolve(ex)), "تنبيه تحميل البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _isLoadingLookups = false;
            }
        }

        private void BindBuyerColumn()
        {
            colBuyer.DataSource = null;
            colBuyer.DataSource = _buyers;
            colBuyer.DisplayMember = "Name";
            colBuyer.ValueMember = "Code";
        }

        private async Task ReloadBuyersAsync()
        {
            if (_isLoadingLookups) return;
            try
            {
                var fetched = await _repo.GetBuyersLookupAsync(!chkShowAllCustomers.Checked);
                foreach (DataGridViewRow row in dgvLines.Rows)
                {
                    if (row.IsNewRow) continue;
                    string existingId = row.Cells[colBuyer.Index].Value?.ToString();
                    if (!string.IsNullOrWhiteSpace(existingId) &&
                        !fetched.Any(b => string.Equals(b.Code, existingId, StringComparison.OrdinalIgnoreCase)))
                    {
                        var old = _buyers.FirstOrDefault(b => string.Equals(b.Code, existingId, StringComparison.OrdinalIgnoreCase));
                        fetched.Add(old ?? new CodeNameLookupDto { Code = existingId, Name = existingId });
                    }
                }
                _buyers = fetched;
                BindBuyerColumn();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionReceiptForm.ReloadBuyersAsync");
            }
        }

        private void ApplyOverridePolicyToGrid()
        {
            bool allowOverride = _defaults != null && _defaults.AllowOverrideInInvoice;
            colCommissionAmount.ReadOnly = !allowOverride;
            colHandlingFee.ReadOnly = !allowOverride;

            string commText = _defaults.FarmerCommissionValue > 0m
                ? $"{_defaults.FarmerCommissionValue:N2}{(_defaults.FarmerCommissionType == "PERCENT" ? "%" : " ثابت")}"
                : "0";
            string handText = _defaults.HandlingFeeValue > 0m
                ? $"{_defaults.HandlingFeeValue:N2}{(_defaults.HandlingFeeType == "PERCENT" ? "%" : " ثابت")}"
                : "0";
            lblPolicyHint.Text = $"وكالة الرعوي ({commText}) | الخصم الإضافي ({handText}) | {(allowOverride ? "التعديل اليدوي مسموح" : "مقفول من الإعدادات")}  •  الإضافة مباشرة بآخر سطر، والحذف والتكرار عبر الزر الأيمن.";
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);

            txtReceiptCode.ReadOnly = true;
            txtTotalGross.ReadOnly = true;
            txtTotalCommission.ReadOnly = true;
            txtTotalHandling.ReadOnly = true;
            txtNetPayable.ReadOnly = true;
            txtReceiptCode.BackColor = Color.FromArgb(245, 247, 250);
            txtTotalGross.BackColor = Color.FromArgb(245, 247, 250);
            txtTotalCommission.BackColor = Color.FromArgb(245, 247, 250);
            txtTotalHandling.BackColor = Color.FromArgb(245, 247, 250);
            txtNetPayable.BackColor = Color.FromArgb(236, 253, 245);

            bool editing = CurrentMode == FormMode.New || CurrentMode == FormMode.Edit;
            chkShowAllCustomers.Enabled = true;
            cmbSettlementMode.Enabled = editing && _hasSettlementColumns;

            dgvLines.Enabled = true;
            dgvLines.ReadOnly = !editing;
            dgvLines.AllowUserToAddRows = editing;
            dgvLines.AllowUserToDeleteRows = editing;
            dgvLines.DefaultCellStyle.BackColor = editing ? Color.White : SystemColors.Control;

            if (editing)
            {
                Col_Serial.ReadOnly = true;
                colTotalAmount.ReadOnly = true;
                colNetToFarmer.ReadOnly = true;
                colRowStatus.ReadOnly = true;
                ApplyOverridePolicyToGrid();
            }
        }

        public override async void OnNew()
        {
            base.OnNew();
            if (CurrentMode != FormMode.New) return;

            _currentReceiptId = 0;
            _currentRowVersion = null;
            _currentIsSettled = false;
            _currentHasBilledLines = false;
            CurrentDocumentStatus = DocumentStatus.Draft;

            dgvLines.Rows.Clear();
            cmbFarmer.SelectedIndex = -1;
            cmbSettlementMode.SelectedValue = AuctionSettlementModes.Aggregated;
            dtpReceiptDate.DateValue = DateTime.Today;
            txtVehicle.Clear();
            txtDriver.Clear();
            txtNotes.Clear();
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
        }

        public override void OnEdit()
        {
            if (_currentReceiptId <= 0)
            {
                MessageBox.Show("يرجى البحث واختيار فاتورة حراج أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_currentIsSettled)
            {
                MessageBox.Show("لا يمكن تعديل فاتورة حراج بعد تسويتها للمزارع. قم بإلغاء التسوية أولاً من شاشة تسوية المزارعين.", "حظر رقابي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (_currentHasBilledLines)
            {
                MessageBox.Show("لا يمكن تعديل فاتورة حراج تحتوي سطوراً تم تجميعها في فاتورة مشتري.", "حظر رقابي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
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

                foreach (var line in dto.Lines)
                {
                    if (!string.IsNullOrWhiteSpace(line.BuyerId) &&
                        !_buyers.Any(b => string.Equals(b.Code, line.BuyerId, StringComparison.OrdinalIgnoreCase)))
                    {
                        _buyers.Add(new CodeNameLookupDto { Code = line.BuyerId, Name = string.IsNullOrWhiteSpace(line.BuyerName) ? line.BuyerId : line.BuyerName });
                    }
                }
                BindBuyerColumn();

                _currentReceiptId = dto.ReceiptId;
                _currentRowVersion = dto.RowVersion;
                _currentIsSettled = dto.IsSettled;
                _currentHasBilledLines = dto.Lines.Any(l => l.IsBilledToBuyer);
                CurrentDocumentStatus = dto.IsJournalPosted ? DocumentStatus.Posted : DocumentStatus.Draft;

                txtReceiptCode.Text = dto.ReceiptCode;
                dtpReceiptDate.DateValue = dto.ReceiptDate;
                cmbFarmer.SelectedValue = dto.FarmerId;
                cmbSettlementMode.SelectedValue = string.IsNullOrWhiteSpace(dto.SettlementMode)
                    ? AuctionSettlementModes.Aggregated
                    : dto.SettlementMode;
                txtVehicle.Text = dto.VehicleNumber;
                txtDriver.Text = dto.DriverName;
                txtNotes.Text = dto.Notes;

                _isRecalculating = true;
                dgvLines.Rows.Clear();
                foreach (var line in dto.Lines)
                {
                    int idx = dgvLines.Rows.Add();
                    var row = dgvLines.Rows[idx];
                    row.Cells[colItem.Index].Value = line.ItemId;
                    row.Cells[colUnit.Index].Value = line.UnitId;
                    row.Cells[colBuyer.Index].Value = line.BuyerId;
                    row.Cells[colQuantity.Index].Value = line.Quantity;
                    row.Cells[colUnitPrice.Index].Value = line.UnitPrice;
                    row.Cells[colTotalAmount.Index].Value = line.TotalAmount;
                    row.Cells[colCommissionAmount.Index].Value = line.CommissionAmount;
                    row.Cells[colHandlingFee.Index].Value = line.HandlingFee;
                    row.Cells[colNetToFarmer.Index].Value = line.NetToFarmer;
                    row.Cells[colRowStatus.Index].Value = line.IsBilledToBuyer
                        ? "مجمّع لمشتري"
                        : (line.IsSettledToFarmer ? "مسوّى للمزارع" : "مفتوح");
                    row.Tag = line.IsBilledToBuyer || line.IsSettledToFarmer;
                }
                _isRecalculating = false;

                UpdateFooterTotals();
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
            if (_units.Count > 0) e.Row.Cells[colUnit.Index].Value = _units[0].Id;
            e.Row.Cells[colQuantity.Index].Value = 1m;
            e.Row.Cells[colUnitPrice.Index].Value = 0m;
            e.Row.Cells[colTotalAmount.Index].Value = 0m;
            e.Row.Cells[colCommissionAmount.Index].Value = 0m;
            e.Row.Cells[colHandlingFee.Index].Value = 0m;
            e.Row.Cells[colNetToFarmer.Index].Value = 0m;
            e.Row.Cells[colRowStatus.Index].Value = "جديد";
            e.Row.Tag = false;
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
            int insertIndex = Math.Min(src.Index + 1, dgvLines.AllowUserToAddRows ? Math.Max(0, dgvLines.Rows.Count - 1) : dgvLines.Rows.Count);

            _isRecalculating = true;
            try
            {
                dgvLines.Rows.Insert(insertIndex, 1);
                var copy = dgvLines.Rows[insertIndex];
                copy.Cells[colItem.Index].Value = src.Cells[colItem.Index].Value;
                copy.Cells[colUnit.Index].Value = src.Cells[colUnit.Index].Value;
                copy.Cells[colBuyer.Index].Value = src.Cells[colBuyer.Index].Value;
                copy.Cells[colQuantity.Index].Value = src.Cells[colQuantity.Index].Value;
                copy.Cells[colUnitPrice.Index].Value = src.Cells[colUnitPrice.Index].Value;
                copy.Cells[colTotalAmount.Index].Value = src.Cells[colTotalAmount.Index].Value;
                copy.Cells[colCommissionAmount.Index].Value = src.Cells[colCommissionAmount.Index].Value;
                copy.Cells[colHandlingFee.Index].Value = src.Cells[colHandlingFee.Index].Value;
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
                e.ColumnIndex != colHandlingFee.Index)
                return;

            var row = dgvLines.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            decimal qty = ParseDec(row.Cells[colQuantity.Index].Value);
            decimal price = ParseDec(row.Cells[colUnitPrice.Index].Value);
            bool manualEdit = (e.ColumnIndex == colCommissionAmount.Index || e.ColumnIndex == colHandlingFee.Index)
                              && _defaults != null && _defaults.AllowOverrideInInvoice;

            try
            {
                var priced = AuctionPricingEngine.CalculateSaleLine(
                    qty,
                    price,
                    _defaults,
                    overrideAmounts: manualEdit,
                    manualCommission: ParseDec(row.Cells[colCommissionAmount.Index].Value),
                    manualHandlingFee: ParseDec(row.Cells[colHandlingFee.Index].Value));

                _isRecalculating = true;
                row.Cells[colTotalAmount.Index].Value = priced.GrossTotal;
                row.Cells[colCommissionAmount.Index].Value = priced.CommissionAmount;
                row.Cells[colHandlingFee.Index].Value = priced.HandlingFee;
                row.Cells[colNetToFarmer.Index].Value = priced.NetToFarmer;
                _isRecalculating = false;
                UpdateFooterTotals();
            }
            catch (InvalidOperationException ex)
            {
                _isRecalculating = false;
                MessageBox.Show(ex.Message, "تنبيه تسعير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateFooterTotals()
        {
            decimal gross = 0m, comm = 0m, hand = 0m, net = 0m;
            foreach (DataGridViewRow row in dgvLines.Rows)
            {
                if (row.IsNewRow) continue;
                gross += ParseDec(row.Cells[colTotalAmount.Index].Value);
                comm += ParseDec(row.Cells[colCommissionAmount.Index].Value);
                hand += ParseDec(row.Cells[colHandlingFee.Index].Value);
                net += ParseDec(row.Cells[colNetToFarmer.Index].Value);
            }

            txtTotalGross.Text = SystemSettingsHelper.Format(gross, NumericCategory.AccountingAmount);
            txtTotalCommission.Text = SystemSettingsHelper.Format(comm, NumericCategory.AccountingAmount);
            txtTotalHandling.Text = SystemSettingsHelper.Format(hand, NumericCategory.AccountingAmount);
            txtNetPayable.Text = SystemSettingsHelper.Format(net, NumericCategory.AccountingAmount);
        }

        private void UpdateStatusBadge(string text, Color foreColor)
        {
            lblStatusBadge.Text = $"الحالة: {text}";
            lblStatusBadge.ForeColor = foreColor;
        }

        protected override bool ValidateFields(Control parent)
        {
            if (cmbFarmer.SelectedValue == null || string.IsNullOrWhiteSpace(cmbFarmer.SelectedValue.ToString()))
            {
                MessageBox.Show("يرجى اختيار المزارع (الرعوي) أولاً.", "بيانات ناقصة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbFarmer.Focus();
                return false;
            }
            int dataRowCount = dgvLines.Rows.Cast<DataGridViewRow>().Count(r => !r.IsNewRow);
            if (dataRowCount == 0)
            {
                MessageBox.Show("يرجى إدخال سطر بيع واحد على الأقل في الجدول.", "بيانات ناقصة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return ValidateFinancialPeriodBeforeSave(dtpReceiptDate.DateValue);
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
            var lines = new List<AuctionSaleLineDto>();
            foreach (DataGridViewRow row in dgvLines.Rows)
            {
                if (row.IsNewRow) continue;
                lines.Add(new AuctionSaleLineDto
                {
                    ItemId = row.Cells[colItem.Index].Value != null ? Convert.ToInt32(row.Cells[colItem.Index].Value) : 0,
                    UnitId = row.Cells[colUnit.Index].Value != null ? Convert.ToInt32(row.Cells[colUnit.Index].Value) : 0,
                    BuyerId = row.Cells[colBuyer.Index].Value?.ToString() ?? string.Empty,
                    Quantity = ParseDec(row.Cells[colQuantity.Index].Value),
                    UnitPrice = ParseDec(row.Cells[colUnitPrice.Index].Value),
                    CommissionAmount = ParseDec(row.Cells[colCommissionAmount.Index].Value),
                    HandlingFee = ParseDec(row.Cells[colHandlingFee.Index].Value)
                });
            }

            var model = new AuctionReceiptSaveModel
            {
                ReceiptId = _currentReceiptId,
                ReceiptCode = txtReceiptCode.Text.Trim(),
                ReceiptDate = dtpReceiptDate.DateValue,
                FarmerId = cmbFarmer.SelectedValue?.ToString() ?? string.Empty,
                VehicleNumber = txtVehicle.Text.Trim(),
                DriverName = txtDriver.Text.Trim(),
                SettlementMode = cmbSettlementMode.SelectedValue?.ToString() ?? AuctionSettlementModes.Aggregated,
                Notes = txtNotes.Text.Trim(),
                UserId = GetEffectiveUserId(),
                RowVersion = _currentRowVersion,
                Lines = lines
            };

            bool isNew = CurrentMode == FormMode.New || _currentReceiptId <= 0;
            var result = await _repo.SaveReceiptTransactionAsync(model, isNew, transaction);
            _currentReceiptId = result.ReceiptId;
            txtReceiptCode.Text = result.ReceiptCode;
            return true;
        }

        protected override async void RefreshData()
        {
            if (_currentReceiptId > 0)
                await LoadReceiptAsync(_currentReceiptId);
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
            dgvLines.Rows.Clear();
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
