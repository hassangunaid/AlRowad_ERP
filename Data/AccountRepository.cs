using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public static class AccountRepository
    {
        public static DataTable GetAccountsTree()
        {
            return DatabaseHelper.GetTable("SELECT Acc_ID, Acc_Name, Parent_ID FROM Accounts ORDER BY Acc_ID");
        }

        public static DataTable GetAccountDetails(string accId)
        {
            string query = $@"
                SELECT a.*, 
                       ISNULL(uc.Full_Name, uc.Username) AS CreatedByName,
                       ISNULL(uu.Full_Name, uu.Username) AS UpdatedByName
                FROM Accounts a
                LEFT JOIN Users uc ON a.{SystemConstants.AuditFields.CreatedBy} = uc.User_ID
                LEFT JOIN Users uu ON a.{SystemConstants.AuditFields.UpdatedBy} = uu.User_ID
                WHERE a.Acc_ID = @Acc_ID";

            return DatabaseHelper.ExecuteQuery(query, new[] { new SqlParameter("@Acc_ID", accId) });
        }

        /// <summary>
        /// الفحص السيادي: التأكد من خلو الحساب من أي ارتباطات مالية أو مرجعية قبل الحذف المنطقي
        /// </summary>
        private static async Task<bool> HasFinancialTransactionsAsync(string accId, SqlTransaction trans)
        {
            string query = @"
                SELECT 
                    (SELECT COUNT(1) FROM Journal_Details WHERE Acc_ID = @AccID) +
                    (SELECT COUNT(1) FROM Invoice_Header WHERE Acc_ID = @AccID) +
                    (SELECT COUNT(1) FROM Receipt_Vouchers WHERE Acc_ID = @AccID) +
                    (SELECT COUNT(1) FROM Payment_Vouchers WHERE Acc_ID = @AccID)";

            object result = await DatabaseHelper.ExecuteScalarAsync(query, new[] { new SqlParameter("@AccID", accId) }, trans);
            return (result != null && Convert.ToInt32(result) > 0);
        }

        /// <summary>
        /// الحذف المنطقي الآمن (Soft Delete)
        /// </summary>
        public static async Task SoftDeleteAccountAsync(string accId, int currentUserId, SqlTransaction trans)
        {
            bool hasTransactions = await HasFinancialTransactionsAsync(accId, trans);
            if (hasTransactions)
            {
                throw new InvalidOperationException("حظر سيادي: يُمنع منعاً باتاً حذف أو إيقاف هذا الحساب لارتباطه بحركات مالية أو قيود محاسبية سابقة.");
            }

            string updateAcc = $@"UPDATE Accounts SET Is_Stopped = 1, {SystemConstants.AuditFields.UpdatedBy} = @UserId, {SystemConstants.AuditFields.UpdatedAt} = GETDATE() WHERE Acc_ID = @AccID";

            await DatabaseHelper.ExecuteNonQueryAsync(updateAcc, new[] {
                new SqlParameter("@AccID", accId),
                new SqlParameter("@UserId", currentUserId)
            }, trans);
        }

        public static DataTable GetDropdownData(string tableName, string idCol, string nameCol)
        {
            return DatabaseHelper.GetTable($"SELECT {idCol}, {nameCol} FROM {tableName} ORDER BY {idCol}");
        }

        public static DataTable GetAccountCurrencies(string accId, string parentId, int level)
        {
            string query = "";
            SqlParameter[] p = null;

            if (level == 4)
            {
                query = @"
                    SELECT C.Cur_ID, C.Cur_Name,
                           ISNULL(C.Is_Active, 0) AS Global_Active,
                           ISNULL(A.Is_Active, 0) AS Is_Active,
                           ISNULL(A.Is_Frozen, 0) AS Is_Frozen,
                           ISNULL(A.Is_Default, 0) AS Is_Default
                    FROM Currencies C
                    LEFT JOIN Account_Allowed_Currencies A ON C.Cur_ID = A.Cur_ID AND A.Acc_ID = @Acc_ID";

                p = new[] { new SqlParameter("@Acc_ID", accId) };
            }
            else if (level == 5)
            {
                query = @"
                    SELECT C.Cur_ID, C.Cur_Name,
                           ISNULL(C.Is_Active, 0) AS Global_Active,
                           ISNULL(A.Is_Active, 0) AS Is_Active,
                           ISNULL(A.Is_Frozen, 0) AS Is_Frozen,
                           ISNULL(A.Is_Default, 0) AS Is_Default
                    FROM Currencies C
                    INNER JOIN Account_Allowed_Currencies P ON C.Cur_ID = P.Cur_ID AND P.Acc_ID = @ParentID AND P.Is_Active = 1
                    LEFT JOIN Account_Allowed_Currencies A ON C.Cur_ID = A.Cur_ID AND A.Acc_ID = @Acc_ID";

                p = new[] { new SqlParameter("@Acc_ID", accId), new SqlParameter("@ParentID", parentId) };
            }

            return DatabaseHelper.ExecuteQuery(query, p);
        }

        public static int CheckParentCurrenciesCount(string parentId)
        {
            string checkParentSql = "SELECT COUNT(*) FROM Account_Allowed_Currencies WHERE Acc_ID = @ParentID AND Is_Active = 1";
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkParentSql, new[] { new SqlParameter("@ParentID", parentId) }) ?? 0);
        }

        public static bool CanDeactivateCurrency(string accId, int curId, int level, out string errorMessage)
        {
            errorMessage = "";
            try
            {
                string sqlTrans = "SELECT COUNT(*) FROM System_Ledger WHERE Acc_ID = @AccID AND Currency_ID = @CurID";
                int transCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sqlTrans, new[] { new SqlParameter("@AccID", accId), new SqlParameter("@CurID", curId) }) ?? 0);

                if (transCount > 0)
                {
                    errorMessage = $"لا يمكن إلغاء تفعيل العملة لوجود ({transCount}) حركة مالية مسجلة عليها في دفتر الأستاذ.";
                    return false;
                }

                if (level == 4)
                {
                    string sqlChildren = @"
                        SELECT COUNT(*) FROM Account_Allowed_Currencies AAC 
                        INNER JOIN Accounts A ON AAC.Acc_ID = A.Acc_ID 
                        WHERE A.Parent_ID = @AccID AND AAC.Cur_ID = @CurID AND AAC.Is_Active = 1";
                    int childrenCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sqlChildren, new[] { new SqlParameter("@AccID", accId), new SqlParameter("@CurID", curId) }) ?? 0);

                    if (childrenCount > 0)
                    {
                        errorMessage = $"مرفوض: يوجد ({childrenCount}) حسابات فرعية تعتمد على هذه العملة. قم بإلغائها من الأبناء أولاً.";
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "خطأ في فحص سياسة إلغاء التفعيل: " + ex.Message;
                return false;
            }
        }

        public static string GetNextAccountID(string parentId)
        {
            try
            {
                string query = string.IsNullOrWhiteSpace(parentId)
                    ? "SELECT MAX(CAST(Acc_ID AS BIGINT)) FROM Accounts WHERE Parent_ID IS NULL OR Parent_ID = ''"
                    : "SELECT MAX(CAST(Acc_ID AS BIGINT)) FROM Accounts WHERE Parent_ID = @Parent_ID";
                SqlParameter[] p = string.IsNullOrWhiteSpace(parentId) ? null : new[] { new SqlParameter("@Parent_ID", parentId) };
                object result = DatabaseHelper.ExecuteScalar(query, p);

                if (result != null && result != DBNull.Value) return (Convert.ToInt64(result) + 1).ToString();
                return string.IsNullOrWhiteSpace(parentId) ? "1" : parentId + "01";
            }
            catch { return string.IsNullOrWhiteSpace(parentId) ? "1" : parentId + "01"; }
        }

        public static int GetAccountLevel(string accountId)
        {
            object result = DatabaseHelper.ExecuteScalar("SELECT Account_Level FROM Accounts WHERE Acc_ID = @Parent_ID", new[] { new SqlParameter("@Parent_ID", accountId) });
            return result != null ? Convert.ToInt32(result) : 0;
        }

        public static async Task DeleteAccountAsync(string accountId)
        {
            try
            {
                await DatabaseHelper.ExecuteTransactionAsync(async (trans) =>
                {
                    string checkSql = "SELECT COUNT(*) FROM Accounts WHERE Acc_ID LIKE @Pattern AND Acc_ID != @ParentID";
                    object scalarResult = await DatabaseHelper.ExecuteScalarAsync(checkSql, new[] {
                        new SqlParameter("@Pattern", accountId + "%"),
                        new SqlParameter("@ParentID", accountId)
                    }, trans);

                    int childrenCount = scalarResult != null ? Convert.ToInt32(scalarResult) : 0;

                    if (childrenCount > 0)
                        throw new InvalidOperationException($"لا يمكن الحذف لوجود ({childrenCount}) حسابات تابعة له.");

                    await DatabaseHelper.ExecuteNonQueryAsync("DELETE FROM Account_Allowed_Currencies WHERE Acc_ID = @ParentID", new[] { new SqlParameter("@ParentID", accountId) }, trans);
                    await DatabaseHelper.ExecuteNonQueryAsync("DELETE FROM Accounts WHERE Acc_ID = @ParentID", new[] { new SqlParameter("@ParentID", accountId) }, trans);
                });
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException("الحساب مرتبط بحركات مالية ولا يمكن حذفه.");
            }
        }

        public static async Task<DataTable> GetAccountsForSearchAsync()
        {
            string query = "SELECT Acc_ID AS [رقم الحساب], Acc_Name AS [اسم الحساب] FROM Accounts WHERE ISNULL(Is_Stopped, 0) = 0";
            return await DatabaseHelper.GetTableAsync(query);
        }

        public static async Task<string> GetValidatedAccountNameAsync(string accId)
        {
            if (string.IsNullOrWhiteSpace(accId)) return string.Empty;

            string query = "SELECT Acc_Name FROM Accounts WHERE Acc_ID = @AccId AND ISNULL(Is_Stopped, 0) = 0";
            SqlParameter[] p = { new SqlParameter("@AccId", accId.Trim()) };

            object result = await DatabaseHelper.ExecuteScalarAsync(query, p);
            return (result != null && result != DBNull.Value) ? result.ToString() : string.Empty;
        }

        public static async Task<DateTime> GetCurrentFinancialPeriodStartDateAsync()
        {
            try
            {
                string query = "SELECT TOP 1 Start_Date FROM Financial_Periods WHERE ISNULL(Is_Closed, 0) = 0 ORDER BY Start_Date DESC";
                object result = await DatabaseHelper.ExecuteScalarAsync(query);

                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToDateTime(result);
                }
            }
            catch (Exception ex)
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "GetFinancialPeriodStart");
            }
            return DateTime.Now;
        }

        public static async Task<DataTable> GetActiveCurrenciesAsync()
        {
            string query = "SELECT * FROM Currencies WHERE ISNULL(Is_Active, 1) = 1 ORDER BY Cur_ID";
            return await DatabaseHelper.GetTableAsync(query);
        }

        public static async Task<DataTable> GetAllowedCurrenciesForAccountAsync(string accId)
        {
            string query = @"
                SELECT C.*, ISNULL(A.Is_Default, 0) AS Is_Default
                FROM Currencies C
                INNER JOIN Account_Allowed_Currencies A ON C.Cur_ID = A.Cur_ID
                WHERE RTRIM(A.Acc_ID) = @AccID 
                  AND ISNULL(A.Is_Active, 0) = 1 
                  AND ISNULL(A.Is_Frozen, 0) = 0
                  AND ISNULL(C.Is_Active, 1) = 1
                ORDER BY ISNULL(A.Is_Default, 0) DESC, C.Cur_ID ASC";

            DataTable dt = await DatabaseHelper.GetTableAsync(query, new[] { new SqlParameter("@AccID", accId.Trim()) });

            if (dt == null || dt.Rows.Count == 0)
            {
                return await GetActiveCurrenciesAsync();
            }
            return dt;
        }

        public static string GetMainAccountsSearchQuery()
        {
            return @"SELECT Acc_ID AS [رقم الحساب الرئيسي], Acc_Name AS [اسم الحساب الرئيسي], Parent_ID AS [الحساب الأب]
                     FROM Accounts A
                     WHERE ISNULL(Is_Stopped, 0) = 0 
                       AND (ISNULL(Acc_Type, 0) = 0 OR EXISTS (SELECT 1 FROM Accounts C WHERE C.Parent_ID = A.Acc_ID))
                     ORDER BY Acc_ID";
        }

        public static string GetSubAccountsSearchQuery(string mainAccFrom = "", string mainAccTo = "")
        {
            string query = @"SELECT Acc_ID AS [رقم الحساب الفرعي], Acc_Name AS [اسم الحساب الفرعي], Parent_ID AS [الحساب الأب]
                             FROM Accounts A
                             WHERE ISNULL(Is_Stopped, 0) = 0 
                               AND (Acc_Type = 1 OR NOT EXISTS (SELECT 1 FROM Accounts C WHERE C.Parent_ID = A.Acc_ID))";

            string cleanFrom = mainAccFrom?.Trim().Replace("'", "") ?? "";
            string cleanTo = mainAccTo?.Trim().Replace("'", "") ?? "";

            if (!string.IsNullOrWhiteSpace(cleanFrom) && !string.IsNullOrWhiteSpace(cleanTo))
            {
                query += $@" AND (
                                LEFT(A.Acc_ID, LEN('{cleanFrom}')) >= '{cleanFrom}' 
                                AND LEFT(A.Acc_ID, LEN('{cleanTo}')) <= '{cleanTo}'
                                AND A.Acc_ID != '{cleanFrom}' 
                                AND A.Acc_ID != '{cleanTo}'
                             )";
            }
            else if (!string.IsNullOrWhiteSpace(cleanFrom))
            {
                query += $" AND (A.Acc_ID LIKE '{cleanFrom}%' AND A.Acc_ID != '{cleanFrom}')";
            }

            query += " ORDER BY A.Acc_ID";
            return query;
        }

        /// <summary>
        /// المحرك الذكي الموحد لإنزال الحسابات مع إمكانية الفلترة بنطاق الحسابات وعملة محددة
        /// </summary>
        public static async Task<DataTable> GetAccountsForOpeningBalanceAdvancedAsync(
            string mainAccFrom, string mainAccTo,
            string subAccFrom, string subAccTo,
            int? currencyFilterId = null)
        {
            try
            {
                string query = @"
                    SELECT 
                        A.Acc_ID, 
                        A.Acc_Name, 
                        AAC.Cur_ID AS Default_Currency_Id,
                        ISNULL(AAC.Is_Default, 0) AS Is_Default,
                        1.0 AS Exchange_Rate, 
                        0.0 AS Foreign_Debit, 
                        0.0 AS Foreign_Credit, 
                        0.0 AS Debit, 
                        0.0 AS Credit, 
                        N'رصيد افتتاحى مرحل' AS Memo
                    FROM Accounts A
                    INNER JOIN Account_Allowed_Currencies AAC ON RTRIM(A.Acc_ID) = RTRIM(AAC.Acc_ID)
                    WHERE ISNULL(A.Is_Stopped, 0) = 0 
                      AND (A.Acc_Type = 1 OR NOT EXISTS (SELECT 1 FROM Accounts C WHERE C.Parent_ID = A.Acc_ID))
                      AND ISNULL(AAC.Is_Active, 0) = 1 
                      AND ISNULL(AAC.Is_Frozen, 0) = 0";

                List<SqlParameter> parameters = new List<SqlParameter>();
                List<string> conditions = new List<string>();

                if (currencyFilterId.HasValue && currencyFilterId.Value > 0)
                {
                    conditions.Add("AAC.Cur_ID = @CurrencyFilterId");
                    parameters.Add(new SqlParameter("@CurrencyFilterId", currencyFilterId.Value));
                }

                if (!string.IsNullOrWhiteSpace(mainAccFrom) && !string.IsNullOrWhiteSpace(mainAccTo))
                {
                    conditions.Add(@"(LEFT(A.Acc_ID, LEN(@MainFrom)) >= @MainFrom 
                                      AND LEFT(A.Acc_ID, LEN(@MainTo)) <= @MainTo 
                                      AND A.Acc_ID != @MainFrom AND A.Acc_ID != @MainTo)");
                    parameters.Add(new SqlParameter("@MainFrom", mainAccFrom.Trim()));
                    parameters.Add(new SqlParameter("@MainTo", mainAccTo.Trim()));
                }
                else if (!string.IsNullOrWhiteSpace(mainAccFrom))
                {
                    conditions.Add("(A.Acc_ID LIKE @MainPattern AND A.Acc_ID != @MainFrom)");
                    parameters.Add(new SqlParameter("@MainPattern", mainAccFrom.Trim() + "%"));
                    parameters.Add(new SqlParameter("@MainFrom", mainAccFrom.Trim()));
                }

                if (!string.IsNullOrWhiteSpace(subAccFrom) && !string.IsNullOrWhiteSpace(subAccTo))
                {
                    conditions.Add("(A.Acc_ID >= @SubFrom AND A.Acc_ID <= @SubTo)");
                    parameters.Add(new SqlParameter("@SubFrom", subAccFrom.Trim()));
                    parameters.Add(new SqlParameter("@SubTo", subAccTo.Trim()));
                }
                else if (!string.IsNullOrWhiteSpace(subAccFrom))
                {
                    conditions.Add("A.Acc_ID >= @SubFrom");
                    parameters.Add(new SqlParameter("@SubFrom", subAccFrom.Trim()));
                }

                if (conditions.Count > 0)
                {
                    query += " AND (" + string.Join(" AND ", conditions) + ")";
                }

                query += " ORDER BY A.Acc_ID, ISNULL(AAC.Is_Default, 0) DESC, AAC.Cur_ID ASC";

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

            string query = @"
                SELECT TOP 1 Journal_ID, Entry_Date AS Journal_Date, Description AS Notes, Is_Posted, Reference_No 
                FROM Journal_Entries 
                WHERE Entry_Type = 0 
                  AND Reference_No = @OpeningRef";

            return await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@OpeningRef", openingRef)
            });
        }

        /// <summary>
        /// جلب ترويسة القيد الافتتاحي الموحد عبر استدعاء تاريخ الفترة المالية تلقائياً (Overload)
        /// </summary>
        public static async Task<DataTable> GetSingleOpeningBalanceHeaderAsync()
        {
            DateTime periodStart = await GetCurrentFinancialPeriodStartDateAsync();
            return await GetSingleOpeningBalanceHeaderAsync(periodStart);
        }

        /// <summary>
        /// جلب تفاصيل القيد الافتتاحي من Journal_Details مرتبطة بـ Journal_Entries
        /// </summary>
        public static async Task<DataTable> GetSingleOpeningBalanceDetailsAsync(long journalId)
        {
            string query = @"
                SELECT 
                    d.Journal_Detail_ID,
                    d.Journal_ID,
                    d.Acc_ID AS [Account_ID],
                    d.Cur_ID AS [Currency_ID],
                    d.Exchange_Rate,
                    d.Foreign_Debit,
                    d.Foreign_Credit,
                    d.Debit,
                    d.Credit,
                    d.Description,
                    a.Acc_Name
                FROM Journal_Details d
                INNER JOIN Accounts a ON RTRIM(d.Acc_ID) = RTRIM(a.Acc_ID)
                WHERE d.Journal_ID = @JournalId
                ORDER BY d.Acc_ID ASC";

            return await DatabaseHelper.GetTableAsync(query, new[] { new SqlParameter("@JournalId", journalId) });
        }

        /// <summary>
        /// تنفيذ الحفظ الذري الموحد (Upsert) للأرصدة الافتتاحية مع حجز المرجع المعزول OPN-YYYY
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

            if (targetJournalId > 0)
            {
                // 1. تحديث ترويسة القيد الافتتاحي المعزول
                string updateHeader = @"
                    UPDATE Journal_Entries 
                    SET Entry_Date = @DocDate,
                        Description = @Notes,
                        Is_Posted = 1
                    WHERE Journal_ID = @JournalId";

                await DatabaseHelper.ExecuteNonQueryAsync(updateHeader, new[]
                {
                    new SqlParameter("@DocDate", docDate),
                    new SqlParameter("@Notes", notes),
                    new SqlParameter("@JournalId", targetJournalId)
                }, trans);

                // 2. التنظيف الجذري للتفاصيل والترحيلات القديمة لمنع التكرار
                await DatabaseHelper.ExecuteNonQueryAsync(
                    "DELETE FROM Journal_Details WHERE Journal_ID = @JournalId",
                    new[] { new SqlParameter("@JournalId", targetJournalId) }, trans);

                await DatabaseHelper.ExecuteNonQueryAsync(
                    "DELETE FROM System_Ledger WHERE Doc_ID = @JournalId AND Doc_Type_ID = 1",
                    new[] { new SqlParameter("@JournalId", targetJournalId) }, trans);
            }
            else
            {
                // 1. إنشاء قيد افتتاحي جديد بمرجع معزول لا يؤثر على ترقيم القيود العامة
                string insertHeader = @"
                    INSERT INTO Journal_Entries 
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

            // 3. إدراج التفاصيل وترحيلها إلى الأستاذ العام System_Ledger
            foreach (DataRow row in dtLines.Rows)
            {
                string accountId = row["Account_ID"].ToString().Trim();
                int currencyId = Convert.ToInt32(row["Currency_ID"]);
                decimal exchangeRate = Convert.ToDecimal(row["Exchange_Rate"]);
                decimal foreignDebit = Convert.ToDecimal(row["Foreign_Debit"]);
                decimal foreignCredit = Convert.ToDecimal(row["Foreign_Credit"]);
                decimal debit = Convert.ToDecimal(row["Debit"]);
                decimal credit = Convert.ToDecimal(row["Credit"]);
                string memo = row["Description"].ToString();

                string insertDetail = @"
                    INSERT INTO Journal_Details 
                    (Journal_ID, Acc_ID, Cur_ID, Exchange_Rate, Foreign_Debit, Foreign_Credit, Debit, Credit, Description)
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

                string insertLedger = @"
                    INSERT INTO System_Ledger 
                    (Acc_ID, Doc_ID, Doc_Type_ID, Debit_Local, Credit_Local, Currency_ID, Amount_Foreign, Exchange_Rate, Post_Date, Notes)
                    VALUES 
                    (@AccountId, @DocId, 1, @Debit, @Credit, @CurrencyId, @ForeignDebit, @Rate, @DocDate, @Desc);";

                await DatabaseHelper.ExecuteNonQueryAsync(insertLedger, new[]
                {
                    new SqlParameter("@AccountId", accountId),
                    new SqlParameter("@DocId", targetJournalId),
                    new SqlParameter("@CurrencyId", currencyId),
                    new SqlParameter("@ForeignDebit", foreignDebit > 0 ? foreignDebit : foreignCredit),
                    new SqlParameter("@Rate", exchangeRate),
                    new SqlParameter("@DocDate", docDate),
                    new SqlParameter("@Debit", debit),
                    new SqlParameter("@Credit", credit),
                    new SqlParameter("@Desc", "رصيد افتتاحي: " + memo)
                }, trans);
            }

            return targetJournalId;
        }
    }
}