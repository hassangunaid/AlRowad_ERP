using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

using AlRowad_ERP.Core.Security;

namespace AlRowad_ERP.UI.Forms.Accounts
{
    [ScreenPermission("إدارة الحسابات", "الأرصدة الافتتاحية", SortOrder = 110)]
    public partial class Frm_OpeningBalances : BaseEntryForm
    {
        private const string DefaultOpeningDescription = "قيد الافتتاح والأرصدة المرحلة للفترة المالية والعملات المتعددة";

        private bool _isInternalCalculation = false;
        private bool _isBusy = false;
        private List<CurrencyOptionDto> _allCurrenciesCache = new List<CurrencyOptionDto>();
        private List<CurrencyOptionDto> _activeCurrenciesCache = new List<CurrencyOptionDto>();

        private long _existingOpeningJournalId = 0;
        private bool _wasNewOpeningBeforeSave = false;
        private string _loadedStateSignature = "EMPTY";
        private string _originalAuditSummary = string.Empty;
        private string _lastSavedAuditSummary = string.Empty;

        // بصمة السطور التاريخية المحفوظة لحماية العملات المجمدة لاحقاً من إيقاف حفظ سطور أخرى غير معدّلة
        private readonly Dictionary<string, (decimal Rate, decimal Debit, decimal Credit, decimal FDebit, decimal FCredit)> _originalLinesSnapshot
            = new Dictionary<string, (decimal, decimal, decimal, decimal, decimal)>(StringComparer.OrdinalIgnoreCase);

        public Frm_OpeningBalances()
        {
            InitializeComponent();
            PrimaryIdFieldName = "txtDocumentNo";
            MainTableName = SystemConstants.Tables.Journal_Entries;

            if (button1 != null)
            {
                button1.Click -= btnImportAccounts_Click;
                button1.Click += btnImportAccounts_Click;
            }

            WireFilterBoxesSearchEvents();
        }

