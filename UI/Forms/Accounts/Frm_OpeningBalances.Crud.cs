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
    public partial class Frm_OpeningBalances
    {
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

                if (row.Cells["Col_Currency"]?.Value == null || Convert.IsDBNull(row.Cells["Col_Currency"].Value))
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

            var lines = new List<OpeningBalanceLineDto>();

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

                lines.Add(new OpeningBalanceLineDto
                {
                    Account_ID = row.Cells["Col_AccountId"].Value.ToString().Trim(),
                    Currency_ID = curId,
                    Exchange_Rate = rate,
                    Foreign_Debit = isLocal ? 0m : foreignDebit,
                    Foreign_Credit = isLocal ? 0m : foreignCredit,
                    Debit = debit,
                    Credit = credit,
                    Description = row.Cells["Col_Memo"]?.Value?.ToString()?.Trim() ?? "رصيد افتتاحى مرحل"
                });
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
                    AccountRepository.BuildOpeningBalanceDataTable(lines),
                    transaction);

                _existingOpeningJournalId = savedId;
                txtDocumentNo.Text = savedId.ToString();
                _lastSavedAuditSummary = AccountRepository.BuildOpeningBalanceAuditSummary(
                    savedId, dtpDocumentDate.DateValue, notes, lines);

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

                List<OpeningBalanceAccountOptionDto> accounts = await AccountRepository.GetAccountsForOpeningBalanceAdvancedDtosAsync(
                    mainFrom, mainTo, subFrom, subTo, currencyFilterId);

                if (accounts == null || accounts.Count == 0)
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
                    if (!string.IsNullOrWhiteSpace(exAccId) && exCurObj != null && !Convert.IsDBNull(exCurObj))
                    {
                        existingKeys.Add(BuildLineKey(exAccId, Convert.ToInt32(exCurObj)));
                    }
                }

                _isInternalCalculation = true;
                int newlyAddedCount = 0;

                foreach (OpeningBalanceAccountOptionDto acc in accounts)
                {
                    string accId = acc.Acc_ID?.Trim() ?? string.Empty;
                    int rowCurId = acc.Default_Currency_Id;
                    string key = BuildLineKey(accId, rowCurId);

                    if (existingKeys.Contains(key)) continue;

                    int rowIndex = dgvOpeningDetails.Rows.Add();
                    var gridRow = dgvOpeningDetails.Rows[rowIndex];

                    gridRow.Cells["Col_AccountId"].Value = accId;
                    gridRow.Cells["Col_AccountName"].Value = acc.Acc_Name;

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
                    gridRow.Cells["Col_Memo"].Value = acc.Memo ?? "رصيد افتتاحى مرحل";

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
