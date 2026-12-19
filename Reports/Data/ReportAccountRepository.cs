using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models.Reports;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data.Reports
{
    public class ReportAccountRepository
    {
        /// <summary>
        /// التحقق من وجود حساب وجلب اسمه وحالته (للإدخال اليدوي برقم الحساب أو ترويسة التقرير)
        /// </summary>
        public async Task<(bool Exists, string AccId, string AccName, bool IsStopped)> GetAccountInfoAsync(string accountId)
        {
            string cleanAccId = accountId?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(cleanAccId))
                return (false, string.Empty, string.Empty, false);

            string query = $@"
                SELECT TOP 1
                       {SystemConstants.Columns.Acc_ID},
                       {SystemConstants.Columns.Acc_Name},
                       ISNULL(Is_Stopped, 0) AS Is_Stopped
                FROM {SystemConstants.Tables.Accounts}
                WHERE LTRIM(RTRIM({SystemConstants.Columns.Acc_ID})) = @AccID";

            DataTable dt = await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@AccID", SqlDbType.NVarChar, 100) { Value = cleanAccId }
            });

            if (dt == null || dt.Rows.Count == 0)
                return (false, cleanAccId, string.Empty, false);

            DataRow r = dt.Rows[0];
            return (
                true,
                r[SystemConstants.Columns.Acc_ID]?.ToString()?.Trim() ?? cleanAccId,
                r[SystemConstants.Columns.Acc_Name]?.ToString()?.Trim() ?? string.Empty,
                r["Is_Stopped"] != DBNull.Value && Convert.ToBoolean(r["Is_Stopped"])
            );
        }

        /// <summary>
        /// جلب كشف الحساب بدعم تعدد العملات (عملة محددة أو كافة العملات) مع تفقيط كل عملة باسمها
        /// باستخدام دوال DatabaseHelper المركزية الآمنة تماماً
        /// </summary>
        public async Task<List<AccountStatementDto>> GetStatementAsync(
            string accountId,
            DateTime fromDate,
            DateTime toDate,
            bool includeUnposted,
            int? currencyId = null)
        {
            string cleanAccId = accountId?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(cleanAccId))
                return new List<AccountStatementDto>();

            if (fromDate.Date > toDate.Date)
                throw new InvalidOperationException("نطاق التاريخ غير صحيح: تاريخ «من» لا يمكن أن يكون أكبر من تاريخ «إلى».");

            var statementList = new List<AccountStatementDto>();

            // 1. جلب بيانات ترويسة الحساب عبر المستودع
            var accInfo = await GetAccountInfoAsync(cleanAccId);
            string accIdVal = accInfo.Exists ? accInfo.AccId : cleanAccId;
            string accNameVal = accInfo.Exists ? accInfo.AccName : string.Empty;

            // 2. بناء استعلام التنفيذ (EXEC) عبر ثوابت SystemConstants
            string baseSpName = includeUnposted
                ? SystemConstants.StoredProcedures.GetUnpostedAccountStatement
                : SystemConstants.StoredProcedures.GetAccountStatement;

            string spCommand = $"EXEC {baseSpName} @AccID, @FromDate, @ToDate, @CurrencyID";

            SqlParameter[] spParams =
            {
                new SqlParameter("@AccID", SqlDbType.NVarChar, 100) { Value = cleanAccId },
                new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = fromDate.Date },
                new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = toDate.Date },
                new SqlParameter("@CurrencyID", SqlDbType.Int)
                {
                    Value = (currencyId.HasValue && currencyId.Value > 0) ? (object)currencyId.Value : DBNull.Value
                }
            };

            // 3. تنفيذ الإجراء المخزّن وجلب النتائج
            DataTable dtStatement = await DatabaseHelper.GetTableAsync(spCommand, spParams);

            if (dtStatement != null && dtStatement.Rows.Count > 0)
            {
                bool hasCurrencyId = dtStatement.Columns.Contains("Currency_ID");
                bool hasSubCurr = dtStatement.Columns.Contains("Sub_Currency_Name");
                bool hasCurrName = dtStatement.Columns.Contains("Currency_Name");
                bool hasDebit = dtStatement.Columns.Contains("Debit");
                bool hasCredit = dtStatement.Columns.Contains("Credit");
                bool hasTransDate = dtStatement.Columns.Contains("Trans_Date");
                bool hasDesc = dtStatement.Columns.Contains("Description");
                bool hasSourceId = dtStatement.Columns.Contains("Source_ID");
                bool hasPostStatus = dtStatement.Columns.Contains("Post_Status");

                foreach (DataRow r in dtStatement.Rows)
                {
                    statementList.Add(new AccountStatementDto
                    {
                        Currency_ID = (hasCurrencyId && r["Currency_ID"] != DBNull.Value) ? Convert.ToInt32(r["Currency_ID"]) : 0,
                        Sub_Currency_Name = (hasSubCurr && r["Sub_Currency_Name"] != DBNull.Value) ? r["Sub_Currency_Name"].ToString().Trim() : string.Empty,
                        Currency_Name = (hasCurrName && r["Currency_Name"] != DBNull.Value) ? r["Currency_Name"].ToString().Trim() : string.Empty,
                        Debit = (hasDebit && r["Debit"] != DBNull.Value) ? Convert.ToDecimal(r["Debit"]) : 0m,
                        Credit = (hasCredit && r["Credit"] != DBNull.Value) ? Convert.ToDecimal(r["Credit"]) : 0m,
                        Trans_Date = (hasTransDate && r["Trans_Date"] != DBNull.Value) ? Convert.ToDateTime(r["Trans_Date"]) : DateTime.MinValue,
                        Description = (hasDesc && r["Description"] != DBNull.Value) ? r["Description"].ToString().Trim() : string.Empty,
                        Source_ID = (hasSourceId && r["Source_ID"] != DBNull.Value) ? Convert.ToInt32(r["Source_ID"]) : 0,
                        Post_Status = (hasPostStatus && r["Post_Status"] != DBNull.Value) ? r["Post_Status"].ToString().Trim() : string.Empty
                    });
                }
            }

            if (statementList.Count > 0)
            {
                // 4. التجميع المحاسبي حسب العملة لمنع خلط عملات مختلفة في إجمالي واحد
                var currencyGroups = statementList.GroupBy(x => new { x.Currency_ID, x.Currency_Name });

                foreach (var group in currencyGroups)
                {
                    string mainCurrName = !string.IsNullOrWhiteSpace(group.Key.Currency_Name)
                        ? group.Key.Currency_Name
                        : "ريال";

                    string subCurrName = group.FirstOrDefault()?.Sub_Currency_Name;
                    if (string.IsNullOrWhiteSpace(subCurrName))
                        subCurrName = GetDefaultSubCurrency(mainCurrName);

                    decimal grpDebit = group.Sum(x => x.Debit);
                    decimal grpCredit = group.Sum(x => x.Credit);
                    decimal netBalance = grpDebit - grpCredit;
                    decimal absBalance = Math.Abs(netBalance);

                    string balanceTypeText = netBalance > 0
                        ? "مدين - عليكم"
                        : (netBalance < 0 ? "دائن - لكم" : "متزن");

                    string amountInWords = CurrencyTafqeetHelper.ConvertToWords(absBalance, mainCurrName, subCurrName);

                    decimal runningBal = 0m;
                    foreach (var item in group)
                    {
                        runningBal += (item.Debit - item.Credit);
                        item.Running_Balance = runningBal;

                        item.AccountId = accIdVal;
                        item.AccountName = accNameVal;
                        item.Currency_Name = mainCurrName;
                        item.Total_Debit = grpDebit;
                        item.Total_Credit = grpCredit;
                        item.Final_Balance = absBalance;
                        item.Balance_Type_Text = balanceTypeText;
                        item.Amount_In_Words = amountInWords;
                    }
                }
            }

            return statementList;
        }

        /// <summary>
        /// جلب قائمة العملات غير المحذوفة (شاملة الموقوفة تاريخياً مع تمييزها) مرتبةً بحيث يتصدر خيار «كافة العملات»
        /// </summary>
        public async Task<DataTable> GetCurrenciesLookupAsync()
        {
            string query = $@"
                SELECT Currency_ID, Currency_Name
                FROM (
                    SELECT 0 AS Currency_ID, N'--- كافة العملات ---' AS Currency_Name
                    UNION ALL
                    SELECT Cur_ID AS Currency_ID,
                           Cur_Name + CASE WHEN ISNULL(Is_Active, 1) = 0 THEN N' (موقوفة)' ELSE N'' END AS Currency_Name
                    FROM {SystemConstants.Tables.Currencies}
                    WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                ) T
                ORDER BY Currency_ID ASC";

            return await DatabaseHelper.GetTableAsync(query);
        }

        private string GetDefaultSubCurrency(string mainCurrency)
        {
            if (string.IsNullOrWhiteSpace(mainCurrency)) return "فلس";
            if (mainCurrency.Contains("دولار")) return "سنت";
            if (mainCurrency.Contains("سعودي")) return "هللة";
            return "فلس";
        }

        public string GetAccountsLookupQuery()
        {
            return $@"
                SELECT {SystemConstants.Columns.Acc_ID} AS [رقم الحساب],
                       {SystemConstants.Columns.Acc_Name} AS [اسم الحساب],
                       CASE WHEN ISNULL(Is_Stopped, 0) = 1 THEN N'موقوف' ELSE N'نشط' END AS [الحالة]
                FROM {SystemConstants.Tables.Accounts}
                ORDER BY {SystemConstants.Columns.Acc_ID}";
        }

        /// <summary>
        /// جلب تاريخ بداية الفترة المالية المفتوحة حالياً بشكل غير متزامن وآمن
        /// </summary>
        public async Task<DateTime> GetCurrentPeriodStartDateAsync()
        {
            string activeQuery = @"
                SELECT TOP 1 Start_Date
                FROM Financial_Periods
                WHERE ISNULL(Is_Closed, 0) = 0
                  AND @CurrentDate BETWEEN Start_Date AND End_Date
                ORDER BY Start_Date DESC";

            object startDateObj = await DatabaseHelper.ExecuteScalarAsync(activeQuery, new[]
            {
                new SqlParameter("@CurrentDate", SqlDbType.DateTime) { Value = DateTime.Now.Date }
            });

            if (startDateObj != null && startDateObj != DBNull.Value)
                return Convert.ToDateTime(startDateObj).Date;

            // احتياطي: أحدث فترة مفتوحة في حال لم يقع تاريخ اليوم ضمن فترة محددة
            object fallbackObj = await DatabaseHelper.ExecuteScalarAsync(
                "SELECT TOP 1 Start_Date FROM Financial_Periods WHERE ISNULL(Is_Closed, 0) = 0 ORDER BY Start_Date DESC");

            if (fallbackObj != null && fallbackObj != DBNull.Value)
                return Convert.ToDateTime(fallbackObj).Date;

            return new DateTime(DateTime.Now.Year, 1, 1);
        }

        // توافق رجعي لأي استدعاء متزامن قديم
        public DateTime GetCurrentPeriodStartDate()
        {
            string query = @"
                SELECT TOP 1 Start_Date
                FROM Financial_Periods
                WHERE ISNULL(Is_Closed, 0) = 0
                  AND @CurrentDate BETWEEN Start_Date AND End_Date
                ORDER BY Start_Date DESC";

            object startDateObj = DatabaseHelper.ExecuteScalar(query, new[]
            {
                new SqlParameter("@CurrentDate", SqlDbType.DateTime) { Value = DateTime.Now.Date }
            });

            if (startDateObj != null && startDateObj != DBNull.Value)
                return Convert.ToDateTime(startDateObj).Date;

            return new DateTime(DateTime.Now.Year, 1, 1);
        }
    }
}
