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

            var parameters = new[]
            {
                new SqlParameter("@FormName", SqlDbType.NVarChar, 100) { Value = formName.Trim() }
            };

            DataTable table = await DatabaseHelper.GetTableAsync(sql, parameters);
            if (table == null)
                return result;

            foreach (DataRow row in table.Rows)
            {
                result.Add(new FormFieldRuleEntity
                {
                    RuleID = Convert.ToInt32(row["RuleID"]),
                    FormName = Convert.ToString(row["FormName"]),
                    ControlName = Convert.ToString(row["ControlName"]),
                    DisplayLabel = Convert.ToString(row["DisplayLabel"]),
                    IsRequired = row["Is_Required"] != DBNull.Value && Convert.ToBoolean(row["Is_Required"]),
                    IsActive = row["Is_Active"] != DBNull.Value && Convert.ToBoolean(row["Is_Active"]),
                    UpdatedBy = row["Updated_By"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["Updated_By"]),
                    UpdatedAt = row["Updated_At"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["Updated_At"])
                });
            }

            return result;
        }

        public static async Task SaveFormRulesAsync(string formName, List<FormFieldRuleEntity> rules, int userId)
        {
            if (string.IsNullOrWhiteSpace(formName))
                throw new ArgumentException("اسم الشاشة مطلوب.", nameof(formName));

            if (rules == null || rules.Count == 0)
                return;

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

            string cleanFormName = formName.Trim();
            object dbUserId = userId > 0 ? (object)userId : DBNull.Value;

            await DatabaseHelper.ExecuteTransactionAsync(async trans =>
            {
                foreach (FormFieldRuleEntity rule in rules)
                {
                    if (rule == null || string.IsNullOrWhiteSpace(rule.ControlName))
                        continue;

                    string cleanControl = rule.ControlName.Trim();
                    string cleanLabel = string.IsNullOrWhiteSpace(rule.DisplayLabel)
                        ? cleanControl
                        : rule.DisplayLabel.Trim();

                    var parameters = new[]
                    {
                        new SqlParameter("@FormName", SqlDbType.NVarChar, 100) { Value = cleanFormName },
                        new SqlParameter("@ControlName", SqlDbType.NVarChar, 100) { Value = cleanControl },
                        new SqlParameter("@DisplayLabel", SqlDbType.NVarChar, 150) { Value = cleanLabel },
                        new SqlParameter("@IsRequired", SqlDbType.Bit) { Value = rule.IsRequired },
                        new SqlParameter("@IsActive", SqlDbType.Bit) { Value = rule.IsActive },
                        new SqlParameter("@UpdatedBy", SqlDbType.Int) { Value = dbUserId }
                    };

                    await DatabaseHelper.ExecuteNonQueryAsync(mergeSql, parameters, trans);
                }
            });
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

            await DatabaseHelper.ExecuteTransactionAsync(async trans =>
            {
                var parameters = new[]
                {
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = userId },
                    new SqlParameter("@ThemeId", SqlDbType.Int) { Value = themeId }
                };

                await DatabaseHelper.ExecuteNonQueryAsync(sql, parameters, trans);
            });
        }

        public static async Task<int?> GetUserThemeIdAsync(int userId)
        {
            if (userId <= 0)
                return null;

            const string sql = @"
                SELECT TOP 1 ut.ThemeID
                FROM dbo.Sys_User_Themes ut
                INNER JOIN dbo.Sys_Themes t ON t.ThemeID = ut.ThemeID
                WHERE ut.User_ID = @UserId AND t.Is_Active = 1;";

            var parameters = new[]
            {
                new SqlParameter("@UserId", SqlDbType.Int) { Value = userId }
            };

            object value = await DatabaseHelper.ExecuteScalarAsync(sql, parameters);
            return value == null || value == DBNull.Value ? (int?)null : Convert.ToInt32(value);
        }
    }
}