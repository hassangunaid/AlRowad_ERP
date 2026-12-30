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
        #region استعلامات شجرة الحسابات وتفاصيلها والتزامن

        public static DataTable GetAccountsTree()
        {
            return DatabaseHelper.GetTable(
                $"SELECT {SystemConstants.Columns.Acc_ID}, {SystemConstants.Columns.Acc_Name}, Parent_ID FROM {SystemConstants.Tables.Accounts} ORDER BY {SystemConstants.Columns.Acc_ID}");
        }

        public static async Task<DataTable> GetAccountsTreeAsync()
        {
            return await DatabaseHelper.GetTableAsync(
                $"SELECT {SystemConstants.Columns.Acc_ID}, {SystemConstants.Columns.Acc_Name}, Parent_ID FROM {SystemConstants.Tables.Accounts} ORDER BY {SystemConstants.Columns.Acc_ID}");
        }

        public static async Task<List<AccountTreeNodeDto>> GetAccountsTreeNodesAsync()
        {
            DataTable dt = await GetAccountsTreeAsync();
            var list = new List<AccountTreeNodeDto>();
            if (dt == null || dt.Rows.Count == 0)
                return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new AccountTreeNodeDto
                {
                    AccId = row[SystemConstants.Columns.Acc_ID] != DBNull.Value ? row[SystemConstants.Columns.Acc_ID].ToString().Trim() : string.Empty,
                    AccName = row[SystemConstants.Columns.Acc_Name] != DBNull.Value ? row[SystemConstants.Columns.Acc_Name].ToString().Trim() : string.Empty,
                    ParentId = row["Parent_ID"] != DBNull.Value ? row["Parent_ID"].ToString().Trim() : string.Empty
                });
            }

            return list;
        }

        public static string GetAccountSearchQuery()
        {
            return $@"
                SELECT {SystemConstants.Columns.Acc_ID} AS [رقم الحساب],
                       {SystemConstants.Columns.Acc_Name} AS [اسم الحساب],
                       ISNULL(Parent_ID, '') AS [الحساب الأب],
                       Account_Level AS [المستوى],
                       CASE WHEN ISNULL(Is_Stopped, 0) = 1 THEN N'موقوف' ELSE N'نشط' END AS [الحالة]
                FROM {SystemConstants.Tables.Accounts}
                ORDER BY {SystemConstants.Columns.Acc_ID}";
        }

        public static DataTable GetAccountDetails(string accId)
        {
            string query = $@"
                SELECT a.*, 
                       ISNULL(uc.Full_Name, uc.Username) AS CreatedByName,
                       ISNULL(uu.Full_Name, uu.Username) AS UpdatedByName
                FROM {SystemConstants.Tables.Accounts} a
                LEFT JOIN Users uc ON a.{SystemConstants.AuditFields.CreatedBy} = uc.User_ID
                LEFT JOIN Users uu ON a.{SystemConstants.AuditFields.UpdatedBy} = uu.User_ID
                WHERE a.{SystemConstants.Columns.Acc_ID} = @Acc_ID";

            return DatabaseHelper.ExecuteQuery(query, new[] { new SqlParameter("@Acc_ID", accId?.Trim() ?? string.Empty) });
        }

        public static async Task<DataTable> GetAccountDetailsAsync(string accId)
        {
            string query = $@"
                SELECT a.*, 
                       ISNULL(uc.Full_Name, uc.Username) AS CreatedByName,
                       ISNULL(uu.Full_Name, uu.Username) AS UpdatedByName
                FROM {SystemConstants.Tables.Accounts} a
                LEFT JOIN Users uc ON a.{SystemConstants.AuditFields.CreatedBy} = uc.User_ID
                LEFT JOIN Users uu ON a.{SystemConstants.AuditFields.UpdatedBy} = uu.User_ID
                WHERE a.{SystemConstants.Columns.Acc_ID} = @Acc_ID";

            return await DatabaseHelper.GetTableAsync(query, new[] { new SqlParameter("@Acc_ID", accId?.Trim() ?? string.Empty) });
        }

        public static async Task<AccountDetailsDto> GetAccountDetailsDtoAsync(string accId)
        {
            DataTable dt = await GetAccountDetailsAsync(accId);
            if (dt == null || dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            return new AccountDetailsDto
            {
                AccId = row["Acc_ID"] != DBNull.Value ? row["Acc_ID"].ToString().Trim() : string.Empty,
                AccName = row["Acc_Name"] != DBNull.Value ? row["Acc_Name"].ToString() : string.Empty,
                AccNameEn = dt.Columns.Contains("Acc_Name_En") && row["Acc_Name_En"] != DBNull.Value ? row["Acc_Name_En"].ToString() : string.Empty,
                ParentId = dt.Columns.Contains("Parent_ID") && row["Parent_ID"] != DBNull.Value ? row["Parent_ID"].ToString().Trim() : string.Empty,
                AccountLevel = dt.Columns.Contains("Account_Level") && row["Account_Level"] != DBNull.Value ? Convert.ToInt32(row["Account_Level"]) : 1,
                AccType = dt.Columns.Contains("Acc_Type") && row["Acc_Type"] != DBNull.Value ? (int?)Convert.ToInt32(row["Acc_Type"]) : null,
                AccNature = dt.Columns.Contains("Acc_Nature") && row["Acc_Nature"] != DBNull.Value ? (int?)Convert.ToInt32(row["Acc_Nature"]) : null,
                ReportType = dt.Columns.Contains("Report_Type") && row["Report_Type"] != DBNull.Value ? (int?)Convert.ToInt32(row["Report_Type"]) : null,
                IsStopped = dt.Columns.Contains("Is_Stopped") && row["Is_Stopped"] != DBNull.Value && Convert.ToBoolean(row["Is_Stopped"]),
                RowVersion = dt.Columns.Contains("RowVersion") && row["RowVersion"] != DBNull.Value ? (byte[])row["RowVersion"] : null,
                CreatedBy = dt.Columns.Contains("Created_By") && row["Created_By"] != DBNull.Value ? (int?)Convert.ToInt32(row["Created_By"]) : null,
                CreatedByName = dt.Columns.Contains("CreatedByName") && row["CreatedByName"] != DBNull.Value ? row["CreatedByName"].ToString() : string.Empty,
                CreatedAt = dt.Columns.Contains("Created_At") && row["Created_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["Created_At"]) : null,
                UpdatedBy = dt.Columns.Contains("Updated_By") && row["Updated_By"] != DBNull.Value ? (int?)Convert.ToInt32(row["Updated_By"]) : null,
                UpdatedByName = dt.Columns.Contains("UpdatedByName") && row["UpdatedByName"] != DBNull.Value ? row["UpdatedByName"].ToString() : string.Empty,
                UpdatedAt = dt.Columns.Contains("Updated_At") && row["Updated_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["Updated_At"]) : null
            };
        }

        public static async Task<(bool Exists, byte[] RowVersion, int AccountLevel, string ParentId)> GetAccountConcurrencyStateAsync(string accId)
        {
            if (string.IsNullOrWhiteSpace(accId))
                return (false, null, 0, string.Empty);

            string sql = $@"
                SELECT RowVersion, Account_Level, ISNULL(Parent_ID, '') AS Parent_ID
                FROM {SystemConstants.Tables.Accounts}
                WHERE {SystemConstants.Columns.Acc_ID} = @AccID";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[] { new SqlParameter("@AccID", accId.Trim()) });
            if (dt == null || dt.Rows.Count == 0)
                return (false, null, 0, string.Empty);

            DataRow r = dt.Rows[0];
            byte[] rv = r["RowVersion"] != DBNull.Value ? (byte[])r["RowVersion"] : null;
            int level = r["Account_Level"] != DBNull.Value ? Convert.ToInt32(r["Account_Level"]) : 1;
            string parentId = r["Parent_ID"]?.ToString()?.Trim() ?? string.Empty;

            return (true, rv, level, parentId);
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

        public static string BuildAccountAuditSummary(AccountSaveModel model)
        {
            if (model == null) return string.Empty;

            var sb = new StringBuilder();
            sb.Append($"رقم الحساب: {model.AccId} | الاسم: {model.AccName}");
            if (!string.IsNullOrWhiteSpace(model.AccNameEn))
                sb.Append($" | الإنجليزي: {model.AccNameEn}");
            sb.Append($" | الأب: {(string.IsNullOrWhiteSpace(model.ParentId) ? "-" : model.ParentId)}");
            sb.Append($" | المستوى: {model.AccountLevel} | النوع: {model.AccType} | الطبيعة: {model.AccNature} | التقرير: {model.ReportType}");
            sb.Append($" | موقوف: {(model.IsStopped ? "نعم" : "لا")}");

            if (model.Currencies != null && model.Currencies.Count > 0)
            {
                sb.Append(" || العملات: ");
                bool first = true;
                foreach (var c in model.Currencies)
                {
                    if (!c.IsActive && !c.IsFrozen) continue;
                    if (!first) sb.Append(" ; ");
                    first = false;
                    sb.Append($"[{c.CurId}-{c.CurName}: نشط={(c.IsActive ? "نعم" : "لا")}|افتراضي={(c.IsDefault ? "نعم" : "لا")}|مجمد={(c.IsFrozen ? "نعم" : "لا")}]");
                }
            }

            return sb.ToString();
        }

        #endregion

        #region الفحص السيادي للارتباطات والحذف الآمن (ACID)

        /// <summary>
        /// فحص كافة الجداول الفعلية المرتبطة بالحساب قبل السماح بحذفه
        /// </summary>
        public static async Task<(bool CanDelete, string BlockingReason)> CheckAccountDeleteDependenciesAsync(string accId, SqlTransaction trans = null)
        {
            if (string.IsNullOrWhiteSpace(accId))
                return (false, "رقم الحساب غير محدد.");

            string cleanId = accId.Trim();
            SqlParameter MakeParam() => new SqlParameter("@AccID", cleanId);

            // 1. فحص الحسابات الفرعية (الأبناء)
            object childrenObj = await DatabaseHelper.ExecuteScalarAsync(
                $"SELECT COUNT(1) FROM {SystemConstants.Tables.Accounts} WHERE RTRIM(Parent_ID) = @AccID",
                new[] { MakeParam() }, trans);
            int childrenCount = childrenObj != null && childrenObj != DBNull.Value ? Convert.ToInt32(childrenObj) : 0;
            if (childrenCount > 0)
                return (false, $"لا يمكن الحذف: يوجد ({childrenCount}) حسابات فرعية تابعة لهذا الحساب. يرجى حذفها أو نقلها أولاً.");

            // 2. فحص القيود المحاسبية ودفتر الأستاذ
            object ledgerObj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT
                    (SELECT COUNT(1) FROM {SystemConstants.Tables.Journal_Details} WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID) +
                    (SELECT COUNT(1) FROM {SystemConstants.Tables.System_Ledger} WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID)",
                new[] { MakeParam() }, trans);
            if (ledgerObj != null && ledgerObj != DBNull.Value && Convert.ToInt32(ledgerObj) > 0)
                return (false, "منع أمني: لا يمكن حذف هذا الحساب لارتباطه بقيود وحركات مالية مسجلة في دفتر الأستاذ.\nيمكنك تفعيل خيار «إيقاف» لمنع استخدامه مستقبلاً.");

            // 3. فحص سندات القبض والصرف والقيود اليدوية (مسودات أو مرحّلة)
            object vouchersObj = await DatabaseHelper.ExecuteScalarAsync(@"
                SELECT
                    (SELECT COUNT(1) FROM Cash_Vouchers WHERE RTRIM(Box_Acc_ID) = @AccID) +
                    (SELECT COUNT(1) FROM Cash_Voucher_Details WHERE RTRIM(Acc_ID) = @AccID) +
                    (SELECT COUNT(1) FROM Manual_Journal_Voucher_Details WHERE RTRIM(Acc_ID) = @AccID)",
                new[] { MakeParam() }, trans);
            if (vouchersObj != null && vouchersObj != DBNull.Value && Convert.ToInt32(vouchersObj) > 0)
                return (false, "منع أمني: لا يمكن حذف هذا الحساب لارتباطه بسندات قبض/صرف أو قيود يدوية مسجلة.\nيمكنك تفعيل خيار «إيقاف» بدلاً من الحذف.");

            // 4. فحص ارتباط الحساب بالعملاء والموردين وإعدادات الوكالة
            object entitiesObj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT
                    (SELECT COUNT(1) FROM Customers WHERE RTRIM(Acc_ID) = @AccID) +
                    (SELECT COUNT(1) FROM {SystemConstants.Tables.Suppliers} WHERE RTRIM(Acc_ID) = @AccID) +
                    (SELECT COUNT(1) FROM {SystemConstants.Tables.Agency_Settings}
                     WHERE RTRIM(ISNULL(Commission_Income_Account_ID, '')) = @AccID
                        OR RTRIM(ISNULL(Handling_Payable_Account_ID, '')) = @AccID
                        OR RTRIM(ISNULL(Acc_Farmer_Commission, '')) = @AccID
                        OR RTRIM(ISNULL(Acc_Buyer_Fee, '')) = @AccID
                        OR RTRIM(ISNULL(Acc_Additional_Discount, '')) = @AccID
                        OR RTRIM(ISNULL({SystemConstants.Columns.Auction_Clearing_Acc_ID}, '')) = @AccID)",
                new[] { MakeParam() }, trans);
            if (entitiesObj != null && entitiesObj != DBNull.Value && Convert.ToInt32(entitiesObj) > 0)
                return (false, "منع أمني: هذا الحساب مربوط ببطاقة عميل أو مورد أو إعدادات الوكالة ولا يمكن حذفه.\nيمكنك فك الارتباط أولاً أو تفعيل خيار «إيقاف».");

            return (true, string.Empty);
        }

        private static async Task<bool> HasFinancialTransactionsAsync(string accId, SqlTransaction trans)
        {
            var check = await CheckAccountDeleteDependenciesAsync(accId, trans);
            return !check.CanDelete;
        }

        /// <summary>
        /// الحذف المنطقي الآمن (Soft Delete)
        /// </summary>
        public static async Task SoftDeleteAccountAsync(string accId, int currentUserId, SqlTransaction trans)
        {
            var check = await CheckAccountDeleteDependenciesAsync(accId, trans);
            if (!check.CanDelete)
            {
                throw new InvalidOperationException(check.BlockingReason);
            }

            string updateAcc = $@"UPDATE {SystemConstants.Tables.Accounts}
                                  SET Is_Stopped = 1, {SystemConstants.AuditFields.UpdatedBy} = @UserId, {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                                  WHERE {SystemConstants.Columns.Acc_ID} = @AccID";

            await DatabaseHelper.ExecuteNonQueryAsync(updateAcc, new[] {
                new SqlParameter("@AccID", accId.Trim()),
                new SqlParameter("@UserId", currentUserId)
            }, trans);
        }

        /// <summary>
        /// الحذف الفعلي الآمن داخل معاملة SqlTransaction المركزية (مع إعادة الفحص الذري لمنع أي سباق)
        /// </summary>
        public static async Task DeleteAccountInTransactionAsync(string accountId, SqlTransaction trans)
        {
            string cleanId = accountId?.Trim() ?? string.Empty;

            var check = await CheckAccountDeleteDependenciesAsync(cleanId, trans);
            if (!check.CanDelete)
                throw new InvalidOperationException(check.BlockingReason);

            try
            {
                await DatabaseHelper.ExecuteNonQueryAsync(
                    $"DELETE FROM {SystemConstants.Tables.Account_Allowed_Currencies} WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID",
                    new[] { new SqlParameter("@AccID", cleanId) }, trans);

                int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(
                    $"DELETE FROM {SystemConstants.Tables.Accounts} WHERE {SystemConstants.Columns.Acc_ID} = @AccID",
                    new[] { new SqlParameter("@AccID", cleanId) }, trans);

                if (rowsAffected == 0)
                    throw new InvalidOperationException("هذا الحساب تم حذفه مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException("منع أمني: الحساب مرتبط ببيانات أو حركات مالية في النظام ولا يمكن حذفه. يمكنك إيقافه فقط.");
            }
        }

        public static async Task DeleteAccountAsync(string accountId)
        {
            await DatabaseHelper.ExecuteTransactionAsync(async (trans) =>
            {
                await DeleteAccountInTransactionAsync(accountId, trans);
            });
        }

        #endregion

        #region القوائم المنسدلة والعملات والحفظ الذري للحسابات

        public static DataTable GetDropdownData(string tableName, string idCol, string nameCol)
        {
            string safeTable = DatabaseHelper.QuoteIdentifier(tableName);
            string safeId = DatabaseHelper.QuoteIdentifier(idCol);
            string safeName = DatabaseHelper.QuoteIdentifier(nameCol);
            return DatabaseHelper.GetTable($"SELECT {safeId}, {safeName} FROM {safeTable} ORDER BY {safeId}");
        }

        public static async Task<DataTable> GetDropdownDataAsync(string tableName, string idCol, string nameCol)
        {
            string safeTable = DatabaseHelper.QuoteIdentifier(tableName);
            string safeId = DatabaseHelper.QuoteIdentifier(idCol);
            string safeName = DatabaseHelper.QuoteIdentifier(nameCol);
            return await DatabaseHelper.GetTableAsync($"SELECT {safeId}, {safeName} FROM {safeTable} ORDER BY {safeId}");
        }

        public static async Task<List<IntNameLookupDto>> GetDropdownLookupsAsync(string tableName, string idCol, string nameCol)
        {
            DataTable dt = await GetDropdownDataAsync(tableName, idCol, nameCol);
            var list = new List<IntNameLookupDto>();
            if (dt == null || dt.Rows.Count == 0)
                return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new IntNameLookupDto
                {
                    Id = row[idCol] != DBNull.Value ? Convert.ToInt32(row[idCol]) : 0,
                    Name = row[nameCol] != DBNull.Value ? row[nameCol].ToString() : string.Empty
                });
            }

            return list;
        }

        private static string BuildAccountCurrenciesQuery(int level)
        {
            if (level == 4)
            {
                return $@"
                    SELECT C.Cur_ID, C.Cur_Name,
                           ISNULL(C.Is_Active, 0) AS Global_Active,
                           ISNULL(A.Is_Active, 0) AS Is_Active,
                           ISNULL(A.Is_Frozen, 0) AS Is_Frozen,
                           ISNULL(A.Is_Default, 0) AS Is_Default
                    FROM {SystemConstants.Tables.Currencies} C
                    LEFT JOIN {SystemConstants.Tables.Account_Allowed_Currencies} A
                        ON C.Cur_ID = A.Cur_ID AND RTRIM(A.{SystemConstants.Columns.Acc_ID}) = @Acc_ID
                    WHERE ISNULL(C.{SystemConstants.Columns.Is_Deleted}, 0) = 0 OR A.Cur_ID IS NOT NULL
                    ORDER BY C.Cur_ID";
            }

            if (level == 5)
            {
                return $@"
                    SELECT C.Cur_ID, C.Cur_Name,
                           ISNULL(C.Is_Active, 0) AS Global_Active,
                           ISNULL(A.Is_Active, 0) AS Is_Active,
                           ISNULL(A.Is_Frozen, 0) AS Is_Frozen,
                           ISNULL(A.Is_Default, 0) AS Is_Default
                    FROM {SystemConstants.Tables.Currencies} C
                    INNER JOIN {SystemConstants.Tables.Account_Allowed_Currencies} P
                        ON C.Cur_ID = P.Cur_ID AND RTRIM(P.{SystemConstants.Columns.Acc_ID}) = @ParentID AND ISNULL(P.Is_Active, 0) = 1
                    LEFT JOIN {SystemConstants.Tables.Account_Allowed_Currencies} A
                        ON C.Cur_ID = A.Cur_ID AND RTRIM(A.{SystemConstants.Columns.Acc_ID}) = @Acc_ID
                    WHERE ISNULL(C.{SystemConstants.Columns.Is_Deleted}, 0) = 0 OR A.Cur_ID IS NOT NULL
                    ORDER BY C.Cur_ID";
            }

            return string.Empty;
        }

        public static DataTable GetAccountCurrencies(string accId, string parentId, int level)
        {
            string query = BuildAccountCurrenciesQuery(level);
            if (string.IsNullOrWhiteSpace(query)) return new DataTable();

            SqlParameter[] p = (level == 4)
                ? new[] { new SqlParameter("@Acc_ID", accId?.Trim() ?? "0") }
                : new[] { new SqlParameter("@Acc_ID", accId?.Trim() ?? "0"), new SqlParameter("@ParentID", parentId?.Trim() ?? "0") };

            return DatabaseHelper.ExecuteQuery(query, p);
        }

        public static async Task<DataTable> GetAccountCurrenciesAsync(string accId, string parentId, int level)
        {
            string query = BuildAccountCurrenciesQuery(level);
            if (string.IsNullOrWhiteSpace(query)) return new DataTable();

            SqlParameter[] p = (level == 4)
                ? new[] { new SqlParameter("@Acc_ID", accId?.Trim() ?? "0") }
                : new[] { new SqlParameter("@Acc_ID", accId?.Trim() ?? "0"), new SqlParameter("@ParentID", parentId?.Trim() ?? "0") };

            return await DatabaseHelper.GetTableAsync(query, p);
        }

        public static async Task<List<AccountCurrencyOptionDto>> GetAccountCurrencyOptionsAsync(string accId, string parentId, int level)
        {
            DataTable dt = await GetAccountCurrenciesAsync(accId, parentId, level);
            var list = new List<AccountCurrencyOptionDto>();
            if (dt == null || dt.Rows.Count == 0)
                return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new AccountCurrencyOptionDto
                {
                    CurId = row["Cur_ID"] != DBNull.Value ? Convert.ToInt32(row["Cur_ID"]) : 0,
                    CurName = row["Cur_Name"] != DBNull.Value ? row["Cur_Name"].ToString() : string.Empty,
                    GlobalActive = dt.Columns.Contains("Global_Active") && row["Global_Active"] != DBNull.Value && Convert.ToBoolean(row["Global_Active"]),
                    IsActive = row["Is_Active"] != DBNull.Value && Convert.ToBoolean(row["Is_Active"]),
                    IsFrozen = row["Is_Frozen"] != DBNull.Value && Convert.ToBoolean(row["Is_Frozen"]),
                    IsDefault = row["Is_Default"] != DBNull.Value && Convert.ToBoolean(row["Is_Default"])
                });
            }

            return list;
        }

        public static int CheckParentCurrenciesCount(string parentId)
        {
            string checkParentSql = $"SELECT COUNT(1) FROM {SystemConstants.Tables.Account_Allowed_Currencies} WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @ParentID AND ISNULL(Is_Active, 0) = 1";
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkParentSql, new[] { new SqlParameter("@ParentID", parentId?.Trim() ?? string.Empty) }) ?? 0);
        }

        public static async Task<int> CheckParentCurrenciesCountAsync(string parentId)
        {
            string checkParentSql = $"SELECT COUNT(1) FROM {SystemConstants.Tables.Account_Allowed_Currencies} WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @ParentID AND ISNULL(Is_Active, 0) = 1";
            object res = await DatabaseHelper.ExecuteScalarAsync(checkParentSql, new[] { new SqlParameter("@ParentID", parentId?.Trim() ?? string.Empty) });
            return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 0;
        }

        /// <summary>
        /// فحص سياسة إلغاء تفعيل عملة على حساب (يشمل القيود المرحلة والمسودات والسندات والحسابات الفرعية)
        /// </summary>
        public static async Task<(bool CanDeactivate, string ErrorMessage)> CanDeactivateCurrencyAsync(
            string accId, int curId, int level, SqlTransaction trans = null)
        {
            try
            {
                string cleanAccId = accId?.Trim() ?? string.Empty;

                string sqlTrans = $@"
                    SELECT
                        (SELECT COUNT(1) FROM {SystemConstants.Tables.System_Ledger} WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID AND ISNULL(Currency_ID, 1) = @CurID) +
                        (SELECT COUNT(1) FROM {SystemConstants.Tables.Journal_Details} WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID AND ISNULL(Cur_ID, 1) = @CurID) +
                        (SELECT COUNT(1) FROM Cash_Vouchers WHERE RTRIM(Box_Acc_ID) = @AccID AND ISNULL(Cur_ID, 1) = @CurID) +
                        (SELECT COUNT(1) FROM Cash_Voucher_Details WHERE RTRIM(Acc_ID) = @AccID AND ISNULL(Currency_ID, 1) = @CurID) +
                        (SELECT COUNT(1) FROM Manual_Journal_Voucher_Details WHERE RTRIM(Acc_ID) = @AccID AND ISNULL(Cur_ID, 1) = @CurID)";

                object transObj = await DatabaseHelper.ExecuteScalarAsync(sqlTrans, new[]
                {
                    new SqlParameter("@AccID", cleanAccId),
                    new SqlParameter("@CurID", curId)
                }, trans);

                int transCount = transObj != null && transObj != DBNull.Value ? Convert.ToInt32(transObj) : 0;
                if (transCount > 0)
                {
                    return (false, "لا يمكن إلغاء تفعيل العملة لوجود حركات أو سندات أو قيود مسجلة عليها لهذا الحساب.\nيمكنك استخدام خيار «توقيف/تجميد» لمنع الحركات الجديدة فقط.");
                }

                if (level == 4)
                {
                    string sqlChildren = $@"
                        SELECT COUNT(1)
                        FROM {SystemConstants.Tables.Account_Allowed_Currencies} AAC
                        INNER JOIN {SystemConstants.Tables.Accounts} A ON RTRIM(AAC.{SystemConstants.Columns.Acc_ID}) = RTRIM(A.{SystemConstants.Columns.Acc_ID})
                        WHERE RTRIM(A.Parent_ID) = @AccID AND AAC.Cur_ID = @CurID AND ISNULL(AAC.Is_Active, 0) = 1";

                    object childObj = await DatabaseHelper.ExecuteScalarAsync(sqlChildren, new[]
                    {
                        new SqlParameter("@AccID", cleanAccId),
                        new SqlParameter("@CurID", curId)
                    }, trans);

                    int childrenCount = childObj != null && childObj != DBNull.Value ? Convert.ToInt32(childObj) : 0;
                    if (childrenCount > 0)
                    {
                        return (false, $"مرفوض: يوجد ({childrenCount}) حسابات فرعية تعتمد على هذه العملة. قم بإلغائها من الأبناء أولاً.");
                    }
                }

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, "خطأ في فحص سياسة إلغاء التفعيل: " + ex.Message);
            }
        }

        public static bool CanDeactivateCurrency(string accId, int curId, int level, out string errorMessage)
        {
            var res = CanDeactivateCurrencyAsync(accId, curId, level).GetAwaiter().GetResult();
            errorMessage = res.ErrorMessage;
            return res.CanDeactivate;
        }

        public static string GetNextAccountID(string parentId)
        {
            try
            {
                string cleanParent = parentId?.Trim() ?? string.Empty;
                string query = string.IsNullOrWhiteSpace(cleanParent)
                    ? $"SELECT MAX(TRY_CAST({SystemConstants.Columns.Acc_ID} AS BIGINT)) FROM {SystemConstants.Tables.Accounts} WHERE Parent_ID IS NULL OR Parent_ID = ''"
                    : $"SELECT MAX(TRY_CAST({SystemConstants.Columns.Acc_ID} AS BIGINT)) FROM {SystemConstants.Tables.Accounts} WHERE RTRIM(Parent_ID) = @Parent_ID";

                SqlParameter[] p = string.IsNullOrWhiteSpace(cleanParent) ? null : new[] { new SqlParameter("@Parent_ID", cleanParent) };
                object result = DatabaseHelper.ExecuteScalar(query, p);

                if (result != null && result != DBNull.Value) return (Convert.ToInt64(result) + 1).ToString();
                return string.IsNullOrWhiteSpace(cleanParent) ? "1" : cleanParent + "01";
            }
            catch { return string.IsNullOrWhiteSpace(parentId) ? "1" : parentId.Trim() + "01"; }
        }

        public static async Task<string> GetNextAccountIDAsync(string parentId, SqlTransaction trans = null)
        {
            try
            {
                string cleanParent = parentId?.Trim() ?? string.Empty;
                string lockHint = trans != null ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;

                string query = string.IsNullOrWhiteSpace(cleanParent)
                    ? $"SELECT MAX(TRY_CAST({SystemConstants.Columns.Acc_ID} AS BIGINT)) FROM {SystemConstants.Tables.Accounts}{lockHint} WHERE Parent_ID IS NULL OR Parent_ID = ''"
                    : $"SELECT MAX(TRY_CAST({SystemConstants.Columns.Acc_ID} AS BIGINT)) FROM {SystemConstants.Tables.Accounts}{lockHint} WHERE RTRIM(Parent_ID) = @Parent_ID";

                SqlParameter[] p = string.IsNullOrWhiteSpace(cleanParent) ? null : new[] { new SqlParameter("@Parent_ID", cleanParent) };
                object result = await DatabaseHelper.ExecuteScalarAsync(query, p, trans);

                if (result != null && result != DBNull.Value) return (Convert.ToInt64(result) + 1).ToString();
                return string.IsNullOrWhiteSpace(cleanParent) ? "1" : cleanParent + "01";
            }
            catch { return string.IsNullOrWhiteSpace(parentId) ? "1" : parentId.Trim() + "01"; }
        }

        public static int GetAccountLevel(string accountId)
        {
            object result = DatabaseHelper.ExecuteScalar(
                $"SELECT Account_Level FROM {SystemConstants.Tables.Accounts} WHERE {SystemConstants.Columns.Acc_ID} = @Parent_ID",
                new[] { new SqlParameter("@Parent_ID", accountId?.Trim() ?? string.Empty) });
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        public static async Task<int> GetAccountLevelAsync(string accountId)
        {
            if (string.IsNullOrWhiteSpace(accountId)) return 0;

            object result = await DatabaseHelper.ExecuteScalarAsync(
                $"SELECT Account_Level FROM {SystemConstants.Tables.Accounts} WHERE {SystemConstants.Columns.Acc_ID} = @Parent_ID",
                new[] { new SqlParameter("@Parent_ID", accountId.Trim()) });
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }

        /// <summary>
        /// الحفظ الذري الكامل للحساب وعملاته المسموحة داخل SqlTransaction واحدة (ACID + RowVersion + UPDLOCK)
        /// </summary>
        public static async Task<string> SaveAccountAsync(
            AccountSaveModel model,
            FormMode mode,
            bool allowAutoNextIdOnCollision,
            SqlTransaction trans)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            string cleanAccId = model.AccId?.Trim() ?? string.Empty;
            string cleanParentId = model.ParentId?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cleanAccId))
                throw new InvalidOperationException("يرجى إدخال رقم الحساب.");
            if (string.IsNullOrWhiteSpace(model.AccName))
                throw new InvalidOperationException("يرجى إدخال اسم الحساب.");

            if (!string.IsNullOrWhiteSpace(cleanParentId))
            {
                if (string.Equals(cleanAccId, cleanParentId, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("لا يمكن أن يكون الحساب أباً لنفسه.");

                object parentLevelObj = await DatabaseHelper.ExecuteScalarAsync(
                    $"SELECT Account_Level FROM {SystemConstants.Tables.Accounts} WHERE {SystemConstants.Columns.Acc_ID} = @ParentID",
                    new[] { new SqlParameter("@ParentID", cleanParentId) }, trans);

                if (parentLevelObj == null || parentLevelObj == DBNull.Value)
                    throw new InvalidOperationException($"الحساب الأب [{cleanParentId}] غير موجود في الدليل المحاسبي.");

                int expectedLevel = Convert.ToInt32(parentLevelObj) + 1;
                if (expectedLevel > 5)
                    throw new InvalidOperationException("لا يمكن إضافة حسابات بعد المستوى الخامس وفق هيكل الدليل المحاسبي.");

                model.AccountLevel = expectedLevel;
            }

            if (mode == FormMode.New)
            {
                // حماية ذرية ضد تكرار رقم الحساب عند الإضافة المتزامنة
                object dupObj = await DatabaseHelper.ExecuteScalarAsync(
                    $"SELECT COUNT(1) FROM {SystemConstants.Tables.Accounts} WITH (UPDLOCK, HOLDLOCK) WHERE {SystemConstants.Columns.Acc_ID} = @AccID",
                    new[] { new SqlParameter("@AccID", cleanAccId) }, trans);

                bool alreadyExists = dupObj != null && dupObj != DBNull.Value && Convert.ToInt32(dupObj) > 0;
                if (alreadyExists)
                {
                    if (allowAutoNextIdOnCollision)
                    {
                        cleanAccId = await GetNextAccountIDAsync(cleanParentId, trans);
                        model.AccId = cleanAccId;
                    }
                    else
                    {
                        throw new InvalidOperationException($"رقم الحساب [{cleanAccId}] مسجل مسبقاً في الدليل المحاسبي. يرجى اختيار رقم آخر.");
                    }
                }

                string sqlInsert = $@"
                    INSERT INTO {SystemConstants.Tables.Accounts}
                    ({SystemConstants.Columns.Acc_ID}, {SystemConstants.Columns.Acc_Name}, Acc_Name_En, Parent_ID, Account_Level,
                     Acc_Type, Acc_Nature, Report_Type, Is_Stopped, {SystemConstants.AuditFields.CreatedBy}, {SystemConstants.AuditFields.CreatedAt})
                    VALUES
                    (@Acc_ID, @Acc_Name, @Acc_Name_En, @Parent_ID, @Account_Level,
                     @Acc_Type, @Acc_Nature, @Report_Type, @Is_Stopped, @UserId, GETDATE())";

                await DatabaseHelper.ExecuteNonQueryAsync(sqlInsert, new[]
                {
                    new SqlParameter("@Acc_ID", cleanAccId),
                    new SqlParameter("@Acc_Name", model.AccName.Trim()),
                    new SqlParameter("@Acc_Name_En", string.IsNullOrWhiteSpace(model.AccNameEn) ? (object)DBNull.Value : model.AccNameEn.Trim()),
                    new SqlParameter("@Parent_ID", string.IsNullOrWhiteSpace(cleanParentId) ? (object)DBNull.Value : cleanParentId),
                    new SqlParameter("@Account_Level", model.AccountLevel),
                    new SqlParameter("@Acc_Type", model.AccType),
                    new SqlParameter("@Acc_Nature", model.AccNature),
                    new SqlParameter("@Report_Type", model.ReportType),
                    new SqlParameter("@Is_Stopped", model.IsStopped),
                    new SqlParameter("@UserId", model.UserId > 0 ? (object)model.UserId : DBNull.Value)
                }, trans);
            }
            else if (mode == FormMode.Edit)
            {
                // في وضع التعديل لا يُسمح بتغيير Parent_ID أو Account_Level لحماية سلامة الشجرة
                string sqlUpdate = $@"
                    UPDATE {SystemConstants.Tables.Accounts}
                    SET {SystemConstants.Columns.Acc_Name} = @Acc_Name,
                        Acc_Name_En = @Acc_Name_En,
                        Acc_Type = @Acc_Type,
                        Acc_Nature = @Acc_Nature,
                        Report_Type = @Report_Type,
                        Is_Stopped = @Is_Stopped,
                        {SystemConstants.AuditFields.UpdatedBy} = @UserId,
                        {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                    WHERE {SystemConstants.Columns.Acc_ID} = @Acc_ID
                      AND RowVersion = @OldRowVersion";

                int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(sqlUpdate, new[]
                {
                    new SqlParameter("@Acc_ID", cleanAccId),
                    new SqlParameter("@Acc_Name", model.AccName.Trim()),
                    new SqlParameter("@Acc_Name_En", string.IsNullOrWhiteSpace(model.AccNameEn) ? (object)DBNull.Value : model.AccNameEn.Trim()),
                    new SqlParameter("@Acc_Type", model.AccType),
                    new SqlParameter("@Acc_Nature", model.AccNature),
                    new SqlParameter("@Report_Type", model.ReportType),
                    new SqlParameter("@Is_Stopped", model.IsStopped),
                    new SqlParameter("@UserId", model.UserId > 0 ? (object)model.UserId : DBNull.Value),
                    new SqlParameter("@OldRowVersion", SqlDbType.Timestamp) { Value = model.RowVersion ?? (object)DBNull.Value }
                }, trans);

                if (rowsAffected == 0)
                {
                    object existsObj = await DatabaseHelper.ExecuteScalarAsync(
                        $"SELECT COUNT(1) FROM {SystemConstants.Tables.Accounts} WHERE {SystemConstants.Columns.Acc_ID} = @AccID",
                        new[] { new SqlParameter("@AccID", cleanAccId) }, trans);

                    bool stillExists = existsObj != null && existsObj != DBNull.Value && Convert.ToInt32(existsObj) > 0;
                    if (!stillExists)
                        throw new InvalidOperationException("تضارب بيانات: تم حذف هذا الحساب من شاشة أخرى أو من قِبل مستخدم آخر. يرجى التراجع وتحديث الشجرة.");

                    throw new InvalidOperationException("تضارب بيانات: تم تعديل بيانات هذا الحساب من قِبل مستخدم آخر أثناء استعراضك له. يرجى التراجع وتحديث الشجرة والمحاولة مجدداً.");
                }
            }

            // حفظ العملات المسموحة للمستويين الرابع والخامس
            if (model.AccountLevel == 4 || model.AccountLevel == 5)
            {
                // في وضع التعديل: التحقق ذرياً من أن أي عملة أُلغي تفعيلها غير مستخدمة في حركات أو أبناء
                if (mode == FormMode.Edit)
                {
                    DataTable dtExistingCur = await DatabaseHelper.GetTableAsync(
                        $"SELECT Cur_ID FROM {SystemConstants.Tables.Account_Allowed_Currencies} WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID AND ISNULL(Is_Active, 0) = 1",
                        new[] { new SqlParameter("@AccID", cleanAccId) }, trans);

                    var keptActiveCurIds = new HashSet<int>();
                    foreach (var c in model.Currencies)
                    {
                        if (c.IsActive) keptActiveCurIds.Add(c.CurId);
                    }

                    if (dtExistingCur != null)
                    {
                        foreach (DataRow r in dtExistingCur.Rows)
                        {
                            int oldCurId = Convert.ToInt32(r["Cur_ID"]);
                            if (!keptActiveCurIds.Contains(oldCurId))
                            {
                                var canDeactivate = await CanDeactivateCurrencyAsync(cleanAccId, oldCurId, model.AccountLevel, trans);
                                if (!canDeactivate.CanDeactivate)
                                    throw new InvalidOperationException(canDeactivate.ErrorMessage);
                            }
                        }
                    }
                }

                await DatabaseHelper.ExecuteNonQueryAsync(
                    $"DELETE FROM {SystemConstants.Tables.Account_Allowed_Currencies} WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID",
                    new[] { new SqlParameter("@AccID", cleanAccId) }, trans);

                string insertCur = $@"
                    INSERT INTO {SystemConstants.Tables.Account_Allowed_Currencies}
                    ({SystemConstants.Columns.Acc_ID}, Cur_ID, Is_Active, Is_Frozen, Is_Default)
                    VALUES (@AccID, @CurrID, @IsActive, @IsFrozen, @IsDefault)";

                foreach (var c in model.Currencies)
                {
                    if (!c.IsActive && !c.IsFrozen) continue;

                    await DatabaseHelper.ExecuteNonQueryAsync(insertCur, new[]
                    {
                        new SqlParameter("@AccID", cleanAccId),
                        new SqlParameter("@CurrID", c.CurId),
                        new SqlParameter("@IsActive", c.IsActive),
                        new SqlParameter("@IsFrozen", c.IsFrozen),
                        new SqlParameter("@IsDefault", c.IsDefault)
                    }, trans);
                }
            }

            return cleanAccId;
        }

        public static string GetAccountsForSearchQuery()
        {
            return $"SELECT {SystemConstants.Columns.Acc_ID} AS [رقم الحساب], {SystemConstants.Columns.Acc_Name} AS [اسم الحساب] FROM {SystemConstants.Tables.Accounts} WHERE ISNULL(Is_Stopped, 0) = 0 ORDER BY {SystemConstants.Columns.Acc_ID}";
        }

        public static async Task<DataTable> GetAccountsForSearchAsync()
        {
            return await DatabaseHelper.GetTableAsync(GetAccountsForSearchQuery());
        }

        public static async Task<string> GetValidatedAccountNameAsync(string accId)
        {
            if (string.IsNullOrWhiteSpace(accId)) return string.Empty;

            string query = $"SELECT {SystemConstants.Columns.Acc_Name} FROM {SystemConstants.Tables.Accounts} WHERE {SystemConstants.Columns.Acc_ID} = @AccId AND ISNULL(Is_Stopped, 0) = 0";
            SqlParameter[] p = { new SqlParameter("@AccId", accId.Trim()) };

            object result = await DatabaseHelper.ExecuteScalarAsync(query, p);
            return (result != null && result != DBNull.Value) ? result.ToString() : string.Empty;
        }

        #endregion
    }
}
