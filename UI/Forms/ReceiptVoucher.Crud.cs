using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models;
using AlRowad_ERP.Reports.Form;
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
    public partial class ReceiptVoucher
    {
        #region محركات العمليات السيادية والاتصال اللحظي الموحد (CRUD) - Async
        public override async void OnNew()
        {
            try
            {
                await ReleaseActiveLockAsync();

                currentVoucherId = 0;
                _currentRowVersion = null;
                _originalVoucherSnapshot = null;
                _lastSavedVoucher = null;
                this.CurrentDocumentStatus = DocumentStatus.Draft;

                DetachHeaderEvents();
                ClearFormFields(this);
                RestoreDocTypeSelection();

                if (voucher_NoTextBox != null)
                    voucher_NoTextBox.Text = await VoucherRepository.GetNewVoucherNoAsync(ReceiptDocTypeId);

                if (rbtnCash != null)
                {
                    isUpdatingRadioBoxes = true;
                    rbtnCash.Checked = true;
                    if (rbtnBank != null) rbtnBank.Checked = false;
                    isUpdatingRadioBoxes = false;
                }

                if (is_PostedCheckBox != null) { is_PostedCheckBox.Checked = false; is_PostedCheckBox.Enabled = false; }

                await LoadBoxAccountsAsync(false);

                if (box_Acc_IDComboBox != null) box_Acc_IDComboBox.SelectedIndex = -1;
                if (cur_IDComboBox != null) cur_IDComboBox.DataSource = null;
                if (txt_Difference != null) { txt_Difference.Text = "0.00"; txt_Difference.ForeColor = Color.Green; }
                if (exchange_RateTextBox != null) exchange_RateTextBox.Text = "1.0000";
                if (amountTextBox != null) amountTextBox.Text = "0.00";
                if (amount_ForeignTextBox != null) { amount_ForeignTextBox.Text = "0.00"; amount_ForeignTextBox.Enabled = false; }
                if (notesTextBox != null) notesTextBox.Clear();
                if (voucher_DateDateTimePicker != null) voucher_DateDateTimePicker.DateValue = DateTime.Now;
                if (grid_Details != null) grid_Details.Rows.Clear();
                if (total_grid != null) total_grid.Text = "0.00";

                AttachHeaderEvents();
                ChangeFormMode(FormMode.New);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ReceiptVoucher.OnNew");
                MessageBox.Show("خطأ أثناء تهيئة سند قبض جديد: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public override async void OnEdit()
        {
            try
            {
                if (currentVoucherId <= 0 || CurrentMode == FormMode.New)
                {
                    MessageBox.Show("يرجى استعراض سند محفوظ مسبقاً للتمكن من تعديله.", "منع التعديل", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!await TryAcquireEditLockAsync()) return;

                var state = await VoucherRepository.GetVoucherConcurrencyStateAsync(currentVoucherId);

                if (!state.Exists)
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show("لا يمكن التعديل: تم حذف هذا السند مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.\nسيتم إرجاع الشاشة لوضع العرض.", "سند محذوف", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    await OnAfterDeleteAsync();
                    return;
                }

                if (state.IsPosted)
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show("لا يمكن تعديل سند تم ترحيله محاسبياً. يرجى فك الترحيل أولاً من إدارة الترحيل.", "منع التعديل", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    await LoadVoucherDataAsync(currentVoucherId);
                    return;
                }

                if (IsPeriodClosed(state.VoucherDate))
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show("لا يمكن التعديل: هذا السند يقع ضمن فترة محاسبية مقفلة لحماية الدفاتر.", "فترة مقفلة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    await LoadVoucherDataAsync(currentVoucherId);
                    return;
                }

                if (!VoucherRepository.AreRowVersionsEqual(_currentRowVersion, state.RowVersion))
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show("تنبيه تزامن: تم تعديل هذا السند من قِبل مستخدم آخر أثناء استعراضك له.\nتم تحديث الشاشة بأحدث بيانات محفوظة؛ يرجى مراجعتها ثم النقر على «تعديل» مجدداً.", "تحديث البيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadVoucherDataAsync(currentVoucherId);
                    return;
                }

                ChangeFormMode(FormMode.Edit);
            }
            catch (Exception ex)
            {
                await ReleaseActiveLockAsync();
                GlobalExceptionHandler.LogError(ex, "ReceiptVoucher.OnEdit");
                MessageBox.Show("خطأ أثناء التحقق من حالة السند قبل التعديل: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction trans)
        {
            this.Validate();
            if (grid_Details != null) grid_Details.EndEdit();

            if (this.CurrentDocumentStatus == DocumentStatus.Posted)
            {
                MessageBox.Show("لا يمكن حفظ تعديلات على سند مرحّل أو ضمن فترة مقفلة.", "حماية الترحيل", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            if (voucher_DateDateTimePicker == null || !ValidateFinancialPeriodBeforeSave(voucher_DateDateTimePicker.DateValue))
                return false;

            if (box_Acc_IDComboBox?.SelectedValue == null || cur_IDComboBox?.SelectedValue == null)
            {
                MessageBox.Show("لا يمكن الحفظ! يرجى التأكد من اختيار حساب الصندوق/البنك وعملة السند.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!ValidateHeaderCurrency()) return false;

            string headerBoxAccId = box_Acc_IDComboBox.SelectedValue.ToString().Trim();
            int headerCurId = Convert.ToInt32(cur_IDComboBox.SelectedValue);

            decimal.TryParse(amountTextBox?.Text, out decimal headerAmount);
            if (headerAmount <= 0)
            {
                MessageBox.Show("لا يمكن حفظ سند بقيمة صفرية أو سالبة! يرجى إدخال مبلغ السند.", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            decimal.TryParse(exchange_RateTextBox?.Text, out decimal headerExchRate);
            if (headerExchRate <= 0)
            {
                MessageBox.Show("سعر صرف عملة السند غير صالح!", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            if (!CurrencyHelper.IsExchangeRateValid(headerCurId, headerExchRate, out string headerRateError))
            {
                MessageBox.Show($"عملة الرأس: {headerRateError}", "رقابة سعر الصرف", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            decimal.TryParse(amount_ForeignTextBox?.Text, out decimal headerForeignAmount);
            if (headerExchRate != 1.0000m)
            {
                if (headerForeignAmount <= 0)
                {
                    MessageBox.Show("يرجى إدخال المبلغ الأجنبي في رأس السند للعملة الأجنبية المختارة.", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }

                decimal expectedLocal = Math.Round(headerForeignAmount * headerExchRate, 2);
                if (Math.Abs(expectedLocal - Math.Round(headerAmount, 2)) > 0.01m)
                {
                    MessageBox.Show($"عدم تطابق في تحويل عملة الرأس! المبلغ المحلي ({headerAmount:N2}) لا يطابق ({headerForeignAmount:N2} × {headerExchRate:F4} = {expectedLocal:N2}).", "رقابة العملات", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
            }
            else
            {
                headerForeignAmount = 0m;
            }

            decimal gridTotalCredit = 0;
            int validRowsCount = 0;

            if (grid_Details != null)
            {
                foreach (DataGridViewRow row in grid_Details.Rows)
                {
                    if (row.IsNewRow) continue;

                    string rawAccId = row.Cells["Acc_ID"].Value?.ToString()?.Trim();
                    decimal.TryParse(row.Cells["Amount_Credit"].Value?.ToString(), out decimal amountCredit);
                    decimal.TryParse(row.Cells["Amount_Foreign"].Value?.ToString(), out decimal detForeignAmount);

                    if (string.IsNullOrWhiteSpace(rawAccId))
                    {
                        if (amountCredit > 0 || detForeignAmount > 0)
                        {
                            MessageBox.Show("يوجد سطر يحتوي على مبلغ دون تحديد رقم الحساب! يرجى اختيار الحساب أو حذف السطر.", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }
                        continue;
                    }

                    validRowsCount++;

                    if (string.Equals(rawAccId, headerBoxAccId, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show($"لا يمكن اختيار نفس حساب الصندوق/البنك [{row.Cells["Acc_Name"].Value}] في تفاصيل السند!\nيرجى اختيار الحساب المقابل الصحيح.", "منع الحفظ المحاسبي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                    if (row.Cells["Cur_ID"].Value == null || Convert.IsDBNull(row.Cells["Cur_ID"].Value))
                    {
                        MessageBox.Show($"يرجى اختيار عملة صالحة للحساب [{row.Cells["Acc_Name"].Value}] قبل الحفظ.", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                    int detCurId = Convert.ToInt32(row.Cells["Cur_ID"].Value);
                    var detCurStatus = CurrencyHelper.CheckCurrencyTransactionStatus(rawAccId, detCurId);
                    if (!detCurStatus.IsGloballyActive || detCurStatus.IsAccountFrozen || detCurStatus.IsParentFrozen)
                    {
                        MessageBox.Show($"لا يمكن الحفظ! العملة المختارة للحساب [{row.Cells["Acc_Name"].Value}] موقوفة أو مجمدة.", "تجميد عملة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                    decimal.TryParse(row.Cells["Exchange_Rate"].Value?.ToString(), out decimal detExchRate);
                    if (detExchRate <= 0)
                    {
                        MessageBox.Show($"سعر الصرف غير صالح للحساب [{row.Cells["Acc_Name"].Value}]!", "رقابة سعر الصرف", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                    if (!CurrencyHelper.IsExchangeRateValid(detCurId, detExchRate, out string detRateError))
                    {
                        MessageBox.Show($"الحساب [{row.Cells["Acc_Name"].Value}]: {detRateError}", "رقابة سعر الصرف", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                    if (amountCredit <= 0)
                    {
                        MessageBox.Show($"الحساب [{row.Cells["Acc_Name"].Value}] مسجل بقيمة صفرية!\nيجب إدخال مبلغ صحيح أو حذف السطر.", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                    if (detExchRate != 1.0000m)
                    {
                        if (detForeignAmount <= 0)
                        {
                            MessageBox.Show($"الحساب [{row.Cells["Acc_Name"].Value}] بعملة أجنبية ويجب إدخال المبلغ الأجنبي له.", "رقابة العملات", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }

                        decimal expectedForeign = Math.Round(amountCredit / detExchRate, 2);
                        if (Math.Abs(detForeignAmount - expectedForeign) > 0.02m)
                        {
                            MessageBox.Show($"عدم تطابق تحويل العملة في السطر الخاص بالحساب [{row.Cells["Acc_Name"].Value}]!", "رقابة العملات", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }
                    }

                    gridTotalCredit += amountCredit;
                }
            }

            if (validRowsCount == 0)
            {
                MessageBox.Show("لا يمكن حفظ سند بدون تفاصيل حسابات! يرجى إدخال سطر واحد على الأقل.", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            if (Math.Round(headerAmount, 4) != Math.Round(gridTotalCredit, 4))
            {
                MessageBox.Show($"خطأ محاسبي: السند غير متزن مالياً!\nالفارق: {(headerAmount - gridTotalCredit):N2}", "منع الحفظ المحاسبي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            try
            {
                CashVoucherHeader voucher = new CashVoucherHeader
                {
                    VoucherID = currentVoucherId,
                    VoucherNo = voucher_NoTextBox?.Text?.Trim() ?? string.Empty,
                    VoucherDate = voucher_DateDateTimePicker.DateValue,
                    DocTypeID = ReceiptDocTypeId,
                    BoxAccID = headerBoxAccId,
                    Amount = headerAmount,
                    AmountForeign = headerForeignAmount,
                    CurID = headerCurId,
                    ExchangeRate = headerExchRate,
                    Notes = notesTextBox?.Text?.Trim() ?? string.Empty,
                    IsPosted = 0, // 🌟 الالتزام الصارم: الحفظ دائماً كمسودة والترحيل حصراً عبر إدارة الترحيل
                    CreatedBy = (CurrentMode == FormMode.New) ? CurrentUserId : 0,
                    UpdatedBy = (CurrentMode == FormMode.Edit) ? CurrentUserId : 0,
                    RowVersion = _currentRowVersion
                };

                if (grid_Details != null)
                {
                    foreach (DataGridViewRow row in grid_Details.Rows)
                    {
                        if (row.IsNewRow || row.Cells["Acc_ID"].Value == null || string.IsNullOrWhiteSpace(row.Cells["Acc_ID"].Value.ToString()))
                            continue;

                        decimal.TryParse(row.Cells["Amount_Credit"].Value?.ToString(), out decimal lineCredit);
                        decimal.TryParse(row.Cells["Exchange_Rate"].Value?.ToString(), out decimal lineRate);
                        if (lineRate <= 0) lineRate = 1.0000m;

                        decimal lineForeign = 0;
                        if (lineRate != 1.0000m)
                        {
                            var foreignCol = grid_Details.Columns["Amount_Foreign"];
                            if (foreignCol != null && row.Cells[foreignCol.Index].Value != null)
                                decimal.TryParse(row.Cells[foreignCol.Index].Value.ToString(), out lineForeign);
                        }

                        string lineNotes = grid_Details.Columns.Contains("Notes")
                            ? (row.Cells["Notes"].Value?.ToString()?.Trim() ?? string.Empty)
                            : string.Empty;

                        voucher.Details.Add(new CashVoucherDetail
                        {
                            AccID = row.Cells["Acc_ID"].Value.ToString().Trim(),
                            AccName = row.Cells["Acc_Name"].Value?.ToString()?.Trim() ?? string.Empty,
                            AmountCredit = lineCredit,
                            AmountDebit = 0,
                            CurrencyID = Convert.ToInt32(row.Cells["Cur_ID"].Value),
                            ExchangeRate = lineRate,
                            AmountForeign = lineForeign,
                            Notes = lineNotes
                        });
                    }
                }

                int savedVoucherId = await VoucherRepository.SaveVoucherAsync(voucher, CurrentMode, trans);
                voucher.VoucherID = savedVoucherId;

                string journalDesc = VoucherRepository.BuildJournalDescription(ReceiptDocTypeTitle, voucher.Notes);
                var (isSuccess, entryError) = await JournalEngine.PostEntryAsync(
                    voucher.VoucherDate, journalDesc, voucher.VoucherNo, voucher.DocTypeID,
                    VoucherRepository.BuildVoucherJournalDataTable(voucher, isPayment: false), trans);

                if (!isSuccess) throw new Exception(entryError);

                if (voucher_NoTextBox != null && voucher_NoTextBox.Text != voucher.VoucherNo)
                    voucher_NoTextBox.Text = voucher.VoucherNo;

                currentVoucherId = savedVoucherId;
                _lastSavedVoucher = voucher;
                return true;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "تضارب مالي في التزامن", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ أثناء حفظ السند المالي: {ex.Message}");
            }
        }

        protected override async Task<bool> ExecuteDeleteFromDatabaseAsync(SqlTransaction trans)
        {
            if (currentVoucherId <= 0 || CurrentMode == FormMode.New)
            {
                MessageBox.Show("لا يوجد سند محفوظ للحذف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (this.CurrentDocumentStatus == DocumentStatus.Posted)
            {
                MessageBox.Show("لا يمكن حذف سند مرحل. يرجى فك الترحيل أولاً من إدارة الترحيل.", "منع الحذف", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            if (voucher_DateDateTimePicker != null && IsPeriodClosed(voucher_DateDateTimePicker.DateValue))
            {
                MessageBox.Show("لا يمكن حذف سند يقع ضمن فترة محاسبية مقفلة.", "فترة مقفلة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            string voucherNo = voucher_NoTextBox?.Text?.Trim() ?? string.Empty;
            await VoucherRepository.DeleteVoucherAsync(currentVoucherId, voucherNo, ReceiptDocTypeId, trans);
            return true;
        }

        protected override async Task OnAfterDeleteAsync()
        {
            await ReleaseActiveLockAsync();
            currentVoucherId = 0;
            _currentRowVersion = null;
            _originalVoucherSnapshot = null;
            _lastSavedVoucher = null;
            this.CurrentDocumentStatus = DocumentStatus.Draft;
            await ResetToViewModeAsync();
        }

        protected override string GetCurrentRecordIdForAudit() => currentVoucherId > 0 ? currentVoucherId.ToString() : string.Empty;

        protected override string BuildAuditOldValues()
        {
            if (_originalVoucherSnapshot != null) return VoucherRepository.BuildAuditSummary(_originalVoucherSnapshot);
            return $"سند قبض رقم: {voucher_NoTextBox?.Text?.Trim()} | المبلغ: {amountTextBox?.Text} | الصندوق/البنك: {box_Acc_IDComboBox?.Text}";
        }

        protected override string BuildAuditNewValues()
        {
            return _lastSavedVoucher != null ? VoucherRepository.BuildAuditSummary(_lastSavedVoucher) : base.BuildAuditNewValues();
        }

        protected override string GetAuditActionNotes(string actionType)
        {
            if (actionType == "DELETE") return "حذف سند قبض";
            if (actionType == "UPDATE") return "تعديل سند قبض";
            return base.GetAuditActionNotes(actionType);
        }

        private async Task ResetToViewModeAsync()
        {
            DetachHeaderEvents();
            ClearFormFields(this);
            RestoreDocTypeSelection();

            if (voucher_NoTextBox != null) voucher_NoTextBox.Clear();
            if (voucher_DateDateTimePicker != null) voucher_DateDateTimePicker.DateValue = DateTime.Now;

            if (rbtnCash != null)
            {
                isUpdatingRadioBoxes = true;
                rbtnCash.Checked = true;
                if (rbtnBank != null) rbtnBank.Checked = false;
                isUpdatingRadioBoxes = false;
            }

            if (is_PostedCheckBox != null) { is_PostedCheckBox.Checked = false; is_PostedCheckBox.Enabled = false; }

            await LoadBoxAccountsAsync(false);

            if (box_Acc_IDComboBox != null) box_Acc_IDComboBox.SelectedIndex = -1;
            if (cur_IDComboBox != null) cur_IDComboBox.DataSource = null;
            if (exchange_RateTextBox != null) exchange_RateTextBox.Text = "1.0000";
            if (amountTextBox != null) amountTextBox.Text = "0.00";
            if (amount_ForeignTextBox != null) { amount_ForeignTextBox.Text = "0.00"; amount_ForeignTextBox.Enabled = false; }
            if (notesTextBox != null) notesTextBox.Clear();
            if (grid_Details != null) grid_Details.Rows.Clear();
            if (total_grid != null) total_grid.Text = "0.00";
            if (txt_Difference != null) { txt_Difference.Text = "0.00"; txt_Difference.ForeColor = Color.Green; }

            AttachHeaderEvents();
            ChangeFormMode(FormMode.View);
        }

        public override async void OnSearch()
        {
            try
            {
                using (var search = new UniversalSearchForm("بحث عن سندات القبض", VoucherRepository.GetVouchersSearchQuery(ReceiptDocTypeId)))
                {
                    if (search.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                        await LoadVoucherDataAsync(Convert.ToInt32(search.المعرف_المختار));
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ReceiptVoucher.OnSearch");
                MessageBox.Show("خطأ أثناء البحث: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override string NavigationOrderColumn => "Voucher_ID";
        protected override string NavigationWhereClause => $"Doc_Type_ID = {ReceiptDocTypeId}";
        protected override string CurrentNavigationRecordId => currentVoucherId > 0 ? currentVoucherId.ToString() : string.Empty;

        protected override async Task<bool> LoadRecordByIdAsync(object recordId)
        {
            if (recordId == null || !int.TryParse(recordId.ToString(), out int id) || id <= 0)
                return false;
            await LoadVoucherDataAsync(id);
            return true;
        }

        private async Task LoadVoucherDataAsync(int voucherId)
        {
            CashVoucherHeader voucher = await VoucherRepository.GetVoucherAsync(voucherId);
            if (voucher == null)
            {
                MessageBox.Show("هذا السند لم يعد موجوداً في قاعدة البيانات (تم حذفه من شاشة أخرى أو من قِبل مستخدم آخر).\nسيتم إرجاع الشاشة لوضع العرض.", "سند محذوف", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await OnAfterDeleteAsync();
                return;
            }

            _originalVoucherSnapshot = voucher;
            _currentRowVersion = voucher.RowVersion;
            currentVoucherId = voucher.VoucherID;

            bool isPeriodLocked = IsPeriodClosed(voucher.VoucherDate);
            this.CurrentDocumentStatus = (voucher.IsPosted == 1 || isPeriodLocked) ? DocumentStatus.Posted : DocumentStatus.Pending;

            DetachHeaderEvents();
            RestoreDocTypeSelection();

            if (voucher_NoTextBox != null) voucher_NoTextBox.Text = voucher.VoucherNo;
            if (voucher_DateDateTimePicker != null) voucher_DateDateTimePicker.DateValue = voucher.VoucherDate;
            if (is_PostedCheckBox != null) { is_PostedCheckBox.Checked = (voucher.IsPosted == 1); is_PostedCheckBox.Enabled = false; }

            isUpdatingRadioBoxes = true;
            if (!string.IsNullOrWhiteSpace(voucher.BoxAccID) && voucher.BoxAccID.StartsWith("110102"))
            {
                if (rbtnBank != null) rbtnBank.Checked = true;
                if (rbtnCash != null) rbtnCash.Checked = false;
                await LoadBoxAccountsAsync(true);
            }
            else
            {
                if (rbtnCash != null) rbtnCash.Checked = true;
                if (rbtnBank != null) rbtnBank.Checked = false;
                await LoadBoxAccountsAsync(false);
            }
            isUpdatingRadioBoxes = false;

            if (box_Acc_IDComboBox != null)
            {
                box_Acc_IDComboBox.SelectedValue = voucher.BoxAccID;
                await LoadHeaderAccountCurrenciesAsync(voucher.BoxAccID, false, voucher.CurID);
            }

            if (cur_IDComboBox != null) cur_IDComboBox.SelectedValue = voucher.CurID;
            if (exchange_RateTextBox != null) exchange_RateTextBox.Text = voucher.ExchangeRate.ToString("F4");
            if (amountTextBox != null) amountTextBox.Text = voucher.Amount.ToString("F2");
            if (amount_ForeignTextBox != null) amount_ForeignTextBox.Text = voucher.AmountForeign.ToString("F2");
            if (notesTextBox != null) notesTextBox.Text = voucher.Notes;

            if (grid_Details != null)
            {
                grid_Details.Rows.Clear();
                foreach (var det in voucher.Details)
                {
                    int rowIndex = grid_Details.Rows.Add();
                    var rowG = grid_Details.Rows[rowIndex];

                    rowG.Cells["Acc_ID"].Value = det.AccID;
                    rowG.Cells["Acc_Name"].Value = det.AccName;
                    rowG.Cells["Amount_Credit"].Value = det.AmountCredit.ToString("F2");

                    List<CurrencyOptionDto> allowedCurrencies = await Task.Run(() => CurrencyHelper.GetAllowedCurrencyOptionsForAccount(det.AccID, det.CurrencyID));
                    if (rowG.Cells["Cur_ID"] is DataGridViewComboBoxCell comboCell)
                    {
                        comboCell.DataSource = allowedCurrencies;
                        comboCell.DisplayMember = nameof(CurrencyOptionDto.Cur_Name);
                        comboCell.ValueMember = nameof(CurrencyOptionDto.Cur_ID);
                        comboCell.Value = det.CurrencyID;
                    }

                    rowG.Cells["Exchange_Rate"].Value = det.ExchangeRate.ToString("F4");
                    if (grid_Details.Columns.Contains("Notes")) rowG.Cells["Notes"].Value = det.Notes;

                    var foreignCol = grid_Details.Columns["Amount_Foreign"];
                    if (foreignCol != null) rowG.Cells[foreignCol.Index].Value = det.AmountForeign.ToString("F2");
                    تحديث_حالة_حقل_العملة_الأجنبية(rowG);
                }
            }

            if (this.Controls.ContainsKey("txt_CreatedBy")) txt_CreatedBy.Text = FormatUserInfo(voucher.CreatedBy, voucher.CreatedByName);
            if (this.Controls.ContainsKey("txt_CreatedAt")) txt_CreatedAt.Text = voucher.CreatedAt.HasValue ? voucher.CreatedAt.Value.ToString("yyyy/MM/dd  hh:mm tt") : string.Empty;
            if (this.Controls.ContainsKey("txt_UpdatedBy")) txt_UpdatedBy.Text = FormatUserInfo(voucher.UpdatedBy, voucher.UpdatedByName);
            if (this.Controls.ContainsKey("txt_UpdatedAt")) txt_UpdatedAt.Text = voucher.UpdatedAt.HasValue ? voucher.UpdatedAt.Value.ToString("yyyy/MM/dd  hh:mm tt") : string.Empty;

            CalculateGridTotals();
            AttachHeaderEvents();
            ChangeFormMode(FormMode.RecordSelected);

            if (isPeriodLocked)
                MessageBox.Show("تنبيه أمني: هذا السند يقع ضمن فترة محاسبية مقفلة، لذلك تم عرضه في وضع القراءة فقط لحماية الدفاتر.", "فترة مقفلة", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public override async void OnCancel()
        {
            try
            {
                if (MessageBox.Show("هل أنت متأكد من التراجع وإلغاء التعديلات الحالية؟", "تنبيه التراجع", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                await ReleaseActiveLockAsync();

                if (currentVoucherId > 0) await LoadVoucherDataAsync(currentVoucherId);
                else await ResetToViewModeAsync();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ReceiptVoucher.OnCancel");
                MessageBox.Show("خطأ أثناء التراجع: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion
    }
}
