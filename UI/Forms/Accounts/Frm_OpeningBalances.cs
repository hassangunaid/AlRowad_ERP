using AlRowad_ERP.Core;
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

namespace AlRowad_ERP.UI.Forms.Accounts
{
    public partial class Frm_OpeningBalances : BaseEntryForm
    {
        private bool _isInternalCalculation = false;
        private DataTable _dtCurrenciesCache = new DataTable();
        private long _existingOpeningJournalId = 0;

        public Frm_OpeningBalances()
        {
            InitializeComponent();
            PrimaryIdFieldName = "txtDocumentNo";
            MainTableName = "Journal_Header";

            if (button1 != null)
            {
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
            await LoadCurrenciesIntoGridAsync();

            // تثبيت تاريخ بداية الفترة المالية المعتمدة للعرض فقط
            DateTime periodStart = await AccountRepository.GetCurrentFinancialPeriodStartDateAsync();
            dtpDocumentDate.DateValue = periodStart;
            dtpDocumentDate.Enabled = false;

            // 🌟 1. تعبئة قائمة فلتر العملات في الرأس
            if (cmbFilterCurrency != null && _dtCurrenciesCache != null)
            {
                cmbFilterCurrency.DataSource = _dtCurrenciesCache;
                cmbFilterCurrency.DisplayMember = "Cur_Name";
                cmbFilterCurrency.ValueMember = "Cur_ID";
                cmbFilterCurrency.SelectedIndex = -1; // تركها فارغة لتعني (الكل)
            }

            // 🌟 2. ربط حدث البحث الفوري للجدول
            if (txtQuickSearch != null)
            {
                txtQuickSearch.TextChanged -= TxtQuickSearch_TextChanged;
                txtQuickSearch.TextChanged += TxtQuickSearch_TextChanged;
            }

            // التحميل التلقائي للقيد الافتتاحي الموحد إن كان مسجلاً مسبقاً
            await LoadExistingOpeningBalanceAsync();
        }
        /// <summary>
        /// استرجاع القيد الافتتاحي الموحد المسجل مسبقاً وعرضه في الشاشة
        /// </summary>
        private async Task LoadExistingOpeningBalanceAsync()
        {
            try
            {

                DataTable dtHeader = await AccountRepository.GetSingleOpeningBalanceHeaderAsync(dtpDocumentDate.DateValue);

                if (dtHeader != null && dtHeader.Rows.Count > 0)
                {
                    DataRow hRow = dtHeader.Rows[0];
                    _existingOpeningJournalId = Convert.ToInt64(hRow["Journal_ID"]);
                    txtDocumentNo.Text = _existingOpeningJournalId.ToString();
                    txtDescription.Text = hRow["Notes"]?.ToString() ?? "قيد الافتتاح والأرصدة المرحلة للفترة المالية والعملات المتعددة";

                    if (hRow["Journal_Date"] != DBNull.Value)
                    {
                        dtpDocumentDate.DateValue = Convert.ToDateTime(hRow["Journal_Date"]);
                    }

                    DataTable dtDetails = await AccountRepository.GetSingleOpeningBalanceDetailsAsync(_existingOpeningJournalId);

                    _isInternalCalculation = true;
                    dgvOpeningDetails.Rows.Clear();

                    if (dtDetails != null && dtDetails.Rows.Count > 0)
                    {
                        foreach (DataRow row in dtDetails.Rows)
                        {
                            int rowIndex = dgvOpeningDetails.Rows.Add();
                            var gridRow = dgvOpeningDetails.Rows[rowIndex];

                            string accId = row["Account_ID"].ToString().Trim();
                            gridRow.Cells["Col_AccountId"].Value = accId;
                            gridRow.Cells["Col_AccountName"].Value = row["Acc_Name"];

                            await BindAllowedCurrenciesToRowAsync(gridRow, accId, row["Currency_ID"]);

                            gridRow.Cells["Col_ExchangeRate"].Value = ParseDecimalSafe(row["Exchange_Rate"], 1.00m);
                            gridRow.Cells["Col_ForeignDebit"].Value = ParseDecimalSafe(row["Foreign_Debit"], 0.00m);
                            gridRow.Cells["Col_ForeignCredit"].Value = ParseDecimalSafe(row["Foreign_Credit"], 0.00m);
                            gridRow.Cells["Col_Debit"].Value = ParseDecimalSafe(row["Debit"], 0.00m);
                            gridRow.Cells["Col_Credit"].Value = ParseDecimalSafe(row["Credit"], 0.00m);
                            gridRow.Cells["Col_Memo"].Value = row["Description"]?.ToString() ?? "رصيد افتتاحى مرحل";

                            ConfigureRowCurrencyLockState(gridRow);
                        }
                    }

                    _isInternalCalculation = false;
                    CalculateAndDisplayTotals();

                    // تفعيل وضع السجل المختار لإتاحة زر التعديل مباشرة
                    ChangeFormMode(FormMode.RecordSelected);
                }
                else
                {
                    _existingOpeningJournalId = 0;
                    txtDescription.Text = "قيد الافتتاح والأرصدة المرحلة للفترة المالية والعملات المتعددة";
                    ChangeFormMode(FormMode.View);
                }
            }
            catch (Exception ex)
            {
                _isInternalCalculation = false;
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "LoadExistingOpeningBalance");
                ChangeFormMode(FormMode.View);
            }
        }

