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
    public class UnitRepository
    {
        #region الاستعلامات الأساسية والبحث والتزامن

        public string GetUnitsSearchQuery()
        {
            return $@"
                SELECT {SystemConstants.Columns.Unit_ID} AS [رقم الوحدة],
                       {SystemConstants.Columns.Unit_Name} AS [اسم الوحدة],
                       ISNULL({SystemConstants.Columns.Conversion_Factor}, 1.0000) AS [معامل التحويل]
                FROM {SystemConstants.Tables.Units}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY {SystemConstants.Columns.Unit_ID}";
        }

        public async Task<DataTable> GetAllActiveUnitsAsync()
        {
            string query = $@"
                SELECT U.{SystemConstants.Columns.Unit_ID}, 
                       U.{SystemConstants.Columns.Unit_Name}, 
                       ISNULL(U.{SystemConstants.Columns.Conversion_Factor}, 1.0000) AS {SystemConstants.Columns.Conversion_Factor},
                       (ISNULL(C.Full_Name, C.Username) + ISNULL(' | ' + FORMAT(U.{SystemConstants.Columns.Created_At}, 'yyyy/MM/dd hh:mm tt'), '')) AS CreatedInfo,
                       (ISNULL(M.Full_Name, M.Username) + ISNULL(' | ' + FORMAT(U.{SystemConstants.Columns.Updated_At}, 'yyyy/MM/dd hh:mm tt'), '')) AS UpdatedInfo
                FROM {SystemConstants.Tables.Units} U
                LEFT JOIN Users C ON U.{SystemConstants.Columns.Created_By} = C.User_ID
                LEFT JOIN Users M ON U.{SystemConstants.Columns.Updated_By} = M.User_ID
                WHERE ISNULL(U.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY U.{SystemConstants.Columns.Unit_ID}";

            return await DatabaseHelper.GetTableAsync(query, null);
        }

        public async Task<List<UnitListItemDto>> GetAllActiveUnitDtosAsync()
        {
            DataTable dt = await GetAllActiveUnitsAsync();
            var list = new List<UnitListItemDto>();
            if (dt == null || dt.Rows.Count == 0)
                return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new UnitListItemDto
                {
                    Unit_ID = row[SystemConstants.Columns.Unit_ID] != DBNull.Value ? Convert.ToInt32(row[SystemConstants.Columns.Unit_ID]) : 0,
                    Unit_Name = row[SystemConstants.Columns.Unit_Name] != DBNull.Value ? row[SystemConstants.Columns.Unit_Name].ToString() : string.Empty,
                    Conversion_Factor = row[SystemConstants.Columns.Conversion_Factor] != DBNull.Value ? Convert.ToDecimal(row[SystemConstants.Columns.Conversion_Factor]) : 1.0000m,
                    CreatedInfo = dt.Columns.Contains("CreatedInfo") && row["CreatedInfo"] != DBNull.Value ? row["CreatedInfo"].ToString() : string.Empty,
                    UpdatedInfo = dt.Columns.Contains("UpdatedInfo") && row["UpdatedInfo"] != DBNull.Value ? row["UpdatedInfo"].ToString() : string.Empty
                });
            }

            return list;
        }

        public async Task<DataTable> GetUnitByIdAsync(int unitId)
        {
            string query = $@"
                SELECT U.*, 
                       ISNULL(C.Full_Name, C.Username) AS CreatedByName,
                       ISNULL(M.Full_Name, M.Username) AS UpdatedByName
                FROM {SystemConstants.Tables.Units} U
                LEFT JOIN Users C ON U.{SystemConstants.Columns.Created_By} = C.User_ID
                LEFT JOIN Users M ON U.{SystemConstants.Columns.Updated_By} = M.User_ID
                WHERE U.{SystemConstants.Columns.Unit_ID} = @ID
                  AND ISNULL(U.{SystemConstants.Columns.Is_Deleted}, 0) = 0";

            return await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@ID", SqlDbType.Int) { Value = unitId }
            });
        }

        public async Task<UnitDetailsDto> GetUnitDetailsDtoAsync(int unitId)
        {
            DataTable dt = await GetUnitByIdAsync(unitId);
            if (dt == null || dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            return new UnitDetailsDto
            {
                UnitId = row[SystemConstants.Columns.Unit_ID] != DBNull.Value ? Convert.ToInt32(row[SystemConstants.Columns.Unit_ID]) : 0,
                UnitName = row[SystemConstants.Columns.Unit_Name] != DBNull.Value ? row[SystemConstants.Columns.Unit_Name].ToString() : string.Empty,
                ConversionFactor = row[SystemConstants.Columns.Conversion_Factor] != DBNull.Value ? Convert.ToDecimal(row[SystemConstants.Columns.Conversion_Factor]) : 1.0000m,
                CreatedBy = dt.Columns.Contains(SystemConstants.Columns.Created_By) && row[SystemConstants.Columns.Created_By] != DBNull.Value ? (int?)Convert.ToInt32(row[SystemConstants.Columns.Created_By]) : null,
                CreatedByName = dt.Columns.Contains("CreatedByName") && row["CreatedByName"] != DBNull.Value ? row["CreatedByName"].ToString() : string.Empty,
                CreatedAt = dt.Columns.Contains(SystemConstants.Columns.Created_At) && row[SystemConstants.Columns.Created_At] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row[SystemConstants.Columns.Created_At]) : null,
                UpdatedBy = dt.Columns.Contains(SystemConstants.Columns.Updated_By) && row[SystemConstants.Columns.Updated_By] != DBNull.Value ? (int?)Convert.ToInt32(row[SystemConstants.Columns.Updated_By]) : null,
                UpdatedByName = dt.Columns.Contains("UpdatedByName") && row["UpdatedByName"] != DBNull.Value ? row["UpdatedByName"].ToString() : string.Empty,
                UpdatedAt = dt.Columns.Contains(SystemConstants.Columns.Updated_At) && row[SystemConstants.Columns.Updated_At] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row[SystemConstants.Columns.Updated_At]) : null,
                StateSignature = BuildStateSignatureFromRow(row)
            };
        }

        /// <summary>
        /// فحص حي لحالة الوحدة وبصمة بياناتها لمنع الكتابة الفوقية (بديل RowVersion لجدول Units)
        /// </summary>
        public async Task<(bool Exists, string StateSignature)> GetUnitConcurrencyStateAsync(int unitId, SqlTransaction trans = null)
        {
            if (unitId <= 0) return (false, string.Empty);

            string lockHint = trans != null ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;
            string sql = $@"
                SELECT {SystemConstants.Columns.Unit_ID},
                       {SystemConstants.Columns.Unit_Name},
                       ISNULL({SystemConstants.Columns.Conversion_Factor}, 1.0000) AS {SystemConstants.Columns.Conversion_Factor},
                       {SystemConstants.Columns.Updated_At},
                       {SystemConstants.Columns.Updated_By}
                FROM {SystemConstants.Tables.Units}{lockHint}
                WHERE {SystemConstants.Columns.Unit_ID} = @ID
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0";

            DataTable dt = await DatabaseHelper.GetTableAsync(
                sql,
                new[] { new SqlParameter("@ID", SqlDbType.Int) { Value = unitId } },
                trans);

            if (dt == null || dt.Rows.Count == 0)
                return (false, string.Empty);

            return (true, BuildStateSignatureFromRow(dt.Rows[0]));
        }

        public static string BuildStateSignatureFromRow(DataRow row)
        {
            if (row == null) return string.Empty;

            int id = row[SystemConstants.Columns.Unit_ID] != DBNull.Value
                ? Convert.ToInt32(row[SystemConstants.Columns.Unit_ID])
                : 0;
            string name = row[SystemConstants.Columns.Unit_Name]?.ToString()?.Trim() ?? string.Empty;
            decimal factor = row[SystemConstants.Columns.Conversion_Factor] != DBNull.Value
                ? Convert.ToDecimal(row[SystemConstants.Columns.Conversion_Factor])
                : 1.0000m;
            string updatedAt = (row.Table.Columns.Contains(SystemConstants.Columns.Updated_At) && row[SystemConstants.Columns.Updated_At] != DBNull.Value)
                ? Convert.ToDateTime(row[SystemConstants.Columns.Updated_At]).ToString("yyyyMMddHHmmssfff")
                : "NULL";
            string updatedBy = (row.Table.Columns.Contains(SystemConstants.Columns.Updated_By) && row[SystemConstants.Columns.Updated_By] != DBNull.Value)
                ? row[SystemConstants.Columns.Updated_By].ToString()
                : "NULL";

            return $"{id}|{name}|{factor:F4}|{updatedAt}|{updatedBy}";
        }

        public static string BuildUnitAuditSummary(UnitSaveModel model)
        {
            if (model == null) return string.Empty;
            return $"رقم الوحدة: {model.UnitId} | اسم الوحدة: {model.UnitName} | معامل التحويل: {model.ConversionFactor:F4}";
        }

        #endregion

        #region فحص الارتباطات الفعلي والحذف الآمن (ACID)

        /// <summary>
        /// فحص كافة الجداول الفعلية المرتبطة بالوحدة قبل السماح بحذفها
        /// </summary>
        public async Task<(bool CanDelete, string BlockingReason)> CheckUnitDeleteDependenciesAsync(int unitId, SqlTransaction trans = null)
        {
            if (unitId <= 0)
                return (false, "رقم الوحدة غير محدد.");

            // 1. فحص استخدام الوحدة كوحدة أساسية أو عبوة لأصناف نشطة
            object itemsObj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT
                    (SELECT COUNT(1) FROM {SystemConstants.Tables.Items}
                     WHERE {SystemConstants.Columns.Base_Unit_ID} = @UnitID
                       AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0) +
                    (SELECT COUNT(1) FROM {SystemConstants.Tables.Item_Units} IU
                     INNER JOIN {SystemConstants.Tables.Items} I ON IU.{SystemConstants.Columns.Item_ID} = I.{SystemConstants.Columns.Item_ID}
                     WHERE IU.{SystemConstants.Columns.Unit_ID} = @UnitID
                       AND ISNULL(I.{SystemConstants.Columns.Is_Deleted}, 0) = 0)",
                new[] { new SqlParameter("@UnitID", SqlDbType.Int) { Value = unitId } }, trans);

            if (itemsObj != null && itemsObj != DBNull.Value && Convert.ToInt32(itemsObj) > 0)
                return (false, "منع أمني: لا يمكن حذف هذه الوحدة لأنها مربوطة بأصناف أو عبوات نشطة في دليل الأصناف.");

            // 2. فحص استخدام الوحدة في الحمولات وفواتير المزارعين والمزاد والفواتير العامة
            object transObj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT
                    (SELECT COUNT(1) FROM {SystemConstants.Tables.Shipment_Receipt_Details} WHERE {SystemConstants.Columns.Unit_ID} = @UnitID) +
                    (SELECT COUNT(1) FROM Farmer_Invoices_Details WHERE {SystemConstants.Columns.Unit_ID} = @UnitID) +
                    (SELECT COUNT(1) FROM Auction_Sales_Details WHERE {SystemConstants.Columns.Unit_ID} = @UnitID) +
                    (SELECT COUNT(1) FROM Auction_Buyer_Invoices_Details WHERE {SystemConstants.Columns.Unit_ID} = @UnitID) +
                    (SELECT COUNT(1) FROM Invoice_Details WHERE {SystemConstants.Columns.Unit_ID} = @UnitID)",
                new[] { new SqlParameter("@UnitID", SqlDbType.Int) { Value = unitId } }, trans);

            if (transObj != null && transObj != DBNull.Value && Convert.ToInt32(transObj) > 0)
                return (false, "منع أمني: لا يمكن حذف هذه الوحدة لارتباطها بحمولات أو فواتير مسجلة في النظام.");

            return (true, string.Empty);
        }

        public async Task<bool> DeleteUnitAsync(int unitId, int userId, SqlTransaction trans)
        {
            if (trans == null || trans.Connection == null)
                throw new ArgumentNullException(nameof(trans));

            var check = await CheckUnitDeleteDependenciesAsync(unitId, trans);
            if (!check.CanDelete)
                throw new InvalidOperationException(check.BlockingReason);

            // استخدام الأعمدة الفعلية لجدول Units (Updated_By / Updated_At لعدم وجود Deleted_By / Deleted_At)
            string query = $@"
                UPDATE {SystemConstants.Tables.Units}
                SET {SystemConstants.Columns.Is_Deleted} = 1,
                    {SystemConstants.Columns.Updated_By} = @UserId,
                    {SystemConstants.Columns.Updated_At} = GETDATE()
                WHERE {SystemConstants.Columns.Unit_ID} = @ID
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0";

            int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(query, new[]
            {
                new SqlParameter("@ID", SqlDbType.Int) { Value = unitId },
                new SqlParameter("@UserId", SqlDbType.Int) { Value = userId > 0 ? (object)userId : DBNull.Value }
            }, trans);

            if (rowsAffected == 0)
                throw new InvalidOperationException("تم حذف هذه الوحدة مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.");

            return true;
        }

        #endregion

        #region الحفظ الذري الموحد (ACID + UPDLOCK + فحص التزامن ومنع التكرار)

        public async Task<int> SaveUnitAsync(UnitSaveModel model, bool isNew, SqlTransaction trans)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));

            string cleanName = model.UnitName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(cleanName))
                throw new InvalidOperationException("يجب إدخال اسم الوحدة.");
            if (model.ConversionFactor <= 0m)
                throw new InvalidOperationException("يجب أن يكون معامل التحويل أكبر من الصفر.");

            // منع تكرار اسم وحدة نشطة بنفس الاسم (حماية ذرية ضد السباق المتزامن)
            object dupObj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT COUNT(1)
                FROM {SystemConstants.Tables.Units} WITH (UPDLOCK, HOLDLOCK)
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  AND LTRIM(RTRIM({SystemConstants.Columns.Unit_Name})) = @Name
                  AND (@IsNew = 1 OR {SystemConstants.Columns.Unit_ID} <> @ID)",
                new[]
                {
                    new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = cleanName },
                    new SqlParameter("@IsNew", SqlDbType.Int) { Value = isNew ? 1 : 0 },
                    new SqlParameter("@ID", SqlDbType.Int) { Value = model.UnitId }
                }, trans);

            if (dupObj != null && dupObj != DBNull.Value && Convert.ToInt32(dupObj) > 0)
                throw new InvalidOperationException($"توجد وحدة نشطة مسجلة مسبقاً باسم [{cleanName}]. يرجى إدخال اسم مختلف.");

            var pConv = new SqlParameter("@Conv", SqlDbType.Decimal)
            {
                Precision = 18,
                Scale = 4,
                Value = model.ConversionFactor
            };

            if (isNew)
            {
                string insertSql = $@"
                    INSERT INTO {SystemConstants.Tables.Units}
                    ({SystemConstants.Columns.Unit_Name}, {SystemConstants.Columns.Conversion_Factor},
                     {SystemConstants.Columns.Created_By}, {SystemConstants.Columns.Created_At}, {SystemConstants.Columns.Is_Deleted})
                    VALUES (@Name, @Conv, @UserId, GETDATE(), 0);
                    SELECT SCOPE_IDENTITY();";

                object insertedId = await DatabaseHelper.ExecuteScalarAsync(insertSql, new[]
                {
                    new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = cleanName },
                    pConv,
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = model.UserId > 0 ? (object)model.UserId : DBNull.Value }
                }, trans);

                int newId = Convert.ToInt32(insertedId);
                model.UnitId = newId;
                return newId;
            }
            else
            {
                // فحص ذري للوجود وبصمة الحالة لمنع الكتابة الفوقية
                var liveState = await GetUnitConcurrencyStateAsync(model.UnitId, trans);
                if (!liveState.Exists)
                    throw new InvalidOperationException("تضارب بيانات: تم حذف هذه الوحدة من شاشة أخرى أو من قِبل مستخدم آخر. يرجى التراجع وتحديث الشاشة.");

                if (!string.IsNullOrWhiteSpace(model.ExpectedStateSignature) &&
                    !string.Equals(liveState.StateSignature, model.ExpectedStateSignature, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException("تضارب بيانات: تم تعديل بيانات هذه الوحدة من قِبل مستخدم آخر أثناء استعراضك لها. يرجى التراجع وتحديث الشاشة.");
                }

                string updateSql = $@"
                    UPDATE {SystemConstants.Tables.Units}
                    SET {SystemConstants.Columns.Unit_Name} = @Name,
                        {SystemConstants.Columns.Conversion_Factor} = @Conv,
                        {SystemConstants.Columns.Updated_By} = @UserId,
                        {SystemConstants.Columns.Updated_At} = GETDATE()
                    WHERE {SystemConstants.Columns.Unit_ID} = @ID
                      AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0";

                await DatabaseHelper.ExecuteNonQueryAsync(updateSql, new[]
                {
                    new SqlParameter("@ID", SqlDbType.Int) { Value = model.UnitId },
                    new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = cleanName },
                    pConv,
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = model.UserId > 0 ? (object)model.UserId : DBNull.Value }
                }, trans);

                return model.UnitId;
            }
        }

        // توافق رجعي لأي استدعاءات قديمة بالتوقيع السابق
        public async Task<int> SaveUnitAsync(int unitId, string unitName, decimal conversionFactor, int userId, bool isNew, SqlTransaction trans)
        {
            var model = new UnitSaveModel
            {
                UnitId = unitId,
                UnitName = unitName,
                ConversionFactor = conversionFactor,
                UserId = userId
            };
            return await SaveUnitAsync(model, isNew, trans);
        }

        #endregion
    }
}