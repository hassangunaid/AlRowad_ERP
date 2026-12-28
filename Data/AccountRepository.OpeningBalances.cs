using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using AlRowad_ERP.Models;
using System.Threading.Tasks;


namespace AlRowad_ERP.Data
{
    public static partial class AccountRepository
    {
        #region محرك الأرصدة الافتتاحية الموحدة (OPN-YYYY)

        /// <summary>
        /// جلب بداية الفترة المالية المفتوحة التي يقع ضمنها تاريخ اليوم (أو أحدث فترة مفتوحة)
        /// </summary>
        public static async Task<DateTime> GetCurrentFinancialPeriodStartDateAsync()
        {
            try
            {
                string currentPeriodQuery = $@"
                    SELECT TOP 1 Start_Date
                    FROM {SystemConstants.Tables.FinancialPeriods}
                    WHERE ISNULL({SystemConstants.Columns.Is_Closed}, 0) = 0
                      AND CAST(GETDATE() AS DATE) BETWEEN Start_Date AND End_Date
                    ORDER BY Start_Date DESC";

                object currentResult = await DatabaseHelper.ExecuteScalarAsync(currentPeriodQuery);
                if (currentResult != null && currentResult != DBNull.Value)
                {
                    return Convert.ToDateTime(currentResult).Date;
                }

                string fallbackQuery = $@"
                    SELECT TOP 1 Start_Date
                    FROM {SystemConstants.Tables.FinancialPeriods}
                    WHERE ISNULL({SystemConstants.Columns.Is_Closed}, 0) = 0
                    ORDER BY Start_Date DESC";

                object fallbackResult = await DatabaseHelper.ExecuteScalarAsync(fallbackQuery);
                if (fallbackResult != null && fallbackResult != DBNull.Value)
                {
                    return Convert.ToDateTime(fallbackResult).Date;
                }
            }
            catch (Exception ex)
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "GetFinancialPeriodStart");
            }

