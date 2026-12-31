using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public sealed class SystemWorkspaceRepository
    {
        public async Task<SystemInfoDto> GetSystemInfoAsync()
        {
            var fallback = new SystemInfoDto();
            try
            {
                object exists = await DatabaseHelper.ExecuteScalarAsync(
                    "SELECT CASE WHEN OBJECT_ID(N'dbo.System_Info', N'U') IS NULL THEN 0 ELSE 1 END;");
                if (Convert.ToInt32(exists) == 0)
                    return fallback;

                DataTable dt = await DatabaseHelper.GetTableAsync(@"
                    SELECT TOP 1 System_Name_Ar, System_Name_En, Version_Number, Release_Date,
                                 Vendor_Name, Support_Phone, Support_Email, License_Info, Release_Notes
                    FROM dbo.System_Info
                    ORDER BY Info_ID DESC;");
                if (dt == null || dt.Rows.Count == 0)
                    return fallback;

                DataRow r = dt.Rows[0];
                return new SystemInfoDto
                {
                    SystemNameAr = r["System_Name_Ar"]?.ToString()?.Trim() ?? fallback.SystemNameAr,
                    SystemNameEn = r["System_Name_En"]?.ToString()?.Trim() ?? fallback.SystemNameEn,
                    VersionNumber = r["Version_Number"]?.ToString()?.Trim() ?? fallback.VersionNumber,
                    ReleaseDate = r["Release_Date"] != DBNull.Value ? Convert.ToDateTime(r["Release_Date"]) : fallback.ReleaseDate,
                    VendorName = r["Vendor_Name"]?.ToString()?.Trim() ?? fallback.VendorName,
                    SupportPhone = r["Support_Phone"]?.ToString()?.Trim() ?? string.Empty,
                    SupportEmail = r["Support_Email"]?.ToString()?.Trim() ?? string.Empty,
                    LicenseInfo = r["License_Info"]?.ToString()?.Trim() ?? string.Empty,
                    ReleaseNotes = r["Release_Notes"]?.ToString()?.Trim() ?? string.Empty
                };
            }
            catch
            {
                return fallback;
            }
        }

        public async Task<List<FavoriteScreenDto>> GetUserFavoritesAsync(int userId)
        {
            var list = new List<FavoriteScreenDto>();
            if (userId <= 0) return list;

            try
            {
                object exists = await DatabaseHelper.ExecuteScalarAsync(@"
                    SELECT CASE
                        WHEN OBJECT_ID(N'dbo.User_Favorite_Screens', N'U') IS NOT NULL
                         AND OBJECT_ID(N'dbo.Permissions', N'U') IS NOT NULL
                        THEN 1 ELSE 0
                    END;");
                if (Convert.ToInt32(exists) == 0)
                    return list;

                DataTable dt = await DatabaseHelper.GetTableAsync(@"
                    SELECT F.Permission_Code, P.Module_Name, P.Display_Name, F.Sort_Order
                    FROM dbo.User_Favorite_Screens F
                    INNER JOIN dbo.Permissions P ON P.Permission_Code = F.Permission_Code
                    WHERE F.User_ID = @UserID AND P.Is_Active = 1
                    ORDER BY F.Sort_Order ASC, P.Display_Name ASC;",
                    new[] { new SqlParameter("@UserID", SqlDbType.Int) { Value = userId } });

                if (dt == null) return list;
                foreach (DataRow r in dt.Rows)
                {
                    string code = r["Permission_Code"]?.ToString()?.Trim() ?? string.Empty;
                    if (ScreenPermissionDiscovery.IsOperationPermissionCode(code))
                        continue;

                    list.Add(new FavoriteScreenDto
                    {
                        PermissionCode = code,
                        ModuleName = r["Module_Name"]?.ToString()?.Trim() ?? string.Empty,
                        DisplayName = r["Display_Name"]?.ToString()?.Trim() ?? code,
                        SortOrder = r["Sort_Order"] != DBNull.Value ? Convert.ToInt32(r["Sort_Order"]) : 100,
                        IsFavorite = true
                    });
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "SystemWorkspaceRepository.GetUserFavoritesAsync");
            }

            return list;
        }

        public async Task SaveUserFavoritesAsync(int userId, IEnumerable<string> permissionCodes)
        {
            if (userId <= 0) throw new InvalidOperationException("يرجى تسجيل الدخول أولاً.");

            object exists = await DatabaseHelper.ExecuteScalarAsync(
                "SELECT CASE WHEN OBJECT_ID(N'dbo.User_Favorite_Screens', N'U') IS NULL THEN 0 ELSE 1 END;");
            if (Convert.ToInt32(exists) == 0)
                throw new InvalidOperationException("جدول المفضلة غير موجود. يرجى تشغيل السكربت 008_Create_SystemInfo_And_Favorites.sql أولاً.");

            await DatabaseHelper.ExecuteTransactionAsync(async trans =>
            {
                await DatabaseHelper.ExecuteNonQueryAsync(
                    "DELETE FROM dbo.User_Favorite_Screens WHERE User_ID = @UserID;",
                    new[] { new SqlParameter("@UserID", SqlDbType.Int) { Value = userId } },
                    trans);

                int order = 10;
                int count = 0;
                foreach (string rawCode in permissionCodes)
                {
                    if (string.IsNullOrWhiteSpace(rawCode)) continue;
                    await DatabaseHelper.ExecuteNonQueryAsync(@"
                        INSERT INTO dbo.User_Favorite_Screens (User_ID, Permission_Code, Sort_Order, Created_At)
                        VALUES (@UserID, @Code, @SortOrder, GETDATE());",
                        new[]
                        {
                            new SqlParameter("@UserID", SqlDbType.Int) { Value = userId },
                            new SqlParameter("@Code", SqlDbType.NVarChar, 100) { Value = rawCode.Trim() },
                            new SqlParameter("@SortOrder", SqlDbType.Int) { Value = order }
                        },
                        trans);
                    order += 10;
                    count++;
                }

                DatabaseHelper.LogAuditTransaction(
                    trans,
                    "User_Favorite_Screens",
                    userId.ToString(),
                    "UPDATE",
                    null,
                    $"تحديث الشاشات المفضلة للمستخدم ({userId}) — العدد: {count}",
                    "تحديث الشاشات المفضلة",
                    userId);
            });
        }

        public async Task<bool> VerifyUserPasswordAsync(int userId, string plainPassword)
        {
            if (userId <= 0 || string.IsNullOrEmpty(plainPassword)) return false;

            object hashObj = await DatabaseHelper.ExecuteScalarAsync(
                "SELECT Password_Hash FROM dbo.Users WHERE User_ID = @UserID AND Is_Active = 1;",
                new[] { new SqlParameter("@UserID", SqlDbType.Int) { Value = userId } });

            string storedHash = hashObj?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(storedHash)) return false;

            return PasswordHasher.VerifyPassword(plainPassword, storedHash, out _);
        }

        public async Task<List<SystemAlertDto>> GetSystemAlertsAsync()
        {
            var alerts = new List<SystemAlertDto>();

            try
            {
                // 1) تنبيه رصيد حساب وسيط الحراجات غير المقفل (الحسابات الفالتة/المعلقة)
                object clearingAccObj = await DatabaseHelper.ExecuteScalarAsync(@"
                    IF OBJECT_ID(N'dbo.Agency_Settings', N'U') IS NOT NULL
                       AND COL_LENGTH(N'dbo.Agency_Settings', N'Auction_Clearing_Acc_ID') IS NOT NULL
                        SELECT TOP 1 Auction_Clearing_Acc_ID FROM dbo.Agency_Settings WHERE ISNULL(Auction_Clearing_Acc_ID, '') <> '';
                    ELSE
                        SELECT NULL;");
                string clearingAccId = clearingAccObj?.ToString()?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(clearingAccId))
                {
                    object balObj = await DatabaseHelper.ExecuteScalarAsync(@"
                        SELECT ISNULL(SUM(ISNULL(D.Debit, 0) - ISNULL(D.Credit, 0)), 0)
                        FROM dbo.Journal_Details D
                        INNER JOIN dbo.Journal_Headers H ON H.Journal_ID = D.Journal_ID
                        WHERE ISNULL(H.Is_Deleted, 0) = 0
                          AND RTRIM(D.Acc_ID) = RTRIM(@AccId);",
                        new[] { new SqlParameter("@AccId", SqlDbType.NVarChar, 50) { Value = clearingAccId } });

                    decimal clearingBal = balObj != null && balObj != DBNull.Value ? Convert.ToDecimal(balObj) : 0m;
                    if (Math.Abs(clearingBal) > 0.01m)
                    {
                        alerts.Add(new SystemAlertDto
                        {
                            Severity = "عاجل",
                            Category = "حسابات وسيطة غير مقفلة",
                            Message = $"رصيد حساب وسيط الحراجات ({clearingAccId}) غير مقفل: {clearingBal:N2}",
                            Details = "يوجد فارق مفتوح بين فواتير الحراج الفوري وفواتير تجميع المشترين يتطلب المراجعة والتسوية.",
                            TargetScreenCode = "AuctionFarmerSettlementForm",
                            TargetScreenName = "تسوية المزارعين (الحراجات)"
                        });
                    }
                }

                // 2) فواتير الحراج غير المسوّاة للمزارعين
                object unsettledObj = await DatabaseHelper.ExecuteScalarAsync(@"
                    IF OBJECT_ID(N'dbo.Auction_Receipt_Headers', N'U') IS NOT NULL
                       AND COL_LENGTH(N'dbo.Auction_Receipt_Headers', N'Is_Settled') IS NOT NULL
                        SELECT COUNT(1) FROM dbo.Auction_Receipt_Headers WHERE ISNULL(Is_Deleted, 0) = 0 AND ISNULL(Is_Settled, 0) = 0;
                    ELSE
                        SELECT 0;");
                int unsettledCount = Convert.ToInt32(unsettledObj);
                if (unsettledCount > 0)
                {
                    alerts.Add(new SystemAlertDto
                    {
                        Severity = "تنبيه",
                        Category = "الوكيل الوسيط (الحراجات)",
                        Message = $"يوجد ({unsettledCount}) فاتورة حراج غير مسوّاة للمزارعين.",
                        Details = "يرجى مراجعة شاشة تسوية المزارعين لإقفال قيود الاستحقاق.",
                        TargetScreenCode = "AuctionFarmerSettlementForm",
                        TargetScreenName = "تسوية المزارعين (الحراجات)"
                    });
                }

                // 3) سطور حراج مفتوحة غير منزّلة في فواتير المشترين
                object unbilledAuctionObj = await DatabaseHelper.ExecuteScalarAsync(@"
                    IF OBJECT_ID(N'dbo.Auction_Sales_Details', N'U') IS NOT NULL
                        SELECT COUNT(1)
                        FROM dbo.Auction_Sales_Details D
                        INNER JOIN dbo.Auction_Receipt_Headers H ON H.Receipt_ID = D.Receipt_ID
                        WHERE ISNULL(H.Is_Deleted, 0) = 0 AND ISNULL(D.Is_Billed_To_Buyer, 0) = 0;
                    ELSE
                        SELECT 0;");
                int unbilledAuctionCount = Convert.ToInt32(unbilledAuctionObj);
                if (unbilledAuctionCount > 0)
                {
                    alerts.Add(new SystemAlertDto
                    {
                        Severity = "تنبيه",
                        Category = "تجميع الحراجات",
                        Message = $"يوجد ({unbilledAuctionCount}) سطر بيع حراج لم يُنزّل في فواتير المشترين.",
                        Details = "افتح شاشة تجميع الحراجات لتحميل السطور غير المفوترة وإثبات مديونية المشترين.",
                        TargetScreenCode = "AuctionSalesDetails",
                        TargetScreenName = "تجميع الحراجات (فواتير المشترين)"
                    });
                }

                // 4) القيود المحاسبية المسودة غير المرحّلة
                object draftJournalsObj = await DatabaseHelper.ExecuteScalarAsync(@"
                    IF OBJECT_ID(N'dbo.Journal_Headers', N'U') IS NOT NULL
                        SELECT COUNT(1) FROM dbo.Journal_Headers WHERE ISNULL(Is_Deleted, 0) = 0 AND ISNULL(Is_Posted, 0) = 0;
                    ELSE
                        SELECT 0;");
                int draftCount = Convert.ToInt32(draftJournalsObj);
                if (draftCount > 0)
                {
                    alerts.Add(new SystemAlertDto
                    {
                        Severity = "معلومة",
                        Category = "القيود المحاسبية",
                        Message = $"يوجد ({draftCount}) قيد محاسبي في حالة مسوّدة (غير مرحّل).",
                        Details = "تُنشأ القيود التلقائية كمسودة لحين مراجعتها وترحيلها.",
                        TargetScreenCode = "Frm_QuickAccountReview",
                        TargetScreenName = "شاشة التدخل السريع"
                    });
                }

                // 5) بنود حمولات الوكيل المسوّق غير المفوترة للمزارع
                object unbilledMarketerObj = await DatabaseHelper.ExecuteScalarAsync(@"
                    IF OBJECT_ID(N'dbo.Shipment_Receipt_Details', N'U') IS NOT NULL
                        SELECT COUNT(1) FROM dbo.Shipment_Receipt_Details WHERE ISNULL(Is_Invoiced_To_Farmer, 0) = 0;
                    ELSE
                        SELECT 0;");
                int unbilledMarketerCount = Convert.ToInt32(unbilledMarketerObj);
                if (unbilledMarketerCount > 0)
                {
                    alerts.Add(new SystemAlertDto
                    {
                        Severity = "معلومة",
                        Category = "الوكيل المسوّق",
                        Message = $"يوجد ({unbilledMarketerCount}) بند حمولة مسوّق غير مفوتر للمزارعين.",
                        Details = "يمكنك مراجعتها وتقييمها عبر مساعد التقييم الفعلي.",
                        TargetScreenCode = "ShipmentEvaluationAssistantForm",
                        TargetScreenName = "مساعد التقييم الفعلي"
                    });
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "SystemWorkspaceRepository.GetSystemAlertsAsync");
            }

            return alerts;
        }
    }
}
