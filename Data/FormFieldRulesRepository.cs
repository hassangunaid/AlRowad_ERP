using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public static class FormFieldRulesRepository
    {
        // إذا كان اسم دالة فتح الاتصال في DatabaseHelper مختلفاً، عدّل هذا السطر فقط
        private static SqlConnection CreateConnection() => DatabaseHelper.GetConnection();

        public static async Task<List<FormFieldRuleEntity>> GetRulesByFormAsync(string formName)
        {
            var result = new List<FormFieldRuleEntity>();
            if (string.IsNullOrWhiteSpace(formName))
                return result;

            const string sql = @"
                SELECT RuleID, FormName, ControlName, DisplayLabel, Is_Required, Is_Active, Updated_By, Updated_At
                FROM dbo.Sys_Form_FieldRules
                WHERE FormName = @FormName
                ORDER BY RuleID;";

            using (SqlConnection conn = CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@FormName", SqlDbType.NVarChar, 100).Value = formName.Trim();
                await conn.OpenAsync();

                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new FormFieldRuleEntity
                        {
                            RuleID = reader.GetInt32(0),
                            FormName = reader.GetString(1),
                            ControlName = reader.GetString(2),
                            DisplayLabel = reader.GetString(3),
                            IsRequired = reader.GetBoolean(4),
                            IsActive = reader.GetBoolean(5),
                            UpdatedBy = reader.IsDBNull(6) ? (int?)null : reader.GetInt32(6),
                            UpdatedAt = reader.IsDBNull(7) ? (DateTime?)null : reader.GetDateTime(7)
                        });
                    }
                }
            }

            return result;
        }

        public static async Task SaveFormRulesAsync(string formName, List<FormFieldRuleEntity> rules, int userId)
        {
            if (string.IsNullOrWhiteSpace(formName))
                throw new ArgumentException("اسم الشاشة مطلوب.", nameof(formName));

            const string mergeSql = @"
                MERGE dbo.Sys_Form_FieldRules AS Target
                USING (SELECT @FormName AS FormName, @ControlName AS ControlName) AS Source
                    ON Target.FormName = Source.FormName AND Target.ControlName = Source.ControlName
                WHEN MATCHED THEN
                    UPDATE SET
                        DisplayLabel = @DisplayLabel,
                        Is_Required  = @IsRequired,
                        Is_Active    = @IsActive,
                        Updated_By   = @UpdatedBy,
                        Updated_At   = GETDATE()
                WHEN NOT MATCHED THEN
                    INSERT (FormName, ControlName, DisplayLabel, Is_Required, Is_Active, Updated_By, Updated_At)
                    VALUES (@FormName, @ControlName, @DisplayLabel, @IsRequired, @IsActive, @UpdatedBy, GETDATE());";

            using (SqlConnection conn = CreateConnection())
            {
                await conn.OpenAsync();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (FormFieldRuleEntity rule in rules)
                        {
                            using (var cmd = new SqlCommand(mergeSql, conn, trans))
                            {
                                cmd.Parameters.Add("@FormName", SqlDbType.NVarChar, 100).Value = formName.Trim();
                                cmd.Parameters.Add("@ControlName", SqlDbType.NVarChar, 100).Value = rule.ControlName.Trim();
                                cmd.Parameters.Add("@DisplayLabel", SqlDbType.NVarChar, 150).Value =
                                    string.IsNullOrWhiteSpace(rule.DisplayLabel) ? rule.ControlName.Trim() : rule.DisplayLabel.Trim();
                                cmd.Parameters.Add("@IsRequired", SqlDbType.Bit).Value = rule.IsRequired;
                                cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = rule.IsActive;
                                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = userId > 0 ? (object)userId : DBNull.Value;

                                await cmd.ExecuteNonQueryAsync();
                            }
                        }

                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        public static async Task SaveUserThemeAsync(int userId, int themeId)
        {
            if (userId <= 0)
                throw new InvalidOperationException("تعذر تحديد المستخدم الحالي.");

            const string sql = @"
                MERGE dbo.Sys_User_Themes AS Target
                USING (SELECT @UserId AS User_ID) AS Source
                    ON Target.User_ID = Source.User_ID
                WHEN MATCHED THEN
                    UPDATE SET ThemeID = @ThemeId, Updated_At = GETDATE()
                WHEN NOT MATCHED THEN
                    INSERT (User_ID, ThemeID, Updated_At)
                    VALUES (@UserId, @ThemeId, GETDATE());";

            using (SqlConnection conn = CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@ThemeId", SqlDbType.Int).Value = themeId;
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public static async Task<int?> GetUserThemeIdAsync(int userId)
        {
            if (userId <= 0)
                return null;

            const string sql = @"
                SELECT ut.ThemeID
                FROM dbo.Sys_User_Themes ut
                INNER JOIN dbo.Sys_Themes t ON t.ThemeID = ut.ThemeID
                WHERE ut.User_ID = @UserId AND t.Is_Active = 1;";

            using (SqlConnection conn = CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                await conn.OpenAsync();
                object value = await cmd.ExecuteScalarAsync();
                return value == null || value == DBNull.Value ? (int?)null : Convert.ToInt32(value);
            }
        }
    }
}
