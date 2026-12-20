using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public static class ThemeRepository
    {
        public static async Task<List<ThemeEntity>> GetAllThemesAsync()
        {
            const string query = @"
                SELECT ThemeID, ThemeName, Is_Active, Is_Default, Is_Predefined
                FROM dbo.Sys_Themes
                ORDER BY Is_Default DESC, ThemeName, ThemeID;";

            DataTable table = await DatabaseHelper.GetTableAsync(query);
            var themes = new List<ThemeEntity>();

            foreach (DataRow row in table.Rows)
            {
                themes.Add(new ThemeEntity
                {
                    ThemeID = Convert.ToInt32(row["ThemeID"]),
                    ThemeName = Convert.ToString(row["ThemeName"]),
                    IsActive = row["Is_Active"] != DBNull.Value &&
                               Convert.ToBoolean(row["Is_Active"]),
                    IsDefault = row["Is_Default"] != DBNull.Value &&
                                Convert.ToBoolean(row["Is_Default"]),
                    IsPredefined = row["Is_Predefined"] != DBNull.Value &&
                                   Convert.ToBoolean(row["Is_Predefined"])
                });
            }

            return themes;
        }

        public static async Task<ThemeEntity> GetThemeAsync(int themeId)
        {
            const string query = @"
                SELECT ThemeID, ThemeName, Is_Active, Is_Default, Is_Predefined
                FROM dbo.Sys_Themes
                WHERE ThemeID = @ThemeID;";

            SqlParameter[] parameters =
            {
                new SqlParameter("@ThemeID", SqlDbType.Int) { Value = themeId }
            };

            DataTable table = await DatabaseHelper.GetTableAsync(query, parameters);
            if (table.Rows.Count == 0)
                return null;

            DataRow row = table.Rows[0];
            var theme = new ThemeEntity
            {
                ThemeID = Convert.ToInt32(row["ThemeID"]),
                ThemeName = Convert.ToString(row["ThemeName"]),
                IsActive = row["Is_Active"] != DBNull.Value &&
                           Convert.ToBoolean(row["Is_Active"]),
                IsDefault = row["Is_Default"] != DBNull.Value &&
                            Convert.ToBoolean(row["Is_Default"]),
                IsPredefined = row["Is_Predefined"] != DBNull.Value &&
                               Convert.ToBoolean(row["Is_Predefined"])
            };

            const string tokenQuery = @"
                SELECT TokenKey, TokenValue
                FROM dbo.Sys_Theme_Tokens
                WHERE ThemeID = @ThemeID;";

            SqlParameter[] tokenParameters =
            {
                new SqlParameter("@ThemeID", SqlDbType.Int) { Value = theme.ThemeID }
            };
            DataTable tokens = await DatabaseHelper.GetTableAsync(tokenQuery, tokenParameters);
            foreach (DataRow token in tokens.Rows)
            {
                string key = Convert.ToString(token["TokenKey"]);
                if (!string.IsNullOrWhiteSpace(key))
                    theme.Tokens[key] = token["TokenValue"] == DBNull.Value
                        ? string.Empty
                        : Convert.ToString(token["TokenValue"]);
            }

            return theme;
        }

        public static async Task<int> SaveThemeAsync(
            ThemeEntity theme,
            IList<ThemeTokenEntity> tokens)
        {
            if (theme == null)
                throw new ArgumentNullException(nameof(theme));

            if (string.IsNullOrWhiteSpace(theme.ThemeName))
                throw new ArgumentException("يجب إدخال اسم للثيم.", nameof(theme));

            int savedThemeId = 0;
            await DatabaseHelper.ExecuteTransactionAsync(async transaction =>
            {
                if (theme.ThemeID <= 0)
                {
                    const string insertTheme = @"
                        INSERT INTO dbo.Sys_Themes
                            (ThemeName, Is_Default, Is_Active, Is_Predefined)
                        OUTPUT INSERTED.ThemeID
                        VALUES (@ThemeName, 0, @IsActive, 0);";

                    object result = await DatabaseHelper.ExecuteScalarAsync(
                        insertTheme,
                        CreateThemeParameters(theme),
                        transaction);
                    savedThemeId = Convert.ToInt32(result);
                }
                else
                {
                    const string updateTheme = @"
                        IF EXISTS
                        (
                            SELECT 1
                            FROM dbo.Sys_Themes
                            WHERE ThemeID = @ThemeID
                              AND Is_Default = 1
                              AND @IsActive = 0
                        )
                            THROW 51010, N'لا يمكن تعطيل الثيم الافتراضي قبل تعيين ثيم افتراضي آخر.', 1;

                        UPDATE dbo.Sys_Themes
                        SET ThemeName = @ThemeName,
                            Is_Active = @IsActive
                        WHERE ThemeID = @ThemeID;";

                    SqlParameter[] parameters = CreateThemeParameters(theme);
                    Array.Resize(ref parameters, parameters.Length + 1);
                    parameters[parameters.Length - 1] =
                        new SqlParameter("@ThemeID", SqlDbType.Int) { Value = theme.ThemeID };

                    int affected = await DatabaseHelper.ExecuteNonQueryAsync(
                        updateTheme,
                        parameters,
                        transaction);

                    if (affected == 0)
                        throw new InvalidOperationException("لم يعد الثيم المحدد موجوداً.");

                    savedThemeId = theme.ThemeID;
                }

                if (tokens != null)
                {
                    foreach (ThemeTokenEntity token in tokens)
                    {
                        if (token == null || string.IsNullOrWhiteSpace(token.TokenKey))
                            continue;

                        const string saveToken = @"
                            UPDATE dbo.Sys_Theme_Tokens
                            SET TokenValue = @TokenValue
                            WHERE ThemeID = @ThemeID AND TokenKey = @TokenKey;

                            IF @@ROWCOUNT = 0
                                INSERT INTO dbo.Sys_Theme_Tokens
                                    (ThemeID, TokenKey, TokenValue)
                                VALUES (@ThemeID, @TokenKey, @TokenValue);";

                        SqlParameter[] tokenParameters =
                        {
                            new SqlParameter("@ThemeID", SqlDbType.Int) { Value = savedThemeId },
                            new SqlParameter("@TokenKey", SqlDbType.NVarChar, 100)
                                { Value = token.TokenKey },
                            new SqlParameter("@TokenValue", SqlDbType.NVarChar, 500)
                                { Value = (object)token.TokenValue ?? DBNull.Value }
                        };

                        await DatabaseHelper.ExecuteNonQueryAsync(
                            saveToken,
                            tokenParameters,
                            transaction);
                    }
                }
            });

            return savedThemeId;
        }

        public static async Task SetDefaultThemeAsync(int themeId)
        {
            await DatabaseHelper.ExecuteTransactionAsync(async transaction =>
            {
                const string verifyTheme = @"
                    SELECT COUNT(1)
                    FROM dbo.Sys_Themes
                    WHERE ThemeID = @ThemeID AND Is_Active = 1;";

                object exists = await DatabaseHelper.ExecuteScalarAsync(
                    verifyTheme,
                    new[]
                    {
                        new SqlParameter("@ThemeID", SqlDbType.Int) { Value = themeId }
                    },
                    transaction);

                if (Convert.ToInt32(exists) != 1)
                    throw new InvalidOperationException("لا يمكن تعيين ثيم غير موجود أو غير نشط كافتراضي.");

                await DatabaseHelper.ExecuteNonQueryAsync(
                    "UPDATE dbo.Sys_Themes SET Is_Default = 0 WHERE Is_Default = 1;",
                    null,
                    transaction);

                int affected = await DatabaseHelper.ExecuteNonQueryAsync(
                    "UPDATE dbo.Sys_Themes SET Is_Default = 1 WHERE ThemeID = @ThemeID AND Is_Active = 1;",
                    new[]
                    {
                        new SqlParameter("@ThemeID", SqlDbType.Int) { Value = themeId }
                    },
                    transaction);

                if (affected != 1)
                    throw new InvalidOperationException("تعذر تعيين الثيم الافتراضي.");
            });
        }

        public static async Task SetUserThemeAsync(int userId, int themeId)
        {
            if (userId <= 0)
                throw new InvalidOperationException("تعذر تحديد المستخدم الحالي.");

            await DatabaseHelper.ExecuteTransactionAsync(async transaction =>
            {
                const string verifyTheme = @"
                    SELECT COUNT(1)
                    FROM dbo.Sys_Themes
                    WHERE ThemeID = @ThemeID AND Is_Active = 1;";

                object exists = await DatabaseHelper.ExecuteScalarAsync(
                    verifyTheme,
                    new[] { new SqlParameter("@ThemeID", SqlDbType.Int) { Value = themeId } },
                    transaction);

                if (Convert.ToInt32(exists) != 1)
                    throw new InvalidOperationException("لا يمكن اختيار ثيم غير نشط.");

                const string upsertSql = @"
                    UPDATE dbo.Sys_User_Themes
                    SET ThemeID = @ThemeID, Updated_At = GETDATE()
                    WHERE User_ID = @UserID;

                    IF @@ROWCOUNT = 0
                        INSERT INTO dbo.Sys_User_Themes (User_ID, ThemeID, Updated_At)
                        VALUES (@UserID, @ThemeID, GETDATE());";

                await DatabaseHelper.ExecuteNonQueryAsync(
                    upsertSql,
                    new[]
                    {
                        new SqlParameter("@UserID", SqlDbType.Int) { Value = userId },
                        new SqlParameter("@ThemeID", SqlDbType.Int) { Value = themeId }
                    },
                    transaction);
            });
        }

        public static async Task<ThemeEntity> GetEffectiveThemeAsync(int userId)
        {
            if (userId > 0)
            {
                try
                {
                    const string userThemeQuery = @"
                        SELECT TOP 1 ut.ThemeID
                        FROM dbo.Sys_User_Themes ut
                        INNER JOIN dbo.Sys_Themes t ON t.ThemeID = ut.ThemeID
                        WHERE ut.User_ID = @UserID AND t.Is_Active = 1;";

                    object userThemeId = await DatabaseHelper.ExecuteScalarAsync(
                        userThemeQuery,
                        new[] { new SqlParameter("@UserID", SqlDbType.Int) { Value = userId } });

                    if (userThemeId != null && userThemeId != DBNull.Value)
                    {
                        ThemeEntity userTheme = await GetThemeAsync(Convert.ToInt32(userThemeId));
                        if (userTheme != null)
                            return userTheme;
                    }
                }
                catch
                {
                    // الرجوع الآمن للثيم الافتراضي في حال عدم تهيئة جدول تفضيلات المستخدمين
                }
            }

            return await GetDefaultThemeAsync();
        }

        public static async Task<ThemeEntity> GetDefaultThemeAsync()
        {
            const string query = @"
                SELECT TOP 1 ThemeID
                FROM dbo.Sys_Themes
                WHERE Is_Default = 1 AND Is_Active = 1
                ORDER BY ThemeID;";

            object result = await DatabaseHelper.ExecuteScalarAsync(query);
            if (result == null || result == DBNull.Value)
                return null;

            return await GetThemeAsync(Convert.ToInt32(result));
        }

        private static SqlParameter[] CreateThemeParameters(ThemeEntity theme)
        {
            return new[]
            {
                new SqlParameter("@ThemeName", SqlDbType.NVarChar, 150)
                    { Value = theme.ThemeName.Trim() },
                new SqlParameter("@IsActive", SqlDbType.Bit)
                    { Value = theme.IsActive }
            };
        }
    }
}
