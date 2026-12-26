using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public sealed class PermissionRepository
    {
        /// <summary>
        /// مزامنة تلقائية لكل شاشات المشروع المكتشفة (Auto-Discovery) مع جدول dbo.Permissions.
        /// تضيف أي شاشة جديدة تلقائياً دون حذف أو تعديل صلاحيات المستخدمين القائمة.
        /// </summary>
        public async Task<int> SyncDiscoveredScreensAsync(IEnumerable<DiscoveredScreenDto> screens = null)
        {
            string checkSql = $"SELECT CASE WHEN OBJECT_ID(N'dbo.{SystemConstants.Tables.Permissions}', N'U') IS NULL THEN 0 ELSE 1 END;";
            object existsObj = await DatabaseHelper.ExecuteScalarAsync(checkSql);
            if (Convert.ToInt32(existsObj) == 0)
                return 0;

            var list = screens != null
                ? new List<DiscoveredScreenDto>(screens)
                : ScreenPermissionDiscovery.DiscoverScreens();

            if (list.Count == 0)
                return 0;

            int insertedCount = 0;

            await DatabaseHelper.ExecuteTransactionAsync(async trans =>
            {
                string insertIfMissingSql = $@"
                    IF NOT EXISTS (SELECT 1 FROM {SystemConstants.Tables.Permissions} WHERE Permission_Code = @Code)
                    BEGIN
                        INSERT INTO {SystemConstants.Tables.Permissions}
                            (Permission_Code, Module_Name, Display_Name, Sort_Order, Is_Active)
                        VALUES
                            (@Code, @ModuleName, @DisplayName, @SortOrder, 1);
                        SELECT 1;
                    END
                    ELSE
                    BEGIN
                        SELECT 0;
                    END;";

                foreach (var screen in list)
                {
                    object result = await DatabaseHelper.ExecuteScalarAsync(
                        insertIfMissingSql,
                        new[]
                        {
                            new SqlParameter("@Code", SqlDbType.NVarChar, 100) { Value = screen.PermissionCode },
                            new SqlParameter("@ModuleName", SqlDbType.NVarChar, 100) { Value = screen.ModuleName },
                            new SqlParameter("@DisplayName", SqlDbType.NVarChar, 150) { Value = screen.DisplayName },
                            new SqlParameter("@SortOrder", SqlDbType.Int) { Value = screen.SortOrder }
                        },
                        trans);

                    if (Convert.ToInt32(result) == 1)
                        insertedCount++;
                }
            });

            return insertedCount;
        }
    }
}
