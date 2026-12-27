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
    public class DriverRepository
    {
        #region الاستعلامات الأساسية والبحث وبصمة التزامن

        public string GetSearchQuery()
        {
            return $@"
                SELECT {SystemConstants.Columns.Driver_ID} AS [رقم السائق],
                       {SystemConstants.Columns.Driver_Name} AS [اسم السائق],
                       ISNULL({SystemConstants.Columns.Phone_Number}, N'') AS [رقم الهاتف],
                       ISNULL({SystemConstants.Columns.License_Number}, N'') AS [رقم الرخصة],
                       ISNULL({SystemConstants.Columns.Vehicle_Type}, N'') AS [نوع المركبة]
                FROM {SystemConstants.Tables.Drivers}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY {SystemConstants.Columns.Driver_ID} ASC";
        }

        public async Task<DataTable> GetDriverAsync(int driverId, SqlTransaction trans = null)
        {
            string lockHint = trans != null ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;

            string query = $@"
                SELECT D.*,
                       ISNULL(UC.Full_Name, UC.Username) AS CreatedByName,
                       ISNULL(UU.Full_Name, UU.Username) AS UpdatedByName
                FROM {SystemConstants.Tables.Drivers} D{lockHint}
                LEFT JOIN Users UC ON D.{SystemConstants.Columns.Created_By} = UC.User_ID
                LEFT JOIN Users UU ON D.{SystemConstants.Columns.Updated_By} = UU.User_ID
                WHERE D.{SystemConstants.Columns.Driver_ID} = @DriverID
                  AND ISNULL(D.{SystemConstants.Columns.Is_Deleted}, 0) = 0";

            return await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@DriverID", SqlDbType.Int) { Value = driverId }
            }, trans);
        }

        public async Task<DriverDetailsDto> GetDriverDtoAsync(int driverId, SqlTransaction trans = null)
        {
            DataTable dt = await GetDriverAsync(driverId, trans);
            if (dt == null || dt.Rows.Count == 0)
                return null;

            DataRow r = dt.Rows[0];
            return new DriverDetailsDto
            {
                DriverId = r[SystemConstants.Columns.Driver_ID] != DBNull.Value ? Convert.ToInt32(r[SystemConstants.Columns.Driver_ID]) : 0,
                DriverName = r[SystemConstants.Columns.Driver_Name] != DBNull.Value ? r[SystemConstants.Columns.Driver_Name].ToString() : string.Empty,
                PhoneNumber = r[SystemConstants.Columns.Phone_Number] != DBNull.Value ? r[SystemConstants.Columns.Phone_Number].ToString() : string.Empty,
                LicenseNumber = r[SystemConstants.Columns.License_Number] != DBNull.Value ? r[SystemConstants.Columns.License_Number].ToString() : string.Empty,
                VehicleType = r[SystemConstants.Columns.Vehicle_Type] != DBNull.Value ? r[SystemConstants.Columns.Vehicle_Type].ToString() : string.Empty,
                Notes = r[SystemConstants.Columns.Notes] != DBNull.Value ? r[SystemConstants.Columns.Notes].ToString() : string.Empty,
                CreatedBy = dt.Columns.Contains(SystemConstants.Columns.Created_By) && r[SystemConstants.Columns.Created_By] != DBNull.Value ? (int?)Convert.ToInt32(r[SystemConstants.Columns.Created_By]) : null,
                CreatedByName = dt.Columns.Contains("CreatedByName") && r["CreatedByName"] != DBNull.Value ? r["CreatedByName"].ToString() : string.Empty,
                CreatedAt = dt.Columns.Contains(SystemConstants.Columns.Created_At) && r[SystemConstants.Columns.Created_At] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r[SystemConstants.Columns.Created_At]) : null,
                UpdatedBy = dt.Columns.Contains(SystemConstants.Columns.Updated_By) && r[SystemConstants.Columns.Updated_By] != DBNull.Value ? (int?)Convert.ToInt32(r[SystemConstants.Columns.Updated_By]) : null,
                UpdatedByName = dt.Columns.Contains("UpdatedByName") && r["UpdatedByName"] != DBNull.Value ? r["UpdatedByName"].ToString() : string.Empty,
                UpdatedAt = dt.Columns.Contains(SystemConstants.Columns.Updated_At) && r[SystemConstants.Columns.Updated_At] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r[SystemConstants.Columns.Updated_At]) : null,
                StateSignature = BuildStateSignatureFromRow(r)
            };
        }

        public async Task<(bool Exists, string StateSignature)> GetDriverConcurrencyStateAsync(
            int driverId, SqlTransaction trans = null)
        {
            if (driverId <= 0) return (false, string.Empty);

            DataTable dt = await GetDriverAsync(driverId, trans);
            if (dt == null || dt.Rows.Count == 0)
                return (false, string.Empty);

            return (true, BuildStateSignatureFromRow(dt.Rows[0]));
        }

        public static string BuildStateSignatureFromRow(DataRow r)
        {
            if (r == null) return string.Empty;

            return BuildStateSignature(new DriverSaveModel
            {
                DriverId = r[SystemConstants.Columns.Driver_ID] != DBNull.Value ? Convert.ToInt32(r[SystemConstants.Columns.Driver_ID]) : 0,
                DriverName = r[SystemConstants.Columns.Driver_Name] != DBNull.Value ? r[SystemConstants.Columns.Driver_Name].ToString() : string.Empty,
                PhoneNumber = r[SystemConstants.Columns.Phone_Number] != DBNull.Value ? r[SystemConstants.Columns.Phone_Number].ToString() : string.Empty,
                LicenseNumber = r[SystemConstants.Columns.License_Number] != DBNull.Value ? r[SystemConstants.Columns.License_Number].ToString() : string.Empty,
                VehicleType = r[SystemConstants.Columns.Vehicle_Type] != DBNull.Value ? r[SystemConstants.Columns.Vehicle_Type].ToString() : string.Empty,
                Notes = r[SystemConstants.Columns.Notes] != DBNull.Value ? r[SystemConstants.Columns.Notes].ToString() : string.Empty
            });
        }

        public static string BuildStateSignature(DriverSaveModel m)
        {
            if (m == null) return string.Empty;

            return string.Join("|", new[]
            {
                m.DriverId.ToString(),
                m.DriverName?.Trim() ?? string.Empty,
                m.PhoneNumber?.Trim() ?? string.Empty,
                m.LicenseNumber?.Trim() ?? string.Empty,
                m.VehicleType?.Trim() ?? string.Empty,
                m.Notes?.Trim() ?? string.Empty
            });
        }

        public static string BuildDriverAuditSummary(DriverSaveModel m)
        {
            if (m == null) return string.Empty;

            return $"رقم السائق: {m.DriverId} | الاسم: {m.DriverName?.Trim()} | " +
                   $"الهاتف: {(string.IsNullOrWhiteSpace(m.PhoneNumber) ? "-" : m.PhoneNumber.Trim())} | " +
                   $"الرخصة: {(string.IsNullOrWhiteSpace(m.LicenseNumber) ? "-" : m.LicenseNumber.Trim())} | " +
                   $"المركبة: {(string.IsNullOrWhiteSpace(m.VehicleType) ? "-" : m.VehicleType.Trim())} | " +
                   $"ملاحظات: {(string.IsNullOrWhiteSpace(m.Notes) ? "-" : m.Notes.Trim())}";
        }

        #endregion

        #region الحفظ الذري الموحد والحذف المنطقي الآمن (ACID + UPDLOCK + StateSignature)

        public async Task<int> SaveDriverAsync(
            DriverSaveModel model,
            bool isNew,
            SqlTransaction trans)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));

            string cleanName = model.DriverName?.Trim() ?? string.Empty;
            string cleanPhone = model.PhoneNumber?.Trim() ?? string.Empty;
            string cleanLicense = model.LicenseNumber?.Trim() ?? string.Empty;
            string cleanVehicle = model.VehicleType?.Trim() ?? string.Empty;
            string cleanNotes = model.Notes?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cleanName))
                throw new InvalidOperationException("اسم السائق حقل إجباري.");
            if (cleanName.Length > 150)
                throw new InvalidOperationException("اسم السائق يتجاوز الحد الأقصى المسموح (150 حرفاً).");
            if (cleanPhone.Length > 50)
                throw new InvalidOperationException("رقم الهاتف يتجاوز الحد الأقصى المسموح (50 حرفاً).");
            if (cleanLicense.Length > 50)
                throw new InvalidOperationException("رقم الرخصة يتجاوز الحد الأقصى المسموح (50 حرفاً).");
            if (cleanVehicle.Length > 100)
                throw new InvalidOperationException("نوع المركبة يتجاوز الحد الأقصى المسموح (100 حرف).");
            if (cleanNotes.Length > 300)
                throw new InvalidOperationException("الملاحظات تتجاوز الحد الأقصى المسموح (300 حرف).");

            // 1. منع تكرار اسم السائق بين السائقين النشطين (حماية ذرية)
            object dupNameObj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT COUNT(1)
                FROM {SystemConstants.Tables.Drivers} WITH (UPDLOCK, HOLDLOCK)
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  AND LTRIM(RTRIM({SystemConstants.Columns.Driver_Name})) = @Name
                  AND (@IsNew = 1 OR {SystemConstants.Columns.Driver_ID} <> @DriverID)",
                new[]
                {
                    new SqlParameter("@Name", SqlDbType.NVarChar, 150) { Value = cleanName },
                    new SqlParameter("@IsNew", SqlDbType.Int) { Value = isNew ? 1 : 0 },
                    new SqlParameter("@DriverID", SqlDbType.Int) { Value = model.DriverId }
                }, trans);

            if (dupNameObj != null && dupNameObj != DBNull.Value && Convert.ToInt32(dupNameObj) > 0)
                throw new InvalidOperationException($"يوجد سائق نشط مسجّل مسبقاً باسم [{cleanName}]. يرجى التمييز بين الاسمين.");

            // 2. منع تكرار رقم الرخصة إن تم إدخاله
            if (!string.IsNullOrWhiteSpace(cleanLicense))
            {
                object dupLicObj = await DatabaseHelper.ExecuteScalarAsync($@"
                    SELECT COUNT(1)
                    FROM {SystemConstants.Tables.Drivers} WITH (UPDLOCK, HOLDLOCK)
                    WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                      AND LTRIM(RTRIM({SystemConstants.Columns.License_Number})) = @License
                      AND (@IsNew = 1 OR {SystemConstants.Columns.Driver_ID} <> @DriverID)",
                    new[]
                    {
                        new SqlParameter("@License", SqlDbType.NVarChar, 50) { Value = cleanLicense },
                        new SqlParameter("@IsNew", SqlDbType.Int) { Value = isNew ? 1 : 0 },
                        new SqlParameter("@DriverID", SqlDbType.Int) { Value = model.DriverId }
                    }, trans);

                if (dupLicObj != null && dupLicObj != DBNull.Value && Convert.ToInt32(dupLicObj) > 0)
                    throw new InvalidOperationException($"رقم الرخصة [{cleanLicense}] مسجّل مسبقاً لسائق آخر.");
            }

            if (isNew)
            {
                string insertSql = $@"
                    INSERT INTO {SystemConstants.Tables.Drivers}
                    ({SystemConstants.Columns.Driver_Name},
                     {SystemConstants.Columns.Phone_Number},
                     {SystemConstants.Columns.License_Number},
                     {SystemConstants.Columns.Vehicle_Type},
                     {SystemConstants.Columns.Notes},
                     {SystemConstants.Columns.Is_Deleted},
                     {SystemConstants.Columns.Created_By},
                     {SystemConstants.Columns.Created_At})
                    VALUES
                    (@Name, @Phone, @License, @VehicleType, @Notes, 0, @UserId, GETDATE());
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                object res = await DatabaseHelper.ExecuteScalarAsync(
                    insertSql, BuildSaveParameters(model, includeDriverId: false), trans);

                int newId = (res != null && res != DBNull.Value) ? Convert.ToInt32(res) : 0;
                model.DriverId = newId;
                return newId;
            }
            else
            {
                // فحص ذري للوجود وبصمة الحالة قبل التحديث لمنع الكتابة الفوقية
                var liveState = await GetDriverConcurrencyStateAsync(model.DriverId, trans);
                if (!liveState.Exists)
                    throw new InvalidOperationException("تضارب بيانات: تم حذف هذا السائق من شاشة أخرى أو من قِبل مستخدم آخر. يرجى التراجع.");

                if (!string.IsNullOrWhiteSpace(model.ExpectedStateSignature) &&
                    !string.Equals(liveState.StateSignature, model.ExpectedStateSignature, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException("تضارب بيانات: تم تعديل بيانات هذا السائق من قِبل مستخدم آخر أثناء استعراضك لها. يرجى التراجع وتحديث الشاشة.");
                }

                string updateSql = $@"
                    UPDATE {SystemConstants.Tables.Drivers}
                    SET {SystemConstants.Columns.Driver_Name} = @Name,
                        {SystemConstants.Columns.Phone_Number} = @Phone,
                        {SystemConstants.Columns.License_Number} = @License,
                        {SystemConstants.Columns.Vehicle_Type} = @VehicleType,
                        {SystemConstants.Columns.Notes} = @Notes,
                        {SystemConstants.Columns.Updated_By} = @UserId,
                        {SystemConstants.Columns.Updated_At} = GETDATE()
                    WHERE {SystemConstants.Columns.Driver_ID} = @DriverID
                      AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0";

                int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(
                    updateSql, BuildSaveParameters(model, includeDriverId: true), trans);

                if (rowsAffected == 0)
                    throw new InvalidOperationException("تعذّر تحديث السجل: تم حذفه مسبقاً من شاشة أخرى.");

                return model.DriverId;
            }
        }

        // توافق رجعي لأي استدعاء خارجي بالتوقيع القديم
        public async Task<int> SaveDriverAsync(
            int driverId, string driverName, string phone, string license,
            string vehicleType, string notes, int userId, bool isNew, SqlTransaction trans)
        {
            return await SaveDriverAsync(new DriverSaveModel
            {
                DriverId = driverId,
                DriverName = driverName,
                PhoneNumber = phone,
                LicenseNumber = license,
                VehicleType = vehicleType,
                Notes = notes,
                UserId = userId
            }, isNew, trans);
        }

        public async Task<bool> ExecuteDeleteAsync(int driverId, int userId, SqlTransaction trans)
        {
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));

            string query = $@"
                UPDATE {SystemConstants.Tables.Drivers}
                SET {SystemConstants.Columns.Is_Deleted} = 1,
                    {SystemConstants.Columns.Updated_By} = @UserId,
                    {SystemConstants.Columns.Updated_At} = GETDATE()
                WHERE {SystemConstants.Columns.Driver_ID} = @DriverID
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0";

            int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(query, new[]
            {
                new SqlParameter("@DriverID", SqlDbType.Int) { Value = driverId },
                new SqlParameter("@UserId", SqlDbType.Int) { Value = userId > 0 ? (object)userId : DBNull.Value }
            }, trans);

            if (rowsAffected == 0)
                throw new InvalidOperationException("تم حذف هذا السائق مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.");

            return true;
        }

        private static object ToDbString(string val) =>
            string.IsNullOrWhiteSpace(val) ? (object)DBNull.Value : val.Trim();

        private static SqlParameter[] BuildSaveParameters(DriverSaveModel m, bool includeDriverId)
        {
            var list = new List<SqlParameter>
            {
                new SqlParameter("@Name", SqlDbType.NVarChar, 150) { Value = m.DriverName.Trim() },
                new SqlParameter("@Phone", SqlDbType.NVarChar, 50) { Value = ToDbString(m.PhoneNumber) },
                new SqlParameter("@License", SqlDbType.NVarChar, 50) { Value = ToDbString(m.LicenseNumber) },
                new SqlParameter("@VehicleType", SqlDbType.NVarChar, 100) { Value = ToDbString(m.VehicleType) },
                new SqlParameter("@Notes", SqlDbType.NVarChar, 300) { Value = ToDbString(m.Notes) },
                new SqlParameter("@UserId", SqlDbType.Int) { Value = m.UserId > 0 ? (object)m.UserId : DBNull.Value }
            };

            if (includeDriverId)
            {
                list.Add(new SqlParameter("@DriverID", SqlDbType.Int) { Value = m.DriverId });
            }

            return list.ToArray();
        }

        #endregion
    }
}