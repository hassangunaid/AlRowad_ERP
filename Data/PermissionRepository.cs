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
    public sealed class PermissionRepository
    {
        private static async Task<bool> PermissionTablesExistAsync(SqlTransaction trans = null)
        {
            string sql = $@"
                SELECT CASE
                    WHEN OBJECT_ID(N'dbo.{SystemConstants.Tables.Permissions}', N'U') IS NOT NULL
                     AND OBJECT_ID(N'dbo.{SystemConstants.Tables.User_Permissions}', N'U') IS NOT NULL
                    THEN 1 ELSE 0
                END;";

            object res = await DatabaseHelper.ExecuteScalarAsync(sql, null, trans);
            return Convert.ToInt32(res) == 1;
        }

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
                        UPDATE {SystemConstants.Tables.Permissions}
                        SET Module_Name = @ModuleName,
                            Display_Name = @DisplayName,
                            Sort_Order = @SortOrder
                        WHERE Permission_Code = @Code
                          AND Display_Name = Permission_Code
                          AND @DisplayName <> Permission_Code;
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

        /// <summary>
        /// جلب صلاحيات مستخدم محدد لتحميلها في UserSession عند تسجيل الدخول.
        /// تعيد قائمة فارغة بأمان إذا لم تُنفَّذ جداول الصلاحيات بعد.
        /// </summary>
        public async Task<List<UserPermissionGrant>> GetUserGrantsAsync(int userId)
        {
            var grants = new List<UserPermissionGrant>();
            if (userId <= 0) return grants;

            try
            {
                if (!await PermissionTablesExistAsync())
                    return grants;

                string sql = $@"
                    SELECT Permission_Code, Can_View, Can_Add, Can_Edit, Can_Delete, Can_Print
                    FROM {SystemConstants.Tables.User_Permissions}
                    WHERE User_ID = @UserID";

                DataTable dt = await DatabaseHelper.GetTableAsync(
                    sql,
                    new[] { new SqlParameter("@UserID", SqlDbType.Int) { Value = userId } });

                if (dt == null) return grants;

                foreach (DataRow row in dt.Rows)
                {
                    grants.Add(new UserPermissionGrant
                    {
                        PermissionCode = row["Permission_Code"]?.ToString() ?? string.Empty,
                        CanView = row["Can_View"] != DBNull.Value && Convert.ToBoolean(row["Can_View"]),
                        CanAdd = row["Can_Add"] != DBNull.Value && Convert.ToBoolean(row["Can_Add"]),
                        CanEdit = row["Can_Edit"] != DBNull.Value && Convert.ToBoolean(row["Can_Edit"]),
                        CanDelete = row["Can_Delete"] != DBNull.Value && Convert.ToBoolean(row["Can_Delete"]),
                        CanPrint = row["Can_Print"] != DBNull.Value && Convert.ToBoolean(row["Can_Print"])
                    });
                }
            }
            catch (Exception ex)
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "Permissions_LoadGrants");
            }

            return grants;
        }

        /// <summary>
        /// جلب مصفوفة الصلاحيات الكاملة لمستخدم محدد (كل الشاشات النشطة في dbo.Permissions).
        /// </summary>
        public async Task<List<UserPermissionDto>> GetUserPermissionsMatrixAsync(int userId)
        {
            var items = new List<UserPermissionDto>();
            if (!await PermissionTablesExistAsync())
            {
                throw new InvalidOperationException(
                    "جداول الصلاحيات (dbo.Permissions / dbo.User_Permissions) غير موجودة بعد.\nيرجى تشغيل السكربت Database/Schema/002_Create_User_Permissions.sql أولاً.");
            }

            string sql = $@"
                SELECT P.Permission_Code,
                       P.Module_Name,
                       P.Display_Name,
                       P.Sort_Order,
                       ISNULL(UP.Can_View, CAST(0 AS BIT)) AS Can_View,
                       ISNULL(UP.Can_Add, CAST(0 AS BIT)) AS Can_Add,
                       ISNULL(UP.Can_Edit, CAST(0 AS BIT)) AS Can_Edit,
                       ISNULL(UP.Can_Delete, CAST(0 AS BIT)) AS Can_Delete,
                       ISNULL(UP.Can_Print, CAST(0 AS BIT)) AS Can_Print
                FROM {SystemConstants.Tables.Permissions} P
                LEFT JOIN {SystemConstants.Tables.User_Permissions} UP
                    ON UP.Permission_Code = P.Permission_Code AND UP.User_ID = @UserID
                WHERE P.Is_Active = 1
                ORDER BY P.Sort_Order ASC, P.Module_Name ASC, P.Display_Name ASC";

            DataTable dt = await DatabaseHelper.GetTableAsync(
                sql,
                new[] { new SqlParameter("@UserID", SqlDbType.Int) { Value = userId } });

            if (dt == null) return items;

            foreach (DataRow row in dt.Rows)
            {
                string code = row["Permission_Code"]?.ToString() ?? string.Empty;
                items.Add(new UserPermissionDto
                {
                    PermissionCode = code,
                    ModuleName = row["Module_Name"]?.ToString() ?? string.Empty,
                    DisplayName = row["Display_Name"]?.ToString() ?? string.Empty,
                    SortOrder = row["Sort_Order"] != DBNull.Value ? Convert.ToInt32(row["Sort_Order"]) : 0,
                    CanView = row["Can_View"] != DBNull.Value && Convert.ToBoolean(row["Can_View"]),
                    CanAdd = row["Can_Add"] != DBNull.Value && Convert.ToBoolean(row["Can_Add"]),
                    CanEdit = row["Can_Edit"] != DBNull.Value && Convert.ToBoolean(row["Can_Edit"]),
                    CanDelete = row["Can_Delete"] != DBNull.Value && Convert.ToBoolean(row["Can_Delete"]),
                    CanPrint = row["Can_Print"] != DBNull.Value && Convert.ToBoolean(row["Can_Print"]),
                    IsOperationPermission = ScreenPermissionDiscovery.IsOperationPermissionCode(code)
                });
            }

            return items;
        }

        /// <summary>
        /// حفظ مصفوفة صلاحيات مستخدم داخل معاملة ذرية مع تسجيل التعديل في سجل التدقيق.
        /// </summary>
        public async Task SaveUserPermissionsAsync(
            int userId,
            IEnumerable<UserPermissionDto> permissions,
            int actorUserId,
            SqlTransaction trans)
        {
            if (userId <= 0) throw new InvalidOperationException("يرجى اختيار مستخدم صالح.");
            if (permissions == null) throw new ArgumentNullException(nameof(permissions));
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));
            if (UserSession.UserId > 0 && !UserSession.IsSuperAdmin)
                throw new UnauthorizedAccessException("تعديل صلاحيات المستخدمين متاح لمدير النظام الكامل فقط.");

            if (!await PermissionTablesExistAsync(trans))
            {
                throw new InvalidOperationException(
                    "جداول الصلاحيات (dbo.Permissions / dbo.User_Permissions) غير موجودة بعد.\nيرجى تشغيل السكربت Database/Schema/002_Create_User_Permissions.sql أولاً.");
            }

            string upsertSql = $@"
                IF EXISTS (SELECT 1 FROM {SystemConstants.Tables.User_Permissions} WHERE User_ID = @UserID AND Permission_Code = @Code)
                BEGIN
                    UPDATE {SystemConstants.Tables.User_Permissions}
                    SET Can_View = @CanView,
                        Can_Add = @CanAdd,
                        Can_Edit = @CanEdit,
                        Can_Delete = @CanDelete,
                        Can_Print = @CanPrint,
                        Updated_By = @ActorUserId,
                        Updated_At = GETDATE()
                    WHERE User_ID = @UserID AND Permission_Code = @Code;
                END
                ELSE
                BEGIN
                    INSERT INTO {SystemConstants.Tables.User_Permissions}
                        (User_ID, Permission_Code, Can_View, Can_Add, Can_Edit, Can_Delete, Can_Print, Updated_By, Updated_At)
                    VALUES
                        (@UserID, @Code, @CanView, @CanAdd, @CanEdit, @CanDelete, @CanPrint, @ActorUserId, GETDATE());
                END;";

            var list = permissions.ToList();
            int grantedScreens = 0;

            foreach (var item in list)
            {
                if (string.IsNullOrWhiteSpace(item.PermissionCode)) continue;

                if (item.CanView || item.CanAdd || item.CanEdit || item.CanDelete || item.CanPrint)
                    grantedScreens++;

                await DatabaseHelper.ExecuteNonQueryAsync(
                    upsertSql,
                    new[]
                    {
                        new SqlParameter("@UserID", SqlDbType.Int) { Value = userId },
                        new SqlParameter("@Code", SqlDbType.NVarChar, 100) { Value = item.PermissionCode.Trim() },
                        new SqlParameter("@CanView", SqlDbType.Bit) { Value = item.CanView },
                        new SqlParameter("@CanAdd", SqlDbType.Bit) { Value = item.CanAdd },
                        new SqlParameter("@CanEdit", SqlDbType.Bit) { Value = item.CanEdit },
                        new SqlParameter("@CanDelete", SqlDbType.Bit) { Value = item.CanDelete },
                        new SqlParameter("@CanPrint", SqlDbType.Bit) { Value = item.CanPrint },
                        new SqlParameter("@ActorUserId", SqlDbType.Int) { Value = actorUserId > 0 ? (object)actorUserId : DBNull.Value }
                    },
                    trans);
            }

            DatabaseHelper.LogAuditTransaction(
                trans,
                SystemConstants.Tables.User_Permissions,
                userId.ToString(),
                "UPDATE",
                null,
                $"تم تحديث صلاحيات المستخدم ({userId}) — عدد الشاشات الممنوحة: {grantedScreens} من {list.Count}",
                "تحديث مصفوفة الصلاحيات",
                actorUserId > 0 ? (int?)actorUserId : null);
        }
    }
}
