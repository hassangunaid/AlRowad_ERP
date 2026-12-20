using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Services
{
    public class QuickVoucherService
    {
        public const string CashVouchersTableName = "Cash_Vouchers";

        /// <summary>
        /// استعلام البحث عن الحسابات الفرعية النشطة فقط (يستبعد الموقوفة والحسابات الأب/التجميعية)
        /// </summary>
        public string GetActiveAccountsSearchQuery()
        {
            return $@"
                SELECT A.{SystemConstants.Columns.Acc_ID} AS [رقم الحساب],
                       A.{SystemConstants.Columns.Acc_Name} AS [اسم الحساب]
                FROM {SystemConstants.Tables.Accounts} A
                WHERE ISNULL(A.Is_Stopped, 0) = 0
                  AND NOT EXISTS (
                      SELECT 1 FROM {SystemConstants.Tables.Accounts} C
                      WHERE C.Parent_ID = A.{SystemConstants.Columns.Acc_ID}
                  )";
        }

        /// <summary>
        /// التحقق من أن الحساب موجود ونشط وفرعي (قابل للقيد المباشر)
        /// </summary>
        public async Task<string> GetActiveAccountNameAsync(string accId)
        {
            if (string.IsNullOrWhiteSpace(accId)) return null;

            string query = $@"
                SELECT A.{SystemConstants.Columns.Acc_Name}
                FROM {SystemConstants.Tables.Accounts} A
                WHERE A.{SystemConstants.Columns.Acc_ID} = @AccID
                  AND ISNULL(A.Is_Stopped, 0) = 0
                  AND NOT EXISTS (
                      SELECT 1 FROM {SystemConstants.Tables.Accounts} C
                      WHERE C.Parent_ID = A.{SystemConstants.Columns.Acc_ID}
                  )";

            object res = await DatabaseHelper.ExecuteScalarAsync(query, new[] { new SqlParameter("@AccID", accId.Trim()) });
            return (res != null && res != DBNull.Value) ? res.ToString() : null;
        }

        /// <summary>
        /// جلب اسم الحساب للعرض التاريخي فقط (حتى لو تم إيقاف الحساب لاحقاً)
        /// </summary>
        public async Task<string> GetAccountNameForDisplayAsync(string accId)
        {
            if (string.IsNullOrWhiteSpace(accId)) return null;

            string query = $@"
                SELECT {SystemConstants.Columns.Acc_Name}
                FROM {SystemConstants.Tables.Accounts}
                WHERE {SystemConstants.Columns.Acc_ID} = @AccID";

            object res = await DatabaseHelper.ExecuteScalarAsync(query, new[] { new SqlParameter("@AccID", accId.Trim()) });
            return (res != null && res != DBNull.Value) ? res.ToString() : null;
        }

        /// <summary>
        /// جلب العملات النشطة مع إمكانية تضمين عملة تاريخية موقوفة لعرض سند سابق بأمان
        /// </summary>
        public async Task<List<QuickCurrencyDto>> GetActiveCurrenciesAsync(int? includeHistoricalCurId = null)
        {
            string query = @"
                SELECT Cur_ID, Cur_Name, CAST(ISNULL(Is_Base_Currency, ISNULL(Is_Local_Currency, 0)) AS BIT) AS IsDefault
                FROM Currencies
                WHERE ISNULL(Is_Active, 1) = 1 AND ISNULL(Is_Deleted, 0) = 0
                UNION
                SELECT Cur_ID, Cur_Name, CAST(0 AS BIT) AS IsDefault
                FROM Currencies
                WHERE @HistoricalCurID IS NOT NULL
                  AND Cur_ID = @HistoricalCurID
                ORDER BY IsDefault DESC, Cur_ID ASC";

            SqlParameter[] pars =
            {
                new SqlParameter("@HistoricalCurID", SqlDbType.Int)
                {
                    Value = includeHistoricalCurId.HasValue ? (object)includeHistoricalCurId.Value : DBNull.Value
                }
            };

            DataTable dt = await DatabaseHelper.GetTableAsync(query, pars);
            var list = new List<QuickCurrencyDto>();

            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new QuickCurrencyDto
                    {
                        CurId = Convert.ToInt32(row["Cur_ID"]),
                        CurName = row["Cur_Name"].ToString(),
                        IsDefault = Convert.ToBoolean(row["IsDefault"])
                    });
                }
            }
            return list;
        }

        /// <summary>
        /// جلب تاريخ بداية الفترة المالية المفتوحة التي يقع ضمنها تاريخ اليوم (أو أحدث فترة مفتوحة)
        /// </summary>
        public async Task<DateTime> GetActiveFinancialPeriodStartAsync()
        {
            string currentPeriodQuery = @"
                SELECT TOP 1 Start_Date
                FROM Financial_Periods
                WHERE ISNULL(Is_Closed, 0) = 0
                  AND CAST(GETDATE() AS DATE) BETWEEN Start_Date AND End_Date
                ORDER BY Start_Date DESC";

            object result = await DatabaseHelper.ExecuteScalarAsync(currentPeriodQuery);
            if (result != null && result != DBNull.Value && DateTime.TryParse(result.ToString(), out DateTime currentStart))
                return currentStart.Date;

            string fallbackQuery = @"
                SELECT TOP 1 Start_Date
                FROM Financial_Periods
                WHERE ISNULL(Is_Closed, 0) = 0
                ORDER BY Start_Date DESC";

            object fallback = await DatabaseHelper.ExecuteScalarAsync(fallbackQuery);
            if (fallback != null && fallback != DBNull.Value && DateTime.TryParse(fallback.ToString(), out DateTime fallbackStart))
                return fallbackStart.Date;

            return new DateTime(DateTime.Now.Year, 1, 1);
        }

        public async Task<bool> IsPeriodClosedAsync(DateTime transDate)
        {
            string query = @"
                SELECT COUNT(1)
                FROM Financial_Periods
                WHERE CAST(@Date AS DATE) BETWEEN Start_Date AND End_Date
                  AND ISNULL(Is_Closed, 0) = 1";

            object res = await DatabaseHelper.ExecuteScalarAsync(query, new[] { new SqlParameter("@Date", transDate.Date) });
            return res != null && res != DBNull.Value && Convert.ToInt32(res) > 0;
        }

        /// <summary>
        /// جلب السند المرتبط بسطر كشف الحساب (عبر Journal_ID) مع حجز القفل الحصري وكافة فحوصات الأمان
        /// </summary>
        public async Task<QuickVoucherLoadResult> TryLoadEditableVoucherByJournalIdAsync(
            int journalId,
            string currentViewedAccId,
            int userId,
            string userName,
            string formInstanceId)
        {
            if (journalId <= 0)
                return new QuickVoucherLoadResult { CanEdit = false, Message = "هذا السطر رصيد افتتاحي ولا يمكن تعديله." };

            string qJournal = @"
                SELECT TOP 1 Entry_Type, Reference_No, ISNULL(Is_Posted, 0) AS Is_Posted, Entry_Date
                FROM Journal_Entries
                WHERE Journal_ID = @JournalID";

            DataTable dtJ = await DatabaseHelper.GetTableAsync(qJournal, new[] { new SqlParameter("@JournalID", journalId) });
            if (dtJ == null || dtJ.Rows.Count == 0)
                return new QuickVoucherLoadResult { CanEdit = false, Message = "لم يتم العثور على القيد المحاسبي المرتبط بهذه الحركة (ربما تم حذفه من شاشة أخرى)." };

            int entryType = Convert.ToInt32(dtJ.Rows[0]["Entry_Type"]);
            string refNo = dtJ.Rows[0]["Reference_No"]?.ToString()?.Trim() ?? string.Empty;
            bool isJournalPosted = Convert.ToBoolean(dtJ.Rows[0]["Is_Posted"]);

            if (entryType != 1 && entryType != 2)
                return new QuickVoucherLoadResult { CanEdit = false, Message = "هذه الحركة ليست من مجال سندات القبض أو الصرف ولا يمكن تعديلها من شاشة المراجعة السريعة." };

            if (isJournalPosted)
                return new QuickVoucherLoadResult { CanEdit = false, Message = "لا يمكن تعديل أو حذف سند مرحّل محاسبياً. يرجى فك الترحيل أولاً من إدارة الترحيل." };

            string qVoucherId = $@"
                SELECT TOP 1 Voucher_ID
                FROM {CashVouchersTableName}
                WHERE Voucher_No = @VoucherNo AND Doc_Type_ID = @DocTypeID";

            object vIdObj = await DatabaseHelper.ExecuteScalarAsync(qVoucherId, new[]
            {
                new SqlParameter("@VoucherNo", refNo),
                new SqlParameter("@DocTypeID", entryType)
            });

            if (vIdObj == null || vIdObj == DBNull.Value)
                return new QuickVoucherLoadResult { CanEdit = false, Message = "لم يتم العثور على السند الأصلي في جدول السندات (ربما تم حذفه من شاشة أخرى)." };

            int voucherId = Convert.ToInt32(vIdObj);
            string lockRecordId = voucherId.ToString();

            // 🌟 الطبقة الأولى: حجز القفل الحصري قبل قراءة السند لمنع التداخل الحي مع شاشات السندات أو النوافذ الأخرى
            var lockResult = await RecordLockService.AcquireLockAsync(
                CashVouchersTableName,
                lockRecordId,
                userId,
                userName,
                formInstanceId);

            if (!lockResult.IsAcquired)
            {
                return new QuickVoucherLoadResult
                {
                    CanEdit = false,
                    LockAcquired = false,
                    Message = lockResult.Message
                };
            }

            try
            {
                // 🌟 الطبقة الثانية: تحميل السند بعد تأمين القفل والتحقق من كافة شروط السلامة
                CashVoucherHeader voucher = await VoucherRepository.GetVoucherAsync(voucherId);
                if (voucher == null)
                {
                    await RecordLockService.ReleaseLockAsync(CashVouchersTableName, lockRecordId, formInstanceId);
                    return new QuickVoucherLoadResult { CanEdit = false, Message = "تعذر تحميل بيانات السند (تم حذفه من شاشة أخرى)." };
                }

                if (voucher.IsPosted == 1)
                {
                    await RecordLockService.ReleaseLockAsync(CashVouchersTableName, lockRecordId, formInstanceId);
                    return new QuickVoucherLoadResult { CanEdit = false, Message = "لا يمكن تعديل أو حذف سند مرحّل محاسبياً." };
                }

                if (await IsPeriodClosedAsync(voucher.VoucherDate))
                {
                    await RecordLockService.ReleaseLockAsync(CashVouchersTableName, lockRecordId, formInstanceId);
                    return new QuickVoucherLoadResult { CanEdit = false, Message = "هذا السند يقع ضمن فترة مالية مقفلة ولا يمكن تعديله أو حذفه." };
                }

                if (voucher.Details == null || voucher.Details.Count != 1)
                {
                    await RecordLockService.ReleaseLockAsync(CashVouchersTableName, lockRecordId, formInstanceId);
                    return new QuickVoucherLoadResult { CanEdit = false, Message = "هذا السند مركّب (يحتوي على أكثر من حساب في تفاصيله)، يرجى تعديله من شاشة السندات الرئيسية حفاظاً على بقية السطور." };
                }

                if (voucher.CurID != voucher.Details[0].CurrencyID)
                {
                    await RecordLockService.ReleaseLockAsync(CashVouchersTableName, lockRecordId, formInstanceId);
                    return new QuickVoucherLoadResult { CanEdit = false, Message = "هذا السند يحتوي على عملتين مختلفتين بين الرأس والتفاصيل؛ يرجى تعديله من شاشة السندات الرئيسية." };
                }

                if (!string.Equals(voucher.Details[0].AccID?.Trim(), currentViewedAccId?.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    await RecordLockService.ReleaseLockAsync(CashVouchersTableName, lockRecordId, formInstanceId);
                    return new QuickVoucherLoadResult { CanEdit = false, Message = "هذا السند يخص الطرف المقابل (الصندوق/البنك)؛ يرجى استعراض حساب الطرف الأساسي أو تعديله من شاشة السندات الرئيسية." };
                }

                string counterName = await GetAccountNameForDisplayAsync(voucher.BoxAccID) ?? voucher.BoxAccID;

                return new QuickVoucherLoadResult
                {
                    CanEdit = true,
                    LockAcquired = true,
                    Voucher = voucher,
                    CounterAccName = counterName
                };
            }
            catch
            {
                await RecordLockService.ReleaseLockAsync(CashVouchersTableName, lockRecordId, formInstanceId);
                throw;
            }
        }

        /// <summary>
        /// حفظ سند جديد أو تعديل سند قائم ككتلة ذرية واحدة (ACID) مع كافة الفحوصات الرقابية والتزامنية
        /// </summary>
        public async Task<string> SaveQuickCashVoucherAsync(QuickCashActionRequest req)
        {
            if (req == null) throw new ArgumentNullException(nameof(req));
            if (string.IsNullOrWhiteSpace(req.TargetAccId)) throw new InvalidOperationException("يرجى اختيار الحساب أولاً.");
            if (string.IsNullOrWhiteSpace(req.CounterAccId)) throw new InvalidOperationException("يرجى اختيار حساب طرف القيد الآخر.");
            if (string.Equals(req.TargetAccId.Trim(), req.CounterAccId.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("لا يمكن أن يكون الحساب وطرف القيد الآخر نفس الحساب.");
            if (req.EnteredAmount <= 0) throw new InvalidOperationException("يجب أن يكون المبلغ أكبر من صفر.");

            bool isEdit = req.VoucherId > 0;

            // 1. فحص حي للتزامن في حالة التعديل (الوجود، الترحيل، إقفال الفترة الأصلية)
            if (isEdit)
            {
                var state = await VoucherRepository.GetVoucherConcurrencyStateAsync(req.VoucherId);
                if (!state.Exists)
                    throw new VoucherConcurrencyException("تم حذف هذا السند مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر. تم إلغاء وضع التعديل وتحديث الشاشة.");

                if (state.IsPosted)
                    throw new VoucherConcurrencyException("لا يمكن حفظ التعديل: تم ترحيل هذا السند محاسبياً من شاشة أخرى.");

                if (await IsPeriodClosedAsync(state.VoucherDate))
                    throw new VoucherConcurrencyException("لا يمكن تعديل السند لأن تاريخه الأصلي أصبح ضمن فترة مالية مقفلة.");
            }

            // 2. فحص إقفال الفترة المالية لتاريخ الحركة الجديد
            if (await IsPeriodClosedAsync(req.TransDate))
                throw new InvalidOperationException("تاريخ العملية يقع ضمن فترة مالية مقفلة ولا يمكن الحفظ عليها.");

            // 3. التحقق من وجود وفاعلية وفرعية الحسابين
            string verifiedTargetName = await GetActiveAccountNameAsync(req.TargetAccId);
            if (verifiedTargetName == null)
                throw new InvalidOperationException($"الحساب [{req.TargetAccId}] غير موجود أو موقوف أو حساب رئيسي لا يقبل القيد المباشر.");

            string verifiedCounterName = await GetActiveAccountNameAsync(req.CounterAccId);
            if (verifiedCounterName == null)
                throw new InvalidOperationException($"حساب طرف القيد الآخر [{req.CounterAccId}] غير موجود أو موقوف أو حساب رئيسي لا يقبل القيد المباشر.");

            // 4. فحص ربط العملة المسموحة وتجميدها للطرفين وحدود سعر الصرف
            await ValidateAccountCurrencyAsync(req.TargetAccId, verifiedTargetName, req.CurrencyId);
            await ValidateAccountCurrencyAsync(req.CounterAccId, verifiedCounterName, req.CurrencyId);

            decimal rate = req.ExchangeRate > 0 ? req.ExchangeRate : CurrencyHelper.GetExchangeRate(req.CurrencyId);
            if (rate <= 0)
                throw new InvalidOperationException("سعر صرف العملة غير صالح.");

            if (!CurrencyHelper.IsExchangeRateValid(req.CurrencyId, rate, out string rateError))
                throw new InvalidOperationException(rateError);

            bool isReceipt = (req.DocTypeId == 1);
            string docTitle = isReceipt ? "سند قبض" : "سند صرف";
            string rawNotes = req.Notes?.Trim() ?? string.Empty;
            string journalDesc = VoucherRepository.BuildJournalDescription(docTitle, rawNotes);

            decimal localAmount = (rate == 1.0000m) ? req.EnteredAmount : Math.Round(req.EnteredAmount * rate, 2);
            decimal foreignAmount = (rate == 1.0000m) ? 0m : req.EnteredAmount;

            string initialVoucherNo = isEdit
                ? req.ExistingVoucherNo
                : await VoucherRepository.GetNewVoucherNoAsync(req.DocTypeId);

            FormMode saveMode = isEdit ? FormMode.Edit : FormMode.New;
            string finalVoucherNo = initialVoucherNo;

            await DatabaseHelper.ExecuteTransactionAsync(async (SqlTransaction trans) =>
            {
                var voucher = new CashVoucherHeader
                {
                    VoucherID = req.VoucherId,
                    VoucherNo = initialVoucherNo,
                    VoucherDate = req.TransDate,
                    DocTypeID = req.DocTypeId,
                    BoxAccID = req.CounterAccId.Trim(),
                    CurID = req.CurrencyId,
                    ExchangeRate = rate,
                    Amount = localAmount,
                    AmountForeign = foreignAmount,
                    Notes = rawNotes,
                    IsPosted = 0,
                    CreatedBy = isEdit ? 0 : req.UserId,
                    UpdatedBy = isEdit ? req.UserId : 0,
                    RowVersion = req.RowVersion,
                    Details = new List<CashVoucherDetail>
                    {
                        new CashVoucherDetail
                        {
                            AccID = req.TargetAccId.Trim(),
                            AccName = verifiedTargetName,
                            CurrencyID = req.CurrencyId,
                            ExchangeRate = rate,
                            AmountDebit = isReceipt ? 0m : localAmount,
                            AmountCredit = isReceipt ? localAmount : 0m,
                            AmountForeign = foreignAmount,
                            Notes = rawNotes
                        }
                    }
                };

                // 1. حفظ أو تعديل السند عبر المستودع المعتمد (مع حماية ذرية لتفرد الرقم وفحص RowVersion)
                int savedVoucherId;
                try
                {
                    savedVoucherId = await VoucherRepository.SaveVoucherAsync(voucher, saveMode, trans);
                }
                catch (InvalidOperationException ex) when (isEdit)
                {
                    throw new VoucherConcurrencyException(ex.Message);
                }

                voucher.VoucherID = savedVoucherId;
                // 🌟 التقاط رقم السند الفعلي المعتمد بعد التحقق الذري لمنع أي انفصال بين السند والقيد
                finalVoucherNo = voucher.VoucherNo;

                // 2. تثبيت علامة مصدر الشاشة داخل نفس المعاملة
                await DatabaseHelper.ExecuteNonQueryAsync(
                    $"UPDATE {CashVouchersTableName} SET Source_Screen = @SourceScreen WHERE Voucher_ID = @VoucherID",
                    new[]
                    {
                        new SqlParameter("@SourceScreen", SystemConstants.ScreenSources.QuickAccountReview),
                        new SqlParameter("@VoucherID", savedVoucherId)
                    },
                    trans);

                // 3. ترحيل القيد المتوازن كمسودة بنفس الرقم الفعلي (finalVoucherNo)
                DataTable dtJournal = BuildBalancedJournalTable(isReceipt, req, localAmount, foreignAmount, rate);
                var (isSuccess, errorMessage) = await JournalEngine.PostEntryAsync(
                    req.TransDate,
                    journalDesc,
                    finalVoucherNo,
                    req.DocTypeId,
                    dtJournal,
                    trans);

                if (!isSuccess)
                    throw new InvalidOperationException(errorMessage);

                // 4. توثيق العملية في سجل الرقابة System_Audit_Log
                string oldAudit = isEdit && req.OriginalSnapshot != null
                    ? VoucherRepository.BuildAuditSummary(req.OriginalSnapshot)
                    : null;
                string newAudit = VoucherRepository.BuildAuditSummary(voucher);
                string actionType = isEdit ? "QUICK_UPDATE" : "QUICK_INSERT";
                string auditNote = $"{(isEdit ? "تعديل" : "إدخال")} {docTitle} عبر شاشة {SystemConstants.ScreenSources.QuickAccountReview}";

                DatabaseHelper.LogAuditTransaction(
                    trans,
                    CashVouchersTableName,
                    savedVoucherId.ToString(),
                    actionType,
                    oldAudit,
                    newAudit,
                    auditNote,
                    req.UserId);

                // 5. تحرير قفل التعديل ذرياً داخل نفس المعاملة قبل Commit
                if (isEdit && !string.IsNullOrWhiteSpace(req.FormInstanceId))
                {
                    await RecordLockService.ReleaseLockInTransactionAsync(
                        CashVouchersTableName,
                        savedVoucherId.ToString(),
                        req.FormInstanceId,
                        trans);
                }
            });

            return finalVoucherNo;
        }

        /// <summary>
        /// حذف سند غير مرحّل من الشاشة السريعة مع فحص القفل والتزامن الحي والتوثيق في سجل الرقابة (ACID)
        /// </summary>
        public async Task DeleteQuickCashVoucherAsync(
            CashVoucherHeader voucher,
            int userId,
            string userName,
            string formInstanceId)
        {
            if (voucher == null || voucher.VoucherID <= 0)
                throw new InvalidOperationException("لا يوجد سند محدد للحذف.");

            string lockRecordId = voucher.VoucherID.ToString();

            // 1. فحص القفل النشط للتأكد من عدم استحواذ نافذة أو مستخدم آخر على السند
            var lockCheck = await RecordLockService.CheckActiveLockAsync(
                CashVouchersTableName, lockRecordId, userId, formInstanceId);

            if (lockCheck.IsLockedByOther)
                throw new InvalidOperationException(lockCheck.Message);

            // 2. فحص حي لحالة السند في قاعدة البيانات قبل الحذف
            var state = await VoucherRepository.GetVoucherConcurrencyStateAsync(voucher.VoucherID);
            if (!state.Exists)
                throw new VoucherConcurrencyException("تم حذف هذا السند مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.");

            if (state.IsPosted)
                throw new VoucherConcurrencyException("لا يمكن الحذف: تم ترحيل هذا السند محاسبياً من شاشة أخرى.");

            if (await IsPeriodClosedAsync(state.VoucherDate))
                throw new VoucherConcurrencyException("لا يمكن حذف سند يقع ضمن فترة مالية مقفلة.");

            // 3. ضمان استمرار ملكية القفل لهذه النافذة قبل بدء معاملة الحذف
            var lockAcquire = await RecordLockService.AcquireLockAsync(
                CashVouchersTableName, lockRecordId, userId, userName, formInstanceId);

            if (!lockAcquire.IsAcquired)
                throw new InvalidOperationException(lockAcquire.Message);

            string docTitle = (voucher.DocTypeID == 1) ? "سند قبض" : "سند صرف";
            string oldAudit = VoucherRepository.BuildAuditSummary(voucher);

            await DatabaseHelper.ExecuteTransactionAsync(async (SqlTransaction trans) =>
            {
                await VoucherRepository.DeleteVoucherAsync(voucher.VoucherID, voucher.VoucherNo, voucher.DocTypeID, trans);

                DatabaseHelper.LogAuditTransaction(
                    trans,
                    CashVouchersTableName,
                    lockRecordId,
                    "QUICK_DELETE",
                    oldAudit,
                    null,
                    $"حذف {docTitle} عبر شاشة {SystemConstants.ScreenSources.QuickAccountReview}",
                    userId);

                await RecordLockService.ReleaseLockInTransactionAsync(
                    CashVouchersTableName,
                    lockRecordId,
                    formInstanceId,
                    trans);
            });
        }

        private async Task ValidateAccountCurrencyAsync(string accId, string accName, int curId)
        {
            string cleanAccId = accId.Trim();

            // 🌟 التحقق الصارم من ربط العملة بالحساب في Account_Allowed_Currencies (منع تجاوز الدليل المحاسبي)
            string allowedQuery = @"
                SELECT COUNT(1)
                FROM Account_Allowed_Currencies
                WHERE Acc_ID = @AccID AND Cur_ID = @CurID";

            object allowedObj = await DatabaseHelper.ExecuteScalarAsync(allowedQuery, new[]
            {
                new SqlParameter("@AccID", cleanAccId),
                new SqlParameter("@CurID", curId)
            });

            bool isLinked = allowedObj != null && allowedObj != DBNull.Value && Convert.ToInt32(allowedObj) > 0;
            if (!isLinked)
                throw new InvalidOperationException($"العملة المختارة غير مرتبطة بالحساب [{accName}] في الدليل المحاسبي. يرجى ربط العملة بالحساب أولاً.");

            var status = CurrencyHelper.CheckCurrencyTransactionStatus(cleanAccId, curId);
            if (!status.IsGloballyActive)
                throw new InvalidOperationException("العملة المختارة موقوفة سيادياً من إدارة النظام.");
            if (status.IsParentFrozen)
                throw new InvalidOperationException($"العملة المختارة مجمدة من الحساب الأب للحساب [{accName}].");
            if (status.IsAccountFrozen)
                throw new InvalidOperationException($"العملة المختارة مجمدة للحساب [{accName}].");
        }

        private DataTable BuildBalancedJournalTable(
            bool isReceipt,
            QuickCashActionRequest req,
            decimal localAmount,
            decimal foreignAmount,
            decimal rate)
        {
            var dt = new DataTable();
            dt.Columns.Add("Acc_ID", typeof(string));
            dt.Columns.Add("Debit", typeof(decimal));
            dt.Columns.Add("Credit", typeof(decimal));
            dt.Columns.Add("Cur_ID", typeof(int));
            dt.Columns.Add("Exchange_Rate", typeof(decimal));
            dt.Columns.Add("Foreign_Debit", typeof(decimal));
            dt.Columns.Add("Foreign_Credit", typeof(decimal));

            if (isReceipt)
            {
                // قبض (له): طرف القيد الآخر مدين، والحساب المختار دائن
                dt.Rows.Add(req.CounterAccId.Trim(), localAmount, 0m, req.CurrencyId, rate, foreignAmount, 0m);
                dt.Rows.Add(req.TargetAccId.Trim(), 0m, localAmount, req.CurrencyId, rate, 0m, foreignAmount);
            }
            else
            {
                // صرف (عليه): الحساب المختار مدين، وطرف القيد الآخر دائن
                dt.Rows.Add(req.TargetAccId.Trim(), localAmount, 0m, req.CurrencyId, rate, foreignAmount, 0m);
                dt.Rows.Add(req.CounterAccId.Trim(), 0m, localAmount, req.CurrencyId, rate, 0m, foreignAmount);
            }

            return dt;
        }
    }
}