        private void WireFilterBoxesSearchEvents()
        {
            if (txtMainAccFrom != null) txtMainAccFrom.KeyDown += FilterTextBox_KeyDown;
            if (txtMainAccTo != null) txtMainAccTo.KeyDown += FilterTextBox_KeyDown;
            if (txtSubAccFrom != null) txtSubAccFrom.KeyDown += FilterTextBox_KeyDown;
            if (txtSubAccTo != null) txtSubAccTo.KeyDown += FilterTextBox_KeyDown;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            try
            {
                await LoadCurrenciesIntoGridAsync();

                // تنسيق الأعمدة الرقمية بدقة (4 منازل لسعر الصرف ومنزلتين للمبالغ)
                if (dgvOpeningDetails != null)
                {
                    UIHelper.FormatGridColumns(dgvOpeningDetails, NumericCategory.AccountingAmount,
                        "Col_ForeignDebit", "Col_ForeignCredit", "Col_Debit", "Col_Credit");
                    UIHelper.FormatGridColumn(dgvOpeningDetails, "Col_ExchangeRate", NumericCategory.ExchangeRate);
                }

                // تثبيت تاريخ بداية الفترة المالية المفتوحة للعرض فقط
                DateTime periodStart = await AccountRepository.GetCurrentFinancialPeriodStartDateAsync();
                dtpDocumentDate.DateValue = periodStart;
                dtpDocumentDate.Enabled = false;

                // تعبئة قائمة فلتر العملات بنسخة مستقلة لمنع تداخل CurrencyManager مع عمود الشبكة
                if (cmbFilterCurrency != null && _activeCurrenciesCache != null)
                {
                    cmbFilterCurrency.DataSource = new List<CurrencyOptionDto>(_activeCurrenciesCache);
                    cmbFilterCurrency.DisplayMember = nameof(CurrencyOptionDto.Cur_Name);
                    cmbFilterCurrency.ValueMember = nameof(CurrencyOptionDto.Cur_ID);
                    cmbFilterCurrency.SelectedIndex = -1;
                }

                if (txtQuickSearch != null)
                {
                    txtQuickSearch.TextChanged -= TxtQuickSearch_TextChanged;
                    txtQuickSearch.TextChanged += TxtQuickSearch_TextChanged;
                }

                await LoadExistingOpeningBalanceAsync();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_OpeningBalances.OnLoad");
                MessageBox.Show("حدث خطأ أثناء تحميل شاشة الأرصدة الافتتاحية: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetOpeningReferenceKey()
        {
            DateTime dt = dtpDocumentDate != null ? dtpDocumentDate.DateValue : DateTime.Now;
            return $"OPN-{dt.Year}";
        }

        private string BuildLineKey(string accId, int curId)
        {
            return $"{accId?.Trim()}|{curId}";
        }

        #region التحميل والاسترجاع والتحديث بعد الحفظ

        private async Task LoadExistingOpeningBalanceAsync()
        {
            try
            {
                _originalLinesSnapshot.Clear();
                _lastSavedAuditSummary = string.Empty;

                if (txtQuickSearch != null && !string.IsNullOrEmpty(txtQuickSearch.Text))
                    txtQuickSearch.Clear();

                DateTime docDate = dtpDocumentDate != null ? dtpDocumentDate.DateValue : DateTime.Now;
                var liveState = await AccountRepository.GetOpeningBalanceConcurrencyStateAsync(docDate);
                _loadedStateSignature = liveState.StateSignature;

                OpeningBalanceHeaderDto headerDto = await AccountRepository.GetSingleOpeningBalanceHeaderDtoAsync(docDate);

                if (headerDto != null)
                {
                    _existingOpeningJournalId = headerDto.Journal_ID;
                    txtDocumentNo.Text = _existingOpeningJournalId.ToString();
                    txtDescription.Text = !string.IsNullOrEmpty(headerDto.Notes) ? headerDto.Notes : DefaultOpeningDescription;

                    if (headerDto.Journal_Date.HasValue)
                    {
                        dtpDocumentDate.DateValue = headerDto.Journal_Date.Value;
                    }

                    bool isPeriodLocked = IsPeriodClosed(dtpDocumentDate.DateValue);
                    // القيد الافتتاحي قابل للتعديل طالما الفترة مفتوحة، ومقفل بالكامل عند إقفال الفترة
                    this.CurrentDocumentStatus = isPeriodLocked ? DocumentStatus.Posted : DocumentStatus.Pending;

                    List<OpeningBalanceLineDto> details = await AccountRepository.GetSingleOpeningBalanceDetailDtosAsync(_existingOpeningJournalId);
                    _originalAuditSummary = AccountRepository.BuildOpeningBalanceAuditSummary(
                        _existingOpeningJournalId, dtpDocumentDate.DateValue, txtDescription.Text, details);

                    _isInternalCalculation = true;
                    dgvOpeningDetails.Rows.Clear();

                    if (details != null && details.Count > 0)
                    {
                        foreach (OpeningBalanceLineDto line in details)
                        {
                            int rowIndex = dgvOpeningDetails.Rows.Add();
                            var gridRow = dgvOpeningDetails.Rows[rowIndex];

                            string accId = line.Account_ID?.Trim() ?? string.Empty;
                            int curId = line.Currency_ID > 0 ? line.Currency_ID : 1;
                            decimal exchRate = line.Exchange_Rate;
                            decimal fDebit = line.Foreign_Debit;
                            decimal fCredit = line.Foreign_Credit;
                            decimal debit = line.Debit;
                            decimal credit = line.Credit;

                            gridRow.Cells["Col_AccountId"].Value = accId;
                            gridRow.Cells["Col_AccountName"].Value = line.Acc_Name;

                            // تمرير العملة التاريخية لضمان ظهورها حتى لو جُمّدت أو أُوقفت لاحقاً
                            await BindAllowedCurrenciesToRowAsync(gridRow, accId, curId, includeHistoricalCurId: curId);

                            gridRow.Cells["Col_ExchangeRate"].Value = exchRate;
                            gridRow.Cells["Col_ForeignDebit"].Value = fDebit;
                            gridRow.Cells["Col_ForeignCredit"].Value = fCredit;
                            gridRow.Cells["Col_Debit"].Value = debit;
                            gridRow.Cells["Col_Credit"].Value = credit;
                            gridRow.Cells["Col_Memo"].Value = !string.IsNullOrEmpty(line.Description) ? line.Description : "رصيد افتتاحى مرحل";

                            _originalLinesSnapshot[BuildLineKey(accId, curId)] = (exchRate, debit, credit, fDebit, fCredit);

                            ConfigureRowCurrencyLockState(gridRow);
                        }
                    }

                    _isInternalCalculation = false;
                    CalculateAndDisplayTotals();

                    ChangeFormMode(FormMode.RecordSelected);

                    if (isPeriodLocked)
                    {
                        MessageBox.Show(
                            "تنبيه أمني: القيد الافتتاحي يقع ضمن فترة محاسبية مقفلة، لذلك تم عرضه في وضع القراءة فقط لحماية الدفاتر.",
                            "فترة مقفلة",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
                else
                {
                    _existingOpeningJournalId = 0;
                    _originalAuditSummary = "قيد افتتاحي جديد (لا توجد أرصدة سابقة)";
                    txtDocumentNo.Clear();
                    txtDescription.Text = DefaultOpeningDescription;

                    bool isPeriodLocked = IsPeriodClosed(dtpDocumentDate.DateValue);
                    this.CurrentDocumentStatus = isPeriodLocked ? DocumentStatus.Posted : DocumentStatus.Draft;

                    _isInternalCalculation = true;
                    dgvOpeningDetails.Rows.Clear();
                    _isInternalCalculation = false;
                    CalculateAndDisplayTotals();

                    ChangeFormMode(FormMode.View);
                }
            }
            catch (Exception ex)
            {
                _isInternalCalculation = false;
                GlobalExceptionHandler.LogError(ex, "Frm_OpeningBalances.LoadExistingOpeningBalance");
                ChangeFormMode(FormMode.View);
            }
        }

        protected override async void RefreshData()
        {
            try
            {
                await LoadExistingOpeningBalanceAsync();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_OpeningBalances.RefreshData");
                MessageBox.Show("تعذر تحديث بيانات القيد الافتتاحي: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task<bool> BindAllowedCurrenciesToRowAsync(DataGridViewRow gridRow, string accId, object preferredCurrencyId, int? includeHistoricalCurId = null)
        {
            List<CurrencyOptionDto> allowedCurrencies = await AccountRepository.GetAllowedCurrencyOptionsForAccountAsync(accId, includeHistoricalCurId);
            var comboCell = gridRow.Cells["Col_Currency"] as DataGridViewComboBoxCell;

            if (comboCell != null && allowedCurrencies != null && allowedCurrencies.Count > 0)
            {
                comboCell.DataSource = allowedCurrencies;
                comboCell.DisplayMember = nameof(CurrencyOptionDto.Cur_Name);
                comboCell.ValueMember = nameof(CurrencyOptionDto.Cur_ID);

                int targetCurId = (preferredCurrencyId != null && !Convert.IsDBNull(preferredCurrencyId) &&
                                   int.TryParse(preferredCurrencyId.ToString(), out int parsedCur))
                    ? parsedCur
                    : allowedCurrencies[0].Cur_ID;

                bool existsInList = allowedCurrencies.Exists(c => c.Cur_ID == targetCurId);
                comboCell.Value = existsInList ? targetCurId : allowedCurrencies[0].Cur_ID;
                comboCell.Tag = comboCell.Value; // حفظ آخر عملة صالحة للتراجع عند رفض التغيير
                return true;
            }

            return false;
        }

        private async Task LoadCurrenciesIntoGridAsync()
        {
            try
            {
                _allCurrenciesCache = await AccountRepository.GetAllCurrencyOptionsAsync();
                _activeCurrenciesCache = await AccountRepository.GetActiveCurrencyOptionsAsync();

                // ربط العمود بكافة العملات لحماية عرض السطور التاريخية دون DataError
                if (_allCurrenciesCache != null && _allCurrenciesCache.Count > 0)
                {
                    Col_Currency.DataSource = _allCurrenciesCache;
                    Col_Currency.DisplayMember = nameof(CurrencyOptionDto.Cur_Name);
                    Col_Currency.ValueMember = nameof(CurrencyOptionDto.Cur_ID);
                }

                dgvOpeningDetails.DataError -= dgvOpeningDetails_DataError;
                dgvOpeningDetails.DataError += dgvOpeningDetails_DataError;
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "LoadCurrencies_OpeningBalances");
            }
        }

        private void dgvOpeningDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = true;
        }

        #endregion

        #region محرك البحث الذكي (F9) لحقول الفلترة الرئيسية والفرعية

        private void FilterTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F9)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                OpenSearchForFilterControl(sender as Control);
            }
        }

        internal override void OnF9Pressed()
        {
            if (OpenSearchForFilterControl(this.ActiveControl))
                return;

            base.OnF9Pressed();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9 && !_isBusy && OpenSearchForFilterControl(this.ActiveControl))
            {
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private bool OpenSearchForFilterControl(Control activeCtrl)
        {
            if (activeCtrl == null) return false;

            if (activeCtrl == txtMainAccFrom || activeCtrl == txtMainAccTo)
            {
                string sql = AccountRepository.GetMainAccountsSearchQuery();
                using (var searchForm = new UniversalSearchForm("البحث عن الحسابات الرئيسية", sql))
                {
                    if (searchForm.ShowDialog(this) == DialogResult.OK && !string.IsNullOrEmpty(searchForm.المعرف_المختار))
                    {
                        activeCtrl.Text = searchForm.المعرف_المختار;
                        if (activeCtrl == txtMainAccFrom && string.IsNullOrWhiteSpace(txtMainAccTo.Text))
                        {
                            txtMainAccTo.Text = searchForm.المعرف_المختار;
                        }
                    }
                }
                return true;
            }

            if (activeCtrl == txtSubAccFrom || activeCtrl == txtSubAccTo)
            {
                string sql = AccountRepository.GetSubAccountsSearchQuery(txtMainAccFrom?.Text, txtMainAccTo?.Text);
                using (var searchForm = new UniversalSearchForm("البحث عن الحسابات الفرعية", sql))
                {
                    if (searchForm.ShowDialog(this) == DialogResult.OK && !string.IsNullOrEmpty(searchForm.المعرف_المختار))
                    {
                        activeCtrl.Text = searchForm.المعرف_المختار;
                        if (activeCtrl == txtSubAccFrom && string.IsNullOrWhiteSpace(txtSubAccTo.Text))
                        {
                            txtSubAccTo.Text = searchForm.المعرف_المختار;
                        }
                    }
                }
                return true;
            }

            return false;
        }

        #endregion

        #region إدارة العملات، أسعار الصرف، وقفل الأعمدة الأجنبية، والحساب العكسي

        private bool IsLocalCurrency(object currencyIdObj)
        {
            if (currencyIdObj == null || Convert.IsDBNull(currencyIdObj)) return true;

            string curIdStr = currencyIdObj.ToString().Trim();
            if (int.TryParse(curIdStr, out int parsedId))
            {
                CurrencyOptionDto cached = _allCurrenciesCache?.Find(c => c.Cur_ID == parsedId);
                if (cached != null) return cached.Is_Local_Currency;
                return parsedId == CurrencyHelper.GetLocalCurrencyId();
            }

            return curIdStr == "1";
        }

        private decimal GetCurrencyExchangeRate(object currencyIdObj)
        {
            if (IsLocalCurrency(currencyIdObj)) return 1.0000m;

            if (currencyIdObj != null && !Convert.IsDBNull(currencyIdObj) && int.TryParse(currencyIdObj.ToString(), out int curId))
            {
                decimal helperRate = CurrencyHelper.GetExchangeRate(curId);
                if (helperRate > 0) return helperRate;

                CurrencyOptionDto cached = _allCurrenciesCache?.Find(c => c.Cur_ID == curId);
                if (cached != null && cached.Exchange_Rate > 0) return cached.Exchange_Rate;
            }
            return 1.0000m;
        }

        private bool IsDuplicateAccountCurrencyRow(int currentRowIndex, string accId, int curId)
        {
            for (int i = 0; i < dgvOpeningDetails.Rows.Count; i++)
            {
                if (i == currentRowIndex) continue;
                var r = dgvOpeningDetails.Rows[i];
                if (r.IsNewRow) continue;

                string otherAcc = r.Cells["Col_AccountId"].Value?.ToString()?.Trim();
                object otherCurObj = r.Cells["Col_Currency"].Value;
                if (string.Equals(otherAcc, accId, StringComparison.OrdinalIgnoreCase) &&
                    otherCurObj != null && !Convert.IsDBNull(otherCurObj) &&
                    Convert.ToInt32(otherCurObj) == curId)
                {
                    return true;
                }
            }
            return false;
        }

        private void ConfigureRowCurrencyLockState(DataGridViewRow row)
        {
            if (row == null || row.IsNewRow) return;

            bool isFormEditable = (this.CurrentMode == FormMode.Edit || this.CurrentMode == FormMode.New)
                                  && this.CurrentDocumentStatus != DocumentStatus.Posted;
            bool isLocal = IsLocalCurrency(row.Cells["Col_Currency"].Value);

            row.Cells["Col_AccountId"].ReadOnly = true;
            row.Cells["Col_AccountName"].ReadOnly = true;

            if (!isFormEditable)
            {
                row.Cells["Col_Currency"].ReadOnly = true;
                row.Cells["Col_ExchangeRate"].ReadOnly = true;
                row.Cells["Col_ForeignDebit"].ReadOnly = true;
                row.Cells["Col_ForeignCredit"].ReadOnly = true;
                row.Cells["Col_Debit"].ReadOnly = true;
                row.Cells["Col_Credit"].ReadOnly = true;
                row.Cells["Col_Memo"].ReadOnly = true;
                return;
            }

            var comboCell = row.Cells["Col_Currency"] as DataGridViewComboBoxCell;
            int allowedCurrenciesCount = (comboCell?.DataSource as List<CurrencyOptionDto>)?.Count ?? 1;
            row.Cells["Col_Currency"].ReadOnly = (allowedCurrenciesCount <= 1);

            row.Cells["Col_ExchangeRate"].ReadOnly = isLocal;
            row.Cells["Col_ForeignDebit"].ReadOnly = isLocal;
            row.Cells["Col_ForeignCredit"].ReadOnly = isLocal;

            Color foreignBgColor = isLocal ? Color.FromArgb(235, 235, 235) : Color.White;
            row.Cells["Col_ExchangeRate"].Style.BackColor = foreignBgColor;
            row.Cells["Col_ForeignDebit"].Style.BackColor = foreignBgColor;
            row.Cells["Col_ForeignCredit"].Style.BackColor = foreignBgColor;

            row.Cells["Col_Debit"].ReadOnly = false;
            row.Cells["Col_Credit"].ReadOnly = false;
            row.Cells["Col_Memo"].ReadOnly = false;
        }

        private void ApplyCurrencyRulesToAllRows()
        {
            if (dgvOpeningDetails == null) return;

            bool prevCalcState = _isInternalCalculation;
            _isInternalCalculation = true;
            try
            {
                foreach (DataGridViewRow row in dgvOpeningDetails.Rows)
                {
                    if (!row.IsNewRow) ConfigureRowCurrencyLockState(row);
                }
            }
            finally
            {
                _isInternalCalculation = prevCalcState;
            }
        }

        private void dgvOpeningDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvOpeningDetails.IsCurrentCellDirty && dgvOpeningDetails.CurrentCell is DataGridViewComboBoxCell)
            {
                dgvOpeningDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvOpeningDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_isInternalCalculation || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            try
            {
                _isInternalCalculation = true;
                var row = dgvOpeningDetails.Rows[e.RowIndex];
                string colName = dgvOpeningDetails.Columns[e.ColumnIndex].Name;
                string accId = row.Cells["Col_AccountId"].Value?.ToString()?.Trim() ?? string.Empty;
                string accName = row.Cells["Col_AccountName"].Value?.ToString()?.Trim() ?? accId;

                if (colName == "Col_Currency")
                {
                    var curCell = row.Cells["Col_Currency"];
                    if (curCell.Value != null && !Convert.IsDBNull(curCell.Value) && !string.IsNullOrWhiteSpace(accId))
                    {
                        int newCurId = Convert.ToInt32(curCell.Value);

                        // 1. منع تكرار (الحساب + العملة) في سطرين
                        if (IsDuplicateAccountCurrencyRow(e.RowIndex, accId, newCurId))
                        {
                            MessageBox.Show($"الحساب [{accName}] مسجّل مسبقاً بنفس هذه العملة في سطر آخر!", "منع التكرار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            if (curCell.Tag != null) curCell.Value = curCell.Tag;
                            return;
                        }

                        // 2. فحص تجميد العملة سيادياً أو على الحساب أو الحساب الأب
                        var status = CurrencyHelper.CheckCurrencyTransactionStatus(accId, newCurId);
                        if (!status.IsGloballyActive || status.IsAccountFrozen || status.IsParentFrozen)
                        {
                            string msg = !status.IsGloballyActive
                                ? "العملة المختارة موقوفة سيادياً من إدارة النظام ولا يمكن استخدامها."
                                : status.IsParentFrozen
                                    ? $"عذراً! هذه العملة مجمدة من الحساب الأب للحساب [{accName}]."
                                    : $"عذراً! هذه العملة مجمدة حالياً للحساب [{accName}].";

                            MessageBox.Show(msg, "تجميد عملة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            if (curCell.Tag != null) curCell.Value = curCell.Tag;
                            return;
                        }

                        curCell.Tag = curCell.Value;
                    }

                    bool isLocalNow = IsLocalCurrency(row.Cells["Col_Currency"].Value);
                    decimal autoRate = GetCurrencyExchangeRate(row.Cells["Col_Currency"].Value);
                    row.Cells["Col_ExchangeRate"].Value = autoRate;
                    ConfigureRowCurrencyLockState(row);

                    if (isLocalNow)
                    {
                        row.Cells["Col_ForeignDebit"].Value = 0.00m;
                        row.Cells["Col_ForeignCredit"].Value = 0.00m;
                    }
                    else
                    {
                        decimal fDeb = ParseDecimalSafe(row.Cells["Col_ForeignDebit"].Value, 0m);
                        decimal fCred = ParseDecimalSafe(row.Cells["Col_ForeignCredit"].Value, 0m);
                        decimal locDeb = ParseDecimalSafe(row.Cells["Col_Debit"].Value, 0m);
                        decimal locCred = ParseDecimalSafe(row.Cells["Col_Credit"].Value, 0m);

                        if (fDeb > 0) row.Cells["Col_Debit"].Value = Math.Round(fDeb * autoRate, 2);
                        else if (locDeb > 0 && autoRate > 0) row.Cells["Col_ForeignDebit"].Value = Math.Round(locDeb / autoRate, 2);

                        if (fCred > 0) row.Cells["Col_Credit"].Value = Math.Round(fCred * autoRate, 2);
                        else if (locCred > 0 && autoRate > 0) row.Cells["Col_ForeignCredit"].Value = Math.Round(locCred / autoRate, 2);
                    }
                }

                bool isLocal = IsLocalCurrency(row.Cells["Col_Currency"].Value);
                decimal rate = ParseDecimalSafe(row.Cells["Col_ExchangeRate"].Value, 1.0000m);

                if (colName == "Col_ExchangeRate" && !isLocal)
                {
                    int curId = Convert.ToInt32(row.Cells["Col_Currency"].Value ?? 1);
                    string rateErr = string.Empty;

                    if (rate <= 0 || !CurrencyHelper.IsExchangeRateValid(curId, rate, out rateErr))
                    {
                        MessageBox.Show(string.IsNullOrWhiteSpace(rateErr) ? "سعر الصرف غير صالح!" : rateErr, "رقابة سعر الصرف", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        rate = GetCurrencyExchangeRate(curId);
                        row.Cells["Col_ExchangeRate"].Value = rate;
                    }
                }

                else if (rate <= 0)
                {
                    rate = 1.0000m;
                    row.Cells["Col_ExchangeRate"].Value = 1.0000m;
                }

                decimal fDebit = ParseDecimalSafe(row.Cells["Col_ForeignDebit"].Value, 0m);
                decimal fCredit = ParseDecimalSafe(row.Cells["Col_ForeignCredit"].Value, 0m);
                decimal debit = ParseDecimalSafe(row.Cells["Col_Debit"].Value, 0m);
                decimal credit = ParseDecimalSafe(row.Cells["Col_Credit"].Value, 0m);

                if (colName == "Col_ForeignDebit")
                {
                    if (fDebit > 0)
                    {
                        row.Cells["Col_ForeignCredit"].Value = 0.00m;
                        row.Cells["Col_Credit"].Value = 0.00m;
                        row.Cells["Col_Debit"].Value = Math.Round(fDebit * rate, 2);
                    }
                    else
                    {
                        row.Cells["Col_Debit"].Value = 0.00m;
                    }
                }
                else if (colName == "Col_ForeignCredit")
                {
                    if (fCredit > 0)
                    {
                        row.Cells["Col_ForeignDebit"].Value = 0.00m;
                        row.Cells["Col_Debit"].Value = 0.00m;
                        row.Cells["Col_Credit"].Value = Math.Round(fCredit * rate, 2);
                    }
                    else
                    {
                        row.Cells["Col_Credit"].Value = 0.00m;
                    }
                }
                else if (colName == "Col_Debit")
                {
                    if (debit > 0)
                    {
                        row.Cells["Col_Credit"].Value = 0.00m;
                        row.Cells["Col_ForeignCredit"].Value = 0.00m;
                        if (!isLocal && rate > 0)
                            row.Cells["Col_ForeignDebit"].Value = Math.Round(debit / rate, 2);
                    }
                    else if (!isLocal)
                    {
                        row.Cells["Col_ForeignDebit"].Value = 0.00m;
                    }
                }
                else if (colName == "Col_Credit")
                {
                    if (credit > 0)
                    {
                        row.Cells["Col_Debit"].Value = 0.00m;
                        row.Cells["Col_ForeignDebit"].Value = 0.00m;
                        if (!isLocal && rate > 0)
                            row.Cells["Col_ForeignCredit"].Value = Math.Round(credit / rate, 2);
                    }
                    else if (!isLocal)
                    {
                        row.Cells["Col_ForeignCredit"].Value = 0.00m;
                    }
                }
                else if (colName == "Col_ExchangeRate" && !isLocal)
                {
                    if (fDebit > 0) row.Cells["Col_Debit"].Value = Math.Round(fDebit * rate, 2);
                    if (fCredit > 0) row.Cells["Col_Credit"].Value = Math.Round(fCredit * rate, 2);
                }

                CalculateAndDisplayTotals();
            }
            finally
            {
                _isInternalCalculation = false;
            }
        }

        private decimal ParseDecimalSafe(object val, decimal defaultValue)
        {
            if (val == null || Convert.IsDBNull(val)) return defaultValue;
            return decimal.TryParse(val.ToString(), out decimal result) ? result : defaultValue;
        }

        private void CalculateAndDisplayTotals()
        {
            decimal totalDebit = 0;
            decimal totalCredit = 0;

            foreach (DataGridViewRow row in dgvOpeningDetails.Rows)
            {
                if (row.IsNewRow) continue;

                totalDebit += ParseDecimalSafe(row.Cells["Col_Debit"]?.Value, 0m);
                totalCredit += ParseDecimalSafe(row.Cells["Col_Credit"]?.Value, 0m);
            }

            lblTotalDebitVal.Text = totalDebit.ToString("N2");
            lblTotalCreditVal.Text = totalCredit.ToString("N2");
        }

        #endregion

    }
}