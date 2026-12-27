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
    public class ItemRepository
    {
        #region الاستعلامات الأساسية والبحث والتزامن

        public string GetItemsSearchQuery()
        {
            return $@"
                SELECT I.{SystemConstants.Columns.Item_ID} AS [رقم الصنف],
                       I.{SystemConstants.Columns.Item_Name} AS [اسم الصنف],
                       ISNULL(U.{SystemConstants.Columns.Unit_Name}, N'') AS [الوحدة الأساسية],
                       ISNULL(I.{SystemConstants.Columns.Default_Price}, 0) AS [السعر الافتراضي]
                FROM {SystemConstants.Tables.Items} I
                LEFT JOIN {SystemConstants.Tables.Units} U ON I.{SystemConstants.Columns.Base_Unit_ID} = U.{SystemConstants.Columns.Unit_ID}
                WHERE ISNULL(I.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY I.{SystemConstants.Columns.Item_ID}";
        }

        public string GetUnitsSearchQuery()
        {
            return $@"
                SELECT {SystemConstants.Columns.Unit_ID} AS [رقم الوحدة],
                       {SystemConstants.Columns.Unit_Name} AS [اسم الوحدة]
                FROM {SystemConstants.Tables.Units}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY {SystemConstants.Columns.Unit_ID}";
        }

        public async Task<DataTable> GetAllActiveItemsAsync()
        {
            string query = $@"
                SELECT I.{SystemConstants.Columns.Item_ID}, 
                       I.{SystemConstants.Columns.Item_Name}, 
                       U.{SystemConstants.Columns.Unit_Name} AS Base_Unit_Name,
                       I.{SystemConstants.Columns.Default_Price},
                       (ISNULL(C.Full_Name, C.Username) + ISNULL(' | ' + FORMAT(I.{SystemConstants.Columns.Created_At}, 'yyyy/MM/dd hh:mm tt'), '')) AS CreatedInfo,
                       (ISNULL(M.Full_Name, M.Username) + ISNULL(' | ' + FORMAT(I.{SystemConstants.Columns.Updated_At}, 'yyyy/MM/dd hh:mm tt'), '')) AS UpdatedInfo
                FROM {SystemConstants.Tables.Items} I
                LEFT JOIN {SystemConstants.Tables.Units} U ON I.{SystemConstants.Columns.Base_Unit_ID} = U.{SystemConstants.Columns.Unit_ID}
                LEFT JOIN Users C ON I.{SystemConstants.Columns.Created_By} = C.User_ID
                LEFT JOIN Users M ON I.{SystemConstants.Columns.Updated_By} = M.User_ID
                WHERE ISNULL(I.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY I.{SystemConstants.Columns.Item_ID}";

            return await DatabaseHelper.GetTableAsync(query, null);
        }

        public async Task<DataTable> GetItemByIdAsync(int itemId)
        {
            string query = $@"
                SELECT I.*, 
                       ISNULL(C.Full_Name, C.Username) AS CreatedByName,
                       ISNULL(M.Full_Name, M.Username) AS UpdatedByName
                FROM {SystemConstants.Tables.Items} I
                LEFT JOIN Users C ON I.{SystemConstants.Columns.Created_By} = C.User_ID
                LEFT JOIN Users M ON I.{SystemConstants.Columns.Updated_By} = M.User_ID
                WHERE I.{SystemConstants.Columns.Item_ID} = @ID
                  AND ISNULL(I.{SystemConstants.Columns.Is_Deleted}, 0) = 0";

            return await DatabaseHelper.GetTableAsync(query, new[] { new SqlParameter("@ID", SqlDbType.Int) { Value = itemId } });
        }

        public async Task<ItemDetailsDto> GetItemDetailsDtoAsync(int itemId)
        {
            DataTable dt = await GetItemByIdAsync(itemId);
            if (dt == null || dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            return new ItemDetailsDto
            {
                ItemId = row[SystemConstants.Columns.Item_ID] != DBNull.Value ? Convert.ToInt32(row[SystemConstants.Columns.Item_ID]) : 0,
                ItemName = row[SystemConstants.Columns.Item_Name] != DBNull.Value ? row[SystemConstants.Columns.Item_Name].ToString() : string.Empty,
                BaseUnitId = dt.Columns.Contains(SystemConstants.Columns.Base_Unit_ID) && row[SystemConstants.Columns.Base_Unit_ID] != DBNull.Value ? (int?)Convert.ToInt32(row[SystemConstants.Columns.Base_Unit_ID]) : null,
                DefaultPrice = dt.Columns.Contains(SystemConstants.Columns.Default_Price) && row[SystemConstants.Columns.Default_Price] != DBNull.Value ? Convert.ToDecimal(row[SystemConstants.Columns.Default_Price]) : 0m,
                RowVersion = dt.Columns.Contains("RowVersion") && row["RowVersion"] != DBNull.Value ? (byte[])row["RowVersion"] : null,
                CreatedBy = dt.Columns.Contains(SystemConstants.Columns.Created_By) && row[SystemConstants.Columns.Created_By] != DBNull.Value ? (int?)Convert.ToInt32(row[SystemConstants.Columns.Created_By]) : null,
                CreatedByName = dt.Columns.Contains("CreatedByName") && row["CreatedByName"] != DBNull.Value ? row["CreatedByName"].ToString() : string.Empty,
                CreatedAt = dt.Columns.Contains(SystemConstants.Columns.Created_At) && row[SystemConstants.Columns.Created_At] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row[SystemConstants.Columns.Created_At]) : null,
                UpdatedBy = dt.Columns.Contains(SystemConstants.Columns.Updated_By) && row[SystemConstants.Columns.Updated_By] != DBNull.Value ? (int?)Convert.ToInt32(row[SystemConstants.Columns.Updated_By]) : null,
                UpdatedByName = dt.Columns.Contains("UpdatedByName") && row["UpdatedByName"] != DBNull.Value ? row["UpdatedByName"].ToString() : string.Empty,
                UpdatedAt = dt.Columns.Contains(SystemConstants.Columns.Updated_At) && row[SystemConstants.Columns.Updated_At] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row[SystemConstants.Columns.Updated_At]) : null
            };
        }

        public async Task<DataTable> GetUnitsForDropdownAsync()
        {
            string query = $@"
                SELECT {SystemConstants.Columns.Unit_ID}, {SystemConstants.Columns.Unit_Name}
                FROM {SystemConstants.Tables.Units}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY {SystemConstants.Columns.Unit_ID}";

            return await DatabaseHelper.GetTableAsync(query, null);
        }

        public async Task<List<UnitLookupDto>> GetUnitLookupsForDropdownAsync()
        {
            DataTable dt = await GetUnitsForDropdownAsync();
            var list = new List<UnitLookupDto>();
            if (dt == null || dt.Rows.Count == 0)
                return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new UnitLookupDto
                {
                    Unit_ID = row[SystemConstants.Columns.Unit_ID] != DBNull.Value ? Convert.ToInt32(row[SystemConstants.Columns.Unit_ID]) : 0,
                    Unit_Name = row[SystemConstants.Columns.Unit_Name] != DBNull.Value ? row[SystemConstants.Columns.Unit_Name].ToString() : string.Empty
                });
            }

            return list;
        }

        public async Task<DataTable> GetUnitByNameAsync(string unitName)
        {
            if (string.IsNullOrWhiteSpace(unitName)) return new DataTable();

            string query = $@"
                SELECT TOP 1 {SystemConstants.Columns.Unit_ID}, {SystemConstants.Columns.Unit_Name}
                FROM {SystemConstants.Tables.Units}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  AND LTRIM(RTRIM({SystemConstants.Columns.Unit_Name})) = @UnitName";

            return await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@UnitName", SqlDbType.NVarChar, 100) { Value = unitName.Trim() }
            });
        }

        public async Task<UnitLookupDto> GetUnitLookupByNameAsync(string unitName)
        {
            if (string.IsNullOrWhiteSpace(unitName)) return null;

            DataTable dt = await GetUnitByNameAsync(unitName);
            if (dt == null || dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            return new UnitLookupDto
            {
                Unit_ID = row[SystemConstants.Columns.Unit_ID] != DBNull.Value ? Convert.ToInt32(row[SystemConstants.Columns.Unit_ID]) : 0,
                Unit_Name = row[SystemConstants.Columns.Unit_Name] != DBNull.Value ? row[SystemConstants.Columns.Unit_Name].ToString() : string.Empty
            };
        }

        public async Task<(bool Exists, byte[] RowVersion)> GetItemConcurrencyStateAsync(int itemId)
        {
            if (itemId <= 0) return (false, null);

            string sql = $@"
                SELECT RowVersion
                FROM {SystemConstants.Tables.Items}
                WHERE {SystemConstants.Columns.Item_ID} = @ID
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[] { new SqlParameter("@ID", SqlDbType.Int) { Value = itemId } });
            if (dt == null || dt.Rows.Count == 0)
                return (false, null);

            byte[] rv = dt.Rows[0]["RowVersion"] != DBNull.Value ? (byte[])dt.Rows[0]["RowVersion"] : null;
            return (true, rv);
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

        public static string BuildItemAuditSummary(ItemSaveModel model)
        {
            if (model == null) return string.Empty;

            var sb = new StringBuilder();
            sb.Append($"رقم الصنف: {model.ItemId} | الاسم: {model.ItemName} | الوحدة الأساسية: {model.BaseUnitId} ({model.BaseUnitName}) | السعر: {model.DefaultPrice:N2}");

            if (model.Units != null && model.Units.Count > 0)
            {
                sb.Append(" || العبوات: ");
                for (int i = 0; i < model.Units.Count; i++)
                {
                    var u = model.Units[i];
                    if (i > 0) sb.Append(" ; ");
                    sb.Append($"[{u.UnitId}-{u.UnitName}|معامل:{u.ConversionFactor:G29}|سعر:{u.SalesPrice:N2}|باركود:{(string.IsNullOrWhiteSpace(u.Barcode) ? "-" : u.Barcode)}|بيع:{(u.IsDefaultSale ? "نعم" : "لا")}|شراء:{(u.IsDefaultPurchase ? "نعم" : "لا")}|الحالة:{(u.IsActive ? "نشط" : "موقوف")}]");
                }
            }

            return sb.ToString();
        }

        #endregion

        #region الفحص السيادي للارتباطات والحذف الآمن (ACID)

        public async Task<(bool CanDelete, string BlockingReason)> CheckItemDeleteDependenciesAsync(int itemId, SqlTransaction trans = null)
        {
            if (itemId <= 0)
                return (false, "رقم الصنف غير محدد.");

            // 1. فحص الأرصدة المخزنية الفعلية
            object balObj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT COUNT(1)
                FROM {SystemConstants.Tables.Item_Balances}
                WHERE {SystemConstants.Columns.Item_ID} = @ItemID
                  AND ISNULL({SystemConstants.Columns.Quantity}, 0) <> 0",
                new[] { new SqlParameter("@ItemID", SqlDbType.Int) { Value = itemId } }, trans);

            if (balObj != null && balObj != DBNull.Value && Convert.ToInt32(balObj) > 0)
                return (false, "منع أمني: لا يمكن حذف هذا الصنف لوجود رصيد مخزني فعلي له في المخازن.");

            // 2. فحص استخدام الصنف في الحمولات وفواتير المزارعين والمزاد والفواتير العامة
            object usageObj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT
                    (SELECT COUNT(1) FROM {SystemConstants.Tables.Shipment_Receipt_Details} WHERE {SystemConstants.Columns.Item_ID} = @ItemID) +
                    (SELECT COUNT(1) FROM Farmer_Invoices_Details WHERE {SystemConstants.Columns.Item_ID} = @ItemID) +
                    (SELECT COUNT(1) FROM Auction_Sales_Details WHERE {SystemConstants.Columns.Item_ID} = @ItemID) +
                    (SELECT COUNT(1) FROM Auction_Buyer_Invoices_Details WHERE {SystemConstants.Columns.Item_ID} = @ItemID) +
                    (SELECT COUNT(1) FROM Invoice_Details WHERE {SystemConstants.Columns.Item_ID} = @ItemID)",
                new[] { new SqlParameter("@ItemID", SqlDbType.Int) { Value = itemId } }, trans);

            if (usageObj != null && usageObj != DBNull.Value && Convert.ToInt32(usageObj) > 0)
                return (false, "منع أمني: لا يمكن حذف هذا الصنف لارتباطه بحمولات أو فواتير أو مبيعات سابقة.\nيمكنك إيقاف عبواته لمنع التعامل معه مستقبلاً.");

            return (true, string.Empty);
        }

        public async Task<bool> IsItemUnitUsedInTransactionsAsync(int itemId, int unitId, SqlTransaction trans = null)
        {
            if (itemId <= 0 || unitId <= 0) return false;

            object usageObj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT
                    (SELECT COUNT(1) FROM {SystemConstants.Tables.Shipment_Receipt_Details} WHERE {SystemConstants.Columns.Item_ID} = @ItemID AND {SystemConstants.Columns.Unit_ID} = @UnitID) +
                    (SELECT COUNT(1) FROM Farmer_Invoices_Details WHERE {SystemConstants.Columns.Item_ID} = @ItemID AND {SystemConstants.Columns.Unit_ID} = @UnitID) +
                    (SELECT COUNT(1) FROM Auction_Sales_Details WHERE {SystemConstants.Columns.Item_ID} = @ItemID AND {SystemConstants.Columns.Unit_ID} = @UnitID) +
                    (SELECT COUNT(1) FROM Auction_Buyer_Invoices_Details WHERE {SystemConstants.Columns.Item_ID} = @ItemID AND {SystemConstants.Columns.Unit_ID} = @UnitID) +
                    (SELECT COUNT(1) FROM Invoice_Details WHERE {SystemConstants.Columns.Item_ID} = @ItemID AND {SystemConstants.Columns.Unit_ID} = @UnitID)",
                new[]
                {
                    new SqlParameter("@ItemID", SqlDbType.Int) { Value = itemId },
                    new SqlParameter("@UnitID", SqlDbType.Int) { Value = unitId }
                }, trans);

            return usageObj != null && usageObj != DBNull.Value && Convert.ToInt32(usageObj) > 0;
        }

        public async Task<bool> DeleteItemAsync(int itemId, int userId, SqlTransaction trans)
        {
            var check = await CheckItemDeleteDependenciesAsync(itemId, trans);
            if (!check.CanDelete)
                throw new InvalidOperationException(check.BlockingReason);

            // مطابقة الأعمدة الفعلية لجدول Items (Updated_By / Updated_At لعدم وجود Deleted_By / Deleted_At)
            string query = $@"
                UPDATE {SystemConstants.Tables.Items}
                SET {SystemConstants.Columns.Is_Deleted} = 1,
                    {SystemConstants.Columns.Updated_By} = @UserId,
                    {SystemConstants.Columns.Updated_At} = GETDATE()
                WHERE {SystemConstants.Columns.Item_ID} = @ID
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0";

            int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(query, new[]
            {
                new SqlParameter("@ID", SqlDbType.Int) { Value = itemId },
                new SqlParameter("@UserId", SqlDbType.Int) { Value = userId > 0 ? (object)userId : DBNull.Value }
            }, trans);

            if (rowsAffected == 0)
                throw new InvalidOperationException("تم حذف هذا الصنف مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.");

            // إيقاف جميع عبوات الصنف المحذوف لمنع ظهورها في أي شاشة أخرى
            await DatabaseHelper.ExecuteNonQueryAsync(
                $"UPDATE {SystemConstants.Tables.Item_Units} SET Is_Active = 0 WHERE {SystemConstants.Columns.Item_ID} = @ID",
                new[] { new SqlParameter("@ID", SqlDbType.Int) { Value = itemId } }, trans);

            return true;
        }

        #endregion

        #region الحفظ الذري الموحد للصنف والعبوات (ACID + RowVersion + Barcode Check)

        public async Task<int> SaveItemWithUnitsTransactionAsync(ItemSaveModel model, bool isNew, SqlTransaction trans)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));

            string cleanName = model.ItemName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(cleanName))
                throw new InvalidOperationException("يجب إدخال اسم الصنف.");
            if (model.BaseUnitId <= 0)
                throw new InvalidOperationException("يجب اختيار الوحدة الأساسية للصنف.");
            if (model.DefaultPrice < 0m)
                throw new InvalidOperationException("لا يمكن أن يكون سعر الصنف قيمة سالبة.");

            // 1. منع تكرار اسم صنف نشط بنفس الاسم (حماية ذرية)
            object dupNameObj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT COUNT(1)
                FROM {SystemConstants.Tables.Items} WITH (UPDLOCK, HOLDLOCK)
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  AND LTRIM(RTRIM({SystemConstants.Columns.Item_Name})) = @Name
                  AND (@IsNew = 1 OR {SystemConstants.Columns.Item_ID} <> @ID)",
                new[]
                {
                    new SqlParameter("@Name", SqlDbType.NVarChar, 200) { Value = cleanName },
                    new SqlParameter("@IsNew", SqlDbType.Int) { Value = isNew ? 1 : 0 },
                    new SqlParameter("@ID", SqlDbType.Int) { Value = model.ItemId }
                }, trans);

            if (dupNameObj != null && dupNameObj != DBNull.Value && Convert.ToInt32(dupNameObj) > 0)
                throw new InvalidOperationException($"يوجد صنف نشط مسجّل مسبقاً باسم [{cleanName}]. يرجى اختيار اسم مميز.");

            // 2. فحص عدم تكرار الباركود مع أصناف أخرى نشطة
            if (model.Units != null)
            {
                var localBarcodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var u in model.Units)
                {
                    string bc = u.Barcode?.Trim() ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(bc)) continue;

                    if (!localBarcodes.Add(bc))
                        throw new InvalidOperationException($"الباركود [{bc}] مكرر في أكثر من عبوة داخل نفس الصنف.");

                    object dupBcObj = await DatabaseHelper.ExecuteScalarAsync($@"
                        SELECT TOP 1 I.{SystemConstants.Columns.Item_Name}
                        FROM {SystemConstants.Tables.Item_Units} IU WITH (UPDLOCK, HOLDLOCK)
                        INNER JOIN {SystemConstants.Tables.Items} I ON IU.{SystemConstants.Columns.Item_ID} = I.{SystemConstants.Columns.Item_ID}
                        WHERE ISNULL(I.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                          AND LTRIM(RTRIM(ISNULL(IU.Barcode, N''))) = @Barcode
                          AND (@IsNew = 1 OR IU.{SystemConstants.Columns.Item_ID} <> @ItemID)",
                        new[]
                        {
                            new SqlParameter("@Barcode", SqlDbType.NVarChar, 100) { Value = bc },
                            new SqlParameter("@IsNew", SqlDbType.Int) { Value = isNew ? 1 : 0 },
                            new SqlParameter("@ItemID", SqlDbType.Int) { Value = model.ItemId }
                        }, trans);

                    if (dupBcObj != null && dupBcObj != DBNull.Value)
                        throw new InvalidOperationException($"الباركود [{bc}] مستخدم مسبقاً للصنف [{dupBcObj}]. لا يمكن تكرار الباركود.");
                }
            }

            int savedItemId = model.ItemId;

            if (isNew)
            {
                string insertSql = $@"
                    INSERT INTO {SystemConstants.Tables.Items}
                    ({SystemConstants.Columns.Item_Name}, {SystemConstants.Columns.Base_Unit_ID}, {SystemConstants.Columns.Default_Price},
                     {SystemConstants.Columns.Created_By}, {SystemConstants.Columns.Created_At}, {SystemConstants.Columns.Is_Deleted})
                    VALUES (@Name, @UnitID, @Price, @UserId, GETDATE(), 0);
                    SELECT SCOPE_IDENTITY();";

                var pPrice = new SqlParameter("@Price", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = model.DefaultPrice };
                object insertedId = await DatabaseHelper.ExecuteScalarAsync(insertSql, new[]
                {
                    new SqlParameter("@Name", SqlDbType.NVarChar, 200) { Value = cleanName },
                    new SqlParameter("@UnitID", SqlDbType.Int) { Value = model.BaseUnitId },
                    pPrice,
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = model.UserId > 0 ? (object)model.UserId : DBNull.Value }
                }, trans);

                savedItemId = Convert.ToInt32(insertedId);
                model.ItemId = savedItemId;
            }
            else
            {
                // فحص حماية العبوات المستخدمة في حركات سابقة قبل تحديث الصنف والعبوات
                DataTable dtOldUnits = await DatabaseHelper.GetTableAsync($@"
                    SELECT IU.{SystemConstants.Columns.Unit_ID}, U.{SystemConstants.Columns.Unit_Name}, IU.Conversion_Factor
                    FROM {SystemConstants.Tables.Item_Units} IU
                    LEFT JOIN {SystemConstants.Tables.Units} U ON IU.{SystemConstants.Columns.Unit_ID} = U.{SystemConstants.Columns.Unit_ID}
                    WHERE IU.{SystemConstants.Columns.Item_ID} = @ItemID",
                    new[] { new SqlParameter("@ItemID", SqlDbType.Int) { Value = savedItemId } }, trans);

                var newUnitsMap = new Dictionary<int, ItemUnitModel>();
                if (model.Units != null)
                {
                    foreach (var u in model.Units)
                        newUnitsMap[u.UnitId] = u;
                }

                if (dtOldUnits != null)
                {
                    foreach (DataRow oldRow in dtOldUnits.Rows)
                    {
                        int oldUnitId = Convert.ToInt32(oldRow[SystemConstants.Columns.Unit_ID]);
                        string oldUnitName = oldRow[SystemConstants.Columns.Unit_Name]?.ToString() ?? oldUnitId.ToString();
                        decimal oldFactor = Convert.ToDecimal(oldRow["Conversion_Factor"]);

                        bool removed = !newUnitsMap.TryGetValue(oldUnitId, out var updatedUnit);
                        bool factorChanged = !removed && updatedUnit.ConversionFactor != oldFactor;

                        if ((removed || factorChanged) && await IsItemUnitUsedInTransactionsAsync(savedItemId, oldUnitId, trans))
                        {
                            if (removed)
                                throw new InvalidOperationException($"لا يمكن حذف الوحدة [{oldUnitName}] لارتباطها بحركات وفواتير سابقة؛ يمكنك التأشير على خيار «ايقاف» بدلاً من حذفها.");

                            throw new InvalidOperationException($"لا يمكن تغيير معامل التحويل للوحدة [{oldUnitName}] من ({oldFactor:G29}) إلى ({updatedUnit.ConversionFactor:G29}) لوجود حركات وفواتير مسجلة عليها مسبقاً.");
                        }
                    }
                }

                string updateSql = $@"
                    UPDATE {SystemConstants.Tables.Items}
                    SET {SystemConstants.Columns.Item_Name} = @Name,
                        {SystemConstants.Columns.Base_Unit_ID} = @UnitID,
                        {SystemConstants.Columns.Default_Price} = @Price,
                        {SystemConstants.Columns.Updated_By} = @UserId,
                        {SystemConstants.Columns.Updated_At} = GETDATE()
                    WHERE {SystemConstants.Columns.Item_ID} = @ID
                      AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                      AND RowVersion = @OldRowVersion";

                var pPrice = new SqlParameter("@Price", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = model.DefaultPrice };
                int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(updateSql, new[]
                {
                    new SqlParameter("@ID", SqlDbType.Int) { Value = savedItemId },
                    new SqlParameter("@Name", SqlDbType.NVarChar, 200) { Value = cleanName },
                    new SqlParameter("@UnitID", SqlDbType.Int) { Value = model.BaseUnitId },
                    pPrice,
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = model.UserId > 0 ? (object)model.UserId : DBNull.Value },
                    new SqlParameter("@OldRowVersion", SqlDbType.Timestamp) { Value = model.RowVersion ?? (object)DBNull.Value }
                }, trans);

                if (rowsAffected == 0)
                {
                    object existsObj = await DatabaseHelper.ExecuteScalarAsync(
                        $"SELECT COUNT(1) FROM {SystemConstants.Tables.Items} WHERE {SystemConstants.Columns.Item_ID} = @ID AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0",
                        new[] { new SqlParameter("@ID", SqlDbType.Int) { Value = savedItemId } }, trans);

                    bool stillExists = existsObj != null && existsObj != DBNull.Value && Convert.ToInt32(existsObj) > 0;
                    if (!stillExists)
                        throw new InvalidOperationException("تضارب بيانات: تم حذف هذا الصنف من شاشة أخرى أو من قِبل مستخدم آخر. يرجى التراجع.");

                    throw new InvalidOperationException("تضارب بيانات: تم تعديل هذا الصنف من قِبل مستخدم آخر أثناء استعراضك له. يرجى التراجع وتحديث البيانات.");
                }
            }

            // 3. مزامنة عبوات الصنف في Item_Units داخل نفس المعاملة
            await DatabaseHelper.ExecuteNonQueryAsync(
                $"DELETE FROM {SystemConstants.Tables.Item_Units} WHERE {SystemConstants.Columns.Item_ID} = @ItemId",
                new[] { new SqlParameter("@ItemId", SqlDbType.Int) { Value = savedItemId } }, trans);

            if (model.Units != null && model.Units.Count > 0)
            {
                string insertUnitSql = $@"
                    INSERT INTO {SystemConstants.Tables.Item_Units}
                    ({SystemConstants.Columns.Item_ID}, {SystemConstants.Columns.Unit_ID}, Conversion_Factor, Barcode, Sales_Price, Is_Default_Sale, Is_Default_Purchase, Is_Active)
                    VALUES
                    (@ItemId, @UnitId, @ConversionFactor, @Barcode, @SalesPrice, @IsDefaultSale, @IsDefaultPurchase, @IsActive)";

                foreach (var u in model.Units)
                {
                    string bc = u.Barcode?.Trim() ?? string.Empty;
                    var pFactor = new SqlParameter("@ConversionFactor", SqlDbType.Decimal) { Precision = 18, Scale = 4, Value = u.ConversionFactor };
                    var pSalePrice = new SqlParameter("@SalesPrice", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = u.SalesPrice };

                    await DatabaseHelper.ExecuteNonQueryAsync(insertUnitSql, new[]
                    {
                        new SqlParameter("@ItemId", SqlDbType.Int) { Value = savedItemId },
                        new SqlParameter("@UnitId", SqlDbType.Int) { Value = u.UnitId },
                        pFactor,
                        new SqlParameter("@Barcode", SqlDbType.NVarChar, 100) { Value = string.IsNullOrWhiteSpace(bc) ? (object)DBNull.Value : bc },
                        pSalePrice,
                        new SqlParameter("@IsDefaultSale", SqlDbType.Bit) { Value = u.IsDefaultSale },
                        new SqlParameter("@IsDefaultPurchase", SqlDbType.Bit) { Value = u.IsDefaultPurchase },
                        new SqlParameter("@IsActive", SqlDbType.Bit) { Value = u.IsActive }
                    }, trans);
                }
            }

            return savedItemId;
        }

        // توافق رجعي لأي شاشات قديمة تستدعي SaveItemAsync مباشرة
        public async Task<int> SaveItemAsync(int itemId, string itemName, int baseUnitId, decimal defaultPrice, int userId, bool isNew, SqlTransaction trans)
        {
            var pPrice = new SqlParameter("@Price", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = defaultPrice };

            if (isNew)
            {
                string sqlInsert = $@"
                    INSERT INTO {SystemConstants.Tables.Items}
                    ({SystemConstants.Columns.Item_Name}, {SystemConstants.Columns.Base_Unit_ID}, {SystemConstants.Columns.Default_Price},
                     {SystemConstants.Columns.Created_By}, {SystemConstants.Columns.Created_At}, {SystemConstants.Columns.Is_Deleted})
                    VALUES (@Name, @UnitID, @Price, @UserId, GETDATE(), 0);
                    SELECT SCOPE_IDENTITY();";

                object insertedId = await DatabaseHelper.ExecuteScalarAsync(sqlInsert, new[]
                {
                    new SqlParameter("@Name", SqlDbType.NVarChar, 200) { Value = itemName?.Trim() ?? string.Empty },
                    new SqlParameter("@UnitID", SqlDbType.Int) { Value = baseUnitId },
                    pPrice,
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = userId > 0 ? (object)userId : DBNull.Value }
                }, trans);

                return Convert.ToInt32(insertedId);
            }
            else
            {
                string sqlUpdate = $@"
                    UPDATE {SystemConstants.Tables.Items}
                    SET {SystemConstants.Columns.Item_Name} = @Name,
                        {SystemConstants.Columns.Base_Unit_ID} = @UnitID,
                        {SystemConstants.Columns.Default_Price} = @Price,
                        {SystemConstants.Columns.Updated_By} = @UserId,
                        {SystemConstants.Columns.Updated_At} = GETDATE()
                    WHERE {SystemConstants.Columns.Item_ID} = @ID";

                await DatabaseHelper.ExecuteNonQueryAsync(sqlUpdate, new[]
                {
                    new SqlParameter("@ID", SqlDbType.Int) { Value = itemId },
                    new SqlParameter("@Name", SqlDbType.NVarChar, 200) { Value = itemName?.Trim() ?? string.Empty },
                    new SqlParameter("@UnitID", SqlDbType.Int) { Value = baseUnitId },
                    pPrice,
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = userId > 0 ? (object)userId : DBNull.Value }
                }, trans);

                return itemId;
            }
        }

        #endregion

        #region إدارة عبوات الصنف (Item_Units)

        public async Task<DataTable> GetItemUnitsByItemIdAsync(int itemId)
        {
            string query = $@"
                SELECT IU.{SystemConstants.Columns.Item_ID},
                       IU.{SystemConstants.Columns.Unit_ID},
                       U.{SystemConstants.Columns.Unit_Name},
                       IU.Conversion_Factor,
                       IU.Barcode,
                       IU.Sales_Price,
                       IU.Is_Default_Sale,
                       IU.Is_Default_Purchase,
                       IU.Is_Active
                FROM {SystemConstants.Tables.Item_Units} IU
                INNER JOIN {SystemConstants.Tables.Units} U ON IU.{SystemConstants.Columns.Unit_ID} = U.{SystemConstants.Columns.Unit_ID}
                WHERE IU.{SystemConstants.Columns.Item_ID} = @ItemId
                ORDER BY IU.Conversion_Factor ASC, U.{SystemConstants.Columns.Unit_Name} ASC";

            return await DatabaseHelper.GetTableAsync(query, new[] { new SqlParameter("@ItemId", SqlDbType.Int) { Value = itemId } });
        }

        public async Task<List<ItemUnitModel>> GetItemUnitModelsByItemIdAsync(int itemId)
        {
            DataTable dt = await GetItemUnitsByItemIdAsync(itemId);
            var list = new List<ItemUnitModel>();
            if (dt == null || dt.Rows.Count == 0)
                return list;

            foreach (DataRow dr in dt.Rows)
            {
                list.Add(new ItemUnitModel
                {
                    UnitId = dr["Unit_ID"] != DBNull.Value ? Convert.ToInt32(dr["Unit_ID"]) : 0,
                    UnitName = dr["Unit_Name"] != DBNull.Value ? dr["Unit_Name"].ToString() : string.Empty,
                    ConversionFactor = dr["Conversion_Factor"] != DBNull.Value ? Convert.ToDecimal(dr["Conversion_Factor"]) : 1m,
                    Barcode = dr["Barcode"] != DBNull.Value ? dr["Barcode"].ToString() : string.Empty,
                    SalesPrice = dr["Sales_Price"] != DBNull.Value ? Convert.ToDecimal(dr["Sales_Price"]) : 0m,
                    IsDefaultSale = dr["Is_Default_Sale"] != DBNull.Value && Convert.ToBoolean(dr["Is_Default_Sale"]),
                    IsDefaultPurchase = dr["Is_Default_Purchase"] != DBNull.Value && Convert.ToBoolean(dr["Is_Default_Purchase"]),
                    IsActive = dr["Is_Active"] == DBNull.Value || Convert.ToBoolean(dr["Is_Active"])
                });
            }

            return list;
        }

        public async Task<bool> SaveItemUnitsAsync(int itemId, DataTable unitsTable, SqlTransaction transaction)
        {
            if (transaction == null || transaction.Connection == null)
                throw new ArgumentNullException(nameof(transaction));

            string deleteQuery = $"DELETE FROM {SystemConstants.Tables.Item_Units} WHERE {SystemConstants.Columns.Item_ID} = @ItemId";
            await DatabaseHelper.ExecuteNonQueryAsync(deleteQuery, new[] { new SqlParameter("@ItemId", SqlDbType.Int) { Value = itemId } }, transaction);

            if (unitsTable == null || unitsTable.Rows.Count == 0)
                return true;

            string insertQuery = $@"
                INSERT INTO {SystemConstants.Tables.Item_Units}
                ({SystemConstants.Columns.Item_ID}, {SystemConstants.Columns.Unit_ID}, Conversion_Factor, Barcode, Sales_Price, Is_Default_Sale, Is_Default_Purchase, Is_Active)
                VALUES
                (@ItemId, @UnitId, @ConversionFactor, @Barcode, @SalesPrice, @IsDefaultSale, @IsDefaultPurchase, @IsActive)";

            foreach (DataRow row in unitsTable.Rows)
            {
                int unitId = Convert.ToInt32(row["Unit_ID"]);
                decimal conversionFactor = Convert.ToDecimal(row["Conversion_Factor"]);
                string barcode = row["Barcode"] != DBNull.Value ? row["Barcode"].ToString().Trim() : string.Empty;
                decimal salesPrice = row["Sales_Price"] != DBNull.Value ? Convert.ToDecimal(row["Sales_Price"]) : 0m;
                bool isDefaultSale = row["Is_Default_Sale"] != DBNull.Value && Convert.ToBoolean(row["Is_Default_Sale"]);
                bool isDefaultPurchase = row["Is_Default_Purchase"] != DBNull.Value && Convert.ToBoolean(row["Is_Default_Purchase"]);
                bool isActive = row["Is_Active"] == DBNull.Value || Convert.ToBoolean(row["Is_Active"]);

                var pFactor = new SqlParameter("@ConversionFactor", SqlDbType.Decimal) { Precision = 18, Scale = 4, Value = conversionFactor };
                var pSalePrice = new SqlParameter("@SalesPrice", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = salesPrice };

                await DatabaseHelper.ExecuteNonQueryAsync(insertQuery, new[]
                {
                    new SqlParameter("@ItemId", SqlDbType.Int) { Value = itemId },
                    new SqlParameter("@UnitId", SqlDbType.Int) { Value = unitId },
                    pFactor,
                    new SqlParameter("@Barcode", SqlDbType.NVarChar, 100) { Value = string.IsNullOrWhiteSpace(barcode) ? (object)DBNull.Value : barcode },
                    pSalePrice,
                    new SqlParameter("@IsDefaultSale", SqlDbType.Bit) { Value = isDefaultSale },
                    new SqlParameter("@IsDefaultPurchase", SqlDbType.Bit) { Value = isDefaultPurchase },
                    new SqlParameter("@IsActive", SqlDbType.Bit) { Value = isActive }
                }, transaction);
            }

            return true;
        }

        #endregion

        #region المعالجات المخزنية اللحظية (تحديث الأرصدة - مطابقة لبنية Item_Balances الفعلية)

        public async Task<decimal> GetItemBalanceAsync(int itemId, int storeId, SqlTransaction transaction = null)
        {
            string query = $@"
                SELECT ISNULL({SystemConstants.Columns.Quantity}, 0)
                FROM {SystemConstants.Tables.Item_Balances}
                WHERE {SystemConstants.Columns.Item_ID} = @ItemId
                  AND {SystemConstants.Columns.Store_ID} = @StoreId";

            SqlParameter[] parameters =
            {
                new SqlParameter("@ItemId", SqlDbType.Int) { Value = itemId },
                new SqlParameter("@StoreId", SqlDbType.Int) { Value = storeId }
            };

            object result = transaction != null
                ? await DatabaseHelper.ExecuteScalarAsync(query, parameters, transaction)
                : await DatabaseHelper.ExecuteScalarAsync(query, parameters);

            return (result != null && result != DBNull.Value) ? Convert.ToDecimal(result) : 0m;
        }

        public async Task UpdateQuantityAsync(int itemId, int storeId, decimal quantity, string userId, string auditField, SqlTransaction transaction)
        {
            // مطابقة الأعمدة الفعلية لجدول Item_Balances (Balance_ID, Item_ID, Store_ID, Quantity) مع قفل ذري
            var pQty = new SqlParameter("@Qty", SqlDbType.Decimal) { Precision = 18, Scale = 4, Value = quantity };

            string updateQuery = $@"
                UPDATE {SystemConstants.Tables.Item_Balances} WITH (UPDLOCK, HOLDLOCK)
                SET {SystemConstants.Columns.Quantity} = ISNULL({SystemConstants.Columns.Quantity}, 0) + @Qty
                WHERE {SystemConstants.Columns.Item_ID} = @ItemId
                  AND {SystemConstants.Columns.Store_ID} = @StoreId";

            int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(updateQuery, new[]
            {
                pQty,
                new SqlParameter("@ItemId", SqlDbType.Int) { Value = itemId },
                new SqlParameter("@StoreId", SqlDbType.Int) { Value = storeId }
            }, transaction);

            if (rowsAffected == 0)
            {
                var pQtyIns = new SqlParameter("@Qty", SqlDbType.Decimal) { Precision = 18, Scale = 4, Value = quantity };
                string insertQuery = $@"
                    INSERT INTO {SystemConstants.Tables.Item_Balances}
                    ({SystemConstants.Columns.Item_ID}, {SystemConstants.Columns.Store_ID}, {SystemConstants.Columns.Quantity})
                    VALUES (@ItemId, @StoreId, @Qty)";

                await DatabaseHelper.ExecuteNonQueryAsync(insertQuery, new[]
                {
                    new SqlParameter("@ItemId", SqlDbType.Int) { Value = itemId },
                    new SqlParameter("@StoreId", SqlDbType.Int) { Value = storeId },
                    pQtyIns
                }, transaction);
            }
        }

        #endregion
    }
}