        private async Task BindAllowedCurrenciesToRowAsync(DataGridViewRow gridRow, string accId, object preferredCurrencyId)
        {
            DataTable dtAllowedCur = await AccountRepository.GetAllowedCurrenciesForAccountAsync(accId);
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
                comboCell.Value = Convert.ChangeType(targetCur, targetType);
            }
        }

        private async Task LoadCurrenciesIntoGridAsync()
        {
            try
            {
                _dtCurrenciesCache = await AccountRepository.GetActiveCurrenciesAsync();

                if (_dtCurrenciesCache != null && _dtCurrenciesCache.Rows.Count > 0)
                {
                    Col_Currency.DataSource = _dtCurrenciesCache;
                    Col_Currency.DisplayMember = "Cur_Name";
                    Col_Currency.ValueMember = "Cur_ID";
                }

                dgvOpeningDetails.DataError -= dgvOpeningDetails_DataError;
                dgvOpeningDetails.DataError += dgvOpeningDetails_DataError;
            }
            catch (Exception ex)
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "LoadCurrencies_OpeningBalances");
            }
        }

        private void dgvOpeningDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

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
            if (keyData == Keys.F9 && OpenSearchForFilterControl(this.ActiveControl))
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
            if (_dtCurrenciesCache != null && _dtCurrenciesCache.Rows.Count > 0)
            {
                foreach (DataRow r in _dtCurrenciesCache.Rows)
                {
                    if (r["Cur_ID"].ToString().Trim() == curIdStr)
                    {
                        if (_dtCurrenciesCache.Columns.Contains("Is_Local") && r["Is_Local"] != DBNull.Value)
                            return Convert.ToBoolean(r["Is_Local"]);
                        if (_dtCurrenciesCache.Columns.Contains("Is_Base") && r["Is_Base"] != DBNull.Value)
                            return Convert.ToBoolean(r["Is_Base"]);
                        break;
                    }
                }
            }

            return curIdStr == "1";
        }

        private decimal GetCurrencyExchangeRate(object currencyIdObj)
        {
            if (IsLocalCurrency(currencyIdObj)) return 1.00m;

            string curIdStr = currencyIdObj.ToString().Trim();
            if (_dtCurrenciesCache != null && _dtCurrenciesCache.Rows.Count > 0)
            {
                foreach (DataRow r in _dtCurrenciesCache.Rows)
                {
                    if (r["Cur_ID"].ToString().Trim() == curIdStr)
                    {
                        string[] possibleRateColumns = { "Exchange_Rate", "Cur_Rate", "Rate", "Cur_Exchange_Rate", "Ex_Rate" };
                        foreach (string colName in possibleRateColumns)
                        {
                            if (_dtCurrenciesCache.Columns.Contains(colName) && r[colName] != DBNull.Value)
                            {
                                decimal rate = ParseDecimalSafe(r[colName], 1.00m);
                                return rate > 0 ? rate : 1.00m;
                            }
                        }
                    }
                }
            }
            return 1.00m;
        }

        private void ConfigureRowCurrencyLockState(DataGridViewRow row)
        {
            if (row == null || row.IsNewRow) return;

            bool isFormEditable = (this.CurrentMode == FormMode.Edit || this.CurrentMode == FormMode.New);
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
                    if (!row.IsNewRow)
                    {
                        ConfigureRowCurrencyLockState(row);
                    }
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

                bool isLocal = IsLocalCurrency(row.Cells["Col_Currency"].Value);

                if (colName == "Col_Currency")
                {
                    decimal autoRate = GetCurrencyExchangeRate(row.Cells["Col_Currency"].Value);
                    row.Cells["Col_ExchangeRate"].Value = autoRate;
                    ConfigureRowCurrencyLockState(row);

                    if (isLocal)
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

                decimal rate = ParseDecimalSafe(row.Cells["Col_ExchangeRate"].Value, 1.0m);
                if (rate <= 0)
                {
                    rate = 1.0m;
                    row.Cells["Col_ExchangeRate"].Value = 1.0m;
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
                        {
                            row.Cells["Col_ForeignDebit"].Value = Math.Round(debit / rate, 2);
                        }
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
                        {
                            row.Cells["Col_ForeignCredit"].Value = Math.Round(credit / rate, 2);
                        }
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

        #region تجاوزات BaseEntryForm السيادية وفق الدستور (Upsert Opening Balance)

        public override void OnNew()
        {
            // حظر تعدد القيود الافتتاحية: توجيه المستخدم لتعديل القيد الافتتاحي الموحد القائم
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

            base.OnNew();
            txtDescription.Text = "قيد الافتتاح والأرصدة المرحلة للفترة المالية والعملات المتعددة";
            dgvOpeningDetails.Rows.Clear();
            CalculateAndDisplayTotals();
            ChangeFormMode(FormMode.New);
        }

        public override void OnEdit()
        {
            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                txtDescription.Text = "قيد الافتتاح والأرصدة المرحلة للفترة المالية والعملات المتعددة";
            }

            // السماح بتعديل القيد الافتتاحي الموحد في أي وقت لضبط أرصدة أول المدة
            ChangeFormMode(FormMode.Edit);
        }

        public override async void OnCancel()
        {
            base.OnCancel();
            await LoadExistingOpeningBalanceAsync();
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
            if (dgvOpeningDetails == null || dgvOpeningDetails.Rows.Count == 0)
            {
                MessageBox.Show("يجب إنزال أو إدخال حسابات في جدول الأرصدة الافتتاحية أولاً.", "تحقق أمني", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            decimal totalDebit = 0;
            decimal totalCredit = 0;

            foreach (DataGridViewRow row in dgvOpeningDetails.Rows)
            {
                if (row.IsNewRow) continue;

                if (string.IsNullOrWhiteSpace(row.Cells["Col_AccountId"]?.Value?.ToString()))
                {
                    MessageBox.Show("يوجد سطر بدون رقم حساب، يرجى استكماله أو حذفه.", "تحقق أمني", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                totalDebit += ParseDecimalSafe(row.Cells["Col_Debit"]?.Value, 0m);
                totalCredit += ParseDecimalSafe(row.Cells["Col_Credit"]?.Value, 0m);
            }

            if (totalDebit == 0 && totalCredit == 0 && _existingOpeningJournalId == 0)
            {
                MessageBox.Show("لا يمكن حفظ قيد افتتاحي بقيم صفرية بالكامل.", "خطأ محاسبي", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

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
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// الحفظ الذري الموحد (Upsert ACID Transaction) عبر طبقة المستودع
        /// </summary>
        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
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

                dtLines.Rows.Add(
                    row.Cells["Col_AccountId"].Value.ToString().Trim(),
                    Convert.ToInt32(row.Cells["Col_Currency"]?.Value ?? 1),
                    ParseDecimalSafe(row.Cells["Col_ExchangeRate"]?.Value, 1.00m),
                    foreignDebit,
                    foreignCredit,
                    debit,
                    credit,
                    row.Cells["Col_Memo"]?.Value?.ToString() ?? string.Empty
                );
            }

            string notes = string.IsNullOrWhiteSpace(txtDescription.Text)
                ? "قيد الافتتاح والأرصدة المرحلة للفترة المالية والعملات المتعددة"
                : txtDescription.Text.Trim();

            long savedId = await AccountRepository.UpsertOpeningBalanceAsync(
                _existingOpeningJournalId,
                dtpDocumentDate.DateValue,
                notes,
                this.CurrentUserId,
                dtLines,
                transaction);

            _existingOpeningJournalId = savedId;
            txtDocumentNo.Text = savedId.ToString();

            return true;
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);

            txtDocumentNo.ReadOnly = true;
            txtDescription.ReadOnly = isReadOnly;
            dtpDocumentDate.Enabled = false;

            if (dgvOpeningDetails != null)
            {
                dgvOpeningDetails.Enabled = true;
                dgvOpeningDetails.ReadOnly = isReadOnly;
                dgvOpeningDetails.AllowUserToAddRows = false;
                ApplyCurrencyRulesToAllRows();
            }

            if (txtMainAccFrom != null) txtMainAccFrom.ReadOnly = false;
            if (txtMainAccTo != null) txtMainAccTo.ReadOnly = false;
            if (txtSubAccFrom != null) txtSubAccFrom.ReadOnly = false;
            if (txtSubAccTo != null) txtSubAccTo.ReadOnly = false;
            if (button1 != null) button1.Enabled = true;
        }

        #endregion

        // 🌟 محرك الإنزال والدمج الذكي (يضيف الحسابات الجديدة دون مسح الأرصدة المحفوظة مسبقاً)
        private async void btnImportAccounts_Click(object sender, EventArgs e)
        {
            try
            {
                string mainFrom = txtMainAccFrom?.Text.Trim();
                string mainTo = txtMainAccTo?.Text.Trim();
                string subFrom = txtSubAccFrom?.Text.Trim();
                string subTo = txtSubAccTo?.Text.Trim();

                // 🌟 التقاط قيمة العملة المختارة للفلترة إن وجدت
                int? currencyFilterId = null;
                if (cmbFilterCurrency != null && cmbFilterCurrency.SelectedValue != null)
                {
                    if (int.TryParse(cmbFilterCurrency.SelectedValue.ToString(), out int curId) && curId > 0)
                    {
                        currencyFilterId = curId;
                    }
                }

                // استدعاء دالة الإنزال المتقدمة مع تمرير فلتر العملة
                DataTable dtAccounts = await AccountRepository.GetAccountsForOpeningBalanceAdvancedAsync(
                    mainFrom, mainTo, subFrom, subTo, currencyFilterId);

                if (dtAccounts == null || dtAccounts.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد حسابات مطابقة لمعايير الفلترة والعملة المحددة.", "تنبيه ذكي", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // حصر أرقام الحسابات الموجودة حالياً في الجدول لمنع تكرارها أو مسح أرصدتها
                HashSet<string> existingAccountIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (DataGridViewRow existingRow in dgvOpeningDetails.Rows)
                {
                    if (!existingRow.IsNewRow && existingRow.Cells["Col_AccountId"].Value != null)
                    {
                        existingAccountIds.Add(existingRow.Cells["Col_AccountId"].Value.ToString().Trim());
                    }
                }

                _isInternalCalculation = true;
                int newlyAddedCount = 0;

                foreach (DataRow row in dtAccounts.Rows)
                {
                    string accId = row["Acc_ID"].ToString().Trim();

                    // ملاحظة: إذا كان الحساب يدعم عملات متعددة وتم اختيار عملة محددة، نسمح بإنزال السطر الجديد
                    // أما إذا كان بنفس الحساب والعملة موجود مسبقاً فنتخطاه لمنع التكرار
                    int rowCurId = Convert.ToInt32(row["Default_Currency_Id"]);
                    bool rowExists = false;

                    foreach (DataGridViewRow existingRow in dgvOpeningDetails.Rows)
                    {
                        if (existingRow.IsNewRow) continue;
                        string exAccId = existingRow.Cells["Col_AccountId"].Value?.ToString().Trim();
                        object exCurId = existingRow.Cells["Col_Currency"].Value;
                        if (exAccId == accId && exCurId != null && Convert.ToInt32(exCurId) == rowCurId)
                        {
                            rowExists = true;
                            break;
                        }
                    }

                    if (rowExists) continue;

                    int rowIndex = dgvOpeningDetails.Rows.Add();
                    var gridRow = dgvOpeningDetails.Rows[rowIndex];

                    gridRow.Cells["Col_AccountId"].Value = accId;
                    gridRow.Cells["Col_AccountName"].Value = row["Acc_Name"];

                    await BindAllowedCurrenciesToRowAsync(gridRow, accId, rowCurId);

                    decimal defaultExchangeRate = GetCurrencyExchangeRate(gridRow.Cells["Col_Currency"].Value);

                    gridRow.Cells["Col_ExchangeRate"].Value = defaultExchangeRate;
                    gridRow.Cells["Col_ForeignDebit"].Value = 0.00m;
                    gridRow.Cells["Col_ForeignCredit"].Value = 0.00m;
                    gridRow.Cells["Col_Debit"].Value = 0.00m;
                    gridRow.Cells["Col_Credit"].Value = 0.00m;
                    gridRow.Cells["Col_Memo"].Value = row["Memo"];

                    ConfigureRowCurrencyLockState(gridRow);
                    newlyAddedCount++;
                }

                _isInternalCalculation = false;
                CalculateAndDisplayTotals();

                if (this.CurrentMode == FormMode.View)
                {
                    ChangeFormMode(FormMode.RecordSelected);
                }

                if (newlyAddedCount > 0)
                {
                    MessageBox.Show(
                        $"تم إنزال ودمج ({newlyAddedCount}) حساباً بنجاح.\n" +
                        $"اضغط على زر (تعديل) لإدخال أو تحديث الأرصدة ثم احفظ القيد.",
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
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "ImportAccounts_Button");
                MessageBox.Show("حدث خطأ أثناء عملية الإنزال: " + ex.Message, "خطأ فني", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        
        // حدث البحث الفوري لتصفية الحسابات المدخلة في الشبكة (مربوط بحقل البحث النصي txtQuickSearch)
        private void TxtQuickSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtQuickSearch?.Text.Trim().ToLower() ?? "";

            foreach (DataGridViewRow row in dgvOpeningDetails.Rows)
            {
                if (row.IsNewRow) continue;

                string accId = row.Cells["Col_AccountId"].Value?.ToString().ToLower() ?? "";
                string accName = row.Cells["Col_AccountName"].Value?.ToString().ToLower() ?? "";

                bool match = string.IsNullOrEmpty(keyword) || accId.Contains(keyword) || accName.Contains(keyword);
                row.Visible = match; // إخفاء الأسطر غير المطابقة وإظهار المطابقة فوراً
            }
        }
    }
}