using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Entities;
using AlRowad_ERP.Core.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public static class AuthRepository
    {
        /// <summary>
        /// التحقق من بيانات الدخول باستخدام تجزئة PBKDF2-HMAC-SHA256 مع ترقية تلقائية
        /// آمنة لكلمات المرور النصية القديمة عند نجاح التحقق دون تعطيل دخول المستخدمين الحاليين.
        /// </summary>
        public static async Task<UserEntity> AuthenticateUserAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return null;

            string query = @"SELECT TOP 1 [User_ID], [Username], [Full_Name], [Password_Hash], [Is_Active], [Is_SuperAdmin]
                             FROM [Users]
                             WHERE [Username] = @Username AND [Is_Active] = 1";

            SqlParameter[] parameters = {
                new SqlParameter("@Username", SqlDbType.NVarChar, 150) { Value = username.Trim() }
            };

            DataTable dt = await DatabaseHelper.GetTableAsync(query, parameters);

            if (dt == null || dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            string storedHash = row["Password_Hash"] == DBNull.Value
                ? string.Empty
                : row["Password_Hash"].ToString();

            if (!PasswordHasher.VerifyPassword(password, storedHash, out bool needsRehash))
                return null;

            int userId = Convert.ToInt32(row["User_ID"]);

            if (needsRehash)
            {
                await TryUpgradePasswordHashAsync(userId, password);
            }

            return new UserEntity
            {
                UserID = userId,
                Username = row["Username"].ToString(),
                FullName = row["Full_Name"].ToString(),
                IsActive = Convert.ToBoolean(row["Is_Active"]),
                IsSuperAdmin = row["Is_SuperAdmin"] != DBNull.Value && Convert.ToBoolean(row["Is_SuperAdmin"])
            };
        }

        private static async Task TryUpgradePasswordHashAsync(int userId, string plaintextPassword)
        {
            try
            {
                string upgradedHash = PasswordHasher.HashPassword(plaintextPassword);
                string updateQuery = @"UPDATE [Users]
                                       SET [Password_Hash] = @NewHash
                                       WHERE [User_ID] = @UserID";

                SqlParameter[] parameters = {
                    new SqlParameter("@NewHash", SqlDbType.NVarChar, 255) { Value = upgradedHash },
                    new SqlParameter("@UserID", SqlDbType.Int) { Value = userId }
                };

                await DatabaseHelper.ExecuteNonQueryAsync(updateQuery, parameters);
            }
            catch (Exception ex)
            {
                // لا نمنع دخول المستخدم إذا كان طول عمود Password_Hash يحتاج توسعة أولاً؛ نسجّل الخطأ لمتابعته
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "Auth_PasswordHash_Upgrade");
            }
        }

        /// <summary>
        /// جلب قائمة كافة المستخدمين النشطين في النظام
        /// </summary>
        public static async Task<List<UserEntity>> GetAllActiveUsersAsync()
        {
            var users = new List<UserEntity>();
            string query = "SELECT [User_ID], [Username], [Full_Name] FROM [Users] WHERE [Is_Active] = 1";

            // استخدام المحرك المركزي الآمن GetTableAsync
            DataTable dt = await DatabaseHelper.GetTableAsync(query);

            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    users.Add(new UserEntity
                    {
                        UserID = Convert.ToInt32(row["User_ID"]),
                        Username = row["Username"].ToString(),
                        FullName = row["Full_Name"].ToString()
                    });
                }
            }

            return users;
        }
    }
}