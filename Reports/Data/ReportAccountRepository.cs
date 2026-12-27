using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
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

            var accInfo = await GetAccountInfoAsync(cleanAccId);
            string accIdVal = accInfo.Exists ? accInfo.AccId : cleanAccId;
            string accNameVal = accInfo.Exists ? accInfo.AccName : string.Empty;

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

        public async Task<List<ExtendedAccountStatementRowDto>> GetExtendedAccountStatementAsync(AccountStatementOptionsDto options)
        {
            if (options == null) throw new ArgumentNullException(nameof(options));
            if (options.FromDate.Date > options.ToDate.Date)
                throw new InvalidOperationException("تاريخ «من» لا يمكن أن يكون أكبر من تاريخ «إلى».");

            string spCommand = $@"
                EXEC {SystemConstants.StoredProcedures.GetExtendedAccountStatement}
                     @FromDate, @ToDate,
                     @ParentAccountFrom, @ParentAccountTo,
                     @AnalyticAccountFrom, @AnalyticAccountTo,
                     @IncludeSubAccounts, @HideZeroBalance, @ShowOpeningBalanceRow,
                     @CurrencyID, @CurrencyMode, @ViewMode, @PostingMode,
                     @ShowDocumentDetails, @DocumentType,
                     @SearchText, @AmountFrom, @AmountTo, @ShowAuditInfo";

            SqlParameter[] spParams =
            {
                new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = options.FromDate.Date },
                new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = options.ToDate.Date },
                new SqlParameter("@ParentAccountFrom", SqlDbType.NVarChar, 200) { Value = string.IsNullOrWhiteSpace(options.ParentAccountFrom) ? (object)DBNull.Value : options.ParentAccountFrom.Trim() },
                new SqlParameter("@ParentAccountTo", SqlDbType.NVarChar, 200) { Value = string.IsNullOrWhiteSpace(options.ParentAccountTo) ? (object)DBNull.Value : options.ParentAccountTo.Trim() },
                new SqlParameter("@AnalyticAccountFrom", SqlDbType.NVarChar, 200) { Value = string.IsNullOrWhiteSpace(options.AnalyticAccountFrom) ? (object)DBNull.Value : options.AnalyticAccountFrom.Trim() },
                new SqlParameter("@AnalyticAccountTo", SqlDbType.NVarChar, 200) { Value = string.IsNullOrWhiteSpace(options.AnalyticAccountTo) ? (object)DBNull.Value : options.AnalyticAccountTo.Trim() },
                new SqlParameter("@IncludeSubAccounts", SqlDbType.Bit) { Value = options.IncludeSubAccounts },
                new SqlParameter("@HideZeroBalance", SqlDbType.Bit) { Value = options.HideZeroBalanceAccounts },
                new SqlParameter("@ShowOpeningBalanceRow", SqlDbType.Bit) { Value = options.ShowOpeningBalanceRow },
                new SqlParameter("@CurrencyID", SqlDbType.Int) { Value = (options.CurrencyId.HasValue && options.CurrencyId.Value > 0) ? (object)options.CurrencyId.Value : DBNull.Value },
                new SqlParameter("@CurrencyMode", SqlDbType.Int) { Value = (int)options.CurrencyMode },
                new SqlParameter("@ViewMode", SqlDbType.Int) { Value = (int)options.ViewMode },
                new SqlParameter("@PostingMode", SqlDbType.Int) { Value = (int)options.PostingMode },
                new SqlParameter("@ShowDocumentDetails", SqlDbType.Bit) { Value = options.ShowDocumentDetailsBelowRow },
                new SqlParameter("@DocumentType", SqlDbType.Int) { Value = (int)options.DocumentType },
                new SqlParameter("@SearchText", SqlDbType.NVarChar, 300) { Value = string.IsNullOrWhiteSpace(options.SearchText) ? (object)DBNull.Value : options.SearchText.Trim() },
                new SqlParameter("@AmountFrom", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = options.AmountFrom.HasValue ? (object)options.AmountFrom.Value : DBNull.Value },
                new SqlParameter("@AmountTo", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = options.AmountTo.HasValue ? (object)options.AmountTo.Value : DBNull.Value },
                new SqlParameter("@ShowAuditInfo", SqlDbType.Bit) { Value = options.ShowAuditInfo }
            };

            DataTable dt = await DatabaseHelper.GetTableAsync(spCommand, spParams);
            var rows = new List<ExtendedAccountStatementRowDto>();
            if (dt == null || dt.Rows.Count == 0) return rows;

            string postingLabel = GetPostingModeArabicLabel(options.PostingMode);
            string periodText = $"من {options.FromDate:yyyy/MM/dd} إلى {options.ToDate:yyyy/MM/dd}";
            bool isLocalEq = options.CurrencyMode == StatementCurrencyMode.LocalEquivalent;

            foreach (DataRow r in dt.Rows)
            {
                rows.Add(new ExtendedAccountStatementRowDto
                {
                    Parent_Acc_ID = r["Parent_Acc_ID"]?.ToString()?.Trim() ?? string.Empty,
                    Parent_Acc_Name = r["Parent_Acc_Name"]?.ToString()?.Trim() ?? string.Empty,
                    Acc_ID = r["Acc_ID"]?.ToString()?.Trim() ?? string.Empty,
                    Acc_Name = r["Acc_Name"]?.ToString()?.Trim() ?? string.Empty,
                    Row_Type = r["Row_Type"] != DBNull.Value ? Convert.ToInt32(r["Row_Type"]) : 1,
                    Currency_ID = r["Currency_ID"] != DBNull.Value ? Convert.ToInt32(r["Currency_ID"]) : 0,
                    Currency_Name = r["Currency_Name"]?.ToString()?.Trim() ?? string.Empty,
                    Original_Cur_Name = r["Original_Cur_Name"]?.ToString()?.Trim() ?? string.Empty,
                    Exchange_Rate = r["Exchange_Rate"] != DBNull.Value ? Convert.ToDecimal(r["Exchange_Rate"]) : 1m,
                    Trans_Date = r["Trans_Date"] != DBNull.Value ? Convert.ToDateTime(r["Trans_Date"]) : DateTime.MinValue,
                    Journal_ID = r["Journal_ID"] != DBNull.Value ? Convert.ToInt32(r["Journal_ID"]) : 0,
                    Source_ID = r["Source_ID"] != DBNull.Value ? Convert.ToInt32(r["Source_ID"]) : 0,
                    Display_Doc_No = r["Display_Doc_No"]?.ToString()?.Trim() ?? string.Empty,
                    Doc_Type_Name = r["Doc_Type_Name"]?.ToString()?.Trim() ?? string.Empty,
                    Description = r["Description"]?.ToString()?.Trim() ?? string.Empty,
                    Document_Details_Text = r["Document_Details_Text"]?.ToString()?.Trim() ?? string.Empty,
                    Opening_Balance = r["Opening_Balance"] != DBNull.Value ? Convert.ToDecimal(r["Opening_Balance"]) : 0m,
                    Debit = r["Debit"] != DBNull.Value ? Convert.ToDecimal(r["Debit"]) : 0m,
                    Credit = r["Credit"] != DBNull.Value ? Convert.ToDecimal(r["Credit"]) : 0m,
                    Foreign_Debit = r["Foreign_Debit"] != DBNull.Value ? Convert.ToDecimal(r["Foreign_Debit"]) : 0m,
                    Foreign_Credit = r["Foreign_Credit"] != DBNull.Value ? Convert.ToDecimal(r["Foreign_Credit"]) : 0m,
                    Post_Status = r["Post_Status"]?.ToString()?.Trim() ?? string.Empty,
                    Created_By_Name = r["Created_By_Name"]?.ToString()?.Trim() ?? string.Empty,
                    Created_At = r["Created_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r["Created_At"]) : null,
                    Updated_At = r["Updated_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r["Updated_At"]) : null,
                    Movements_Count = r["Movements_Count"] != DBNull.Value ? Convert.ToInt32(r["Movements_Count"]) : 0,

                    Show_Running_Balance = options.ShowRunningBalance,
                    Show_Document_Details = options.ShowDocumentDetailsBelowRow,
                    Show_Audit_Info = options.ShowAuditInfo,
                    Is_Local_Equivalent_Mode = isLocalEq,
                    View_Mode = (int)options.ViewMode,
                    Posting_Mode_Label = postingLabel,
                    Period_Text = periodText
                });
            }

            // عزل الرصيد الإفتتاحي عن إجمالي عمليات الفترة وحساب الرصيد التراكمي والنهائي والتفقيط
            var groups = rows.GroupBy(x => new { x.Acc_ID, x.Currency_ID, x.Currency_Name });
            foreach (var group in groups)
            {
                string mainCurrName = !string.IsNullOrWhiteSpace(group.Key.Currency_Name) ? group.Key.Currency_Name : "ريال";
                string subCurrName = GetDefaultSubCurrency(mainCurrName);

                bool hasOpeningRow = group.Any(x => x.Row_Type == 0);
                decimal openingNet = hasOpeningRow ? group.First(x => x.Row_Type == 0).Opening_Balance : 0m;

                var movementRows = group.Where(x => x.Row_Type != 0).ToList();
                decimal periodTotalDebit = movementRows.Sum(x => x.Debit);
                decimal periodTotalCredit = movementRows.Sum(x => x.Credit);

                decimal netFinal = openingNet + periodTotalDebit - periodTotalCredit;
                decimal absFinal = Math.Abs(netFinal);

                string finalType = netFinal > 0 ? "مدين - عليكم" : (netFinal < 0 ? "دائن - لكم" : "متزن");
                string words = CurrencyTafqeetHelper.ConvertToWords(absFinal, mainCurrName, subCurrName);

                decimal running = 0m;
                foreach (var item in group)
                {
                    if (item.Row_Type == 0)
                        running = item.Opening_Balance;
                    else
                        running += (item.Debit - item.Credit);

                    item.Running_Balance = Math.Abs(running);
                    item.Running_Balance_Type = running > 0 ? "مدين" : (running < 0 ? "دائن" : "متزن");
                    item.Currency_Name = mainCurrName;
                    item.Total_Debit = periodTotalDebit;
                    item.Total_Credit = periodTotalCredit;
                    item.Final_Balance = absFinal;
                    item.Balance_Type_Text = finalType;
                    item.Amount_In_Words = words;
                }
            }

            return rows;
        }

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

        public async Task<List<CurrencyLookupDto>> GetCurrencyLookupsAsync()
        {
            DataTable dt = await GetCurrenciesLookupAsync();
            var list = new List<CurrencyLookupDto>();
            if (dt == null || dt.Rows.Count == 0)
                return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new CurrencyLookupDto
                {
                    Currency_ID = row["Currency_ID"] != DBNull.Value ? Convert.ToInt32(row["Currency_ID"]) : 0,
                    Currency_Name = row["Currency_Name"] != DBNull.Value ? row["Currency_Name"].ToString() : string.Empty
                });
            }

            return list;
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

        public string GetAccountsLookupQuery(bool parentOnly)
        {
            string condition = parentOnly
                ? "WHERE ISNULL(Account_Level, 0) < 5"
                : "WHERE ISNULL(Account_Level, 0) = 5";

            return $@"
                SELECT {SystemConstants.Columns.Acc_ID} AS [رقم الحساب],
                       {SystemConstants.Columns.Acc_Name} AS [اسم الحساب],
                       CASE WHEN ISNULL(Is_Stopped, 0) = 1 THEN N'موقوف' ELSE N'نشط' END AS [الحالة]
                FROM {SystemConstants.Tables.Accounts}
                {condition}
                ORDER BY {SystemConstants.Columns.Acc_ID}";
        }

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

            object fallbackObj = await DatabaseHelper.ExecuteScalarAsync(
                "SELECT TOP 1 Start_Date FROM Financial_Periods WHERE ISNULL(Is_Closed, 0) = 0 ORDER BY Start_Date DESC");

            if (fallbackObj != null && fallbackObj != DBNull.Value)
                return Convert.ToDateTime(fallbackObj).Date;

            return new DateTime(DateTime.Now.Year, 1, 1);
        }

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

        private static string GetDefaultSubCurrency(string mainCurrency)
        {
            if (string.IsNullOrWhiteSpace(mainCurrency)) return "فلس";
            if (mainCurrency.Contains("دولار")) return "سنت";
            if (mainCurrency.Contains("سعودي")) return "هللة";
            return "فلس";
        }

        private static string GetPostingModeArabicLabel(StatementPostingMode mode)
        {
            switch (mode)
            {
                case StatementPostingMode.BeforePosting: return "قبل الترحيل";
                case StatementPostingMode.AfterPosting: return "بعد الترحيل";
                case StatementPostingMode.BeforePostingWithEvaluatedShipments: return "قبل الترحيل (شامل الحمولات المقيّمة)";
                case StatementPostingMode.AfterPostingWithEvaluatedShipments: return "بعد الترحيل (شامل الحمولات المقيّمة)";
                case StatementPostingMode.BeforePostingWithShipments: return "قبل الترحيل (شامل كافة الحمولات)";
                case StatementPostingMode.AfterPostingWithShipments: return "بعد الترحيل (شامل كافة الحمولات)";
                default: return string.Empty;
            }
        }
    }
}