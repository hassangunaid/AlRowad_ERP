using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public sealed class UserRepository
    {
        // العمل محلي: يُسمح بكلمة مرور من حرف أو رقم واحد على الأقل
        public const int MinPasswordLength = 1;

        /// <summary>
        /// استعلام البحث الموحّد لشاشة UniversalSearchForm (F9) دون كشف حقل Password_Hash.
        /// </summary>
        public string GetSearchQuery()
        {
            return $@"
                SELECT User_ID AS [رقم المستخدم],
                       Username AS [اسم المستخدم],
                       ISNULL(Full_Name, N'') AS [الاسم الكامل],
                       CASE WHEN Is_SuperAdmin = 1 THEN N'مدير نظام' ELSE N'مستخدم' END AS [الصلاحية],
                       CASE WHEN Is_Active = 1 THEN N'نشط' ELSE N'معطّل' END AS [الحالة],
                       CASE WHEN Password_Hash LIKE N'PBKDF2$%' THEN N'مشفر (PBKDF2)' ELSE N'غير مشفر (قديم)' END AS [حالة كلمة المرور]
                FROM {SystemConstants.Tables.Users}
                ORDER BY User_ID ASC";
        }

        /// <summary>
        /// جلب قائمة المستخدمين للعرض دون تمرير قيمة Password_Hash إلى طبقة الواجهة.
        /// </summary>
        public async Task<List<UserListItemDto>> GetAllUsersAsync()
        {
            string query = $@"
                SELECT U.User_ID,
                       U.Username,
                       U.Full_Name,
                       U.Is_Active,
                       U.Is_SuperAdmin,
                       CASE WHEN U.Password_Hash LIKE N'PBKDF2$%' THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS Is_Password_Hashed,
                       U.Created_At,
                       U.Updated_At,
                       U.RowVersion,
                       ISNULL(UC.Full_Name, UC.Username) AS CreatedByName,
                       ISNULL(UU.Full_Name, UU.Username) AS UpdatedByName
                FROM {SystemConstants.Tables.Users} U
                LEFT JOIN {SystemConstants.Tables.Users} UC ON U.Created_By = UC.User_ID
                LEFT JOIN {SystemConstants.Tables.Users} UU ON U.Updated_By = UU.User_ID
                ORDER BY U.User_ID ASC";

            DataTable dt = await DatabaseHelper.GetTableAsync(query);
            var list = new List<UserListItemDto>();
            if (dt == null) return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapUserRow(row));
            }

            return list;
        }

        public async Task<UserListItemDto> GetUserByIdAsync(int userId, SqlTransaction trans = null)
        {
            if (userId <= 0) return null;

            string lockHint = trans != null ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;
            string query = $@"
                SELECT U.User_ID,
                       U.Username,
                       U.Full_Name,
                       U.Is_Active,
                       U.Is_SuperAdmin,
                       CASE WHEN U.Password_Hash LIKE N'PBKDF2$%' THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS Is_Password_Hashed,
                       U.Created_At,
                       U.Updated_At,
                       U.RowVersion,
                       ISNULL(UC.Full_Name, UC.Username) AS CreatedByName,
                       ISNULL(UU.Full_Name, UU.Username) AS UpdatedByName
                FROM {SystemConstants.Tables.Users} U{lockHint}
                LEFT JOIN {SystemConstants.Tables.Users} UC ON U.Created_By = UC.User_ID
                LEFT JOIN {SystemConstants.Tables.Users} UU ON U.Updated_By = UU.User_ID
                WHERE U.User_ID = @UserID";

            DataTable dt = await DatabaseHelper.GetTableAsync(
                query,
                new[] { new SqlParameter("@UserID", SqlDbType.Int) { Value = userId } },
                trans);

            if (dt == null || dt.Rows.Count == 0)
                return null;

            return MapUserRow(dt.Rows[0]);
        }

        public async Task<int> SaveUserAsync(UserSaveModel model, bool isNew, SqlTransaction trans)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));

            string username = model.Username?.Trim() ?? string.Empty;
            string fullName = model.FullName?.Trim() ?? string.Empty;
            string newPassword = model.NewPassword ?? string.Empty;

            if (string.IsNullOrWhiteSpace(username))
                throw new InvalidOperationException("يرجى إدخال اسم المستخدم.");

            if (username.Length > 100)
                throw new InvalidOperationException("اسم المستخدم يجب ألا يتجاوز 100 حرف.");

            if (fullName.Length > 250)
                throw new InvalidOperationException("الاسم الكامل يجب ألا يتجاوز 250 حرفاً.");

            if (isNew && newPassword.Length < MinPasswordLength)
                throw new InvalidOperationException("كلمة المرور مطلوبة (حرف أو رقم واحد على الأقل).");

            if (!isNew && newPassword.Length > 0 && newPassword.Length < MinPasswordLength)
                throw new InvalidOperationException("كلمة المرور الجديدة يجب أن تتكون من حرف أو رقم واحد على الأقل.");

            // التحقق من عدم تكرار اسم المستخدم داخل المعاملة
            string dupSql = $@"
                SELECT COUNT(1)
                FROM {SystemConstants.Tables.Users} WITH (UPDLOCK, HOLDLOCK)
                WHERE LOWER(LTRIM(RTRIM(Username))) = LOWER(@Username)
                  AND User_ID <> @UserID";

            object dupCountObj = await DatabaseHelper.ExecuteScalarAsync(
                dupSql,
                new[]
                {
                    new SqlParameter("@Username", SqlDbType.NVarChar, 100) { Value = username },
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = isNew ? 0 : model.UserId }
                },
                trans);

            if (Convert.ToInt32(dupCountObj) > 0)
                throw new InvalidOperationException($"اسم المستخدم ({username}) مستخدم مسبقاً. يرجى اختيار اسم آخر.");

            if (isNew)
            {
                string passwordHash = PasswordHasher.HashPassword(newPassword);
                string insertSql = $@"
                    INSERT INTO {SystemConstants.Tables.Users}
                        (Username, Password_Hash, Full_Name, Is_Active, Is_SuperAdmin, Created_By, Created_At)
                    OUTPUT INSERTED.User_ID
                    VALUES
                        (@Username, @PasswordHash, @FullName, @IsActive, @IsSuperAdmin, @ActorUserId, GETDATE());";

                object newIdObj = await DatabaseHelper.ExecuteScalarAsync(
                    insertSql,
                    new[]
                    {
                        new SqlParameter("@Username", SqlDbType.NVarChar, 100) { Value = username },
                        new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = passwordHash },
                        new SqlParameter("@FullName", SqlDbType.NVarChar, 250) { Value = string.IsNullOrEmpty(fullName) ? (object)DBNull.Value : fullName },
                        new SqlParameter("@IsActive", SqlDbType.Bit) { Value = model.IsActive },
                        new SqlParameter("@IsSuperAdmin", SqlDbType.Bit) { Value = model.IsSuperAdmin },
                        new SqlParameter("@ActorUserId", SqlDbType.Int) { Value = model.ActorUserId > 0 ? (object)model.ActorUserId : DBNull.Value }
                    },
                    trans);

                int newUserId = Convert.ToInt32(newIdObj);
                DatabaseHelper.LogAuditTransaction(
                    trans,
                    SystemConstants.Tables.Users,
                    newUserId.ToString(),
                    "INSERT",
                    null,
                    BuildSafeAuditSummary(newUserId, username, fullName, model.IsActive, model.IsSuperAdmin, true),
                    "إضافة مستخدم جديد (كلمة مرور مشفرة PBKDF2)",
                    model.ActorUserId > 0 ? (int?)model.ActorUserId : null);

                return newUserId;
            }
            else
            {
                UserListItemDto existing = await GetUserByIdAsync(model.UserId, trans);
                if (existing == null)
                    throw new InvalidOperationException("المستخدم المطلوب تعديله غير موجود في قاعدة البيانات.");

                if (model.RowVersion != null && existing.RowVersion != null && !model.RowVersion.SequenceEqual(existing.RowVersion))
                    throw new InvalidOperationException("تم تعديل بيانات هذا المستخدم من جلسة أخرى. يرجى تحديث القائمة والمحاولة مجدداً.");

                if (model.UserId == model.ActorUserId && !model.IsActive)
                    throw new InvalidOperationException("لا يمكنك تعطيل حسابك الحالي أثناء تسجيل الدخول به.");

                if (existing.IsActive && existing.IsSuperAdmin && (!model.IsActive || !model.IsSuperAdmin))
                {
                    int otherAdmins = await CountOtherActiveSuperAdminsAsync(model.UserId, trans);
                    if (otherAdmins == 0)
                        throw new InvalidOperationException("لا يمكن تعطيل أو إزالة صلاحية مدير النظام عن آخر مدير نظام نشط في النظام.");
                }

                bool updatePassword = newPassword.Length > 0;
                string passwordHash = updatePassword ? PasswordHasher.HashPassword(newPassword) : null;

                string updateSql = updatePassword
                    ? $@"
                        UPDATE {SystemConstants.Tables.Users}
                        SET Username = @Username,
                            Full_Name = @FullName,
                            Password_Hash = @PasswordHash,
                            Is_Active = @IsActive,
                            Is_SuperAdmin = @IsSuperAdmin,
                            Updated_By = @ActorUserId,
                            Updated_At = GETDATE()
                        WHERE User_ID = @UserID;"
                    : $@"
                        UPDATE {SystemConstants.Tables.Users}
                        SET Username = @Username,
                            Full_Name = @FullName,
                            Is_Active = @IsActive,
                            Is_SuperAdmin = @IsSuperAdmin,
                            Updated_By = @ActorUserId,
                            Updated_At = GETDATE()
                        WHERE User_ID = @UserID;";

                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Username", SqlDbType.NVarChar, 100) { Value = username },
                    new SqlParameter("@FullName", SqlDbType.NVarChar, 250) { Value = string.IsNullOrEmpty(fullName) ? (object)DBNull.Value : fullName },
                    new SqlParameter("@IsActive", SqlDbType.Bit) { Value = model.IsActive },
                    new SqlParameter("@IsSuperAdmin", SqlDbType.Bit) { Value = model.IsSuperAdmin },
                    new SqlParameter("@ActorUserId", SqlDbType.Int) { Value = model.ActorUserId > 0 ? (object)model.ActorUserId : DBNull.Value },
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = model.UserId }
                };

                if (updatePassword)
                {
                    parameters.Add(new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = passwordHash });
                }

                await DatabaseHelper.ExecuteNonQueryAsync(updateSql, parameters.ToArray(), trans);

                DatabaseHelper.LogAuditTransaction(
                    trans,
                    SystemConstants.Tables.Users,
                    model.UserId.ToString(),
                    "UPDATE",
                    BuildSafeAuditSummary(existing.UserId, existing.Username, existing.FullName, existing.IsActive, existing.IsSuperAdmin, existing.IsPasswordHashed),
                    BuildSafeAuditSummary(model.UserId, username, fullName, model.IsActive, model.IsSuperAdmin, updatePassword || existing.IsPasswordHashed),
                    updatePassword ? "تعديل بيانات مستخدم مع تحديث كلمة المرور (PBKDF2)" : "تعديل بيانات مستخدم",
                    model.ActorUserId > 0 ? (int?)model.ActorUserId : null);

                return model.UserId;
            }
        }

        /// <summary>
        /// تغيير كلمة المرور لمستخدم محدد مع تجزئتها دائماً بـ PBKDF2-HMAC-SHA256.
        /// عند requireCurrentPassword = true يتم التحقق من كلمة المرور الحالية أولاً.
        /// </summary>
        public async Task ChangePasswordAsync(
            int userId,
            string currentPassword,
            string newPassword,
            bool requireCurrentPassword,
            int actorUserId)
        {
            if (userId <= 0)
                throw new InvalidOperationException("يرجى تحديد مستخدم صالح.");

            if (string.IsNullOrEmpty(newPassword) || newPassword.Length < MinPasswordLength)
                throw new InvalidOperationException("يرجى إدخال كلمة المرور الجديدة (حرف أو رقم واحد على الأقل).");

            await DatabaseHelper.ExecuteTransactionAsync(async trans =>
            {
                string selectSql = $@"
                    SELECT User_ID, Username, Password_Hash
                    FROM {SystemConstants.Tables.Users} WITH (UPDLOCK, HOLDLOCK)
                    WHERE User_ID = @UserID";

                DataTable dt = await DatabaseHelper.GetTableAsync(
                    selectSql,
                    new[] { new SqlParameter("@UserID", SqlDbType.Int) { Value = userId } },
                    trans);

                if (dt == null || dt.Rows.Count == 0)
                    throw new InvalidOperationException("المستخدم غير موجود في قاعدة البيانات.");

                string username = dt.Rows[0]["Username"].ToString();
                string storedHash = dt.Rows[0]["Password_Hash"] == DBNull.Value
                    ? string.Empty
                    : dt.Rows[0]["Password_Hash"].ToString();

                if (requireCurrentPassword)
                {
                    if (!PasswordHasher.VerifyPassword(currentPassword, storedHash, out _))
                        throw new InvalidOperationException("كلمة المرور الحالية غير صحيحة.");
                }

                string newHash = PasswordHasher.HashPassword(newPassword);

                string updateSql = $@"
                    UPDATE {SystemConstants.Tables.Users}
                    SET Password_Hash = @PasswordHash,
                        Updated_By = @ActorUserId,
                        Updated_At = GETDATE()
                    WHERE User_ID = @UserID";

                await DatabaseHelper.ExecuteNonQueryAsync(
                    updateSql,
                    new[]
                    {
                        new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = newHash },
                        new SqlParameter("@ActorUserId", SqlDbType.Int) { Value = actorUserId > 0 ? (object)actorUserId : DBNull.Value },
                        new SqlParameter("@UserID", SqlDbType.Int) { Value = userId }
                    },
                    trans);

                DatabaseHelper.LogAuditTransaction(
                    trans,
                    SystemConstants.Tables.Users,
                    userId.ToString(),
                    "PWD_CHANGE",
                    $"User: {username}",
                    $"User: {username} | Password: مشفر (PBKDF2)",
                    requireCurrentPassword ? "تغيير كلمة المرور بواسطة المستخدم" : "إعادة تعيين كلمة المرور بواسطة مدير النظام",
                    actorUserId > 0 ? (int?)actorUserId : null);
            });
        }

        private async Task<int> CountOtherActiveSuperAdminsAsync(int excludeUserId, SqlTransaction trans)
        {
            string sql = $@"
                SELECT COUNT(1)
                FROM {SystemConstants.Tables.Users} WITH (UPDLOCK, HOLDLOCK)
                WHERE Is_Active = 1 AND Is_SuperAdmin = 1 AND User_ID <> @ExcludeID";

            object res = await DatabaseHelper.ExecuteScalarAsync(
                sql,
                new[] { new SqlParameter("@ExcludeID", SqlDbType.Int) { Value = excludeUserId } },
                trans);

            return Convert.ToInt32(res);
        }

        private static string BuildSafeAuditSummary(
            int userId,
            string username,
            string fullName,
            bool isActive,
            bool isSuperAdmin,
            bool isPasswordHashed)
        {
            return $"User_ID: {userId} | Username: {username} | Full_Name: {fullName} | " +
                   $"Active: {(isActive ? "نعم" : "لا")} | SuperAdmin: {(isSuperAdmin ? "نعم" : "لا")} | " +
                   $"PasswordStatus: {(isPasswordHashed ? "مشفر (PBKDF2)" : "غير مشفر (قديم)")}";
        }

        private static UserListItemDto MapUserRow(DataRow row)
        {
            return new UserListItemDto
            {
                UserId = Convert.ToInt32(row["User_ID"]),
                Username = row["Username"] != DBNull.Value ? row["Username"].ToString() : string.Empty,
                FullName = row["Full_Name"] != DBNull.Value ? row["Full_Name"].ToString() : string.Empty,
                IsActive = row["Is_Active"] != DBNull.Value && Convert.ToBoolean(row["Is_Active"]),
                IsSuperAdmin = row["Is_SuperAdmin"] != DBNull.Value && Convert.ToBoolean(row["Is_SuperAdmin"]),
                IsPasswordHashed = row["Is_Password_Hashed"] != DBNull.Value && Convert.ToBoolean(row["Is_Password_Hashed"]),
                CreatedByName = row.Table.Columns.Contains("CreatedByName") && row["CreatedByName"] != DBNull.Value
                    ? row["CreatedByName"].ToString()
                    : string.Empty,
                CreatedAt = row["Created_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["Created_At"]) : null,
                UpdatedByName = row.Table.Columns.Contains("UpdatedByName") && row["UpdatedByName"] != DBNull.Value
                    ? row["UpdatedByName"].ToString()
                    : string.Empty,
                UpdatedAt = row["Updated_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["Updated_At"]) : null,
                RowVersion = row["RowVersion"] != DBNull.Value ? (byte[])row["RowVersion"] : null
            };
        }
    }
}
