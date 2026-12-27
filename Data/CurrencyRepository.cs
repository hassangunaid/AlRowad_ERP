using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public class CurrencyRepository
    {
        #region الاستعلامات الأساسية والتاريخ والتزامن

        public string GetCurrenciesSearchQuery()
        {
            return $@"
                SELECT Cur_ID AS [رقم العملة],
                       Cur_Name AS [اسم العملة],
                       Cur_Symbol AS [الرمز],
                       Exchange_Rate AS [سعر الصرف],
                       CASE WHEN ISNULL(Is_Active, 1) = 1 THEN N'نشطة' ELSE N'موقوفة' END AS [الحالة],
                       CASE WHEN ISNULL(Is_Local_Currency, 0) = 1 THEN N'محلية'
                            WHEN ISNULL(Is_Base_Currency, 0) = 1 THEN N'افتراضية'
                            ELSE N'أجنبية' END AS [التصنيف]
                FROM {SystemConstants.Tables.Currencies}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY Cur_ID";
        }

        public async Task<int> GetNextCurrencyIdAsync(SqlTransaction trans = null)
        {
            string lockHint = trans != null ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;
            string sql = $"SELECT ISNULL(MAX(Cur_ID), 0) + 1 FROM {SystemConstants.Tables.Currencies}{lockHint}";
            object res = await DatabaseHelper.ExecuteScalarAsync(sql, null, trans);
            return (res != null && res != DBNull.Value) ? Convert.ToInt32(res) : 1;
        }

        public async Task<DataTable> GetCurrencyByIdAsync(int curId)
        {
            string sql = $@"
                SELECT C.*,
                       ISNULL(UC.Full_Name, UC.Username) AS CreatedByName,
                       ISNULL(UU.Full_Name, UU.Username) AS UpdatedByName
                FROM {SystemConstants.Tables.Currencies} C
                LEFT JOIN Users UC ON C.{SystemConstants.AuditFields.CreatedBy} = UC.User_ID
                LEFT JOIN Users UU ON C.{SystemConstants.AuditFields.UpdatedBy} = UU.User_ID
                WHERE C.Cur_ID = @CurID
                  AND ISNULL(C.{SystemConstants.Columns.Is_Deleted}, 0) = 0";

            return await DatabaseHelper.GetTableAsync(sql, new[]
            {
                new SqlParameter("@CurID", SqlDbType.Int) { Value = curId }
            });
        }

        public async Task<CurrencyDetailsDto> GetCurrencyDetailsDtoAsync(int curId)
        {
            DataTable dt = await GetCurrencyByIdAsync(curId);
            if (dt == null || dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            return new CurrencyDetailsDto
            {
                CurId = row["Cur_ID"] != DBNull.Value ? Convert.ToInt32(row["Cur_ID"]) : 0,
                CurName = row["Cur_Name"] != DBNull.Value ? row["Cur_Name"].ToString() : string.Empty,
                CurSymbol = row["Cur_Symbol"] != DBNull.Value ? row["Cur_Symbol"].ToString() : string.Empty,
                ExchangeRate = row["Exchange_Rate"] != DBNull.Value ? Convert.ToDecimal(row["Exchange_Rate"]) : 1.0000m,
                MinExchangeRate = row["Min_Exchange_Rate"] != DBNull.Value ? Convert.ToDecimal(row["Min_Exchange_Rate"]) : 1.0000m,
                MaxExchangeRate = row["Max_Exchange_Rate"] != DBNull.Value ? Convert.ToDecimal(row["Max_Exchange_Rate"]) : 1.0000m,
                IsActive = row["Is_Active"] == DBNull.Value || Convert.ToBoolean(row["Is_Active"]),
                IsBaseCurrency = row["Is_Base_Currency"] != DBNull.Value && Convert.ToBoolean(row["Is_Base_Currency"]),
                IsLocalCurrency = row["Is_Local_Currency"] != DBNull.Value && Convert.ToBoolean(row["Is_Local_Currency"]),
                RowVersion = dt.Columns.Contains("RowVersion") && row["RowVersion"] != DBNull.Value ? (byte[])row["RowVersion"] : null,
                CreatedBy = dt.Columns.Contains(SystemConstants.AuditFields.CreatedBy) && row[SystemConstants.AuditFields.CreatedBy] != DBNull.Value ? (int?)Convert.ToInt32(row[SystemConstants.AuditFields.CreatedBy]) : null,
                CreatedByName = dt.Columns.Contains("CreatedByName") && row["CreatedByName"] != DBNull.Value ? row["CreatedByName"].ToString() : string.Empty,
                CreatedAt = dt.Columns.Contains(SystemConstants.AuditFields.CreatedAt) && row[SystemConstants.AuditFields.CreatedAt] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row[SystemConstants.AuditFields.CreatedAt]) : null,
                UpdatedBy = dt.Columns.Contains(SystemConstants.AuditFields.UpdatedBy) && row[SystemConstants.AuditFields.UpdatedBy] != DBNull.Value ? (int?)Convert.ToInt32(row[SystemConstants.AuditFields.UpdatedBy]) : null,
                UpdatedByName = dt.Columns.Contains("UpdatedByName") && row["UpdatedByName"] != DBNull.Value ? row["UpdatedByName"].ToString() : string.Empty,
                UpdatedAt = dt.Columns.Contains(SystemConstants.AuditFields.UpdatedAt) && row[SystemConstants.AuditFields.UpdatedAt] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row[SystemConstants.AuditFields.UpdatedAt]) : null
            };
        }

        public async Task<DataTable> GetCurrencyHistoryAsync(int curId)
        {
            string sql = $@"
                SELECT C.Cur_Name,
                       H.Exchange_Rate,
                       H.Min_Exchange_Rate,
                       H.Max_Exchange_Rate,
                       H.Change_Date,
                       H.Cur_ID,
                       ISNULL(U.Full_Name, U.Username) AS ModifiedBy
                FROM {SystemConstants.Tables.Currency_Rates_History} H
                INNER JOIN {SystemConstants.Tables.Currencies} C ON H.Cur_ID = C.Cur_ID
                LEFT JOIN Users U ON H.Modified_By = U.User_ID
                WHERE H.Cur_ID = @CurID
                ORDER BY H.Change_Date DESC, H.History_ID DESC";

            return await DatabaseHelper.GetTableAsync(sql, new[]
            {
                new SqlParameter("@CurID", SqlDbType.Int) { Value = curId }
            });
        }

        public async Task<List<CurrencyHistoryDto>> GetCurrencyHistoryDtosAsync(int curId)
        {
            DataTable dt = await GetCurrencyHistoryAsync(curId);
            var list = new List<CurrencyHistoryDto>();
            if (dt == null || dt.Rows.Count == 0)
                return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new CurrencyHistoryDto
                {
                    Cur_ID = row["Cur_ID"] != DBNull.Value ? Convert.ToInt32(row["Cur_ID"]) : 0,
                    Cur_Name = row["Cur_Name"] != DBNull.Value ? row["Cur_Name"].ToString() : string.Empty,
                    Exchange_Rate = row["Exchange_Rate"] != DBNull.Value ? Convert.ToDecimal(row["Exchange_Rate"]) : 0m,
                    Min_Exchange_Rate = row["Min_Exchange_Rate"] != DBNull.Value ? Convert.ToDecimal(row["Min_Exchange_Rate"]) : 0m,
                    Max_Exchange_Rate = row["Max_Exchange_Rate"] != DBNull.Value ? Convert.ToDecimal(row["Max_Exchange_Rate"]) : 0m,
                    Change_Date = row["Change_Date"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["Change_Date"]) : null,
                    ModifiedBy = dt.Columns.Contains("ModifiedBy") && row["ModifiedBy"] != DBNull.Value ? row["ModifiedBy"].ToString() : string.Empty
                });
            }

            return list;
        }

        public async Task<bool> HasOtherLocalCurrencyAsync(int? excludeCurId = null, SqlTransaction trans = null)
        {
            string sql = $@"
                SELECT COUNT(1)
                FROM {SystemConstants.Tables.Currencies}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  AND ISNULL(Is_Local_Currency, 0) = 1
                  AND (@ExcludeId IS NULL OR Cur_ID <> @ExcludeId)";

            SqlParameter[] pars =
            {
                new SqlParameter("@ExcludeId", SqlDbType.Int)
                {
                    Value = excludeCurId.HasValue ? (object)excludeCurId.Value : DBNull.Value
                }
            };

            object res = await DatabaseHelper.ExecuteScalarAsync(sql, pars, trans);
            return res != null && res != DBNull.Value && Convert.ToInt32(res) > 0;
        }

        public async Task<(bool Exists, byte[] RowVersion, bool IsLocal, bool IsBase)> GetCurrencyConcurrencyStateAsync(int curId)
        {
            if (curId <= 0) return (false, null, false, false);

            string sql = $@"
                SELECT RowVersion,
                       ISNULL(Is_Local_Currency, 0) AS Is_Local_Currency,
                       ISNULL(Is_Base_Currency, 0) AS Is_Base_Currency
                FROM {SystemConstants.Tables.Currencies}
                WHERE Cur_ID = @CurID
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[]
            {
                new SqlParameter("@CurID", SqlDbType.Int) { Value = curId }
            });

            if (dt == null || dt.Rows.Count == 0)
                return (false, null, false, false);

            DataRow r = dt.Rows[0];
            byte[] rv = r["RowVersion"] != DBNull.Value ? (byte[])r["RowVersion"] : null;
            bool isLocal = Convert.ToBoolean(r["Is_Local_Currency"]);
            bool isBase = Convert.ToBoolean(r["Is_Base_Currency"]);

            return (true, rv, isLocal, isBase);
        }

        public static bool AreRowVersionsEqual(byte[] current, byte[] latest)
        {
            if (current == null && latest == null) return true;
            if (current == null || latest == null || current.Length != latest.Length) return false;

            for (int i = 0; i < current.Length; i++)
            {
                if (current[i] != latest[i]) return false;
            }
            return true;
        }

        public static string BuildCurrencyAuditSummary(CurrencySaveModel model)
        {
            if (model == null) return string.Empty;

            return $"رقم العملة: {model.CurId} | الاسم: {model.CurName} | الرمز: {model.CurSymbol} | " +
                   $"سعر الصرف: {model.ExchangeRate:F4} (أدنى: {model.MinExchangeRate:F4} - أعلى: {model.MaxExchangeRate:F4}) | " +
                   $"الحالة: {(model.IsActive ? "نشطة" : "موقوفة")} | " +
                   $"محلية: {(model.IsLocalCurrency ? "نعم" : "لا")} | " +
                   $"افتراضية: {(model.IsBaseCurrency ? "نعم" : "لا")}";
        }

        #endregion

        #region فحص الارتباطات الفعلي والحذف الآمن (ACID)

        public async Task<(bool CanDelete, string BlockingReason)> CheckCurrencyDeleteDependenciesAsync(
            int curId, SqlTransaction trans = null)
        {
            if (curId <= 0)
                return (false, "رقم العملة غير محدد.");

            // 1. حظر حذف العملة المحلية أو العملة الافتراضية
            DataTable dtFlags = await DatabaseHelper.GetTableAsync($@"
                SELECT ISNULL(Is_Local_Currency, 0) AS Is_Local_Currency,
                       ISNULL(Is_Base_Currency, 0) AS Is_Base_Currency
                FROM {SystemConstants.Tables.Currencies}
                WHERE Cur_ID = @CurID
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0",
                new[] { new SqlParameter("@CurID", SqlDbType.Int) { Value = curId } }, trans);

            if (dtFlags == null || dtFlags.Rows.Count == 0)
                return (false, "تم حذف هذه العملة مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.");

            if (Convert.ToBoolean(dtFlags.Rows[0]["Is_Local_Currency"]))
                return (false, "حظر سيادي: لا يمكن حذف العملة المحلية المعتمدة للنظام.");

            if (Convert.ToBoolean(dtFlags.Rows[0]["Is_Base_Currency"]))
                return (false, "حظر سيادي: لا يمكن حذف العملة الافتراضية للنظام؛ قم بتعيين عملة أخرى كافتراضية أولاً.");

            // 2. فحص ارتباط العملة بحركات مالية أو قيود أو سندات (مرحّلة أو مسودات)
            object transObj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT
                    (SELECT COUNT(1) FROM {SystemConstants.Tables.Journal_Details} WHERE Cur_ID = @CurID) +
                    (SELECT COUNT(1) FROM {SystemConstants.Tables.System_Ledger} WHERE Currency_ID = @CurID) +
                    (SELECT COUNT(1) FROM Cash_Vouchers WHERE Cur_ID = @CurID) +
                    (SELECT COUNT(1) FROM Cash_Voucher_Details WHERE Currency_ID = @CurID) +
                    (SELECT COUNT(1) FROM Manual_Journal_Voucher_Details WHERE Cur_ID = @CurID)",
                new[] { new SqlParameter("@CurID", SqlDbType.Int) { Value = curId } }, trans);

            if (transObj != null && transObj != DBNull.Value && Convert.ToInt32(transObj) > 0)
                return (false, "منع أمني: لا يمكن حذف هذه العملة لارتباطها بقيود أو سندات أو حركات مالية سابقة.\nيمكنك التأشير على خيار «ايقاف» لمنع استخدامها مستقبلاً.");

            // 3. فحص ارتباط العملة بالحسابات في الدليل المحاسبي (FK_Account_Allowed_Currencies_Currencies / FK_Accounts_Currencies)
            object accObj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT
                    (SELECT COUNT(1) FROM {SystemConstants.Tables.Account_Allowed_Currencies} WHERE Cur_ID = @CurID) +
                    (SELECT COUNT(1) FROM {SystemConstants.Tables.Accounts} WHERE Cur_ID = @CurID)",
                new[] { new SqlParameter("@CurID", SqlDbType.Int) { Value = curId } }, trans);

            if (accObj != null && accObj != DBNull.Value && Convert.ToInt32(accObj) > 0)
                return (false, "منع أمني: لا يمكن حذف هذه العملة لارتباطها بحسابات مفعّلة في الدليل المحاسبي.\nقم بفك ارتباطها من الحسابات أولاً أو استخدم خيار «ايقاف».");

            return (true, string.Empty);
        }

        public async Task<bool> DeleteCurrencyAsync(int curId, int userId, SqlTransaction trans)
        {
            if (trans == null || trans.Connection == null)
                throw new ArgumentNullException(nameof(trans));

            var check = await CheckCurrencyDeleteDependenciesAsync(curId, trans);
            if (!check.CanDelete)
                throw new InvalidOperationException(check.BlockingReason);

            // الحذف المنطقي الآمن مع حفظ سجل تاريخ أسعار الصرف Currency_Rates_History للمراجعة
            string sql = $@"
                UPDATE {SystemConstants.Tables.Currencies}
                SET {SystemConstants.Columns.Is_Deleted} = 1,
                    Is_Active = 0,
                    {SystemConstants.AuditFields.UpdatedBy} = @UserId,
                    {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                WHERE Cur_ID = @ID
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0";

            int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(sql, new[]
            {
                new SqlParameter("@ID", SqlDbType.Int) { Value = curId },
                new SqlParameter("@UserId", SqlDbType.Int) { Value = userId > 0 ? (object)userId : DBNull.Value }
            }, trans);

            if (rowsAffected == 0)
                throw new InvalidOperationException("تم حذف هذه العملة مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.");

            return true;
        }

        #endregion

        #region الحفظ الذري الموحد وسجل أسعار الصرف (ACID + RowVersion + UPDLOCK)

        public async Task<int> SaveCurrencyTransactionAsync(
            CurrencySaveModel model,
            bool isNew,
            bool allowAutoNextIdOnCollision,
            SqlTransaction trans)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));

            string cleanName = model.CurName?.Trim() ?? string.Empty;
            string cleanSymbol = model.CurSymbol?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cleanName))
                throw new InvalidOperationException("اسم العملة حقل إجباري.");
            if (cleanName.Length > 100)
                throw new InvalidOperationException("اسم العملة يتجاوز الحد الأقصى المسموح (100 حرف).");

            if (string.IsNullOrWhiteSpace(cleanSymbol))
                throw new InvalidOperationException("رمز العملة حقل إجباري (مثل: YER، SAR، USD).");
            if (cleanSymbol.Length > 20)
                throw new InvalidOperationException("رمز العملة يتجاوز الحد الأقصى المسموح (20 حرفاً).");

            if (model.IsLocalCurrency)
            {
                model.ExchangeRate = 1.0000m;
                model.MinExchangeRate = 1.0000m;
                model.MaxExchangeRate = 1.0000m;
            }

            if (model.IsLocalCurrency && !model.IsActive)
                throw new InvalidOperationException("حظر رقابي: لا يمكن إيقاف العملة المحلية للنظام.");

            if (model.IsBaseCurrency && !model.IsActive)
                throw new InvalidOperationException("حظر رقابي: لا يمكن إيقاف العملة الافتراضية للنظام.");

            if (model.ExchangeRate <= 0m || model.MinExchangeRate <= 0m || model.MaxExchangeRate <= 0m)
                throw new InvalidOperationException("يجب أن يكون سعر الصرف والحد الأدنى والحد الأعلى قيماً موجبة أكبر من الصفر.");

            if (model.MinExchangeRate > model.MaxExchangeRate)
                throw new InvalidOperationException("الحد الأدنى لسعر الصرف لا يمكن أن يكون أكبر من الحد الأعلى.");

            if (model.ExchangeRate < model.MinExchangeRate || model.ExchangeRate > model.MaxExchangeRate)
                throw new InvalidOperationException($"سعر الصرف ({model.ExchangeRate:F4}) خارج النطاق المسموح بين ({model.MinExchangeRate:F4}) و ({model.MaxExchangeRate:F4}).");

            // منع تكرار اسم العملة أو رمزها بين العملات النشطة (حماية ذرية)
            object dupObj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT COUNT(1)
                FROM {SystemConstants.Tables.Currencies} WITH (UPDLOCK, HOLDLOCK)
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  AND (LTRIM(RTRIM(Cur_Name)) = @Name OR UPPER(LTRIM(RTRIM(Cur_Symbol))) = UPPER(@Symbol))
                  AND (@IsNew = 1 OR Cur_ID <> @CurID)",
                new[]
                {
                    new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = cleanName },
                    new SqlParameter("@Symbol", SqlDbType.NVarChar, 20) { Value = cleanSymbol },
                    new SqlParameter("@IsNew", SqlDbType.Int) { Value = isNew ? 1 : 0 },
                    new SqlParameter("@CurID", SqlDbType.Int) { Value = model.CurId }
                }, trans);

            if (dupObj != null && dupObj != DBNull.Value && Convert.ToInt32(dupObj) > 0)
                throw new InvalidOperationException($"توجد عملة نشطة مسجلة مسبقاً بنفس الاسم [{cleanName}] أو بنفس الرمز [{cleanSymbol}].");

            int targetCurId = model.CurId;

            if (isNew)
            {
                if (model.IsLocalCurrency && await HasOtherLocalCurrencyAsync(null, trans))
                    throw new InvalidOperationException("حظر سيادي: توجد عملة محلية معتمدة مسبقاً للنظام ولا يمكن تعيين عملة محلية ثانية.");

                // توليد رقم Cur_ID ذرياً عند الإدخال المتزامن (لأن Cur_ID ليس IDENTITY)
                if (targetCurId <= 0)
                {
                    targetCurId = await GetNextCurrencyIdAsync(trans);
                }
                else
                {
                    object idExistsObj = await DatabaseHelper.ExecuteScalarAsync(
                        $"SELECT COUNT(1) FROM {SystemConstants.Tables.Currencies} WITH (UPDLOCK, HOLDLOCK) WHERE Cur_ID = @ID",
                        new[] { new SqlParameter("@ID", SqlDbType.Int) { Value = targetCurId } }, trans);

                    if (idExistsObj != null && idExistsObj != DBNull.Value && Convert.ToInt32(idExistsObj) > 0)
                    {
                        if (allowAutoNextIdOnCollision)
                            targetCurId = await GetNextCurrencyIdAsync(trans);
                        else
                            throw new InvalidOperationException($"رقم العملة [{targetCurId}] مستخدم مسبقاً.");
                    }
                }

                model.CurId = targetCurId;

                if (model.IsBaseCurrency)
                {
                    await DatabaseHelper.ExecuteNonQueryAsync(
                        $"UPDATE {SystemConstants.Tables.Currencies} SET Is_Base_Currency = 0 WHERE Cur_ID <> @CurrentID",
                        new[] { new SqlParameter("@CurrentID", SqlDbType.Int) { Value = targetCurId } }, trans);
                }

                string sqlInsert = $@"
                    INSERT INTO {SystemConstants.Tables.Currencies}
                    (Cur_ID, Cur_Name, Cur_Symbol, Exchange_Rate, Min_Exchange_Rate, Max_Exchange_Rate,
                     Is_Active, Is_Base_Currency, Is_Local_Currency, {SystemConstants.Columns.Is_Deleted},
                     {SystemConstants.AuditFields.CreatedBy}, {SystemConstants.AuditFields.CreatedAt})
                    VALUES
                    (@ID, @Name, @Symbol, @Rate, @MinRate, @MaxRate,
                     @IsActive, @IsBase, @IsLocal, 0, @UserId, GETDATE())";

                await DatabaseHelper.ExecuteNonQueryAsync(sqlInsert, BuildCurrencySaveParams(model, includeRowVersion: false), trans);
                await InsertRateHistoryAsync(model, trans);
            }
            else
            {
                // قراءة الحالة الحالية والأسعار القديمة داخل نفس المعاملة بقفل UPDLOCK
                DataTable dtOld = await DatabaseHelper.GetTableAsync($@"
                    SELECT Exchange_Rate, Min_Exchange_Rate, Max_Exchange_Rate,
                           ISNULL(Is_Local_Currency, 0) AS Is_Local_Currency,
                           ISNULL(Is_Base_Currency, 0) AS Is_Base_Currency
                    FROM {SystemConstants.Tables.Currencies} WITH (UPDLOCK, HOLDLOCK)
                    WHERE Cur_ID = @ID
                      AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0",
                    new[] { new SqlParameter("@ID", SqlDbType.Int) { Value = targetCurId } }, trans);

                if (dtOld == null || dtOld.Rows.Count == 0)
                    throw new InvalidOperationException("تضارب بيانات: تم حذف هذه العملة من شاشة أخرى أو من قِبل مستخدم آخر. يرجى التراجع.");

                DataRow oldRow = dtOld.Rows[0];
                bool wasLocal = Convert.ToBoolean(oldRow["Is_Local_Currency"]);
                bool wasBase = Convert.ToBoolean(oldRow["Is_Base_Currency"]);

                if (wasLocal && !model.IsLocalCurrency)
                    throw new InvalidOperationException("حظر سيادي: لا يمكن إلغاء صفة «العملة المحلية» عن العملة المحلية المعتمدة للنظام.");

                if (!wasLocal && model.IsLocalCurrency && await HasOtherLocalCurrencyAsync(targetCurId, trans))
                    throw new InvalidOperationException("حظر سيادي: توجد عملة محلية معتمدة مسبقاً للنظام ولا يمكن تعيين عملة محلية ثانية.");

                if (wasBase && !model.IsBaseCurrency)
                    throw new InvalidOperationException("حظر سيادي: لا يمكن إلغاء صفة «العملة الافتراضية» مباشرة؛ يرجى اختيار عملة أخرى وتعيينها كافتراضية بدلاً منها.");

                decimal oldRate = Convert.ToDecimal(oldRow["Exchange_Rate"]);
                decimal oldMin = Convert.ToDecimal(oldRow["Min_Exchange_Rate"]);
                decimal oldMax = Convert.ToDecimal(oldRow["Max_Exchange_Rate"]);
                bool priceChanged = (oldRate != model.ExchangeRate || oldMin != model.MinExchangeRate || oldMax != model.MaxExchangeRate);

                if (model.IsBaseCurrency)
                {
                    await DatabaseHelper.ExecuteNonQueryAsync(
                        $"UPDATE {SystemConstants.Tables.Currencies} SET Is_Base_Currency = 0 WHERE Cur_ID <> @CurrentID",
                        new[] { new SqlParameter("@CurrentID", SqlDbType.Int) { Value = targetCurId } }, trans);
                }

                string sqlUpdate = $@"
                    UPDATE {SystemConstants.Tables.Currencies}
                    SET Cur_Name = @Name,
                        Cur_Symbol = @Symbol,
                        Exchange_Rate = @Rate,
                        Min_Exchange_Rate = @MinRate,
                        Max_Exchange_Rate = @MaxRate,
                        Is_Active = @IsActive,
                        Is_Base_Currency = @IsBase,
                        Is_Local_Currency = @IsLocal,
                        {SystemConstants.AuditFields.UpdatedBy} = @UserId,
                        {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                    WHERE Cur_ID = @ID
                      AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                      AND RowVersion = @OldRowVersion";

                int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(sqlUpdate, BuildCurrencySaveParams(model, includeRowVersion: true), trans);

                if (rowsAffected == 0)
                    throw new InvalidOperationException("تضارب بيانات: تم تعديل بيانات هذه العملة من قِبل مستخدم آخر أثناء استعراضك لها. يرجى التراجع وتحديث الشاشة.");

                if (priceChanged)
                    await InsertRateHistoryAsync(model, trans);
            }

            return targetCurId;
        }

        private SqlParameter[] BuildCurrencySaveParams(CurrencySaveModel model, bool includeRowVersion)
        {
            var pRate = new SqlParameter("@Rate", SqlDbType.Decimal) { Precision = 18, Scale = 4, Value = model.ExchangeRate };
            var pMin = new SqlParameter("@MinRate", SqlDbType.Decimal) { Precision = 18, Scale = 4, Value = model.MinExchangeRate };
            var pMax = new SqlParameter("@MaxRate", SqlDbType.Decimal) { Precision = 18, Scale = 4, Value = model.MaxExchangeRate };

            var list = new System.Collections.Generic.List<SqlParameter>
            {
                new SqlParameter("@ID", SqlDbType.Int) { Value = model.CurId },
                new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = model.CurName.Trim() },
                new SqlParameter("@Symbol", SqlDbType.NVarChar, 20) { Value = model.CurSymbol.Trim() },
                pRate,
                pMin,
                pMax,
                new SqlParameter("@IsActive", SqlDbType.Bit) { Value = model.IsActive },
                new SqlParameter("@IsBase", SqlDbType.Bit) { Value = model.IsBaseCurrency },
                new SqlParameter("@IsLocal", SqlDbType.Bit) { Value = model.IsLocalCurrency },
                new SqlParameter("@UserId", SqlDbType.Int) { Value = model.UserId > 0 ? (object)model.UserId : DBNull.Value }
            };

            if (includeRowVersion)
            {
                list.Add(new SqlParameter("@OldRowVersion", SqlDbType.Timestamp) { Value = model.RowVersion ?? (object)DBNull.Value });
            }

            return list.ToArray();
        }

        private async Task InsertRateHistoryAsync(CurrencySaveModel model, SqlTransaction trans)
        {
            string sqlHistory = $@"
                INSERT INTO {SystemConstants.Tables.Currency_Rates_History}
                (Cur_ID, Exchange_Rate, Min_Exchange_Rate, Max_Exchange_Rate, Change_Date, Modified_By)
                VALUES
                (@CurID, @Rate, @Min, @Max, GETDATE(), @ModBy)";

            var pRate = new SqlParameter("@Rate", SqlDbType.Decimal) { Precision = 18, Scale = 4, Value = model.ExchangeRate };
            var pMin = new SqlParameter("@Min", SqlDbType.Decimal) { Precision = 18, Scale = 4, Value = model.MinExchangeRate };
            var pMax = new SqlParameter("@Max", SqlDbType.Decimal) { Precision = 18, Scale = 4, Value = model.MaxExchangeRate };

            await DatabaseHelper.ExecuteNonQueryAsync(sqlHistory, new[]
            {
                new SqlParameter("@CurID", SqlDbType.Int) { Value = model.CurId },
                pRate,
                pMin,
                pMax,
                new SqlParameter("@ModBy", SqlDbType.Int) { Value = model.UserId > 0 ? (object)model.UserId : DBNull.Value }
            }, trans);
        }

        #endregion
    }
}