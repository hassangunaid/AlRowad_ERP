using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;
using AlRowad_ERP.UI.Base;
using AlRowad_ERP.Core.Constants;

namespace AlRowad_ERP.Data
{
    public static class ThemeRepository
    {
        /// <summary>
        /// جلب الثيم الافتراضي النشط باستخدام دوال DatabaseHelper المركزية (بدون اتصال يدوي مكشوف)
        /// </summary>
        public static async Task<ThemeEntity> GetDefaultThemeAsync()
        {
            string query = "SELECT TOP 1 * FROM Sys_Themes WHERE Is_Default = 1 AND Is_Active = 1";
            DataTable dt = await DatabaseHelper.GetTableAsync(query);

            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow reader = dt.Rows[0];
                return new ThemeEntity
                {
                    ThemeID = Convert.ToInt32(reader["ThemeID"]),
                    ThemeName = reader["ThemeName"].ToString()
                    // قم بتعبئة باقي خصائص الثيم هنا حسب حقول قاعدة البيانات الفعلية
                };
            }

            return null; // في حال عدم وجود ثيم افتراضي
        }

        /// <summary>
        /// الحذف المنطقي الآمن ضمن سياق ACID Transaction ممرر مسبقاً
        /// </summary>
        public static async Task<bool> SoftDeleteAsync(int themeId, int userId, SqlTransaction transaction)
        {
            // بناء استعلام نظيف خالٍ من الـ Magic Strings ومعتمد على SystemConstants
            string query = $@"
            UPDATE [Themes] 
            SET {SystemConstants.AuditFields.IsDeleted} = 1, 
                {SystemConstants.AuditFields.DeletedBy} = @UserId, 
                {SystemConstants.AuditFields.DeletedAt} = GETDATE() 
            WHERE Theme_ID = @ID";

            SqlParameter[] parameters = {
                new SqlParameter("@ID", themeId),
                new SqlParameter("@UserId", userId)
            };

            // تنفيذ الحذف ضمن سياق الـ ACID Transaction الممرر من الواجهة
            int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(query, parameters, transaction);

            return rowsAffected > 0;
        }

        /// <summary>
        /// جلب الثيمات الجاهزة عبر المحرك المركزي الآمن
        /// </summary>
        public static async Task<List<ThemeEntity>> GetPredefinedThemesAsync()
        {
            var list = new List<ThemeEntity>();
            string query = "SELECT * FROM Sys_Themes WHERE Is_Predefined = 1";
            DataTable dt = await DatabaseHelper.GetTableAsync(query);

            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new ThemeEntity
                    {
                        ThemeID = Convert.ToInt32(r["ThemeID"]),
                        ThemeName = r["ThemeName"].ToString()
                    });
                }
            }

            return list;
        }

        /// <summary>
        /// دالة الحفظ ككتلة واحدة (ACID Transaction - Master/Details) متوافقة مع معمارية الرواد
        /// </summary>
        public static async Task<bool> SaveThemeWithTokensAsync(ThemeEntity master, List<ThemeTokenEntity> details, FormMode mode)
        {
            // اعتماد المحرك المركزي المعزول DatabaseHelper.ExecuteTransactionAsync لضمان التراجع التلقائي (Rollback) عند الفشل
            return await DatabaseHelper.ExecuteTransactionAsync(async (transaction) =>
            {
                // 1. حفظ رأس الثيم (Sys_Themes - Master) وأخذ الـ Scope_Identity()
                string masterQuery = @"
                    INSERT INTO Sys_Themes (ThemeName, Is_Default, Is_Active) 
                    OUTPUT INSERTED.ThemeID 
                    VALUES (@ThemeName, @IsDefault, @IsActive)";

                SqlParameter[] masterParams = {
                    new SqlParameter("@ThemeName", (object)master.ThemeName ?? DBNull.Value),
                    new SqlParameter("@IsDefault", master.IsDefault),
                    new SqlParameter("@IsActive", master.IsActive)
                };

                object scalarResult = await DatabaseHelper.ExecuteScalarAsync(masterQuery, masterParams, transaction);
                int newThemeId = Convert.ToInt32(scalarResult);

                // 2. حفظ تفاصيل رموز الثيم (Sys_Theme_Tokens - Details) مرتبطة بالـ ID الجديد
                if (details != null && details.Count > 0)
                {
                    string detailQuery = @"
                        INSERT INTO Sys_Theme_Tokens (ThemeID, TokenKey, TokenValue) 
                        VALUES (@ThemeID, @TokenKey, @TokenValue)";

                    foreach (var token in details)
                    {
                        SqlParameter[] detailParams = {
                            new SqlParameter("@ThemeID", newThemeId),
                            new SqlParameter("@TokenKey", (object)token.TokenKey ?? DBNull.Value),
                            new SqlParameter("@TokenValue", (object)token.TokenValue ?? DBNull.Value)
                        };

                        await DatabaseHelper.ExecuteNonQueryAsync(detailQuery, detailParams, transaction);
                    }
                }
            });
        }
    }
}