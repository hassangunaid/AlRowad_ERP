using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Models;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public static class CustomerRepository
    {
        #region الاستعلامات الأساسية والتزامن

        public static async Task<DataTable> GetMainAccountsAsync()
        {
            string query = $@"
                SELECT {SystemConstants.Columns.Acc_ID},
                       {SystemConstants.Columns.Acc_ID} + ' - ' + {SystemConstants.Columns.Acc_Name} AS Acc_Full_Name
                FROM {SystemConstants.Tables.Accounts}
                WHERE ISNULL(Is_Stopped, 0) = 0
                  AND {SystemConstants.Columns.Acc_ID} LIKE '1102%'
                  AND LEN(RTRIM({SystemConstants.Columns.Acc_ID})) = 6
                  AND {SystemConstants.Columns.Acc_ID} <> '110202'
                ORDER BY {SystemConstants.Columns.Acc_ID}";

            return await DatabaseHelper.GetTableAsync(query);
        }

        public static async Task<List<AccountLookupDto>> GetMainAccountLookupsAsync()
        {
            DataTable dt = await GetMainAccountsAsync();
            var list = new List<AccountLookupDto>();
            if (dt == null || dt.Rows.Count == 0)
                return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new AccountLookupDto
                {
                    Acc_ID = row["Acc_ID"] != DBNull.Value ? row["Acc_ID"].ToString().Trim() : string.Empty,
                    Acc_Full_Name = row["Acc_Full_Name"] != DBNull.Value ? row["Acc_Full_Name"].ToString() : string.Empty
                });
            }

            return list;
        }

        public static string GetNextCustomerId()
        {
            string query = $"SELECT MAX(TRY_CAST(Cust_ID AS INT)) FROM {SystemConstants.Tables.Customers}";
            object result = DatabaseHelper.ExecuteScalar(query);
            if (result != DBNull.Value && result != null)
                return (Convert.ToInt32(result) + 1).ToString("D4");
            return "0001";
        }

        public static async Task<string> GetNextCustomerIdAsync(SqlTransaction trans = null)
        {
            string lockHint = trans != null ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;
            string query = $"SELECT MAX(TRY_CAST(Cust_ID AS INT)) FROM {SystemConstants.Tables.Customers}{lockHint}";
            object result = await DatabaseHelper.ExecuteScalarAsync(query, null, trans);
            if (result != DBNull.Value && result != null)
                return (Convert.ToInt32(result) + 1).ToString("D4");
            return "0001";
        }

        public static async Task<string> GenerateChildAccountIdAsync(string parentAccId, SqlTransaction trans = null)
        {
            if (string.IsNullOrWhiteSpace(parentAccId)) return string.Empty;
            try
            {
                string cleanParent = parentAccId.Trim();
                string lockHint = trans != null ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;
                string query = $"SELECT MAX(TRY_CAST({SystemConstants.Columns.Acc_ID} AS BIGINT)) FROM {SystemConstants.Tables.Accounts}{lockHint} WHERE RTRIM(Parent_ID) = @ParentID";
                object result = await DatabaseHelper.ExecuteScalarAsync(query, new[] { new SqlParameter("@ParentID", cleanParent) }, trans);
                if (result != null && result != DBNull.Value)
                    return (Convert.ToInt64(result) + 1).ToString();
                return cleanParent + "0001";
            }
            catch { return parentAccId.Trim() + "0001"; }
        }

        public static string GetSearchQuery()
        {
            return $@"
                SELECT Cust_ID AS [كود العميل],
                       Cust_Name AS [اسم العميل],
                       ISNULL(Cust_Phone, N'') AS [رقم الهاتف],
                       CASE WHEN ISNULL(Is_Auction_Buyer, 0) = 1 THEN N'عميل مزاد' ELSE N'عميل' END AS [التصنيف],
                       ISNULL({SystemConstants.Columns.Acc_ID}, N'') AS [رقم الحساب]
                FROM {SystemConstants.Tables.Customers}
                WHERE ISNULL({SystemConstants.AuditFields.IsDeleted}, 0) = 0
                ORDER BY Cust_ID";
        }

        public static async Task<DataTable> GetCustomerDetailsAsync(string customerCode)
        {
            string query = $@"
                SELECT c.Cust_ID, c.Cust_Name, c.Cust_Phone, c.Cust_Address, c.Acc_ID,
                       ISNULL(c.Is_Auction_Buyer, 0) AS Is_Auction_Buyer, c.RowVersion,
                       ISNULL(a.Parent_ID, '') AS Account_Parent_ID,
                       c.{SystemConstants.AuditFields.CreatedBy}, c.{SystemConstants.AuditFields.CreatedAt},
                       c.{SystemConstants.AuditFields.UpdatedBy}, c.{SystemConstants.AuditFields.UpdatedAt},
                       ISNULL(uc.Full_Name, uc.Username) AS CreatedByName,
                       ISNULL(uu.Full_Name, uu.Username) AS UpdatedByName
                FROM {SystemConstants.Tables.Customers} c
                LEFT JOIN {SystemConstants.Tables.Accounts} a ON RTRIM(c.Acc_ID) = RTRIM(a.{SystemConstants.Columns.Acc_ID})
                LEFT JOIN Users uc ON c.{SystemConstants.AuditFields.CreatedBy} = uc.User_ID
                LEFT JOIN Users uu ON c.{SystemConstants.AuditFields.UpdatedBy} = uu.User_ID
                WHERE c.Cust_ID = @Code
                  AND ISNULL(c.{SystemConstants.AuditFields.IsDeleted}, 0) = 0";

            return await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@Code", customerCode?.Trim() ?? string.Empty)
            });
        }

        public static async Task<CustomerDetailsDto> GetCustomerDetailsDtoAsync(string customerCode)
        {
            DataTable dt = await GetCustomerDetailsAsync(customerCode);
            if (dt == null || dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            string accId = row["Acc_ID"] != DBNull.Value ? row["Acc_ID"].ToString().Trim() : string.Empty;
            return new CustomerDetailsDto
            {
                CustId = row["Cust_ID"] != DBNull.Value ? row["Cust_ID"].ToString().Trim() : string.Empty,
                CustName = row["Cust_Name"] != DBNull.Value ? row["Cust_Name"].ToString() : string.Empty,
                CustPhone = row["Cust_Phone"] != DBNull.Value ? row["Cust_Phone"].ToString() : string.Empty,
                CustAddress = row["Cust_Address"] != DBNull.Value ? row["Cust_Address"].ToString() : string.Empty,
                AccId = accId,
                AccountParentId = dt.Columns.Contains("Account_Parent_ID") && row["Account_Parent_ID"] != DBNull.Value
                    ? row["Account_Parent_ID"].ToString().Trim()
                    : (accId.Length >= 6 ? accId.Substring(0, 6) : string.Empty),
                IsAuctionBuyer = dt.Columns.Contains("Is_Auction_Buyer") && row["Is_Auction_Buyer"] != DBNull.Value && Convert.ToBoolean(row["Is_Auction_Buyer"]),
                RowVersion = dt.Columns.Contains("RowVersion") && row["RowVersion"] != DBNull.Value ? (byte[])row["RowVersion"] : null,
                CreatedBy = dt.Columns.Contains(SystemConstants.AuditFields.CreatedBy) && row[SystemConstants.AuditFields.CreatedBy] != DBNull.Value ? (int?)Convert.ToInt32(row[SystemConstants.AuditFields.CreatedBy]) : null,
                CreatedByName = dt.Columns.Contains("CreatedByName") && row["CreatedByName"] != DBNull.Value ? row["CreatedByName"].ToString() : string.Empty,
                CreatedAt = dt.Columns.Contains(SystemConstants.AuditFields.CreatedAt) && row[SystemConstants.AuditFields.CreatedAt] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row[SystemConstants.AuditFields.CreatedAt]) : null,
                UpdatedBy = dt.Columns.Contains(SystemConstants.AuditFields.UpdatedBy) && row[SystemConstants.AuditFields.UpdatedBy] != DBNull.Value ? (int?)Convert.ToInt32(row[SystemConstants.AuditFields.UpdatedBy]) : null,
                UpdatedByName = dt.Columns.Contains("UpdatedByName") && row["UpdatedByName"] != DBNull.Value ? row["UpdatedByName"].ToString() : string.Empty,
                UpdatedAt = dt.Columns.Contains(SystemConstants.AuditFields.UpdatedAt) && row[SystemConstants.AuditFields.UpdatedAt] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row[SystemConstants.AuditFields.UpdatedAt]) : null
            };
        }

        public static async Task<(bool Exists, byte[] RowVersion, string AccId)> GetCustomerConcurrencyStateAsync(string customerId)
        {
            if (string.IsNullOrWhiteSpace(customerId))
                return (false, null, string.Empty);

            string sql = $@"
                SELECT RowVersion, ISNULL(Acc_ID, '') AS Acc_ID
                FROM {SystemConstants.Tables.Customers}
                WHERE Cust_ID = @CustID
                  AND ISNULL({SystemConstants.AuditFields.IsDeleted}, 0) = 0";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[] { new SqlParameter("@CustID", customerId.Trim()) });
            if (dt == null || dt.Rows.Count == 0)
                return (false, null, string.Empty);

            DataRow r = dt.Rows[0];
            byte[] rv = r["RowVersion"] != DBNull.Value ? (byte[])r["RowVersion"] : null;
            string accId = r["Acc_ID"]?.ToString()?.Trim() ?? string.Empty;
            return (true, rv, accId);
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

        public static string BuildCustomerAuditSummary(CustomerSaveModel model)
        {
            if (model == null) return string.Empty;

            var sb = new StringBuilder();
            sb.Append($"كود العميل: {model.CustId} | الاسم: {model.CustName} | الحساب: {model.AccId}");
            sb.Append($" | الأب: {(string.IsNullOrWhiteSpace(model.ParentAccId) ? "-" : model.ParentAccId)}");
            sb.Append($" | الهاتف: {(string.IsNullOrWhiteSpace(model.CustPhone) ? "-" : model.CustPhone)}");
            sb.Append($" | العنوان: {(string.IsNullOrWhiteSpace(model.CustAddress) ? "-" : model.CustAddress)}");
            sb.Append($" | عميل مزاد (الوكالات): {(model.IsAuctionBuyer ? "نعم" : "لا")}");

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

        #region فحص الارتباطات الفعلي والحذف الآمن (ACID)

        /// <summary>
        /// فحص كافة الجداول الفعلية المرتبطة بالعميل وحسابه المالي قبل الحذف المنطقي
        /// </summary>
        public static async Task<(bool CanDelete, string BlockingReason)> CheckCustomerDeleteDependenciesAsync(
            string custId, string accId, SqlTransaction trans = null)
        {
            if (string.IsNullOrWhiteSpace(custId))
                return (false, "رقم العميل غير محدد.");

            string cleanCustId = custId.Trim();
            string cleanAccId = accId?.Trim() ?? string.Empty;

            // 1. فحص ارتباطات العميل في المبيعات والمزادات وفواتير المشترين
            object opsObj = await DatabaseHelper.ExecuteScalarAsync(@"
                SELECT
                    (SELECT COUNT(1) FROM Invoice_Header WHERE RTRIM(Cust_ID) = @CustID) +
                    (SELECT COUNT(1) FROM Auction_Sales_Details WHERE RTRIM(Buyer_ID) = @CustID) +
                    (SELECT COUNT(1) FROM Auction_Buyer_Invoices_Header WHERE RTRIM(Buyer_ID) = @CustID)",
                new[] { new SqlParameter("@CustID", cleanCustId) }, trans);

            if (opsObj != null && opsObj != DBNull.Value && Convert.ToInt32(opsObj) > 0)
                return (false, "منع أمني: لا يمكن حذف هذا العميل لارتباطه بفواتير مبيعات أو عمليات مزاد سابقة في النظام.");

            // 2. فحص ارتباطات الحساب المالي المرتبط بالعميل (قيود، دفتر أستاذ، سندات قبض/صرف، حسابات فرعية)
            if (!string.IsNullOrWhiteSpace(cleanAccId))
            {
                object finObj = await DatabaseHelper.ExecuteScalarAsync($@"
                    SELECT
                        (SELECT COUNT(1) FROM {SystemConstants.Tables.Accounts} WHERE RTRIM(Parent_ID) = @AccID) +
                        (SELECT COUNT(1) FROM {SystemConstants.Tables.Journal_Details} WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID) +
                        (SELECT COUNT(1) FROM {SystemConstants.Tables.System_Ledger} WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID) +
                        (SELECT COUNT(1) FROM Cash_Vouchers WHERE RTRIM(Box_Acc_ID) = @AccID) +
                        (SELECT COUNT(1) FROM Cash_Voucher_Details WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID) +
                        (SELECT COUNT(1) FROM Manual_Journal_Voucher_Details WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID)",
                    new[] { new SqlParameter("@AccID", cleanAccId) }, trans);

                if (finObj != null && finObj != DBNull.Value && Convert.ToInt32(finObj) > 0)
                    return (false, "منع أمني: لا يمكن حذف هذا العميل لارتباط حسابه المالي بقيود أو سندات قبض/صرف مسجلة.");
            }

            return (true, string.Empty);
        }

        /// <summary>
        /// الحذف المنطقي الذري للعميل مع إيقاف حسابه المالي داخل نفس معاملة ACID
        /// </summary>
        public static async Task<bool> DeleteCustomerTransactionAsync(
            string custId, string accId, int currentUserId, SqlTransaction trans)
        {
            string cleanCustId = custId?.Trim() ?? string.Empty;
            string cleanAccId = accId?.Trim() ?? string.Empty;

            var check = await CheckCustomerDeleteDependenciesAsync(cleanCustId, cleanAccId, trans);
            if (!check.CanDelete)
                throw new InvalidOperationException(check.BlockingReason);

            // جدول Customers يحتوي فعلياً على Deleted_By و Deleted_At
            string updateCust = $@"
                UPDATE {SystemConstants.Tables.Customers}
                SET {SystemConstants.AuditFields.IsDeleted} = 1,
                    {SystemConstants.AuditFields.DeletedBy} = @UserId,
                    {SystemConstants.AuditFields.DeletedAt} = GETDATE(),
                    {SystemConstants.AuditFields.UpdatedBy} = @UserId,
                    {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                WHERE Cust_ID = @CustID
                  AND ISNULL({SystemConstants.AuditFields.IsDeleted}, 0) = 0";

            int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(updateCust, new[]
            {
                new SqlParameter("@CustID", cleanCustId),
                new SqlParameter("@UserId", currentUserId > 0 ? (object)currentUserId : DBNull.Value)
            }, trans);

            if (rowsAffected == 0)
                throw new InvalidOperationException("تم حذف هذا العميل مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.");

            if (!string.IsNullOrWhiteSpace(cleanAccId))
            {
                string updateAcc = $@"
                    UPDATE {SystemConstants.Tables.Accounts}
                    SET Is_Stopped = 1,
                        {SystemConstants.AuditFields.UpdatedBy} = @UserId,
                        {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                    WHERE {SystemConstants.Columns.Acc_ID} = @AccID";

                await DatabaseHelper.ExecuteNonQueryAsync(updateAcc, new[]
                {
                    new SqlParameter("@AccID", cleanAccId),
                    new SqlParameter("@UserId", currentUserId > 0 ? (object)currentUserId : DBNull.Value)
                }, trans);
            }

            return true;
        }

        // توافق رجعي لأي استدعاءات خارجية
        public static async Task SoftDeleteCustomerAsync(string custId, int currentUserId, SqlTransaction trans)
        {
            string updateCust = $@"
                UPDATE {SystemConstants.Tables.Customers}
                SET {SystemConstants.AuditFields.IsDeleted} = 1,
                    {SystemConstants.AuditFields.DeletedBy} = @UserId,
                    {SystemConstants.AuditFields.DeletedAt} = GETDATE()
                WHERE Cust_ID = @CustID
                  AND ISNULL({SystemConstants.AuditFields.IsDeleted}, 0) = 0";

            await DatabaseHelper.ExecuteNonQueryAsync(updateCust, new[]
            {
                new SqlParameter("@CustID", custId?.Trim() ?? string.Empty),
                new SqlParameter("@UserId", currentUserId > 0 ? (object)currentUserId : DBNull.Value)
            }, trans);
        }

        #endregion

        #region الحفظ الذري الموحد (ACID + RowVersion + UPDLOCK + وراثة الحساب الأب)

        public static async Task<(string CustId, string AccId)> SaveCustomerTransactionAsync(
            CustomerSaveModel model,
            bool isNew,
            bool allowAutoNextCustId,
            bool allowAutoNextAccId,
            SqlTransaction trans)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));

            string cleanCustId = model.CustId?.Trim() ?? string.Empty;
            string cleanName = model.CustName?.Trim() ?? string.Empty;
            string cleanPhone = model.CustPhone?.Trim() ?? string.Empty;
            string cleanAddress = model.CustAddress?.Trim() ?? string.Empty;
            string cleanAccId = model.AccId?.Trim() ?? string.Empty;
            string cleanParentId = model.ParentAccId?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cleanCustId))
                throw new InvalidOperationException("يرجى تحديد رقم العميل.");
            if (string.IsNullOrWhiteSpace(cleanName))
                throw new InvalidOperationException("يرجى إدخال اسم العميل.");
            if (string.IsNullOrWhiteSpace(cleanAccId))
                throw new InvalidOperationException("يرجى تحديد رقم الحساب المالي للعميل.");

            // منع تكرار اسم عميل نشط بنفس الاسم (حماية ذرية)
            object dupNameObj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT COUNT(1)
                FROM {SystemConstants.Tables.Customers} WITH (UPDLOCK, HOLDLOCK)
                WHERE ISNULL({SystemConstants.AuditFields.IsDeleted}, 0) = 0
                  AND LTRIM(RTRIM(Cust_Name)) = @Name
                  AND (@IsNew = 1 OR Cust_ID <> @CustID)",
                new[]
                {
                    new SqlParameter("@Name", cleanName),
                    new SqlParameter("@IsNew", isNew ? 1 : 0),
                    new SqlParameter("@CustID", cleanCustId)
                }, trans);

            if (dupNameObj != null && dupNameObj != DBNull.Value && Convert.ToInt32(dupNameObj) > 0)
                throw new InvalidOperationException($"يوجد عميل نشط مسجّل مسبقاً باسم [{cleanName}]. يرجى التمييز بين الاسمين منعاً لتداخل الحسابات.");

            if (isNew)
            {
                if (string.IsNullOrWhiteSpace(cleanParentId))
                    throw new InvalidOperationException("يرجى اختيار الحساب الأب للعميل أولاً.");

                // وراثة المستوى وطبيعة الحساب ونوع التقرير من الحساب الأب الفعلي
                DataTable dtParent = await DatabaseHelper.GetTableAsync($@"
                    SELECT Account_Level, Acc_Nature, Report_Type
                    FROM {SystemConstants.Tables.Accounts}
                    WHERE {SystemConstants.Columns.Acc_ID} = @ParentID
                      AND ISNULL(Is_Stopped, 0) = 0",
                    new[] { new SqlParameter("@ParentID", cleanParentId) }, trans);

                if (dtParent == null || dtParent.Rows.Count == 0)
                    throw new InvalidOperationException($"الحساب الأب [{cleanParentId}] غير موجود أو موقوف.");

                DataRow pRow = dtParent.Rows[0];
                int childLevel = (pRow["Account_Level"] != DBNull.Value ? Convert.ToInt32(pRow["Account_Level"]) : 4) + 1;
                object inheritedNature = pRow["Acc_Nature"] != DBNull.Value ? pRow["Acc_Nature"] : DBNull.Value;
                object inheritedReport = pRow["Report_Type"] != DBNull.Value ? pRow["Report_Type"] : DBNull.Value;

                // 1. حماية ذرية ضد تضارب Cust_ID عند الإدخال المتزامن
                object dupCustObj = await DatabaseHelper.ExecuteScalarAsync(
                    $"SELECT COUNT(1) FROM {SystemConstants.Tables.Customers} WITH (UPDLOCK, HOLDLOCK) WHERE Cust_ID = @CustID",
                    new[] { new SqlParameter("@CustID", cleanCustId) }, trans);

                if (dupCustObj != null && dupCustObj != DBNull.Value && Convert.ToInt32(dupCustObj) > 0)
                {
                    if (allowAutoNextCustId)
                    {
                        cleanCustId = await GetNextCustomerIdAsync(trans);
                        model.CustId = cleanCustId;
                    }
                    else
                    {
                        throw new InvalidOperationException($"كود العميل [{cleanCustId}] مسجل مسبقاً. يرجى اختيار كود آخر.");
                    }
                }

                // 2. حماية ذرية ضد تضارب Acc_ID عند الإدخال المتزامن
                object dupAccObj = await DatabaseHelper.ExecuteScalarAsync(
                    $"SELECT COUNT(1) FROM {SystemConstants.Tables.Accounts} WITH (UPDLOCK, HOLDLOCK) WHERE {SystemConstants.Columns.Acc_ID} = @AccID",
                    new[] { new SqlParameter("@AccID", cleanAccId) }, trans);

                if (dupAccObj != null && dupAccObj != DBNull.Value && Convert.ToInt32(dupAccObj) > 0)
                {
                    if (allowAutoNextAccId)
                    {
                        cleanAccId = await GenerateChildAccountIdAsync(cleanParentId, trans);
                        model.AccId = cleanAccId;
                    }
                    else
                    {
                        throw new InvalidOperationException($"رقم الحساب [{cleanAccId}] مستخدم مسبقاً في الدليل المحاسبي. يرجى اختيار رقم آخر.");
                    }
                }

                // 3. إدراج الحساب المالي الفرعي
                string accSql = $@"
                    INSERT INTO {SystemConstants.Tables.Accounts}
                    ({SystemConstants.Columns.Acc_ID}, {SystemConstants.Columns.Acc_Name}, Is_Stopped, Account_Level, Parent_ID,
                     Acc_Type, Acc_Nature, Report_Type, {SystemConstants.AuditFields.CreatedBy}, {SystemConstants.AuditFields.CreatedAt})
                    VALUES
                    (@AccID, @AccName, 0, @Level, @ParentID, 1, @AccNature, @ReportType, @UserId, GETDATE())";

                await DatabaseHelper.ExecuteNonQueryAsync(accSql, new[]
                {
                    new SqlParameter("@AccID", cleanAccId),
                    new SqlParameter("@AccName", cleanName),
                    new SqlParameter("@Level", childLevel),
                    new SqlParameter("@ParentID", cleanParentId),
                    new SqlParameter("@AccNature", inheritedNature),
                    new SqlParameter("@ReportType", inheritedReport),
                    new SqlParameter("@UserId", model.UserId > 0 ? (object)model.UserId : DBNull.Value)
                }, trans);

                // 4. إدراج بطاقة العميل
                string custSql = $@"
                    INSERT INTO {SystemConstants.Tables.Customers}
                    (Cust_ID, Cust_Name, Cust_Phone, Cust_Address, Acc_ID, Is_Auction_Buyer,
                     {SystemConstants.AuditFields.IsDeleted}, {SystemConstants.AuditFields.CreatedBy}, {SystemConstants.AuditFields.CreatedAt})
                    VALUES
                    (@Code, @Name, @Phone, @Address, @AccNo, @IsAuctionBuyer, 0, @UserId, GETDATE())";

                await DatabaseHelper.ExecuteNonQueryAsync(custSql, new[]
                {
                    new SqlParameter("@Code", cleanCustId),
                    new SqlParameter("@Name", cleanName),
                    new SqlParameter("@Phone", string.IsNullOrWhiteSpace(cleanPhone) ? (object)DBNull.Value : cleanPhone),
                    new SqlParameter("@Address", string.IsNullOrWhiteSpace(cleanAddress) ? (object)DBNull.Value : cleanAddress),
                    new SqlParameter("@AccNo", cleanAccId),
                    new SqlParameter("@IsAuctionBuyer", model.IsAuctionBuyer),
                    new SqlParameter("@UserId", model.UserId > 0 ? (object)model.UserId : DBNull.Value)
                }, trans);
            }
            else
            {
                // تحديث بطاقة العميل مع فحص RowVersion
                string updateCust = $@"
                    UPDATE {SystemConstants.Tables.Customers}
                    SET Cust_Name = @Name,
                        Cust_Phone = @Phone,
                        Cust_Address = @Address,
                        Is_Auction_Buyer = @IsAuctionBuyer,
                        {SystemConstants.AuditFields.UpdatedBy} = @UserId,
                        {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                    WHERE Cust_ID = @Code
                      AND ISNULL({SystemConstants.AuditFields.IsDeleted}, 0) = 0
                      AND RowVersion = @OldRowVersion";

                int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(updateCust, new[]
                {
                    new SqlParameter("@Name", cleanName),
                    new SqlParameter("@Phone", string.IsNullOrWhiteSpace(cleanPhone) ? (object)DBNull.Value : cleanPhone),
                    new SqlParameter("@Address", string.IsNullOrWhiteSpace(cleanAddress) ? (object)DBNull.Value : cleanAddress),
                    new SqlParameter("@IsAuctionBuyer", model.IsAuctionBuyer),
                    new SqlParameter("@Code", cleanCustId),
                    new SqlParameter("@UserId", model.UserId > 0 ? (object)model.UserId : DBNull.Value),
                    new SqlParameter("@OldRowVersion", SqlDbType.Timestamp) { Value = model.RowVersion ?? (object)DBNull.Value }
                }, trans);

                if (rowsAffected == 0)
                {
                    object existsObj = await DatabaseHelper.ExecuteScalarAsync(
                        $"SELECT COUNT(1) FROM {SystemConstants.Tables.Customers} WHERE Cust_ID = @Code AND ISNULL({SystemConstants.AuditFields.IsDeleted}, 0) = 0",
                        new[] { new SqlParameter("@Code", cleanCustId) }, trans);

                    bool stillExists = existsObj != null && existsObj != DBNull.Value && Convert.ToInt32(existsObj) > 0;
                    if (!stillExists)
                        throw new InvalidOperationException("تضارب بيانات: تم حذف هذا العميل من شاشة أخرى أو من قِبل مستخدم آخر. يرجى التراجع.");

                    throw new InvalidOperationException("تضارب بيانات: تم تعديل بيانات هذا العميل من قِبل مستخدم آخر أثناء استعراضك له. يرجى التراجع وتحديث البيانات.");
                }

                // مزامنة اسم الحساب المالي في الدليل المحاسبي
                string updateAcc = $@"
                    UPDATE {SystemConstants.Tables.Accounts}
                    SET {SystemConstants.Columns.Acc_Name} = @Name,
                        {SystemConstants.AuditFields.UpdatedBy} = @UserId,
                        {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                    WHERE {SystemConstants.Columns.Acc_ID} = @AccID";

                await DatabaseHelper.ExecuteNonQueryAsync(updateAcc, new[]
                {
                    new SqlParameter("@Name", cleanName),
                    new SqlParameter("@AccID", cleanAccId),
                    new SqlParameter("@UserId", model.UserId > 0 ? (object)model.UserId : DBNull.Value)
                }, trans);

                // فحص ذري لأي عملة أُلغي تفعيلها قبل الاستبدال لمنع فك عملة مرتبطة بحركات
                DataTable dtExistingCur = await DatabaseHelper.GetTableAsync(
                    $"SELECT Cur_ID FROM {SystemConstants.Tables.Account_Allowed_Currencies} WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID AND ISNULL(Is_Active, 0) = 1",
                    new[] { new SqlParameter("@AccID", cleanAccId) }, trans);

                var keptActiveCurIds = new HashSet<int>();
                if (model.Currencies != null)
                {
                    foreach (var c in model.Currencies)
                    {
                        if (c.IsActive) keptActiveCurIds.Add(c.CurId);
                    }
                }

                if (dtExistingCur != null)
                {
                    foreach (DataRow r in dtExistingCur.Rows)
                    {
                        int oldCurId = Convert.ToInt32(r["Cur_ID"]);
                        if (!keptActiveCurIds.Contains(oldCurId))
                        {
                            var canDeactivate = await AccountRepository.CanDeactivateCurrencyAsync(cleanAccId, oldCurId, 5, trans);
                            if (!canDeactivate.CanDeactivate)
                                throw new InvalidOperationException(canDeactivate.ErrorMessage);
                        }
                    }
                }
            }

            // مزامنة العملات المسموحة للعميل
            await DatabaseHelper.ExecuteNonQueryAsync(
                $"DELETE FROM {SystemConstants.Tables.Account_Allowed_Currencies} WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID",
                new[] { new SqlParameter("@AccID", cleanAccId) }, trans);

            if (model.Currencies != null && model.Currencies.Count > 0)
            {
                string curSql = $@"
                    INSERT INTO {SystemConstants.Tables.Account_Allowed_Currencies}
                    ({SystemConstants.Columns.Acc_ID}, Cur_ID, Is_Active, Is_Frozen, Is_Default)
                    VALUES (@AccID, @CurID, @IsActive, @IsFrozen, @IsDefault)";

                foreach (var c in model.Currencies)
                {
                    if (!c.IsActive && !c.IsFrozen) continue;

                    await DatabaseHelper.ExecuteNonQueryAsync(curSql, new[]
                    {
                        new SqlParameter("@AccID", cleanAccId),
                        new SqlParameter("@CurID", SqlDbType.Int) { Value = c.CurId },
                        new SqlParameter("@IsActive", SqlDbType.Bit) { Value = c.IsActive },
                        new SqlParameter("@IsFrozen", SqlDbType.Bit) { Value = c.IsFrozen },
                        new SqlParameter("@IsDefault", SqlDbType.Bit) { Value = c.IsDefault }
                    }, trans);
                }
            }

            return (cleanCustId, cleanAccId);
        }

        // توافق رجعي لأي استدعاءات خارجية بالتوقيع القديم
        public static async Task SaveCustomerTransactionAsync(
            FormMode mode, string custId, string custName, string custPhone, string custAddress,
            string accId, object parentId, byte[] rowVersion, int currentUserId,
            List<CustomerCurrencyDto> currencies, SqlTransaction trans, bool isAuctionBuyer = false)
        {
            var model = new CustomerSaveModel
            {
                CustId = custId,
                CustName = custName,
                CustPhone = custPhone,
                CustAddress = custAddress,
                AccId = accId,
                ParentAccId = parentId?.ToString() ?? string.Empty,
                IsAuctionBuyer = isAuctionBuyer,
                UserId = currentUserId,
                RowVersion = rowVersion
            };

            if (currencies != null)
            {
                foreach (var c in currencies)
                {
                    model.Currencies.Add(new CustomerCurrencyItem
                    {
                        CurId = c.CurrencyId,
                        IsActive = c.IsActive,
                        IsDefault = c.IsDefault,
                        IsFrozen = c.IsFrozen
                    });
                }
            }

            await SaveCustomerTransactionAsync(model, mode == FormMode.New, false, false, trans);
        }

        #endregion
    }
}