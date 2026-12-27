using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public class SupplierRepository
    {
        #region الاستعلامات الأساسية والتزامن

        public async Task<DataTable> GetMainAccountsAsync()
        {
            string query = $@"
                SELECT {SystemConstants.Columns.Acc_ID},
                       {SystemConstants.Columns.Acc_ID} + ' - ' + {SystemConstants.Columns.Acc_Name} AS Acc_Full_Name
                FROM {SystemConstants.Tables.Accounts}
                WHERE ISNULL(Is_Stopped, 0) = 0
                  AND {SystemConstants.Columns.Acc_ID} LIKE '2101%'
                  AND LEN(RTRIM({SystemConstants.Columns.Acc_ID})) = 6
                ORDER BY {SystemConstants.Columns.Acc_ID}";

            return await DatabaseHelper.GetTableAsync(query);
        }

        public async Task<List<AccountLookupDto>> GetMainAccountLookupsAsync()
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

        public string GetNextSupplierId()
        {
            string query = $"SELECT MAX(TRY_CAST({SystemConstants.Columns.Supp_ID} AS INT)) FROM {SystemConstants.Tables.Suppliers}";
            object result = DatabaseHelper.ExecuteScalar(query);
            if (result != DBNull.Value && result != null)
                return (Convert.ToInt32(result) + 1).ToString("D4");
            return "0001";
        }

        public async Task<string> GetNextSupplierIdAsync(SqlTransaction trans = null)
        {
            string lockHint = trans != null ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;
            string query = $"SELECT MAX(TRY_CAST({SystemConstants.Columns.Supp_ID} AS INT)) FROM {SystemConstants.Tables.Suppliers}{lockHint}";
            object result = await DatabaseHelper.ExecuteScalarAsync(query, null, trans);
            if (result != DBNull.Value && result != null)
                return (Convert.ToInt32(result) + 1).ToString("D4");
            return "0001";
        }

        public string GenerateChildAccountId(string parentAccId)
        {
            if (string.IsNullOrWhiteSpace(parentAccId)) return string.Empty;
            try
            {
                string cleanParent = parentAccId.Trim();
                string query = $"SELECT MAX(TRY_CAST({SystemConstants.Columns.Acc_ID} AS BIGINT)) FROM {SystemConstants.Tables.Accounts} WHERE RTRIM(Parent_ID) = @ParentID";
                object result = DatabaseHelper.ExecuteScalar(query, new[] { new SqlParameter("@ParentID", cleanParent) });
                if (result != null && result != DBNull.Value) return (Convert.ToInt64(result) + 1).ToString();
                return cleanParent + "0001";
            }
            catch { return parentAccId.Trim() + "0001"; }
        }

        public async Task<string> GenerateChildAccountIdAsync(string parentAccId, SqlTransaction trans = null)
        {
            if (string.IsNullOrWhiteSpace(parentAccId)) return string.Empty;
            try
            {
                string cleanParent = parentAccId.Trim();
                string lockHint = trans != null ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;
                string query = $"SELECT MAX(TRY_CAST({SystemConstants.Columns.Acc_ID} AS BIGINT)) FROM {SystemConstants.Tables.Accounts}{lockHint} WHERE RTRIM(Parent_ID) = @ParentID";
                object result = await DatabaseHelper.ExecuteScalarAsync(query, new[] { new SqlParameter("@ParentID", cleanParent) }, trans);
                if (result != null && result != DBNull.Value) return (Convert.ToInt64(result) + 1).ToString();
                return cleanParent + "0001";
            }
            catch { return parentAccId.Trim() + "0001"; }
        }

        public string GetSearchQuery()
        {
            return $@"
                SELECT {SystemConstants.Columns.Supp_ID} AS [كود المورد],
                       {SystemConstants.Columns.Supp_Name} AS [اسم المورد],
                       ISNULL({SystemConstants.Columns.Supp_Phone}, N'') AS [رقم الهاتف],
                       CASE WHEN ISNULL({SystemConstants.Columns.Is_Farmer}, 0) = 1 THEN N'مزارع' ELSE N'مورد' END AS [التصنيف],
                       ISNULL({SystemConstants.Columns.Acc_ID}, N'') AS [رقم الحساب]
                FROM {SystemConstants.Tables.Suppliers}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY {SystemConstants.Columns.Supp_ID}";
        }

        public async Task<DataTable> GetSupplierDataAsync(string supplierId)
        {
            string query = $@"
                SELECT s.*,
                       ISNULL(a.Parent_ID, '') AS Account_Parent_ID,
                       ISNULL(uc.Full_Name, uc.Username) AS CreatedByName,
                       ISNULL(uu.Full_Name, uu.Username) AS UpdatedByName
                FROM {SystemConstants.Tables.Suppliers} s
                LEFT JOIN {SystemConstants.Tables.Accounts} a ON RTRIM(s.{SystemConstants.Columns.Acc_ID}) = RTRIM(a.{SystemConstants.Columns.Acc_ID})
                LEFT JOIN Users uc ON s.{SystemConstants.AuditFields.CreatedBy} = uc.User_ID
                LEFT JOIN Users uu ON s.{SystemConstants.AuditFields.UpdatedBy} = uu.User_ID
                WHERE s.{SystemConstants.Columns.Supp_ID} = @Code
                  AND ISNULL(s.{SystemConstants.Columns.Is_Deleted}, 0) = 0";

            return await DatabaseHelper.GetTableAsync(query, new[] { new SqlParameter("@Code", supplierId?.Trim() ?? string.Empty) });
        }

        public async Task<SupplierDetailsDto> GetSupplierDetailsDtoAsync(string supplierId)
        {
            DataTable dt = await GetSupplierDataAsync(supplierId);
            if (dt == null || dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            string accId = row[SystemConstants.Columns.Acc_ID] != DBNull.Value ? row[SystemConstants.Columns.Acc_ID].ToString().Trim() : string.Empty;
            return new SupplierDetailsDto
            {
                SuppId = row[SystemConstants.Columns.Supp_ID] != DBNull.Value ? row[SystemConstants.Columns.Supp_ID].ToString().Trim() : string.Empty,
                SuppName = row[SystemConstants.Columns.Supp_Name] != DBNull.Value ? row[SystemConstants.Columns.Supp_Name].ToString() : string.Empty,
                SuppPhone = row[SystemConstants.Columns.Supp_Phone] != DBNull.Value ? row[SystemConstants.Columns.Supp_Phone].ToString() : string.Empty,
                SuppAddress = row[SystemConstants.Columns.Supp_Address] != DBNull.Value ? row[SystemConstants.Columns.Supp_Address].ToString() : string.Empty,
                AccId = accId,
                AccountParentId = dt.Columns.Contains("Account_Parent_ID") && row["Account_Parent_ID"] != DBNull.Value
                    ? row["Account_Parent_ID"].ToString().Trim()
                    : (accId.Length >= 6 ? accId.Substring(0, 6) : string.Empty),
                IsFarmer = dt.Columns.Contains(SystemConstants.Columns.Is_Farmer) && row[SystemConstants.Columns.Is_Farmer] != DBNull.Value && Convert.ToBoolean(row[SystemConstants.Columns.Is_Farmer]),
                RowVersion = dt.Columns.Contains("RowVersion") && row["RowVersion"] != DBNull.Value ? (byte[])row["RowVersion"] : null,
                CreatedBy = dt.Columns.Contains(SystemConstants.AuditFields.CreatedBy) && row[SystemConstants.AuditFields.CreatedBy] != DBNull.Value ? (int?)Convert.ToInt32(row[SystemConstants.AuditFields.CreatedBy]) : null,
                CreatedByName = dt.Columns.Contains("CreatedByName") && row["CreatedByName"] != DBNull.Value ? row["CreatedByName"].ToString() : string.Empty,
                CreatedAt = dt.Columns.Contains(SystemConstants.AuditFields.CreatedAt) && row[SystemConstants.AuditFields.CreatedAt] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row[SystemConstants.AuditFields.CreatedAt]) : null,
                UpdatedBy = dt.Columns.Contains(SystemConstants.AuditFields.UpdatedBy) && row[SystemConstants.AuditFields.UpdatedBy] != DBNull.Value ? (int?)Convert.ToInt32(row[SystemConstants.AuditFields.UpdatedBy]) : null,
                UpdatedByName = dt.Columns.Contains("UpdatedByName") && row["UpdatedByName"] != DBNull.Value ? row["UpdatedByName"].ToString() : string.Empty,
                UpdatedAt = dt.Columns.Contains(SystemConstants.AuditFields.UpdatedAt) && row[SystemConstants.AuditFields.UpdatedAt] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row[SystemConstants.AuditFields.UpdatedAt]) : null
            };
        }

        public async Task<DataTable> GetSupplierCurrenciesAsync(string accountId)
        {
            string query = $@"
                SELECT Cur_ID,
                       ISNULL(Is_Default, 0) AS Is_Default,
                       ISNULL(Is_Frozen, 0) AS Is_Frozen,
                       ISNULL(Is_Active, 0) AS Is_Active
                FROM {SystemConstants.Tables.Account_Allowed_Currencies}
                WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID";

            return await DatabaseHelper.GetTableAsync(query, new[] { new SqlParameter("@AccID", accountId?.Trim() ?? string.Empty) });
        }

        public async Task<(bool Exists, byte[] RowVersion, string AccId)> GetSupplierConcurrencyStateAsync(string supplierId)
        {
            if (string.IsNullOrWhiteSpace(supplierId))
                return (false, null, string.Empty);

            string sql = $@"
                SELECT RowVersion, ISNULL({SystemConstants.Columns.Acc_ID}, '') AS Acc_ID
                FROM {SystemConstants.Tables.Suppliers}
                WHERE {SystemConstants.Columns.Supp_ID} = @SuppID
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[] { new SqlParameter("@SuppID", supplierId.Trim()) });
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

        public static string BuildSupplierAuditSummary(SupplierSaveModel model)
        {
            if (model == null) return string.Empty;

            var sb = new StringBuilder();
            sb.Append($"كود المورد: {model.SuppId} | الاسم: {model.SuppName} | الحساب: {model.AccId}");
            sb.Append($" | الأب: {(string.IsNullOrWhiteSpace(model.ParentAccId) ? "-" : model.ParentAccId)}");
            sb.Append($" | الهاتف: {(string.IsNullOrWhiteSpace(model.SuppPhone) ? "-" : model.SuppPhone)}");
            sb.Append($" | العنوان: {(string.IsNullOrWhiteSpace(model.SuppAddress) ? "-" : model.SuppAddress)}");
            sb.Append($" | مزارع: {(model.IsFarmer ? "نعم" : "لا")}");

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
        /// فحص كافة الجداول الفعلية المرتبطة بالمورد/المزارع وحسابه المالي قبل الحذف
        /// </summary>
        public async Task<(bool CanDelete, string BlockingReason)> CheckSupplierDeleteDependenciesAsync(
            string suppId, string accId, SqlTransaction trans = null)
        {
            if (string.IsNullOrWhiteSpace(suppId))
                return (false, "رقم المورد غير محدد.");

            string cleanSuppId = suppId.Trim();
            string cleanAccId = accId?.Trim() ?? string.Empty;

            // 1. فحص ارتباطات المورد/المزارع في الحمولات وفواتير المزارعين والمزاد والمشتريات
            object opsObj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT
                    (SELECT COUNT(1) FROM {SystemConstants.Tables.Shipment_Receipt_Details} WHERE RTRIM({SystemConstants.Columns.Farmer_ID}) = @SuppID) +
                    (SELECT COUNT(1) FROM Farmer_Invoices_Header WHERE RTRIM({SystemConstants.Columns.Farmer_ID}) = @SuppID AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0) +
                    (SELECT COUNT(1) FROM Auction_Receipt_Headers WHERE RTRIM({SystemConstants.Columns.Farmer_ID}) = @SuppID) +
                    (SELECT COUNT(1) FROM Auction_Buyer_Invoices_Details WHERE RTRIM({SystemConstants.Columns.Farmer_ID}) = @SuppID) +
                    (SELECT COUNT(1) FROM Invoice_Header WHERE RTRIM({SystemConstants.Columns.Supp_ID}) = @SuppID)",
                new[] { new SqlParameter("@SuppID", cleanSuppId) }, trans);

            if (opsObj != null && opsObj != DBNull.Value && Convert.ToInt32(opsObj) > 0)
                return (false, "منع أمني: لا يمكن حذف هذا المورد/المزارع لارتباطه بحمولات أو فواتير مسجلة في النظام.");

            // 2. فحص ارتباطات الحساب المالي المرتبط بالمورد (قيود، دفتر أستاذ، سندات قبض/صرف، قيود يدوية)
            if (!string.IsNullOrWhiteSpace(cleanAccId))
            {
                object finObj = await DatabaseHelper.ExecuteScalarAsync($@"
                    SELECT
                        (SELECT COUNT(1) FROM {SystemConstants.Tables.Journal_Details} WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID) +
                        (SELECT COUNT(1) FROM {SystemConstants.Tables.System_Ledger} WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID) +
                        (SELECT COUNT(1) FROM Cash_Vouchers WHERE RTRIM(Box_Acc_ID) = @AccID) +
                        (SELECT COUNT(1) FROM Cash_Voucher_Details WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID) +
                        (SELECT COUNT(1) FROM Manual_Journal_Voucher_Details WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID)",
                    new[] { new SqlParameter("@AccID", cleanAccId) }, trans);

                if (finObj != null && finObj != DBNull.Value && Convert.ToInt32(finObj) > 0)
                    return (false, "منع أمني: لا يمكن حذف هذا المورد لارتباط حسابه المالي بقيود أو سندات قبض/صرف مسجلة.");
            }

            return (true, string.Empty);
        }

        public async Task<bool> ExecuteDeleteAsync(string suppId, string accId, int userId, SqlTransaction trans)
        {
            string cleanSuppId = suppId?.Trim() ?? string.Empty;
            string cleanAccId = accId?.Trim() ?? string.Empty;

            var check = await CheckSupplierDeleteDependenciesAsync(cleanSuppId, cleanAccId, trans);
            if (!check.CanDelete)
                throw new InvalidOperationException(check.BlockingReason);

            // استخدام الأعمدة الفعلية لجدول Suppliers (Updated_By / Updated_At لعدم وجود Deleted_By / Deleted_At)
            string updateSupp = $@"
                UPDATE {SystemConstants.Tables.Suppliers}
                SET {SystemConstants.Columns.Is_Deleted} = 1,
                    {SystemConstants.AuditFields.UpdatedBy} = @UserId,
                    {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                WHERE {SystemConstants.Columns.Supp_ID} = @SuppID
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0";

            int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(updateSupp, new[]
            {
                new SqlParameter("@SuppID", cleanSuppId),
                new SqlParameter("@UserId", userId > 0 ? (object)userId : DBNull.Value)
            }, trans);

            if (rowsAffected == 0)
                throw new InvalidOperationException("تم حذف هذا المورد مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.");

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
                    new SqlParameter("@UserId", userId > 0 ? (object)userId : DBNull.Value)
                }, trans);
            }

            return true;
        }

        #endregion

        #region الحفظ الذري الموحد (ACID + RowVersion + UPDLOCK + وراثة الحساب الأب)

        public async Task<(string SuppId, string AccId)> SaveSupplierTransactionAsync(
            SupplierSaveModel model,
            bool isNew,
            bool allowAutoNextSuppId,
            bool allowAutoNextAccId,
            SqlTransaction trans)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            string cleanSuppId = model.SuppId?.Trim() ?? string.Empty;
            string cleanName = model.SuppName?.Trim() ?? string.Empty;
            string cleanPhone = model.SuppPhone?.Trim() ?? string.Empty;
            string cleanAddress = model.SuppAddress?.Trim() ?? string.Empty;
            string cleanAccId = model.AccId?.Trim() ?? string.Empty;
            string cleanParentId = model.ParentAccId?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cleanSuppId))
                throw new InvalidOperationException("يرجى تحديد رقم المورد.");
            if (string.IsNullOrWhiteSpace(cleanName))
                throw new InvalidOperationException("يرجى إدخال اسم المورد.");
            if (string.IsNullOrWhiteSpace(cleanAccId))
                throw new InvalidOperationException("يرجى تحديد رقم الحساب المالي للمورد.");

            // منع تكرار اسم مورد نشط بنفس الاسم تماماً
            object dupNameObj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT COUNT(1)
                FROM {SystemConstants.Tables.Suppliers} WITH (UPDLOCK, HOLDLOCK)
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  AND LTRIM(RTRIM({SystemConstants.Columns.Supp_Name})) = @Name
                  AND (@IsNew = 1 OR {SystemConstants.Columns.Supp_ID} <> @SuppID)",
                new[]
                {
                    new SqlParameter("@Name", cleanName),
                    new SqlParameter("@IsNew", isNew ? 1 : 0),
                    new SqlParameter("@SuppID", cleanSuppId)
                }, trans);

            if (dupNameObj != null && dupNameObj != DBNull.Value && Convert.ToInt32(dupNameObj) > 0)
                throw new InvalidOperationException($"يوجد مورد/مزارع نشط مسجل مسبقاً باسم [{cleanName}]. يرجى التمييز بين الاسمين منعاً لتداخل الحسابات.");

            if (isNew)
            {
                if (string.IsNullOrWhiteSpace(cleanParentId))
                    throw new InvalidOperationException("يرجى اختيار الحساب الأب للمورد أولاً.");

                // قراءة خصائص الحساب الأب لوراثة الطبيعة ونوع التقرير والمستوى بدقة (دون قيم صلبة خاطئة)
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

                // 1. حماية ذرية ضد تكرار Supp_ID عند الإضافة المتزامنة
                object dupSuppObj = await DatabaseHelper.ExecuteScalarAsync(
                    $"SELECT COUNT(1) FROM {SystemConstants.Tables.Suppliers} WITH (UPDLOCK, HOLDLOCK) WHERE {SystemConstants.Columns.Supp_ID} = @SuppID",
                    new[] { new SqlParameter("@SuppID", cleanSuppId) }, trans);

                if (dupSuppObj != null && dupSuppObj != DBNull.Value && Convert.ToInt32(dupSuppObj) > 0)
                {
                    if (allowAutoNextSuppId)
                    {
                        cleanSuppId = await GetNextSupplierIdAsync(trans);
                        model.SuppId = cleanSuppId;
                    }
                    else
                    {
                        throw new InvalidOperationException($"كود المورد [{cleanSuppId}] مسجل مسبقاً. يرجى اختيار كود آخر.");
                    }
                }

                // 2. حماية ذرية ضد تكرار Acc_ID عند الإضافة المتزامنة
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

                // 3. إنشاء الحساب الفرعي في الدليل المحاسبي بخصائص موروثة من الأب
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

                // 4. إنشاء بطاقة المورد
                string suppSql = $@"
                    INSERT INTO {SystemConstants.Tables.Suppliers}
                    ({SystemConstants.Columns.Supp_ID}, {SystemConstants.Columns.Supp_Name}, {SystemConstants.Columns.Supp_Phone},
                     {SystemConstants.Columns.Supp_Address}, {SystemConstants.Columns.Acc_ID}, {SystemConstants.Columns.Is_Farmer},
                     {SystemConstants.Columns.Is_Deleted}, {SystemConstants.AuditFields.CreatedBy}, {SystemConstants.AuditFields.CreatedAt})
                    VALUES
                    (@ID, @Name, @Phone, @Address, @AccID, @IsFarmer, 0, @UserId, GETDATE())";

                await DatabaseHelper.ExecuteNonQueryAsync(suppSql, new[]
                {
                    new SqlParameter("@ID", cleanSuppId),
                    new SqlParameter("@Name", cleanName),
                    new SqlParameter("@Phone", string.IsNullOrWhiteSpace(cleanPhone) ? (object)DBNull.Value : cleanPhone),
                    new SqlParameter("@Address", string.IsNullOrWhiteSpace(cleanAddress) ? (object)DBNull.Value : cleanAddress),
                    new SqlParameter("@AccID", cleanAccId),
                    new SqlParameter("@IsFarmer", model.IsFarmer),
                    new SqlParameter("@UserId", model.UserId > 0 ? (object)model.UserId : DBNull.Value)
                }, trans);
            }
            else
            {
                // تحديث بطاقة المورد مع فحص RowVersion
                string updateSupp = $@"
                    UPDATE {SystemConstants.Tables.Suppliers}
                    SET {SystemConstants.Columns.Supp_Name} = @Name,
                        {SystemConstants.Columns.Supp_Phone} = @Phone,
                        {SystemConstants.Columns.Supp_Address} = @Address,
                        {SystemConstants.Columns.Is_Farmer} = @IsFarmer,
                        {SystemConstants.AuditFields.UpdatedBy} = @UserId,
                        {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                    WHERE {SystemConstants.Columns.Supp_ID} = @ID
                      AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                      AND RowVersion = @OldRowVersion";

                int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(updateSupp, new[]
                {
                    new SqlParameter("@Name", cleanName),
                    new SqlParameter("@Phone", string.IsNullOrWhiteSpace(cleanPhone) ? (object)DBNull.Value : cleanPhone),
                    new SqlParameter("@Address", string.IsNullOrWhiteSpace(cleanAddress) ? (object)DBNull.Value : cleanAddress),
                    new SqlParameter("@IsFarmer", model.IsFarmer),
                    new SqlParameter("@ID", cleanSuppId),
                    new SqlParameter("@UserId", model.UserId > 0 ? (object)model.UserId : DBNull.Value),
                    new SqlParameter("@OldRowVersion", SqlDbType.Timestamp) { Value = model.RowVersion ?? (object)DBNull.Value }
                }, trans);

                if (rowsAffected == 0)
                {
                    object existsObj = await DatabaseHelper.ExecuteScalarAsync(
                        $"SELECT COUNT(1) FROM {SystemConstants.Tables.Suppliers} WHERE {SystemConstants.Columns.Supp_ID} = @ID AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0",
                        new[] { new SqlParameter("@ID", cleanSuppId) }, trans);

                    bool stillExists = existsObj != null && existsObj != DBNull.Value && Convert.ToInt32(existsObj) > 0;
                    if (!stillExists)
                        throw new InvalidOperationException("تضارب بيانات: تم حذف هذا المورد من شاشة أخرى أو من قِبل مستخدم آخر. يرجى التراجع وإعادة المحاولة.");

                    throw new InvalidOperationException("تضارب بيانات: تم تعديل بيانات هذا المورد من قِبل مستخدم آخر أثناء استعراضك له. يرجى التراجع وتحديث البيانات.");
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

            // مزامنة العملات المسموحة للحساب المالي للمورد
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

            return (cleanSuppId, cleanAccId);
        }

        #endregion
    }
}