            return new DateTime(DateTime.Now.Year, 1, 1);
        }

        public static async Task<DataTable> GetActiveCurrenciesAsync()
        {
            string query = $@"
                SELECT *
                FROM {SystemConstants.Tables.Currencies}
                WHERE ISNULL(Is_Active, 1) = 1
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY Cur_ID";
            return await DatabaseHelper.GetTableAsync(query);
        }

        /// <summary>
        /// جلب كافة العملات للعرض التاريخي في عمود الشبكة دون إخفاء العملات الموقوفة لاحقاً
        /// </summary>
        public static async Task<DataTable> GetAllCurrenciesAsync()
        {
            string query = $"SELECT * FROM {SystemConstants.Tables.Currencies} ORDER BY Cur_ID";
            return await DatabaseHelper.GetTableAsync(query);
        }

        /// <summary>
        /// جلب العملات المسموحة للحساب فقط (دون تجاوز Account_Allowed_Currencies) مع دعم العملة التاريخية
        /// </summary>
        public static async Task<DataTable> GetAllowedCurrenciesForAccountAsync(string accId, int? includeHistoricalCurId = null)
        {
            if (string.IsNullOrWhiteSpace(accId))
                return new DataTable();

            string query = $@"
                SELECT C.Cur_ID, C.Cur_Name, C.Exchange_Rate,
                       CAST(ISNULL(C.Is_Local_Currency, 0) AS BIT) AS Is_Local_Currency,
                       CAST(ISNULL(C.Is_Base_Currency, 0) AS BIT) AS Is_Base_Currency,
                       CAST(ISNULL(A.Is_Default, 0) AS BIT) AS Is_Default
                FROM {SystemConstants.Tables.Currencies} C
                INNER JOIN {SystemConstants.Tables.Account_Allowed_Currencies} A ON C.Cur_ID = A.Cur_ID
                WHERE RTRIM(A.{SystemConstants.Columns.Acc_ID}) = @AccID
                  AND ISNULL(A.Is_Active, 0) = 1
                  AND ISNULL(A.Is_Frozen, 0) = 0
                  AND ISNULL(C.Is_Active, 1) = 1
                  AND ISNULL(C.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                UNION
                SELECT C.Cur_ID, C.Cur_Name, C.Exchange_Rate,
                       CAST(ISNULL(C.Is_Local_Currency, 0) AS BIT) AS Is_Local_Currency,
                       CAST(ISNULL(C.Is_Base_Currency, 0) AS BIT) AS Is_Base_Currency,
                       CAST(0 AS BIT) AS Is_Default
                FROM {SystemConstants.Tables.Currencies} C
                WHERE @HistoricalCurID IS NOT NULL
                  AND C.Cur_ID = @HistoricalCurID
                ORDER BY Is_Default DESC, Cur_ID ASC";

            SqlParameter[] pars =
            {
                new SqlParameter("@AccID", accId.Trim()),
                new SqlParameter("@HistoricalCurID", SqlDbType.Int)
                {
                    Value = includeHistoricalCurId.HasValue ? (object)includeHistoricalCurId.Value : DBNull.Value
                }
            };

            return await DatabaseHelper.GetTableAsync(query, pars);
        }

        public static string GetMainAccountsSearchQuery()
        {
            return $@"SELECT {SystemConstants.Columns.Acc_ID} AS [رقم الحساب الرئيسي], {SystemConstants.Columns.Acc_Name} AS [اسم الحساب الرئيسي], Parent_ID AS [الحساب الأب]
                     FROM {SystemConstants.Tables.Accounts} A
                     WHERE ISNULL(Is_Stopped, 0) = 0 
                       AND (ISNULL(Acc_Type, 0) = 0 OR EXISTS (SELECT 1 FROM {SystemConstants.Tables.Accounts} C WHERE C.Parent_ID = A.{SystemConstants.Columns.Acc_ID}))
                     ORDER BY {SystemConstants.Columns.Acc_ID}";
        }

        public static string GetSubAccountsSearchQuery(string mainAccFrom = "", string mainAccTo = "")
        {
            string query = $@"SELECT {SystemConstants.Columns.Acc_ID} AS [رقم الحساب الفرعي], {SystemConstants.Columns.Acc_Name} AS [اسم الحساب الفرعي], Parent_ID AS [الحساب الأب]
                             FROM {SystemConstants.Tables.Accounts} A
                             WHERE ISNULL(Is_Stopped, 0) = 0 
                               AND NOT EXISTS (SELECT 1 FROM {SystemConstants.Tables.Accounts} C WHERE C.Parent_ID = A.{SystemConstants.Columns.Acc_ID})";

            string cleanFrom = mainAccFrom?.Trim().Replace("'", "") ?? "";
            string cleanTo = mainAccTo?.Trim().Replace("'", "") ?? "";

            if (!string.IsNullOrWhiteSpace(cleanFrom) && !string.IsNullOrWhiteSpace(cleanTo))
            {
                query += $@" AND (
                                LEFT(A.{SystemConstants.Columns.Acc_ID}, LEN('{cleanFrom}')) >= '{cleanFrom}' 
                                AND LEFT(A.{SystemConstants.Columns.Acc_ID}, LEN('{cleanTo}')) <= '{cleanTo}'
                                AND A.{SystemConstants.Columns.Acc_ID} != '{cleanFrom}' 
                                AND A.{SystemConstants.Columns.Acc_ID} != '{cleanTo}'
                             )";
            }
            else if (!string.IsNullOrWhiteSpace(cleanFrom))
            {
                query += $" AND (A.{SystemConstants.Columns.Acc_ID} LIKE '{cleanFrom}%' AND A.{SystemConstants.Columns.Acc_ID} != '{cleanFrom}')";
            }

            query += $" ORDER BY A.{SystemConstants.Columns.Acc_ID}";
            return query;
        }

        /// <summary>
        /// المحرك الذكي الموحد لإنزال الحسابات الفرعية النشطة مع فحص فاعلية العملة وعدم تجميدها من الحساب أو الأب
        /// </summary>
        public static async Task<DataTable> GetAccountsForOpeningBalanceAdvancedAsync(
            string mainAccFrom, string mainAccTo,
            string subAccFrom, string subAccTo,
            int? currencyFilterId = null)
        {
            try
            {
                string query = $@"
                    SELECT 
                        A.{SystemConstants.Columns.Acc_ID}, 
                        A.{SystemConstants.Columns.Acc_Name}, 
                        AAC.Cur_ID AS Default_Currency_Id,
                        ISNULL(AAC.Is_Default, 0) AS Is_Default,
                        ISNULL(C.Exchange_Rate, 1.0000) AS Exchange_Rate, 
                        0.0 AS Foreign_Debit, 
                        0.0 AS Foreign_Credit, 
                        0.0 AS Debit, 
                        0.0 AS Credit, 
                        N'رصيد افتتاحى مرحل' AS Memo
                    FROM {SystemConstants.Tables.Accounts} A
                    INNER JOIN {SystemConstants.Tables.Account_Allowed_Currencies} AAC ON RTRIM(A.{SystemConstants.Columns.Acc_ID}) = RTRIM(AAC.{SystemConstants.Columns.Acc_ID})
                    INNER JOIN {SystemConstants.Tables.Currencies} C ON C.Cur_ID = AAC.Cur_ID
                    LEFT JOIN {SystemConstants.Tables.Account_Allowed_Currencies} PAAC ON RTRIM(PAAC.{SystemConstants.Columns.Acc_ID}) = RTRIM(A.Parent_ID) AND PAAC.Cur_ID = AAC.Cur_ID
                    WHERE ISNULL(A.Is_Stopped, 0) = 0 
                      AND NOT EXISTS (SELECT 1 FROM {SystemConstants.Tables.Accounts} Ch WHERE Ch.Parent_ID = A.{SystemConstants.Columns.Acc_ID})
                      AND ISNULL(C.Is_Active, 1) = 1
                      AND ISNULL(C.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                      AND ISNULL(AAC.Is_Active, 0) = 1 
                      AND ISNULL(AAC.Is_Frozen, 0) = 0
                      AND ISNULL(PAAC.Is_Frozen, 0) = 0";

                List<SqlParameter> parameters = new List<SqlParameter>();
                List<string> conditions = new List<string>();

                if (currencyFilterId.HasValue && currencyFilterId.Value > 0)
                {
                    conditions.Add("AAC.Cur_ID = @CurrencyFilterId");
                    parameters.Add(new SqlParameter("@CurrencyFilterId", currencyFilterId.Value));
                }

                if (!string.IsNullOrWhiteSpace(mainAccFrom) && !string.IsNullOrWhiteSpace(mainAccTo))
                {
                    conditions.Add($@"(LEFT(A.{SystemConstants.Columns.Acc_ID}, LEN(@MainFrom)) >= @MainFrom 
                                      AND LEFT(A.{SystemConstants.Columns.Acc_ID}, LEN(@MainTo)) <= @MainTo 
                                      AND A.{SystemConstants.Columns.Acc_ID} != @MainFrom AND A.{SystemConstants.Columns.Acc_ID} != @MainTo)");
                    parameters.Add(new SqlParameter("@MainFrom", mainAccFrom.Trim()));
                    parameters.Add(new SqlParameter("@MainTo", mainAccTo.Trim()));
                }
                else if (!string.IsNullOrWhiteSpace(mainAccFrom))
                {
                    conditions.Add($"(A.{SystemConstants.Columns.Acc_ID} LIKE @MainPattern AND A.{SystemConstants.Columns.Acc_ID} != @MainFrom)");
                    parameters.Add(new SqlParameter("@MainPattern", mainAccFrom.Trim() + "%"));
                    parameters.Add(new SqlParameter("@MainFrom", mainAccFrom.Trim()));
                }

                if (!string.IsNullOrWhiteSpace(subAccFrom) && !string.IsNullOrWhiteSpace(subAccTo))
                {
                    conditions.Add($"(A.{SystemConstants.Columns.Acc_ID} >= @SubFrom AND A.{SystemConstants.Columns.Acc_ID} <= @SubTo)");
                    parameters.Add(new SqlParameter("@SubFrom", subAccFrom.Trim()));
                    parameters.Add(new SqlParameter("@SubTo", subAccTo.Trim()));
                }
                else if (!string.IsNullOrWhiteSpace(subAccFrom))
                {
                    conditions.Add($"A.{SystemConstants.Columns.Acc_ID} >= @SubFrom");
                    parameters.Add(new SqlParameter("@SubFrom", subAccFrom.Trim()));
                }

                if (conditions.Count > 0)
                {
                    query += " AND (" + string.Join(" AND ", conditions) + ")";
                }

                query += $" ORDER BY A.{SystemConstants.Columns.Acc_ID}, ISNULL(AAC.Is_Default, 0) DESC, AAC.Cur_ID ASC";

                return await DatabaseHelper.GetTableAsync(query, parameters.ToArray());
            }
            catch (Exception ex)
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "GetAccountsAdvanced");
                return new DataTable();
            }
        }

        /// <summary>
        /// جلب ترويسة القيد الافتتاحي المعزول للعام المالي حصراً عبر المرجع المخصص والنوع (Entry_Type = 0)
        /// </summary>
        public static async Task<DataTable> GetSingleOpeningBalanceHeaderAsync(DateTime periodStartDate)
        {
            string openingRef = $"OPN-{periodStartDate.Year}";

            string query = $@"
                SELECT TOP 1 Journal_ID, Entry_Date AS Journal_Date, Description AS Notes, Is_Posted, Reference_No 
                FROM {SystemConstants.Tables.Journal_Entries} 
                WHERE Entry_Type = 0 
                  AND Reference_No = @OpeningRef";

            return await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@OpeningRef", openingRef)
            });
        }

        public static async Task<DataTable> GetSingleOpeningBalanceHeaderAsync()
        {
            DateTime periodStart = await GetCurrentFinancialPeriodStartDateAsync();
            return await GetSingleOpeningBalanceHeaderAsync(periodStart);
        }

        /// <summary>
        /// فحص حي لحالة القيد الافتتاحي وبصمة محتواه لاكتشاف أي تعديل متزامن قبل فتح التعديل
        /// </summary>
        public static async Task<(bool Exists, long JournalId, DateTime JournalDate, string StateSignature)> GetOpeningBalanceConcurrencyStateAsync(DateTime periodStartDate)
        {
            string openingRef = $"OPN-{periodStartDate.Year}";

            string query = $@"
                SELECT TOP 1
                    je.Journal_ID,
                    je.Entry_Date,
                    ISNULL(je.Description, N'') AS Description,
                    COUNT(d.Journal_Detail_ID) AS LinesCount,
                    ISNULL(SUM(d.Debit), 0) AS TotalDebit,
                    ISNULL(SUM(d.Credit), 0) AS TotalCredit,
                    ISNULL(SUM(d.Foreign_Debit), 0) AS TotalFDebit,
                    ISNULL(SUM(d.Foreign_Credit), 0) AS TotalFCredit
                FROM {SystemConstants.Tables.Journal_Entries} je
                LEFT JOIN {SystemConstants.Tables.Journal_Details} d ON je.Journal_ID = d.Journal_ID
                WHERE je.Entry_Type = 0
                  AND je.Reference_No = @OpeningRef
                GROUP BY je.Journal_ID, je.Entry_Date, je.Description";

            DataTable dt = await DatabaseHelper.GetTableAsync(query, new[] { new SqlParameter("@OpeningRef", openingRef) });
            if (dt == null || dt.Rows.Count == 0)
                return (false, 0, periodStartDate.Date, "EMPTY");

            DataRow r = dt.Rows[0];
            long jId = Convert.ToInt64(r["Journal_ID"]);
            DateTime jDate = Convert.ToDateTime(r["Entry_Date"]);
            string sig = $"{jId}|{jDate:yyyyMMdd}|{r["Description"]}|{r["LinesCount"]}|{Convert.ToDecimal(r["TotalDebit"]):F4}|{Convert.ToDecimal(r["TotalCredit"]):F4}|{Convert.ToDecimal(r["TotalFDebit"]):F4}|{Convert.ToDecimal(r["TotalFCredit"]):F4}";

            return (true, jId, jDate, sig);
        }

        /// <summary>
        /// جلب تفاصيل القيد الافتتاحي من Journal_Details مرتبطة بـ Journal_Entries
        /// </summary>
        public static async Task<DataTable> GetSingleOpeningBalanceDetailsAsync(long journalId)
        {
            string query = $@"
                SELECT 
                    d.Journal_Detail_ID,
                    d.Journal_ID,
                    d.{SystemConstants.Columns.Acc_ID} AS [Account_ID],
                    d.Cur_ID AS [Currency_ID],
                    d.Exchange_Rate,
                    d.Foreign_Debit,
                    d.Foreign_Credit,
                    d.Debit,
                    d.Credit,
                    d.Description,
                    a.{SystemConstants.Columns.Acc_Name}
                FROM {SystemConstants.Tables.Journal_Details} d
                INNER JOIN {SystemConstants.Tables.Accounts} a ON RTRIM(d.{SystemConstants.Columns.Acc_ID}) = RTRIM(a.{SystemConstants.Columns.Acc_ID})
                WHERE d.Journal_ID = @JournalId
                ORDER BY d.{SystemConstants.Columns.Acc_ID} ASC, d.Cur_ID ASC";

            return await DatabaseHelper.GetTableAsync(query, new[] { new SqlParameter("@JournalId", journalId) });
        }

        /// <summary>
        /// بناء ملخص تدقيق كامل (Old_Values / New_Values) لسجل الرقابة System_Audit_Log
        /// </summary>
        public static string BuildOpeningBalanceAuditSummary(long journalId, DateTime docDate, string notes, DataTable dtLines)
        {
            var sb = new StringBuilder();
            decimal totalDebit = 0m;
            decimal totalCredit = 0m;
            int count = dtLines?.Rows.Count ?? 0;

            if (dtLines != null)
            {
                foreach (DataRow r in dtLines.Rows)
                {
                    totalDebit += r["Debit"] != DBNull.Value ? Convert.ToDecimal(r["Debit"]) : 0m;
                    totalCredit += r["Credit"] != DBNull.Value ? Convert.ToDecimal(r["Credit"]) : 0m;
                }
            }

            sb.Append($"قيد افتتاحي OPN-{docDate.Year} (رقم: {journalId}) | التاريخ: {docDate:yyyy/MM/dd}");
            sb.Append($" | السطور: {count} | إجمالي المدين: {totalDebit:N2} | إجمالي الدائن: {totalCredit:N2}");
            sb.Append($" | البيان: {(string.IsNullOrWhiteSpace(notes) ? "-" : notes.Trim())}");

            if (dtLines != null && dtLines.Rows.Count > 0)
            {
                sb.Append(" || التفاصيل: ");
                for (int i = 0; i < dtLines.Rows.Count; i++)
                {
                    DataRow r = dtLines.Rows[i];
                    if (i > 0) sb.Append(" ; ");
                    string accId = r["Account_ID"]?.ToString()?.Trim() ?? "";
                    int curId = r["Currency_ID"] != DBNull.Value ? Convert.ToInt32(r["Currency_ID"]) : 1;
                    decimal rate = r["Exchange_Rate"] != DBNull.Value ? Convert.ToDecimal(r["Exchange_Rate"]) : 1m;
                    decimal deb = r["Debit"] != DBNull.Value ? Convert.ToDecimal(r["Debit"]) : 0m;
                    decimal cred = r["Credit"] != DBNull.Value ? Convert.ToDecimal(r["Credit"]) : 0m;
                    decimal fDeb = r["Foreign_Debit"] != DBNull.Value ? Convert.ToDecimal(r["Foreign_Debit"]) : 0m;
                    decimal fCred = r["Foreign_Credit"] != DBNull.Value ? Convert.ToDecimal(r["Foreign_Credit"]) : 0m;

                    sb.Append($"[حساب:{accId}|عملة:{curId}|صرف:{rate:F4}|مدين:{deb:N2}|دائن:{cred:N2}");
                    if (fDeb > 0 || fCred > 0)
                        sb.Append($"|أجنبي م:{fDeb:N2}/د:{fCred:N2}");
                    sb.Append("]");
                }
            }

            return sb.ToString();
        }

        public static async Task<List<CurrencyOptionDto>> GetAllCurrencyOptionsAsync()
        {
            DataTable dt = await GetAllCurrenciesAsync();
            var list = new List<CurrencyOptionDto>();
            if (dt == null || dt.Rows.Count == 0) return list;

            bool hasLocalCur = dt.Columns.Contains("Is_Local_Currency");
            bool hasLocal = dt.Columns.Contains("Is_Local");
            bool hasRate = dt.Columns.Contains("Exchange_Rate");

            foreach (DataRow r in dt.Rows)
            {
                bool isLocal = false;
                if (hasLocalCur && r["Is_Local_Currency"] != DBNull.Value) isLocal = Convert.ToBoolean(r["Is_Local_Currency"]);
                else if (hasLocal && r["Is_Local"] != DBNull.Value) isLocal = Convert.ToBoolean(r["Is_Local"]);

                decimal rate = 1.0000m;
                if (hasRate && r["Exchange_Rate"] != DBNull.Value && Convert.ToDecimal(r["Exchange_Rate"]) > 0m)
                    rate = Convert.ToDecimal(r["Exchange_Rate"]);

                list.Add(new CurrencyOptionDto
                {
                    Cur_ID = r["Cur_ID"] != DBNull.Value ? Convert.ToInt32(r["Cur_ID"]) : 0,
                    Cur_Name = r["Cur_Name"] != DBNull.Value ? r["Cur_Name"].ToString() : string.Empty,
                    Is_Local_Currency = isLocal,
                    Exchange_Rate = rate
                });
            }
            return list;
        }

        public static async Task<List<CurrencyOptionDto>> GetAllowedCurrencyOptionsForAccountAsync(string accId, int? includeHistoricalCurId = null)
        {
            DataTable dt = await GetAllowedCurrenciesForAccountAsync(accId, includeHistoricalCurId);
            var list = new List<CurrencyOptionDto>();
            if (dt == null || dt.Rows.Count == 0) return list;

            foreach (DataRow r in dt.Rows)
            {
                list.Add(new CurrencyOptionDto
                {
                    Cur_ID = r["Cur_ID"] != DBNull.Value ? Convert.ToInt32(r["Cur_ID"]) : 0,
                    Cur_Name = r["Cur_Name"] != DBNull.Value ? r["Cur_Name"].ToString() : string.Empty
                });
            }
            return list;
        }

        public static async Task<OpeningBalanceHeaderDto> GetSingleOpeningBalanceHeaderDtoAsync(DateTime periodStartDate)
        {
            DataTable dt = await GetSingleOpeningBalanceHeaderAsync(periodStartDate);
            if (dt == null || dt.Rows.Count == 0) return null;

            DataRow hRow = dt.Rows[0];
            return new OpeningBalanceHeaderDto
            {
                Journal_ID = hRow["Journal_ID"] != DBNull.Value ? Convert.ToInt64(hRow["Journal_ID"]) : 0L,
                Journal_Date = hRow["Journal_Date"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(hRow["Journal_Date"]) : null,
                Notes = hRow["Notes"] != DBNull.Value ? hRow["Notes"].ToString() : string.Empty
            };
        }

        public static async Task<List<OpeningBalanceLineDto>> GetSingleOpeningBalanceDetailDtosAsync(long journalId)
        {
            DataTable dt = await GetSingleOpeningBalanceDetailsAsync(journalId);
            var list = new List<OpeningBalanceLineDto>();
            if (dt == null || dt.Rows.Count == 0) return list;

            foreach (DataRow r in dt.Rows)
            {
                list.Add(new OpeningBalanceLineDto
                {
                    Account_ID = r["Account_ID"] != DBNull.Value ? r["Account_ID"].ToString().Trim() : string.Empty,
                    Acc_Name = dt.Columns.Contains("Acc_Name") && r["Acc_Name"] != DBNull.Value ? r["Acc_Name"].ToString() : string.Empty,
                    Currency_ID = r["Currency_ID"] != DBNull.Value ? Convert.ToInt32(r["Currency_ID"]) : 1,
                    Exchange_Rate = r["Exchange_Rate"] != DBNull.Value ? Convert.ToDecimal(r["Exchange_Rate"]) : 1.0000m,
                    Foreign_Debit = r["Foreign_Debit"] != DBNull.Value ? Convert.ToDecimal(r["Foreign_Debit"]) : 0m,
                    Foreign_Credit = r["Foreign_Credit"] != DBNull.Value ? Convert.ToDecimal(r["Foreign_Credit"]) : 0m,
                    Debit = r["Debit"] != DBNull.Value ? Convert.ToDecimal(r["Debit"]) : 0m,
                    Credit = r["Credit"] != DBNull.Value ? Convert.ToDecimal(r["Credit"]) : 0m,
                    Description = dt.Columns.Contains("Description") && r["Description"] != DBNull.Value ? r["Description"].ToString() : string.Empty
                });
            }
            return list;
        }

        public static async Task<List<CurrencyOptionDto>> GetActiveCurrencyOptionsAsync()
        {
            DataTable dt = await GetActiveCurrenciesAsync();
            var list = new List<CurrencyOptionDto>();
            if (dt == null || dt.Rows.Count == 0) return list;

            bool hasLocalCur = dt.Columns.Contains("Is_Local_Currency");
            bool hasLocal = dt.Columns.Contains("Is_Local");
            bool hasRate = dt.Columns.Contains("Exchange_Rate");

            foreach (DataRow r in dt.Rows)
            {
                bool isLocal = false;
                if (hasLocalCur && r["Is_Local_Currency"] != DBNull.Value) isLocal = Convert.ToBoolean(r["Is_Local_Currency"]);
                else if (hasLocal && r["Is_Local"] != DBNull.Value) isLocal = Convert.ToBoolean(r["Is_Local"]);

                decimal rate = 1.0000m;
                if (hasRate && r["Exchange_Rate"] != DBNull.Value && Convert.ToDecimal(r["Exchange_Rate"]) > 0m)
                    rate = Convert.ToDecimal(r["Exchange_Rate"]);

                list.Add(new CurrencyOptionDto
                {
                    Cur_ID = r["Cur_ID"] != DBNull.Value ? Convert.ToInt32(r["Cur_ID"]) : 0,
                    Cur_Name = r["Cur_Name"] != DBNull.Value ? r["Cur_Name"].ToString() : string.Empty,
                    Is_Local_Currency = isLocal,
                    Exchange_Rate = rate
                });
            }
            return list;
        }

        public static async Task<List<OpeningBalanceAccountOptionDto>> GetAccountsForOpeningBalanceAdvancedDtosAsync(
            string mainFrom, string mainTo, string subFrom, string subTo, int? currencyFilterId)
        {
            DataTable dt = await GetAccountsForOpeningBalanceAdvancedAsync(mainFrom, mainTo, subFrom, subTo, currencyFilterId);
            var list = new List<OpeningBalanceAccountOptionDto>();
            if (dt == null || dt.Rows.Count == 0) return list;

            foreach (DataRow r in dt.Rows)
            {
                list.Add(new OpeningBalanceAccountOptionDto
                {
                    Acc_ID = r["Acc_ID"] != DBNull.Value ? r["Acc_ID"].ToString().Trim() : string.Empty,
                    Acc_Name = dt.Columns.Contains("Acc_Name") && r["Acc_Name"] != DBNull.Value ? r["Acc_Name"].ToString() : string.Empty,
                    Default_Currency_Id = dt.Columns.Contains("Default_Currency_Id") && r["Default_Currency_Id"] != DBNull.Value
                        ? Convert.ToInt32(r["Default_Currency_Id"]) : 1,
                    Memo = dt.Columns.Contains("Memo") && r["Memo"] != DBNull.Value ? r["Memo"].ToString() : "رصيد افتتاحى مرحل"
                });
            }
            return list;
        }

        public static DataTable BuildOpeningBalanceDataTable(IEnumerable<OpeningBalanceLineDto> lines)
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

            if (lines != null)
            {
                foreach (var l in lines)
                {
                    dtLines.Rows.Add(l.Account_ID, l.Currency_ID, l.Exchange_Rate, l.Foreign_Debit, l.Foreign_Credit, l.Debit, l.Credit, l.Description);
                }
            }
            return dtLines;
        }

        public static string BuildOpeningBalanceAuditSummary(long journalId, DateTime docDate, string notes, IEnumerable<OpeningBalanceLineDto> lines)
        {
            return BuildOpeningBalanceAuditSummary(journalId, docDate, notes, BuildOpeningBalanceDataTable(lines));
        }

        /// <summary>
        /// تنفيذ الحفظ الذري الموحد (Upsert ACID) للأرصدة الافتتاحية مع حجز OPN-YYYY وعزل Doc_Type_ID = 0 في System_Ledger
        /// </summary>
        public static async Task<long> UpsertOpeningBalanceAsync(
            long existingJournalId,
            DateTime docDate,
            string notes,
            int userId,
            DataTable dtLines,
            SqlTransaction trans)
        {
            long targetJournalId = existingJournalId;
            string openingRef = $"OPN-{docDate.Year}";

            // فحص ذري بـ UPDLOCK/HOLDLOCK لمنع تكرار القيد الافتتاحي عند الإدخال المتزامن
            object dbJournalObj = await DatabaseHelper.ExecuteScalarAsync(
                $@"SELECT TOP 1 Journal_ID
                   FROM {SystemConstants.Tables.Journal_Entries} WITH (UPDLOCK, HOLDLOCK)
                   WHERE Entry_Type = 0 AND Reference_No = @RefNo",
                new[] { new SqlParameter("@RefNo", openingRef) },
                trans);

            long dbJournalId = (dbJournalObj != null && dbJournalObj != DBNull.Value) ? Convert.ToInt64(dbJournalObj) : 0;

            if (targetJournalId == 0 && dbJournalId > 0)
            {
                throw new InvalidOperationException("تضارب تزامن: تم إنشاء القيد الافتتاحي لهذا العام المالي من شاشة أخرى أثناء عملك. يرجى التراجع وتحديث الشاشة.");
            }

            if (targetJournalId > 0)
            {
                string updateHeader = $@"
                    UPDATE {SystemConstants.Tables.Journal_Entries}
                    SET Entry_Date = @DocDate,
                        Description = @Notes,
                        Is_Posted = 1
                    WHERE Journal_ID = @JournalId
                      AND Entry_Type = 0";

                int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(updateHeader, new[]
                {
                    new SqlParameter("@DocDate", docDate),
                    new SqlParameter("@Notes", notes),
                    new SqlParameter("@JournalId", targetJournalId)
                }, trans);

                if (rowsAffected == 0)
                    throw new InvalidOperationException("تضارب تزامن: لم يتم العثور على القيد الافتتاحي المطلوب تحديثه. يرجى التراجع وإعادة تحميل الشاشة.");

                await DatabaseHelper.ExecuteNonQueryAsync(
                    $"DELETE FROM {SystemConstants.Tables.Journal_Details} WHERE Journal_ID = @JournalId",
                    new[] { new SqlParameter("@JournalId", targetJournalId) }, trans);

                // حذف آمن ومعزول لسطور القيد الافتتاحي فقط في System_Ledger (دون أي مساس بسندات القبض Doc_Type_ID = 1)
                await DatabaseHelper.ExecuteNonQueryAsync(
                    $@"DELETE FROM {SystemConstants.Tables.System_Ledger}
                       WHERE (Doc_ID = @JournalId AND Doc_Type_ID = 0)
                          OR (Source_Doc_No = @RefNo AND Doc_Type_ID = 0)
                          OR (Doc_ID = @JournalId AND Doc_Type_ID = 1 AND Source_Doc_No IS NULL AND Notes LIKE N'رصيد افتتاحي:%')",
                    new[]
                    {
                        new SqlParameter("@JournalId", targetJournalId),
                        new SqlParameter("@RefNo", openingRef)
                    }, trans);
            }
            else
            {
                string insertHeader = $@"
                    INSERT INTO {SystemConstants.Tables.Journal_Entries}
                    (Entry_Date, Description, Reference_No, Entry_Type, Is_Posted)
                    VALUES 
                    (@DocDate, @Notes, @RefNo, 0, 1);
                    SELECT SCOPE_IDENTITY();";

                object res = await DatabaseHelper.ExecuteScalarAsync(insertHeader, new[]
                {
                    new SqlParameter("@DocDate", docDate),
                    new SqlParameter("@Notes", notes),
                    new SqlParameter("@RefNo", openingRef)
                }, trans);

                targetJournalId = Convert.ToInt64(res);
            }

            foreach (DataRow row in dtLines.Rows)
            {
                string accountId = row["Account_ID"].ToString().Trim();
                int currencyId = Convert.ToInt32(row["Currency_ID"]);
                decimal exchangeRate = Convert.ToDecimal(row["Exchange_Rate"]);
                decimal foreignDebit = Convert.ToDecimal(row["Foreign_Debit"]);
                decimal foreignCredit = Convert.ToDecimal(row["Foreign_Credit"]);
                decimal debit = Convert.ToDecimal(row["Debit"]);
                decimal credit = Convert.ToDecimal(row["Credit"]);
                string memo = row["Description"]?.ToString() ?? string.Empty;

                string insertDetail = $@"
                    INSERT INTO {SystemConstants.Tables.Journal_Details}
                    (Journal_ID, {SystemConstants.Columns.Acc_ID}, Cur_ID, Exchange_Rate, Foreign_Debit, Foreign_Credit, Debit, Credit, Description)
                    VALUES 
                    (@JournalId, @AccountId, @CurrencyId, @Rate, @FDebit, @FCredit, @Debit, @Credit, @Memo);";

                await DatabaseHelper.ExecuteNonQueryAsync(insertDetail, new[]
                {
                    new SqlParameter("@JournalId", targetJournalId),
                    new SqlParameter("@AccountId", accountId),
                    new SqlParameter("@CurrencyId", currencyId),
                    new SqlParameter("@Rate", exchangeRate),
                    new SqlParameter("@FDebit", foreignDebit),
                    new SqlParameter("@FCredit", foreignCredit),
                    new SqlParameter("@Debit", debit),
                    new SqlParameter("@Credit", credit),
                    new SqlParameter("@Memo", memo)
                }, trans);

                // ترحيل معزول بـ Doc_Type_ID = 0 و Source_Doc_No = OPN-YYYY
                string insertLedger = $@"
                    INSERT INTO {SystemConstants.Tables.System_Ledger}
                    ({SystemConstants.Columns.Acc_ID}, Doc_ID, Doc_Type_ID, Debit_Local, Credit_Local, Currency_ID, Amount_Foreign, Exchange_Rate, Post_Date, Notes, Source_Doc_No)
                    VALUES 
                    (@AccountId, @DocId, 0, @Debit, @Credit, @CurrencyId, @AmountForeign, @Rate, @DocDate, @Desc, @SourceDocNo);";

                await DatabaseHelper.ExecuteNonQueryAsync(insertLedger, new[]
                {
                    new SqlParameter("@AccountId", accountId),
                    new SqlParameter("@DocId", targetJournalId),
                    new SqlParameter("@CurrencyId", currencyId),
                    new SqlParameter("@AmountForeign", foreignDebit > 0 ? foreignDebit : foreignCredit),
                    new SqlParameter("@Rate", exchangeRate),
                    new SqlParameter("@DocDate", docDate),
                    new SqlParameter("@Debit", debit),
                    new SqlParameter("@Credit", credit),
                    new SqlParameter("@Desc", "رصيد افتتاحي: " + memo),
                    new SqlParameter("@SourceDocNo", openingRef)
                }, trans);
            }

            return targetJournalId;
        }

        #endregion
    }
}
