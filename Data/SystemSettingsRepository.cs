using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public sealed class SystemSettingsRepository
    {
        /// <summary>
        /// تحميل إعدادات الخانات العشرية من dbo.System_Settings وتطبيقها في SystemSettingsHelper.
        /// في حال لم يُنفَّذ سكربت إنشاء الجدول بعد، تستمر المنظومة بسلاسة بالقيم الافتراضية دون تعطل.
        /// </summary>
        public async Task<bool> LoadIntoHelperAsync()
        {
            try
            {
                var map = await GetAllSettingsMapAsync();
                if (map.Count == 0)
                    return false;

                SystemSettingsHelper.ApplySettings(map);
                return true;
            }
            catch (Exception ex)
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "SystemSettings_Load");
                return false;
            }
        }

        public async Task<Dictionary<string, string>> GetAllSettingsMapAsync()
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            string checkSql = $"SELECT CASE WHEN OBJECT_ID(N'dbo.{SystemConstants.Tables.System_Settings}', N'U') IS NULL THEN 0 ELSE 1 END;";
            object existsObj = await DatabaseHelper.ExecuteScalarAsync(checkSql);
            if (Convert.ToInt32(existsObj) == 0)
                return dict;

            string query = $@"
                SELECT Setting_Key, Setting_Value
                FROM {SystemConstants.Tables.System_Settings}";

            DataTable dt = await DatabaseHelper.GetTableAsync(query);
            if (dt == null) return dict;

            foreach (DataRow row in dt.Rows)
            {
                string key = row["Setting_Key"]?.ToString();
                if (string.IsNullOrWhiteSpace(key)) continue;
                dict[key] = row["Setting_Value"] == DBNull.Value ? string.Empty : row["Setting_Value"].ToString();
            }

            return dict;
        }

        public async Task<ModuleDecimalSettingsDto> GetDecimalSettingsAsync()
        {
            var map = await GetAllSettingsMapAsync();
            SystemSettingsHelper.ApplySettings(map);

            return new ModuleDecimalSettingsDto
            {
                AccountingDecimals = SystemSettingsHelper.AccountingDecimals,
                ExchangeRateDecimals = SystemSettingsHelper.ExchangeRateDecimals,
                SalesPriceDecimals = SystemSettingsHelper.SalesPriceDecimals,
                SalesQuantityDecimals = SystemSettingsHelper.SalesQuantityDecimals,
                SalesDiscountDecimals = SystemSettingsHelper.DiscountDecimals,
                InventoryPriceDecimals = SystemSettingsHelper.PriceDecimals,
                InventoryQuantityDecimals = SystemSettingsHelper.QuantityDecimals
            };
        }

        public async Task SaveDecimalSettingsAsync(ModuleDecimalSettingsDto dto, int actorUserId, SqlTransaction trans)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));
            if (UserSession.UserId > 0 && !UserSession.IsSuperAdmin)
                throw new UnauthorizedAccessException("تعديل متغيرات الإدارات متاح لمدير النظام الكامل فقط.");

            string checkSql = $"SELECT CASE WHEN OBJECT_ID(N'dbo.{SystemConstants.Tables.System_Settings}', N'U') IS NULL THEN 0 ELSE 1 END;";
            object existsObj = await DatabaseHelper.ExecuteScalarAsync(checkSql, null, trans);
            if (Convert.ToInt32(existsObj) == 0)
            {
                throw new InvalidOperationException(
                    "جدول متغيرات الإدارات (dbo.System_Settings) غير موجود بعد.\nيرجى تشغيل السكربت Database/Schema/003_Create_System_Settings.sql أولاً.");
            }

            var entries = new List<SystemSettingItemDto>
            {
                CreateDecimalItem(SystemSettingKeys.AccountingDecimals, "Accounting", dto.AccountingDecimals, "خانات المبالغ المحاسبية"),
                CreateDecimalItem(SystemSettingKeys.ExchangeRateDecimals, "Accounting", dto.ExchangeRateDecimals, "خانات أسعار الصرف"),
                CreateDecimalItem(SystemSettingKeys.SalesPriceDecimals, "Sales", dto.SalesPriceDecimals, "خانات أسعار البيع"),
                CreateDecimalItem(SystemSettingKeys.SalesQuantityDecimals, "Sales", dto.SalesQuantityDecimals, "خانات كميات المبيعات"),
                CreateDecimalItem(SystemSettingKeys.SalesDiscountDecimals, "Sales", dto.SalesDiscountDecimals, "خانات الخصومات والنسب"),
                CreateDecimalItem(SystemSettingKeys.InventoryPriceDecimals, "Inventory", dto.InventoryPriceDecimals, "خانات أسعار الأصناف المخزنية"),
                CreateDecimalItem(SystemSettingKeys.InventoryQuantityDecimals, "Inventory", dto.InventoryQuantityDecimals, "خانات الكميات المخزنية")
            };

            string upsertSql = $@"
                IF EXISTS (SELECT 1 FROM {SystemConstants.Tables.System_Settings} WHERE Setting_Key = @Key)
                BEGIN
                    UPDATE {SystemConstants.Tables.System_Settings}
                    SET Setting_Value = @Value,
                        Updated_By = @ActorUserId,
                        Updated_At = GETDATE()
                    WHERE Setting_Key = @Key;
                END
                ELSE
                BEGIN
                    INSERT INTO {SystemConstants.Tables.System_Settings}
                        (Setting_Key, Module_Key, Setting_Value, Value_Type, Display_Name, Updated_By, Updated_At)
                    VALUES
                        (@Key, @ModuleKey, @Value, N'INT', @DisplayName, @ActorUserId, GETDATE());
                END;";

            foreach (var item in entries)
            {
                await DatabaseHelper.ExecuteNonQueryAsync(
                    upsertSql,
                    new[]
                    {
                        new SqlParameter("@Key", SqlDbType.NVarChar, 100) { Value = item.SettingKey },
                        new SqlParameter("@ModuleKey", SqlDbType.NVarChar, 50) { Value = item.ModuleKey },
                        new SqlParameter("@Value", SqlDbType.NVarChar, 500) { Value = item.SettingValue },
                        new SqlParameter("@DisplayName", SqlDbType.NVarChar, 150) { Value = item.DisplayName },
                        new SqlParameter("@ActorUserId", SqlDbType.Int) { Value = actorUserId > 0 ? (object)actorUserId : DBNull.Value }
                    },
                    trans);
            }

            string summary =
                $"Acc={SystemSettingsHelper.ClampDecimals(dto.AccountingDecimals)} | " +
                $"Fx={SystemSettingsHelper.ClampDecimals(dto.ExchangeRateDecimals)} | " +
                $"SalesPrice={SystemSettingsHelper.ClampDecimals(dto.SalesPriceDecimals)} | " +
                $"SalesQty={SystemSettingsHelper.ClampDecimals(dto.SalesQuantityDecimals)} | " +
                $"SalesDisc={SystemSettingsHelper.ClampDecimals(dto.SalesDiscountDecimals)} | " +
                $"InvPrice={SystemSettingsHelper.ClampDecimals(dto.InventoryPriceDecimals)} | " +
                $"InvQty={SystemSettingsHelper.ClampDecimals(dto.InventoryQuantityDecimals)}";

            DatabaseHelper.LogAuditTransaction(
                trans,
                SystemConstants.Tables.System_Settings,
                "Decimals",
                "UPDATE",
                null,
                summary,
                "تحديث متغيرات الخانات العشرية للإدارات",
                actorUserId > 0 ? (int?)actorUserId : null);
        }

        private static SystemSettingItemDto CreateDecimalItem(string key, string moduleKey, int value, string displayName)
        {
            return new SystemSettingItemDto
            {
                SettingKey = key,
                ModuleKey = moduleKey,
                SettingValue = SystemSettingsHelper.ClampDecimals(value).ToString(),
                ValueType = "INT",
                DisplayName = displayName
            };
        }
    }
}
