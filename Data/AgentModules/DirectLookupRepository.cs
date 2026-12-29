using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Models;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    /// <summary>
    /// مستودع مركزي للتحقق الفوري من الكتابة المباشرة في حقول البحث (المزارع / المشتري / الصنف / الوحدة / السائق).
    /// يدعم المطابقة الدقيقة بالمعرّف أو الاسم، ويكشف تعدد النتائج لفتح شاشة البحث (F9) مفلترة تلقائياً.
    /// </summary>
    public sealed class DirectLookupRepository
    {
        public async Task<DirectLookupMatchDto> ResolveFarmerAsync(string input, bool requireIsFarmerFlag = true)
        {
            string q = (input ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(q))
                return new DirectLookupMatchDto { Status = LookupMatchStatus.NotFound };

            string flagFilter = requireIsFarmerFlag ? "AND ISNULL(Is_Farmer, 0) = 1" : string.Empty;

            DataTable dtExact = await DatabaseHelper.GetTableAsync($@"
                SELECT TOP 2 RTRIM(Supp_ID) AS Code, Supp_Name AS Name, ISNULL(Is_Farmer, 0) AS Is_Farmer
                FROM {SystemConstants.Tables.Suppliers}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  {flagFilter}
                  AND (RTRIM(Supp_ID) = @Q OR Supp_Name = @Q);",
                new[] { new SqlParameter("@Q", SqlDbType.NVarChar, 250) { Value = q } });

            if (dtExact != null && dtExact.Rows.Count == 1)
            {
                return new DirectLookupMatchDto
                {
                    Status = LookupMatchStatus.ExactMatch,
                    Code = ToStr(dtExact.Rows[0]["Code"]),
                    Name = ToStr(dtExact.Rows[0]["Name"])
                };
            }
            if (dtExact != null && dtExact.Rows.Count > 1)
                return new DirectLookupMatchDto { Status = LookupMatchStatus.Ambiguous };

            if (requireIsFarmerFlag)
            {
                DataTable dtNonFarmer = await DatabaseHelper.GetTableAsync($@"
                    SELECT TOP 1 Supp_Name AS Name
                    FROM {SystemConstants.Tables.Suppliers}
                    WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                      AND ISNULL(Is_Farmer, 0) = 0
                      AND (RTRIM(Supp_ID) = @Q OR Supp_Name = @Q);",
                    new[] { new SqlParameter("@Q", SqlDbType.NVarChar, 250) { Value = q } });

                if (dtNonFarmer != null && dtNonFarmer.Rows.Count > 0)
                {
                    return new DirectLookupMatchDto
                    {
                        Status = LookupMatchStatus.NotFound,
                        WarningMessage = $"المورد [{ToStr(dtNonFarmer.Rows[0]["Name"])}] ليس مُصنّفاً كمزارع (Is_Farmer = 0)."
                    };
                }
            }

            DataTable dtLike = await DatabaseHelper.GetTableAsync($@"
                SELECT TOP 2 RTRIM(Supp_ID) AS Code, Supp_Name AS Name
                FROM {SystemConstants.Tables.Suppliers}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  {flagFilter}
                  AND (Supp_ID LIKE @Like OR Supp_Name LIKE @Like);",
                new[] { new SqlParameter("@Like", SqlDbType.NVarChar, 260) { Value = $"%{q}%" } });

            return ResolveLikeTable(dtLike, false, $"القيمة [{q}] غير موجودة في دليل المزارعين. استخدم (F9) للبحث.");
        }

        public async Task<DirectLookupMatchDto> ResolveBuyerAsync(string input, bool auctionBuyersOnly)
        {
            string q = (input ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(q))
                return new DirectLookupMatchDto { Status = LookupMatchStatus.NotFound };

            string flagFilter = auctionBuyersOnly ? "AND ISNULL(Is_Auction_Buyer, 0) = 1" : string.Empty;

            DataTable dtExact = await DatabaseHelper.GetTableAsync($@"
                SELECT TOP 2 RTRIM(Cust_ID) AS Code, Cust_Name AS Name
                FROM {SystemConstants.Tables.Customers}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  {flagFilter}
                  AND (RTRIM(Cust_ID) = @Q OR Cust_Name = @Q);",
                new[] { new SqlParameter("@Q", SqlDbType.NVarChar, 250) { Value = q } });

            if (dtExact != null && dtExact.Rows.Count == 1)
            {
                return new DirectLookupMatchDto
                {
                    Status = LookupMatchStatus.ExactMatch,
                    Code = ToStr(dtExact.Rows[0]["Code"]),
                    Name = ToStr(dtExact.Rows[0]["Name"])
                };
            }
            if (dtExact != null && dtExact.Rows.Count > 1)
                return new DirectLookupMatchDto { Status = LookupMatchStatus.Ambiguous };

            if (auctionBuyersOnly)
            {
                DataTable dtOther = await DatabaseHelper.GetTableAsync($@"
                    SELECT TOP 1 Cust_Name AS Name
                    FROM {SystemConstants.Tables.Customers}
                    WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                      AND ISNULL(Is_Auction_Buyer, 0) = 0
                      AND (RTRIM(Cust_ID) = @Q OR Cust_Name = @Q);",
                    new[] { new SqlParameter("@Q", SqlDbType.NVarChar, 250) { Value = q } });

                if (dtOther != null && dtOther.Rows.Count > 0)
                {
                    return new DirectLookupMatchDto
                    {
                        Status = LookupMatchStatus.NotFound,
                        WarningMessage = $"العميل [{ToStr(dtOther.Rows[0]["Name"])}] ليس مُصنّفاً كمشتري حراج (Is_Auction_Buyer = 0). يمكنك تفعيل «عرض كل العملاء» أو اختيار مشتري حراج."
                    };
                }
            }

            DataTable dtLike = await DatabaseHelper.GetTableAsync($@"
                SELECT TOP 2 RTRIM(Cust_ID) AS Code, Cust_Name AS Name
                FROM {SystemConstants.Tables.Customers}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  {flagFilter}
                  AND (Cust_ID LIKE @Like OR Cust_Name LIKE @Like);",
                new[] { new SqlParameter("@Like", SqlDbType.NVarChar, 260) { Value = $"%{q}%" } });

            return ResolveLikeTable(dtLike, false, $"القيمة [{q}] غير موجودة في دليل {(auctionBuyersOnly ? "مشتري الحراج" : "العملاء")}. استخدم (F9) للبحث.");
        }

        public async Task<DirectLookupMatchDto> ResolveItemAsync(string input)
        {
            string q = (input ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(q))
                return new DirectLookupMatchDto { Status = LookupMatchStatus.NotFound };

            DataTable dtExact = await DatabaseHelper.GetTableAsync($@"
                SELECT TOP 2 Item_ID AS Id, Item_Name AS Name
                FROM {SystemConstants.Tables.Items}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  AND (CAST(Item_ID AS NVARCHAR(50)) = @Q OR Item_Name = @Q);",
                new[] { new SqlParameter("@Q", SqlDbType.NVarChar, 150) { Value = q } });

            if (dtExact != null && dtExact.Rows.Count == 1)
            {
                return new DirectLookupMatchDto
                {
                    Status = LookupMatchStatus.ExactMatch,
                    NumericId = Convert.ToInt32(dtExact.Rows[0]["Id"]),
                    Code = ToStr(dtExact.Rows[0]["Id"]),
                    Name = ToStr(dtExact.Rows[0]["Name"])
                };
            }
            if (dtExact != null && dtExact.Rows.Count > 1)
                return new DirectLookupMatchDto { Status = LookupMatchStatus.Ambiguous };

            DataTable dtLike = await DatabaseHelper.GetTableAsync($@"
                SELECT TOP 2 Item_ID AS Id, Item_Name AS Name
                FROM {SystemConstants.Tables.Items}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  AND (CAST(Item_ID AS NVARCHAR(50)) LIKE @Like OR Item_Name LIKE @Like);",
                new[] { new SqlParameter("@Like", SqlDbType.NVarChar, 160) { Value = $"%{q}%" } });

            return ResolveLikeTable(dtLike, true, $"الصنف [{q}] غير موجود في دليل الأصناف. استخدم (F9) للبحث.");
        }

        public async Task<DirectLookupMatchDto> ResolveUnitAsync(int itemId, string input)
        {
            string q = (input ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(q))
                return new DirectLookupMatchDto { Status = LookupMatchStatus.NotFound };

            if (itemId <= 0)
            {
                return new DirectLookupMatchDto
                {
                    Status = LookupMatchStatus.NotFound,
                    WarningMessage = "يرجى اختيار الصنف أولاً قبل إدخال الوحدة."
                };
            }

            DataTable dtExact = await DatabaseHelper.GetTableAsync($@"
                SELECT TOP 2 U.Unit_ID AS Id, U.Unit_Name AS Name
                FROM {SystemConstants.Tables.Units} U
                INNER JOIN {SystemConstants.Tables.Items} I
                       ON I.Item_ID = @ItemId
                      AND ISNULL(I.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                LEFT JOIN Item_Units IU
                       ON IU.Unit_ID = U.Unit_ID
                      AND IU.Item_ID = I.Item_ID
                      AND ISNULL(IU.Is_Active, 1) = 1
                WHERE ISNULL(U.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                  AND (IU.Unit_ID IS NOT NULL OR U.Unit_ID = I.Base_Unit_ID)
                  AND (CAST(U.Unit_ID AS NVARCHAR(50)) = @Q OR U.Unit_Name = @Q);",
                new[]
                {
                    new SqlParameter("@ItemId", SqlDbType.Int) { Value = itemId },
                    new SqlParameter("@Q", SqlDbType.NVarChar, 100) { Value = q }
                });

            if (dtExact != null && dtExact.Rows.Count == 1)
            {
                return new DirectLookupMatchDto
                {
                    Status = LookupMatchStatus.ExactMatch,
                    NumericId = Convert.ToInt32(dtExact.Rows[0]["Id"]),
                    Code = ToStr(dtExact.Rows[0]["Id"]),
                    Name = ToStr(dtExact.Rows[0]["Name"])
                };
            }
            if (dtExact != null && dtExact.Rows.Count > 1)
                return new DirectLookupMatchDto { Status = LookupMatchStatus.Ambiguous };

            DataTable dtLike = await DatabaseHelper.GetTableAsync($@"
                SELECT TOP 2 U.Unit_ID AS Id, U.Unit_Name AS Name
                FROM {SystemConstants.Tables.Units} U
                INNER JOIN {SystemConstants.Tables.Items} I
                       ON I.Item_ID = @ItemId
                      AND ISNULL(I.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                LEFT JOIN Item_Units IU
                       ON IU.Unit_ID = U.Unit_ID
                      AND IU.Item_ID = I.Item_ID
                      AND ISNULL(IU.Is_Active, 1) = 1
                WHERE ISNULL(U.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                  AND (IU.Unit_ID IS NOT NULL OR U.Unit_ID = I.Base_Unit_ID)
                  AND (CAST(U.Unit_ID AS NVARCHAR(50)) LIKE @Like OR U.Unit_Name LIKE @Like);",
                new[]
                {
                    new SqlParameter("@ItemId", SqlDbType.Int) { Value = itemId },
                    new SqlParameter("@Like", SqlDbType.NVarChar, 110) { Value = $"%{q}%" }
                });

            return ResolveLikeTable(dtLike, true, $"الوحدة [{q}] غير مرتبطة بالصنف المختار أو غير موجودة. استخدم (F9) للبحث.");
        }

        public string GetBuyersSearchQuery(bool auctionBuyersOnly, string searchText = "")
        {
            string safe = (searchText ?? string.Empty).Trim().Replace("'", "''");
            string flagFilter = auctionBuyersOnly ? "AND ISNULL(Is_Auction_Buyer, 0) = 1" : string.Empty;
            string searchFilter = string.IsNullOrWhiteSpace(safe)
                ? string.Empty
                : $"AND (Cust_Name LIKE N'%{safe}%' OR Cust_ID LIKE N'%{safe}%')";

            return $@"
                SELECT RTRIM(Cust_ID) AS [رقم المشتري], Cust_Name AS [اسم المشتري]
                FROM {SystemConstants.Tables.Customers}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  {flagFilter}
                  {searchFilter}
                ORDER BY Cust_Name";
        }

        public string GetSuppliersSearchQuery(string searchText = "")
        {
            string safe = (searchText ?? string.Empty).Trim().Replace("'", "''");
            string searchFilter = string.IsNullOrWhiteSpace(safe)
                ? string.Empty
                : $"AND (Supp_Name LIKE N'%{safe}%' OR Supp_ID LIKE N'%{safe}%')";

            return $@"
                SELECT RTRIM(Supp_ID) AS [رقم المزارع], Supp_Name AS [اسم المزارع]
                FROM {SystemConstants.Tables.Suppliers}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  {searchFilter}
                ORDER BY Supp_Name";
        }

        private static DirectLookupMatchDto ResolveLikeTable(DataTable dt, bool numericId, string notFoundMessage)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                return new DirectLookupMatchDto
                {
                    Status = LookupMatchStatus.NotFound,
                    WarningMessage = notFoundMessage
                };
            }
            if (dt.Rows.Count == 1)
            {
                var r = dt.Rows[0];
                return new DirectLookupMatchDto
                {
                    Status = LookupMatchStatus.ExactMatch,
                    NumericId = numericId ? Convert.ToInt32(r["Id"]) : 0,
                    Code = ToStr(numericId ? r["Id"] : r["Code"]),
                    Name = ToStr(r["Name"])
                };
            }
            return new DirectLookupMatchDto { Status = LookupMatchStatus.Ambiguous };
        }

        private static string ToStr(object o) =>
            o == null || o == DBNull.Value ? string.Empty : o.ToString().Trim();
    }
}
