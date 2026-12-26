using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Data;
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
        private DataTable _dtAllCurrenciesCache = new DataTable();
        private DataTable _dtActiveCurrenciesCache = new DataTable();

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
                if (cmbFilterCurrency != null && _dtActiveCurrenciesCache != null)
                {
                    cmbFilterCurrency.DataSource = _dtActiveCurrenciesCache.Copy();
                    cmbFilterCurrency.DisplayMember = "Cur_Name";
                    cmbFilterCurrency.ValueMember = "Cur_ID";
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

                DataTable dtHeader = await AccountRepository.GetSingleOpeningBalanceHeaderAsync(docDate);

                if (dtHeader != null && dtHeader.Rows.Count > 0)
                {
                    DataRow hRow = dtHeader.Rows[0];
                    _existingOpeningJournalId = Convert.ToInt64(hRow["Journal_ID"]);
                    txtDocumentNo.Text = _existingOpeningJournalId.ToString();
                    txtDescription.Text = hRow["Notes"]?.ToString() ?? DefaultOpeningDescription;

                    if (hRow["Journal_Date"] != DBNull.Value)
                    {
                        dtpDocumentDate.DateValue = Convert.ToDateTime(hRow["Journal_Date"]);
                    }

                    bool isPeriodLocked = IsPeriodClosed(dtpDocumentDate.DateValue);
                    // القيد الافتتاحي قابل للتعديل طالما الفترة مفتوحة، ومقفل بالكامل عند إقفال الفترة
                    this.CurrentDocumentStatus = isPeriodLocked ? DocumentStatus.Posted : DocumentStatus.Pending;

                    DataTable dtDetails = await AccountRepository.GetSingleOpeningBalanceDetailsAsync(_existingOpeningJournalId);
                    _originalAuditSummary = AccountRepository.BuildOpeningBalanceAuditSummary(
                        _existingOpeningJournalId, dtpDocumentDate.DateValue, txtDescription.Text, dtDetails);

                    _isInternalCalculation = true;
                    dgvOpeningDetails.Rows.Clear();

                    if (dtDetails != null && dtDetails.Rows.Count > 0)
                    {
                        foreach (DataRow row in dtDetails.Rows)
                        {
                            int rowIndex = dgvOpeningDetails.Rows.Add();
                            var gridRow = dgvOpeningDetails.Rows[rowIndex];

                            string accId = row["Account_ID"].ToString().Trim();
                            int curId = row["Currency_ID"] != DBNull.Value ? Convert.ToInt32(row["Currency_ID"]) : 1;
                            decimal exchRate = ParseDecimalSafe(row["Exchange_Rate"], 1.0000m);
                            decimal fDebit = ParseDecimalSafe(row["Foreign_Debit"], 0.00m);
                            decimal fCredit = ParseDecimalSafe(row["Foreign_Credit"], 0.00m);
                            decimal debit = ParseDecimalSafe(row["Debit"], 0.00m);
                            decimal credit = ParseDecimalSafe(row["Credit"], 0.00m);

                            gridRow.Cells["Col_AccountId"].Value = accId;
                            gridRow.Cells["Col_AccountName"].Value = row["Acc_Name"];

                            // تمرير العملة التاريخية لضمان ظهورها حتى لو جُمّدت أو أُوقفت لاحقاً
                            await BindAllowedCurrenciesToRowAsync(gridRow, accId, curId, includeHistoricalCurId: curId);

                            gridRow.Cells["Col_ExchangeRate"].Value = exchRate;
                            gridRow.Cells["Col_ForeignDebit"].Value = fDebit;
                            gridRow.Cells["Col_ForeignCredit"].Value = fCredit;
                            gridRow.Cells["Col_Debit"].Value = debit;
                            gridRow.Cells["Col_Credit"].Value = credit;
                            gridRow.Cells["Col_Memo"].Value = row["Description"]?.ToString() ?? "رصيد افتتاحى مرحل";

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
            DataTable dtAllowedCur = await AccountRepository.GetAllowedCurrenciesForAccountAsync(accId, includeHistoricalCurId);
            var comboCell = gridRow.Cells["Col_Currency"] as DataGridViewComboBoxCell;

            if (comboCell != null && dtAllowedCur != null && dtAllowedCur.Rows.Count > 0)
            {
                comboCell.DataSource = dtAllowedCur;
                comboCell.DisplayMember = "Cur_Name";
                comboCell.ValueMember = "Cur_ID";

                object targetCur = (preferredCurrencyId != null && preferredCurrencyId != DBNull.Value)
                    ? preferredCurrencyId
                    : dtAllowedCur.Rows[0]["Cur_ID"];

                Type targetType = dtAllowedCur.Columns["Cur_ID"].DataType;
                object typedTarget = Convert.ChangeType(targetCur, targetType);

                bool existsInList = false;
                foreach (DataRow r in dtAllowedCur.Rows)
                {
                    if (r["Cur_ID"].ToString() == typedTarget.ToString())
                    {
                        existsInList = true;
                        break;
                    }
                }

                comboCell.Value = existsInList ? typedTarget : dtAllowedCur.Rows[0]["Cur_ID"];
                comboCell.Tag = comboCell.Value; // حفظ آخر عملة صالحة للتراجع عند رفض التغيير
                return true;
            }

            return false;
        }

        private async Task LoadCurrenciesIntoGridAsync()
        {
            try
            {
                _dtAllCurrenciesCache = await AccountRepository.GetAllCurrenciesAsync();
                _dtActiveCurrenciesCache = await AccountRepository.GetActiveCurrenciesAsync();

                // ربط العمود بكافة العملات لحماية عرض السطور التاريخية دون DataError
                if (_dtAllCurrenciesCache != null && _dtAllCurrenciesCache.Rows.Count > 0)
                {
                    Col_Currency.DataSource = _dtAllCurrenciesCache;
                    Col_Currency.DisplayMember = "Cur_Name";
                    Col_Currency.ValueMember = "Cur_ID";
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
            if (currencyIdObj == null || currencyIdObj == DBNull.Value) return true;

            string curIdStr = currencyIdObj.ToString().Trim();
            if (_dtAllCurrenciesCache != null && _dtAllCurrenciesCache.Rows.Count > 0)
            {
                foreach (DataRow r in _dtAllCurrenciesCache.Rows)
                {
                    if (r["Cur_ID"].ToString().Trim() == curIdStr)
                    {
                        if (_dtAllCurrenciesCache.Columns.Contains("Is_Local_Currency") && r["Is_Local_Currency"] != DBNull.Value)
                            return Convert.ToBoolean(r["Is_Local_Currency"]);
                        if (_dtAllCurrenciesCache.Columns.Contains("Is_Local") && r["Is_Local"] != DBNull.Value)
                            return Convert.ToBoolean(r["Is_Local"]);
                        break;
                    }
                }
            }

            if (int.TryParse(curIdStr, out int parsedId))
                return parsedId == CurrencyHelper.GetLocalCurrencyId();

            return curIdStr == "1";
        }

        private decimal GetCurrencyExchangeRate(object currencyIdObj)
        {
            if (IsLocalCurrency(currencyIdObj)) return 1.0000m;

            if (currencyIdObj != null && currencyIdObj != DBNull.Value && int.TryParse(currencyIdObj.ToString(), out int curId))
            {
                decimal helperRate = CurrencyHelper.GetExchangeRate(curId);
                if (helperRate > 0) return helperRate;
            }

            string curIdStr = currencyIdObj?.ToString()?.Trim() ?? string.Empty;
            if (_dtAllCurrenciesCache != null && _dtAllCurrenciesCache.Rows.Count > 0)
            {
                foreach (DataRow r in _dtAllCurrenciesCache.Rows)
                {
                    if (r["Cur_ID"].ToString().Trim() == curIdStr && _dtAllCurrenciesCache.Columns.Contains("Exchange_Rate") && r["Exchange_Rate"] != DBNull.Value)
                    {
                        decimal rate = ParseDecimalSafe(r["Exchange_Rate"], 1.0000m);
                        return rate > 0 ? rate : 1.0000m;
                    }
                }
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
                    otherCurObj != null && otherCurObj != DBNull.Value &&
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
            int allowedCurrenciesCount = (comboCell?.DataSource as DataTable)?.Rows.Count ?? 1;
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
                    if (curCell.Value != null && curCell.Value != DBNull.Value && !string.IsNullOrWhiteSpace(accId))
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
            if (val == null || val == DBNull.Value) return defaultValue;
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

        #region تجاوزات BaseEntryForm السيادية والقفل والتدقيق (Upsert Opening Balance)

        protected override string GetCurrentRecordIdForLock()
        {
            // قفل موحّد على مستوى العام المالي (OPN-YYYY) يعمل حتى قبل أول حفظ
            return GetOpeningReferenceKey();
        }

        protected override string GetCurrentRecordIdForAudit()
        {
            return _existingOpeningJournalId > 0
                ? _existingOpeningJournalId.ToString()
                : GetOpeningReferenceKey();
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
            if (actionType == "UPDATE")
                return _wasNewOpeningBeforeSave ? "إنشاء القيد الافتتاحي الموحد" : "تعديل القيد الافتتاحي الموحد";
            return base.GetAuditActionNotes(actionType);
        }

        public override void OnNew()
        {
            if (_existingOpeningJournalId > 0)
            {
                MessageBox.Show(
                    $"يوجد قيد افتتاحي موحد مسجل مسبقاً برقم ({_existingOpeningJournalId}).\n" +
                    $"سياسة النظام تعتمد قيداً افتتاحياً واحداً يتم تعديله وإضافة الحسابات الجديدة إليه مباشرة دون تكرار القيود.",
                    "القيد الافتتاحي الموحد",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                OnEdit();
                return;
            }

            OnEdit();
        }

        public override async void OnEdit()
        {
            await TryEnterEditModeAsync();
        }

        private async Task<bool> TryEnterEditModeAsync()
        {
            try
            {
                if (IsPeriodClosed(dtpDocumentDate.DateValue))
                {
                    MessageBox.Show(
                        "لا يمكن تعديل القيد الافتتاحي: الفترة المالية الحالية مقفلة لحماية الدفاتر.",
                        "فترة مقفلة",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Stop);
                    this.CurrentDocumentStatus = DocumentStatus.Posted;
                    ChangeFormMode(_existingOpeningJournalId > 0 ? FormMode.RecordSelected : FormMode.View);
                    return false;
                }

                // الطبقة الأولى: حجز القفل الحصري النشط عبر RecordLockService لمنع التعديل المتزامن
                if (!await TryAcquireEditLockAsync())
                    return false;

                // الطبقة الثانية: فحص حي لبصمة القيد في قاعدة البيانات لاكتشاف أي تعديل من شاشة أخرى
                var liveState = await AccountRepository.GetOpeningBalanceConcurrencyStateAsync(dtpDocumentDate.DateValue);
                if (!string.Equals(liveState.StateSignature, _loadedStateSignature, StringComparison.Ordinal))
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show(
                        "تنبيه تزامن: تم تعديل القيد الافتتاحي من شاشة أخرى أو من قِبل مستخدم آخر أثناء استعراضك له.\nتم تحديث الشاشة بأحدث بيانات محفوظة؛ يرجى مراجعتها ثم النقر على «تعديل» مجدداً.",
                        "تحديث البيانات",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    await LoadExistingOpeningBalanceAsync();
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtDescription.Text))
                    txtDescription.Text = DefaultOpeningDescription;

                ChangeFormMode(FormMode.Edit);
                return true;
            }
            catch (Exception ex)
            {
                await ReleaseActiveLockAsync();
                GlobalExceptionHandler.LogError(ex, "Frm_OpeningBalances.OnEdit");
                MessageBox.Show("خطأ أثناء التحقق من حالة القيد الافتتاحي قبل التعديل: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public override async void OnCancel()
        {
            try
            {
                DialogResult result = MessageBox.Show(
                    "هل أنت متأكد من إلغاء كافة التغييرات الحالية والتراجع؟",
                    "تأكيد التراجع",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (result != DialogResult.Yes)
                    return;

                await ReleaseActiveLockAsync();
                await LoadExistingOpeningBalanceAsync();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_OpeningBalances.OnCancel");
                MessageBox.Show("حدث خطأ أثناء التراجع: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public override void OnDelete()
        {
            MessageBox.Show(
                "حظر سيادي: لا يُسمح بحذف القيد الافتتاحي الموحد للنظام؛ يمكنك تصفير أرصدة الحسابات المطلوبة وحفظ التعديل.",
                "حماية القيد الافتتاحي",
                MessageBoxButtons.OK,
                MessageBoxIcon.Stop);
        }

        protected override bool ValidateFields(Control parent)
        {
            this.Validate();
            if (dgvOpeningDetails != null) dgvOpeningDetails.EndEdit();

            if (!ValidateFinancialPeriodBeforeSave(dtpDocumentDate.DateValue))
                return false;

            if (dgvOpeningDetails == null || dgvOpeningDetails.Rows.Count == 0)
            {
                MessageBox.Show("يجب إنزال أو إدخال حسابات في جدول الأرصدة الافتتاحية أولاً.", "تحقق أمني", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            decimal totalDebit = 0;
            decimal totalCredit = 0;
            var seenAccountCurrencies = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (DataGridViewRow row in dgvOpeningDetails.Rows)
            {
                if (row.IsNewRow) continue;

                string accId = row.Cells["Col_AccountId"]?.Value?.ToString()?.Trim();
                string accName = row.Cells["Col_AccountName"]?.Value?.ToString()?.Trim() ?? accId;

                if (string.IsNullOrWhiteSpace(accId))
                {
                    MessageBox.Show("يوجد سطر بدون رقم حساب، يرجى استكماله أو حذفه.", "تحقق أمني", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (row.Cells["Col_Currency"]?.Value == null || row.Cells["Col_Currency"].Value == DBNull.Value)
                {
                    MessageBox.Show($"يرجى اختيار عملة صالحة للحساب [{accName}].", "تحقق أمني", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }

                int curId = Convert.ToInt32(row.Cells["Col_Currency"].Value);
                string lineKey = BuildLineKey(accId, curId);

                if (!seenAccountCurrencies.Add(lineKey))
                {
                    MessageBox.Show($"يوجد تكرار للحساب [{accName}] بنفس العملة في أكثر من سطر! يرجى إزالة التكرار قبل الحفظ.", "منع التكرار", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }

                decimal rate = ParseDecimalSafe(row.Cells["Col_ExchangeRate"]?.Value, 1.0000m);
                decimal fDebit = ParseDecimalSafe(row.Cells["Col_ForeignDebit"]?.Value, 0m);
                decimal fCredit = ParseDecimalSafe(row.Cells["Col_ForeignCredit"]?.Value, 0m);
                decimal debit = ParseDecimalSafe(row.Cells["Col_Debit"]?.Value, 0m);
                decimal credit = ParseDecimalSafe(row.Cells["Col_Credit"]?.Value, 0m);

                if (debit < 0 || credit < 0 || fDebit < 0 || fCredit < 0)
                {
                    MessageBox.Show($"لا يمكن إدخال قيم سالبة للحساب [{accName}].", "خطأ محاسبي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }

                if (debit > 0 && credit > 0)
                {
                    MessageBox.Show($"لا يمكن إدخال رصيد مدين ودائن في آن واحد لنفس السطر للحساب [{accName}].", "خطأ محاسبي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }

                bool hasBalance = (debit > 0 || credit > 0 || fDebit > 0 || fCredit > 0);
                if (hasBalance)
                {
                    // فحص هل هذا السطر تاريخي ولم يتغير (لحماية السطور التاريخية التي جُمّدت عملتها لاحقاً)
                    bool isUnchangedHistoricalLine = _originalLinesSnapshot.TryGetValue(lineKey, out var orig) &&
                        orig.Rate == rate && orig.Debit == debit && orig.Credit == credit &&
                        orig.FDebit == fDebit && orig.FCredit == fCredit;

                    if (!isUnchangedHistoricalLine)
                    {
                        var curStatus = CurrencyHelper.CheckCurrencyTransactionStatus(accId, curId);
                        if (!curStatus.IsGloballyActive || curStatus.IsAccountFrozen || curStatus.IsParentFrozen)
                        {
                            MessageBox.Show($"لا يمكن الحفظ! العملة المختارة للحساب [{accName}] موقوفة أو مجمدة.", "تجميد عملة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }

                        string rateErr = string.Empty;
                        if (rate <= 0 || !CurrencyHelper.IsExchangeRateValid(curId, rate, out rateErr))
                        {
                            MessageBox.Show($"الحساب [{accName}]: {(string.IsNullOrWhiteSpace(rateErr) ? "سعر الصرف غير صالح" : rateErr)}", "رقابة سعر الصرف", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }
                    }

                    bool isLocal = IsLocalCurrency(curId);
                    if (!isLocal)
                    {
                        if (debit > 0 && fDebit <= 0)
                        {
                            MessageBox.Show($"يرجى التأكد من المبلغ الأجنبي المدين للحساب [{accName}].", "رقابة العملات", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }
                        if (credit > 0 && fCredit <= 0)
                        {
                            MessageBox.Show($"يرجى التأكد من المبلغ الأجنبي الدائن للحساب [{accName}].", "رقابة العملات", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }
                    }
                }

                totalDebit += debit;
                totalCredit += credit;
            }

            if (totalDebit == 0 && totalCredit == 0 && _existingOpeningJournalId == 0)
            {
                MessageBox.Show("لا يمكن حفظ قيد افتتاحي بقيم صفرية بالكامل.", "خطأ محاسبي", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // الإبقاء على التحذير المرن (Yes/No) عند عدم الاتزان لإتاحة إدخال الأرصدة على مراحل
            if (Math.Abs(totalDebit - totalCredit) > 0.001m)
            {
                decimal diff = Math.Abs(totalDebit - totalCredit);
                DialogResult warnResult = MessageBox.Show(
                    $"تنبيه محاسبي: القيد الافتتاحي غير متزن محلياً!\n\n" +
                    $"إجمالي المدين المحلي: {totalDebit:N2}\n" +
                    $"إجمالي الدائن المحلي: {totalCredit:N2}\n" +
                    $"فارق عدم الاتزان: {diff:N2}\n\n" +
                    $"هل ترغب في الاستمرار وحفظ وتحديث القيد الافتتاحي الموحد على أي حال؟",
                    "تنبيه عدم اتزان القيد",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1);

                if (warnResult == DialogResult.No)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// الحفظ الذري الموحد (Upsert ACID Transaction) عبر طبقة المستودع
        /// </summary>
        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
            this.Validate();
            if (dgvOpeningDetails != null) dgvOpeningDetails.EndEdit();

            DataTable dtLines = new DataTable();
            dtLines.Columns.Add("Account_ID", typeof(string));
            dtLines.Columns.Add("Currency_ID", typeof(int));
            dtLines.Columns.Add("Exchange_Rate", typeof(decimal));
            dtLines.Columns.Add("Foreign_Debit", typeof(decimal));
            dtLines.Columns.Add("Foreign_Credit", typeof(decimal));
            dtLines.Columns.Add("Debit", typeof(decimal));
            dtLines.Columns.Add("Credit", typeof(decimal));
            dtLines.Columns.Add("Description", typeof(string));

            foreach (DataGridViewRow row in dgvOpeningDetails.Rows)
            {
                if (row.IsNewRow) continue;

                decimal debit = ParseDecimalSafe(row.Cells["Col_Debit"]?.Value, 0m);
                decimal credit = ParseDecimalSafe(row.Cells["Col_Credit"]?.Value, 0m);
                decimal foreignDebit = ParseDecimalSafe(row.Cells["Col_ForeignDebit"]?.Value, 0m);
                decimal foreignCredit = ParseDecimalSafe(row.Cells["Col_ForeignCredit"]?.Value, 0m);

                if (debit == 0m && credit == 0m && foreignDebit == 0m && foreignCredit == 0m)
                    continue;

                int curId = Convert.ToInt32(row.Cells["Col_Currency"]?.Value ?? 1);
                bool isLocal = IsLocalCurrency(curId);
                decimal rate = isLocal ? 1.0000m : ParseDecimalSafe(row.Cells["Col_ExchangeRate"]?.Value, 1.0000m);

                dtLines.Rows.Add(
                    row.Cells["Col_AccountId"].Value.ToString().Trim(),
                    curId,
                    rate,
                    isLocal ? 0m : foreignDebit,
                    isLocal ? 0m : foreignCredit,
                    debit,
                    credit,
                    row.Cells["Col_Memo"]?.Value?.ToString()?.Trim() ?? "رصيد افتتاحى مرحل"
                );
            }

            string notes = string.IsNullOrWhiteSpace(txtDescription.Text)
                ? DefaultOpeningDescription
                : txtDescription.Text.Trim();

            _wasNewOpeningBeforeSave = (_existingOpeningJournalId == 0);

            try
            {
                long savedId = await AccountRepository.UpsertOpeningBalanceAsync(
                    _existingOpeningJournalId,
                    dtpDocumentDate.DateValue,
                    notes,
                    GetEffectiveUserId(),
                    dtLines,
                    transaction);

                _existingOpeningJournalId = savedId;
                txtDocumentNo.Text = savedId.ToString();
                _lastSavedAuditSummary = AccountRepository.BuildOpeningBalanceAuditSummary(
                    savedId, dtpDocumentDate.DateValue, notes, dtLines);

                return true;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "تضارب في التزامن", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);

            bool isLocked = isReadOnly || (this.CurrentDocumentStatus == DocumentStatus.Posted);

            txtDocumentNo.ReadOnly = true;
            txtDescription.ReadOnly = isLocked;
            dtpDocumentDate.Enabled = false;

            if (dgvOpeningDetails != null)
            {
                dgvOpeningDetails.Enabled = true;
                dgvOpeningDetails.ReadOnly = isLocked;
                dgvOpeningDetails.AllowUserToAddRows = false;
                dgvOpeningDetails.AllowUserToDeleteRows = false;
                ApplyCurrencyRulesToAllRows();
            }

            // أدوات الفلترة والبحث الفوري تبقى متاحة دائماً للاستعراض والتصفية
            if (txtMainAccFrom != null) txtMainAccFrom.ReadOnly = false;
            if (txtMainAccTo != null) txtMainAccTo.ReadOnly = false;
            if (txtSubAccFrom != null) txtSubAccFrom.ReadOnly = false;
            if (txtSubAccTo != null) txtSubAccTo.ReadOnly = false;
            if (cmbFilterCurrency != null) cmbFilterCurrency.Enabled = true;
            if (txtQuickSearch != null) txtQuickSearch.ReadOnly = false;
            if (button1 != null) button1.Enabled = (this.CurrentDocumentStatus != DocumentStatus.Posted);
        }

        #endregion

        #region محرك الإنزال والدمج الذكي والبحث الفوري

        private async void btnImportAccounts_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            try
            {
                _isBusy = true;
                if (button1 != null) button1.Enabled = false;

                // الدخول التلقائي الآمن لوضع التعديل وحجز القفل قبل إنزال حسابات جديدة
                if (this.CurrentMode != FormMode.Edit && this.CurrentMode != FormMode.New)
                {
                    bool enteredEdit = await TryEnterEditModeAsync();
                    if (!enteredEdit) return;
                }

                string mainFrom = txtMainAccFrom?.Text.Trim();
                string mainTo = txtMainAccTo?.Text.Trim();
                string subFrom = txtSubAccFrom?.Text.Trim();
                string subTo = txtSubAccTo?.Text.Trim();

                int? currencyFilterId = null;
                if (cmbFilterCurrency != null && cmbFilterCurrency.SelectedValue != null)
                {
                    if (int.TryParse(cmbFilterCurrency.SelectedValue.ToString(), out int curId) && curId > 0)
                    {
                        currencyFilterId = curId;
                    }
                }

                DataTable dtAccounts = await AccountRepository.GetAccountsForOpeningBalanceAdvancedAsync(
                    mainFrom, mainTo, subFrom, subTo, currencyFilterId);

                if (dtAccounts == null || dtAccounts.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد حسابات مطابقة لمعايير الفلترة والعملة المحددة.", "تنبيه ذكي", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // فهرسة سريعة لمنع تكرار (الحساب + العملة)
                var existingKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (DataGridViewRow existingRow in dgvOpeningDetails.Rows)
                {
                    if (existingRow.IsNewRow) continue;
                    string exAccId = existingRow.Cells["Col_AccountId"].Value?.ToString()?.Trim();
                    object exCurObj = existingRow.Cells["Col_Currency"].Value;
                    if (!string.IsNullOrWhiteSpace(exAccId) && exCurObj != null && exCurObj != DBNull.Value)
                    {
                        existingKeys.Add(BuildLineKey(exAccId, Convert.ToInt32(exCurObj)));
                    }
                }

                _isInternalCalculation = true;
                int newlyAddedCount = 0;

                foreach (DataRow row in dtAccounts.Rows)
                {
                    string accId = row["Acc_ID"].ToString().Trim();
                    int rowCurId = Convert.ToInt32(row["Default_Currency_Id"]);
                    string key = BuildLineKey(accId, rowCurId);

                    if (existingKeys.Contains(key)) continue;

                    int rowIndex = dgvOpeningDetails.Rows.Add();
                    var gridRow = dgvOpeningDetails.Rows[rowIndex];

                    gridRow.Cells["Col_AccountId"].Value = accId;
                    gridRow.Cells["Col_AccountName"].Value = row["Acc_Name"];

                    bool bound = await BindAllowedCurrenciesToRowAsync(gridRow, accId, rowCurId);
                    if (!bound)
                    {
                        dgvOpeningDetails.Rows.RemoveAt(rowIndex);
                        continue;
                    }

                    decimal defaultExchangeRate = GetCurrencyExchangeRate(gridRow.Cells["Col_Currency"].Value);

                    gridRow.Cells["Col_ExchangeRate"].Value = defaultExchangeRate;
                    gridRow.Cells["Col_ForeignDebit"].Value = 0.00m;
                    gridRow.Cells["Col_ForeignCredit"].Value = 0.00m;
                    gridRow.Cells["Col_Debit"].Value = 0.00m;
                    gridRow.Cells["Col_Credit"].Value = 0.00m;
                    gridRow.Cells["Col_Memo"].Value = row["Memo"];

                    ConfigureRowCurrencyLockState(gridRow);
                    existingKeys.Add(key);
                    newlyAddedCount++;
                }

                _isInternalCalculation = false;
                CalculateAndDisplayTotals();

                if (newlyAddedCount > 0)
                {
                    MessageBox.Show(
                        $"تم إنزال ودمج ({newlyAddedCount}) سطراً بنجاح.\nيمكنك إدخال الأرصدة مباشرة ثم النقر على «حفظ».",
                        "عملية ناجحة",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "كافة الحسابات المطابقة لخيارات الفلترة هذه منزلة مسبقاً في القيد الافتتاحي.",
                        "تنبيه ذكي",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                _isInternalCalculation = false;
                GlobalExceptionHandler.LogError(ex, "Frm_OpeningBalances.ImportAccounts");
                MessageBox.Show("حدث خطأ أثناء عملية الإنزال: " + ex.Message, "خطأ فني", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBusy = false;
                if (button1 != null) button1.Enabled = (this.CurrentDocumentStatus != DocumentStatus.Posted);
            }
        }

        private void TxtQuickSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgvOpeningDetails == null) return;

            string keyword = txtQuickSearch?.Text.Trim().ToLower() ?? string.Empty;

            // إزالة الخلية النشطة قبل الإخفاء لمنع استثناء WinForms الشهير عند إخفاء الصف المحدد
            if (dgvOpeningDetails.IsCurrentCellInEditMode)
                dgvOpeningDetails.EndEdit();

            dgvOpeningDetails.CurrentCell = null;

            foreach (DataGridViewRow row in dgvOpeningDetails.Rows)
            {
                if (row.IsNewRow) continue;

                string accId = row.Cells["Col_AccountId"].Value?.ToString().ToLower() ?? string.Empty;
                string accName = row.Cells["Col_AccountName"].Value?.ToString().ToLower() ?? string.Empty;

                row.Visible = string.IsNullOrEmpty(keyword) || accId.Contains(keyword) || accName.Contains(keyword);
            }
        }

        #endregion
    }
}