using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Entities;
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
        /// التحقق من بيانات الدخول للمستخدم بشكل آمن ومتزامن مع معمارية DatabaseHelper المركزية
        /// </summary>
        public static async Task<UserEntity> AuthenticateUserAsync(string username, string password)
        {
            // ملاحظة أمنية: في أنظمة الـ Enterprise يجب تشفير المتغير password هنا
            // لمطابقته مع حقل Password_Hash في قاعدة البيانات. 
            // مثال: string hashedPassword = SecurityHelper.ComputeHash(password);

            string query = @"SELECT [User_ID], [Username], [Full_Name], [Is_Active], [Is_SuperAdmin] 
                             FROM [Users] 
                             WHERE [Username] = @Username AND [Password_Hash] = @Password AND [Is_Active] = 1";

            SqlParameter[] parameters = {
                new SqlParameter("@Username", username),
                new SqlParameter("@Password", password) // قم بتغييرها إلى hashedPassword إذا كان هناك تشفير
            };

            // استخدام المحرك المركزي لجلب الجدول مباشرة دون فتح/إغلاق اتصال يدوي مكشوف
            DataTable dt = await DatabaseHelper.GetTableAsync(query, parameters);

            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new UserEntity
                {
                    UserID = Convert.ToInt32(row["User_ID"]),
                    Username = row["Username"].ToString(),
                    FullName = row["Full_Name"].ToString(),
                    IsActive = Convert.ToBoolean(row["Is_Active"]),
                    IsSuperAdmin = row["Is_SuperAdmin"] != DBNull.Value && Convert.ToBoolean(row["Is_SuperAdmin"])
                };
            }

            return null; // إذا لم يجد بيانات مطابقة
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