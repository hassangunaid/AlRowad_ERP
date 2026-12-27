using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Models;
using AlRowad_ERP.Models.Reports;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data.Reports
{
    public class ReportMarketerRepository
    {
        public async Task<List<MarketerOperationsReportRowDto>> GetOperationsReportAsync(MarketerReportOptionsDto options)
        {
            if (options == null) throw new ArgumentNullException(nameof(options));
            if (options.FromDate.Date > options.ToDate.Date)
                throw new InvalidOperationException("تاريخ «من» لا يمكن أن يكون أكبر من تاريخ «إلى».");

            string spCommand = $@"
                EXEC {SystemConstants.StoredProcedures.GetMarketerOperationsReport}
                     @FromDate, @ToDate, @DateReference, @ReportMode, @GroupByMode, @SortByMode,
                     @FarmerFrom, @FarmerTo, @ItemID, @UnitID, @DriverFilter, @StatusCode,
                     @InvoiceStatus, @SourceType,
                     @ShipmentCodeFrom, @ShipmentCodeTo, @InvoiceCodeFrom, @InvoiceCodeTo,
                     @QtyFrom, @QtyTo, @PriceFrom, @PriceTo, @VarianceFilter, @SearchText, @PriceBasis";

            SqlParameter[] spParams =
            {
                new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = options.FromDate.Date },
                new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = options.ToDate.Date },
                new SqlParameter("@DateReference", SqlDbType.Int) { Value = (int)options.DateReference },
                new SqlParameter("@ReportMode", SqlDbType.Int) { Value = (int)options.ReportMode },
                new SqlParameter("@GroupByMode", SqlDbType.Int) { Value = (int)options.GroupByMode },
                new SqlParameter("@SortByMode", SqlDbType.Int) { Value = (int)options.SortByMode },

                new SqlParameter("@FarmerFrom", SqlDbType.NVarChar, 100) { Value = ToDbStr(options.FarmerFrom) },
                new SqlParameter("@FarmerTo", SqlDbType.NVarChar, 100) { Value = ToDbStr(options.FarmerTo) },
                new SqlParameter("@ItemID", SqlDbType.Int) { Value = (options.ItemId.HasValue && options.ItemId.Value > 0) ? (object)options.ItemId.Value : DBNull.Value },
                new SqlParameter("@UnitID", SqlDbType.Int) { Value = (options.UnitId.HasValue && options.UnitId.Value > 0) ? (object)options.UnitId.Value : DBNull.Value },
                new SqlParameter("@DriverFilter", SqlDbType.NVarChar, 240) { Value = ToDbStr(options.DriverFilter) },
                new SqlParameter("@StatusCode", SqlDbType.NVarChar, 40) { Value = ToDbStr(options.StatusCode) },
                new SqlParameter("@InvoiceStatus", SqlDbType.Int) { Value = (int)options.InvoiceStatus },
                new SqlParameter("@SourceType", SqlDbType.Int) { Value = (int)options.SourceType },

                new SqlParameter("@ShipmentCodeFrom", SqlDbType.NVarChar, 60) { Value = ToDbStr(options.ShipmentCodeFrom) },
                new SqlParameter("@ShipmentCodeTo", SqlDbType.NVarChar, 60) { Value = ToDbStr(options.ShipmentCodeTo) },
                new SqlParameter("@InvoiceCodeFrom", SqlDbType.NVarChar, 60) { Value = ToDbStr(options.InvoiceCodeFrom) },
                new SqlParameter("@InvoiceCodeTo", SqlDbType.NVarChar, 60) { Value = ToDbStr(options.InvoiceCodeTo) },
                new SqlParameter("@QtyFrom", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = options.QtyFrom.HasValue ? (object)options.QtyFrom.Value : DBNull.Value },
                new SqlParameter("@QtyTo", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = options.QtyTo.HasValue ? (object)options.QtyTo.Value : DBNull.Value },
                new SqlParameter("@PriceFrom", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = options.PriceFrom.HasValue ? (object)options.PriceFrom.Value : DBNull.Value },
                new SqlParameter("@PriceTo", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = options.PriceTo.HasValue ? (object)options.PriceTo.Value : DBNull.Value },
                new SqlParameter("@VarianceFilter", SqlDbType.Int) { Value = (int)options.VarianceFilter },
                new SqlParameter("@SearchText", SqlDbType.NVarChar, 300) { Value = ToDbStr(options.SearchText) },
                new SqlParameter("@PriceBasis", SqlDbType.Int) { Value = (int)options.PriceBasis }
            };

            DataTable dt = await DatabaseHelper.GetTableAsync(spCommand, spParams);
            var list = new List<MarketerOperationsReportRowDto>();
            if (dt == null || dt.Rows.Count == 0) return list;

            string filterSummary = BuildFilterSummaryText(options);
            string priceBasisLabel = options.PriceBasis == MarketerPriceBasis.EstimatedOnly
                ? "التسعير التقديري"
                : (options.PriceBasis == MarketerPriceBasis.ActualOnly ? "التقييم الفعلي" : "تلقائي (فعلي / تقديري)");

            foreach (DataRow r in dt.Rows)
            {
                decimal basketNetQty = GetDec(r, "Basket_Net_Quantity");
                decimal basketUnitPrice = GetDec(r, "Basket_Unit_Price");
                bool isLaffa = GetBool(r, "Is_Laffa");

                string priceDisplayText;
                if (basketNetQty <= 0m)
                    priceDisplayText = "0";
                else if (isLaffa && options.ShowLaffaLabelForFractionalPrice)
                    priceDisplayText = "لفة";
                else if (isLaffa)
                    priceDisplayText = basketUnitPrice.ToString("#,##0.####");
                else
                    priceDisplayText = basketUnitPrice.ToString("#,##0.##");

                list.Add(new MarketerOperationsReportRowDto
                {
                    Row_Kind = GetInt(r, "Row_Kind", 1),
                    Group_Key = GetStr(r, "Group_Key"),
                    Group_Title = GetStr(r, "Group_Title"),

                    Operation_Date = GetDate(r, "Operation_Date") ?? DateTime.MinValue,
                    Invoice_Date = GetDate(r, "Invoice_Date"),
                    Shipment_ID = GetInt(r, "Shipment_ID"),
                    Shipment_Code = GetStr(r, "Shipment_Code"),
                    Invoice_ID = GetInt(r, "Invoice_ID"),
                    Invoice_Code = GetStr(r, "Invoice_Code"),

                    Source_Type = GetInt(r, "Source_Type"),
                    Source_Type_Label = GetStr(r, "Source_Type_Label"),
                    Status_Code = GetStr(r, "Status_Code"),
                    Status_Name_Ar = GetStr(r, "Status_Name_Ar"),
                    Is_Invoiced = GetBool(r, "Is_Invoiced"),
                    Pipeline_Stage = GetStr(r, "Pipeline_Stage"),
                    Pending_Days = GetInt(r, "Pending_Days"),

                    Farmer_ID = GetStr(r, "Farmer_ID"),
                    Farmer_Name = GetStr(r, "Farmer_Name"),
                    Item_ID = GetInt(r, "Item_ID"),
                    Item_Name = GetStr(r, "Item_Name"),
                    Unit_ID = GetInt(r, "Unit_ID"),
                    Unit_Name = GetStr(r, "Unit_Name"),
                    Driver_Name = GetStr(r, "Driver_Name"),
                    Vehicle_Number = GetStr(r, "Vehicle_Number"),

                    Quantity = GetDec(r, "Quantity"),
                    Estimated_Discount = GetDec(r, "Estimated_Discount"),
                    Count_Discount = GetDec(r, "Count_Discount"),
                    Net_Quantity = GetDec(r, "Net_Quantity"),
                    Estimated_Price = GetDec(r, "Estimated_Price"),
                    Actual_Price = GetDec(r, "Actual_Price"),
                    Min_Actual_Price = GetDec(r, "Min_Actual_Price"),
                    Max_Actual_Price = GetDec(r, "Max_Actual_Price"),
                    Avg_Actual_Price = GetDec(r, "Avg_Actual_Price"),
                    Price_Variance = GetDec(r, "Price_Variance"),
                    Estimated_Total = GetDec(r, "Estimated_Total"),
                    Actual_Gross_Total = GetDec(r, "Actual_Gross_Total"),
                    Value_Variance = GetDec(r, "Value_Variance"),
                    Variance_Percent = GetDec(r, "Variance_Percent"),

                    Agency_Discount_Amount = GetDec(r, "Agency_Discount_Amount"),
                    Zakat_Amount = GetDec(r, "Zakat_Amount"),
                    Office_Discount_Amount = GetDec(r, "Office_Discount_Amount"),
                    Other_Discount_Amount = GetDec(r, "Other_Discount_Amount"),
                    Extra_Expense = GetDec(r, "Extra_Expense"),
                    Total_All_Discounts = GetDec(r, "Total_All_Discounts"),
                    Net_Amount = GetDec(r, "Net_Amount"),

                    Shipments_Count = GetInt(r, "Shipments_Count"),
                    Invoices_Count = GetInt(r, "Invoices_Count"),
                    Lines_Count = GetInt(r, "Lines_Count", 1),
                    Notes = GetStr(r, "Notes"),
                    Created_By_Name = GetStr(r, "Created_By_Name"),
                    Created_At = GetDate(r, "Created_At"),
                    Updated_At = GetDate(r, "Updated_At"),

                    Report_Mode = (int)options.ReportMode,
                    Group_By_Mode = (int)options.GroupByMode,
                    Filter_Summary_Text = filterSummary,
                    Show_Notes_Row = options.ShowNotesRow,
                    Show_Audit_Info = options.ShowAuditInfo,
                    Page_Break_Per_Group = options.PageBreakPerGroup,

                    Half_Quantity = GetDec(r, "Half_Quantity"),
                    Basket_Quantity = GetDec(r, "Basket_Quantity"),
                    Basket_Discount = GetDec(r, "Basket_Discount"),
                    Basket_Net_Quantity = basketNetQty,
                    Basket_Unit_Price = basketUnitPrice,
                    Manifest_Total = GetDec(r, "Manifest_Total"),
                    Is_Laffa = isLaffa,
                    Show_Laffa_Label = options.ShowLaffaLabelForFractionalPrice,
                    Price_Display_Text = priceDisplayText,
                    Price_Basis_Label = priceBasisLabel,
                    Show_Grand_Total = options.ShowGrandTotal,
                });
            }

            return list;
        }

        #region القوائم المرجعية واستعلامات F9 (المزارعون، الأصناف، الوحدات، السائقون، الحالات)

        public async Task<DateTime> GetCurrentPeriodStartDateAsync()
        {
            object startDateObj = await DatabaseHelper.ExecuteScalarAsync(@"
                SELECT TOP 1 Start_Date
                FROM Financial_Periods
                WHERE ISNULL(Is_Closed, 0) = 0
                  AND @CurrentDate BETWEEN Start_Date AND End_Date
                ORDER BY Start_Date DESC",
                new[] { new SqlParameter("@CurrentDate", SqlDbType.DateTime) { Value = DateTime.Now.Date } });

            if (startDateObj != null && startDateObj != DBNull.Value)
                return Convert.ToDateTime(startDateObj).Date;

            return new DateTime(DateTime.Now.Year, 1, 1);
        }

        public async Task<DataTable> GetShipmentStatusesLookupAsync()
        {
            string query = @"
                SELECT Status_Code, Status_Name_Ar, Sort_Order
                FROM (
                    SELECT N'' AS Status_Code, N'--- كافة الحالات ---' AS Status_Name_Ar, 0 AS Sort_Order
                    UNION ALL
                    SELECT Status_Code, Status_Name_Ar, ISNULL(Sort_Order, 99)
                    FROM dbo.Shipment_Statuses
                    WHERE ISNULL(Is_Active, 1) = 1
                ) T
                ORDER BY Sort_Order ASC";

            return await DatabaseHelper.GetTableAsync(query);
        }

        public async Task<DataTable> GetUnitsLookupAsync()
        {
            string query = $@"
                SELECT Unit_ID, Unit_Name
                FROM (
                    SELECT 0 AS Unit_ID, N'--- كافة الوحدات ---' AS Unit_Name
                    UNION ALL
                    SELECT {SystemConstants.Columns.Unit_ID} AS Unit_ID,
                           {SystemConstants.Columns.Unit_Name} AS Unit_Name
                    FROM {SystemConstants.Tables.Units}
                    WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                ) T
                ORDER BY Unit_ID ASC";

            return await DatabaseHelper.GetTableAsync(query);
        }

        public async Task<List<ShipmentStatusLookupDto>> GetShipmentStatusLookupsAsync()
        {
            DataTable dt = await GetShipmentStatusesLookupAsync();
            var list = new List<ShipmentStatusLookupDto>();
            if (dt == null || dt.Rows.Count == 0)
                return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ShipmentStatusLookupDto
                {
                    Status_Code = row["Status_Code"] != DBNull.Value ? row["Status_Code"].ToString() : string.Empty,
                    Status_Name_Ar = row["Status_Name_Ar"] != DBNull.Value ? row["Status_Name_Ar"].ToString() : string.Empty
                });
            }

            return list;
        }

        public async Task<List<UnitLookupDto>> GetUnitLookupsAsync()
        {
            DataTable dt = await GetUnitsLookupAsync();
            var list = new List<UnitLookupDto>();
            if (dt == null || dt.Rows.Count == 0)
                return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new UnitLookupDto
                {
                    Unit_ID = row["Unit_ID"] != DBNull.Value ? Convert.ToInt32(row["Unit_ID"]) : 0,
                    Unit_Name = row["Unit_Name"] != DBNull.Value ? row["Unit_Name"].ToString() : string.Empty
                });
            }

            return list;
        }

        public string GetFarmersSearchQuery()
        {
            return @"
                SELECT Supp_ID AS [رقم المزارع],
                       Supp_Name AS [اسم المزارع],
                       ISNULL(Supp_Phone, N'') AS [رقم الهاتف]
                FROM dbo.Suppliers
                WHERE ISNULL(Is_Deleted, 0) = 0
                  AND ISNULL(Is_Farmer, 0) = 1
                ORDER BY Supp_ID ASC";
        }

        public string GetItemsSearchQuery()
        {
            return $@"
                SELECT Item_ID AS [رقم الصنف],
                       Item_Name AS [اسم الصنف]
                FROM {SystemConstants.Tables.Items}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY Item_ID ASC";
        }

        public string GetDriversSearchQuery()
        {
            return $@"
                SELECT {SystemConstants.Columns.Driver_Name} AS [اسم السائق],
                       ISNULL({SystemConstants.Columns.Vehicle_Type}, N'') AS [نوع المركبة],
                       ISNULL({SystemConstants.Columns.Phone_Number}, N'') AS [رقم الهاتف]
                FROM {SystemConstants.Tables.Drivers}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY {SystemConstants.Columns.Driver_Name} ASC";
        }

        public async Task<(bool Exists, string Name)> GetFarmerNameAsync(string farmerId)
        {
            string clean = farmerId?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(clean)) return (false, string.Empty);

            object res = await DatabaseHelper.ExecuteScalarAsync(
                "SELECT TOP 1 Supp_Name FROM dbo.Suppliers WHERE Supp_ID = @ID AND ISNULL(Is_Deleted, 0) = 0",
                new[] { new SqlParameter("@ID", SqlDbType.NVarChar, 100) { Value = clean } });

            return res != null && res != DBNull.Value
                ? (true, res.ToString().Trim())
                : (false, string.Empty);
        }

        public async Task<(bool Exists, string Name)> GetItemNameAsync(int itemId)
        {
            if (itemId <= 0) return (false, string.Empty);

            object res = await DatabaseHelper.ExecuteScalarAsync(
                $"SELECT TOP 1 Item_Name FROM {SystemConstants.Tables.Items} WHERE Item_ID = @ID AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0",
                new[] { new SqlParameter("@ID", SqlDbType.Int) { Value = itemId } });

            return res != null && res != DBNull.Value
                ? (true, res.ToString().Trim())
                : (false, string.Empty);
        }

        #endregion

        #region الدوال المساعدة

        private static string BuildFilterSummaryText(MarketerReportOptionsDto o)
        {
            var parts = new List<string>
            {
                o.DateReference == MarketerDateReference.InvoiceDate ? "التاريخ: تاريخ الفاتورة" : "التاريخ: تاريخ الحمولة/العملية"
            };

            if (!string.IsNullOrWhiteSpace(o.FarmerFrom) || !string.IsNullOrWhiteSpace(o.FarmerTo))
                parts.Add($"المزارع: {o.FarmerFrom ?? "..."} إلى {o.FarmerTo ?? "..."}");

            if (o.ItemId.HasValue && o.ItemId.Value > 0)
                parts.Add($"رقم الصنف: {o.ItemId.Value}");

            if (!string.IsNullOrWhiteSpace(o.DriverFilter))
                parts.Add($"السائق/المركبة: {o.DriverFilter}");

            if (!string.IsNullOrWhiteSpace(o.StatusCode))
                parts.Add($"الحالة: {o.StatusCode}");

            if (o.InvoiceStatus == MarketerInvoiceStatusFilter.InvoicedOnly)
                parts.Add("الفوترة: مفوتر فقط");
            else if (o.InvoiceStatus == MarketerInvoiceStatusFilter.NotInvoicedOnly)
                parts.Add("الفوترة: غير مفوتر فقط");

            if (o.SourceType == MarketerSourceTypeFilter.FromShipmentOnly)
                parts.Add("المصدر: من الحمولات فقط");
            else if (o.SourceType == MarketerSourceTypeFilter.DirectInvoiceOnly)
                parts.Add("المصدر: إدخال مباشر فقط");

            if (o.VarianceFilter == MarketerVarianceFilter.HasVarianceOnly)
                parts.Add("الانحراف: ذات فارق فقط");
            else if (o.VarianceFilter == MarketerVarianceFilter.ActualLessThanEstimated)
                parts.Add("الانحراف: الفعلي أقل من التقديري");
            else if (o.VarianceFilter == MarketerVarianceFilter.ActualGreaterThanEstimated)
                parts.Add("الانحراف: الفعلي أعلى من التقديري");

            if (o.ReportMode == MarketerReportMode.ShipmentLoadingDetailed
                || o.ReportMode == MarketerReportMode.ShipmentLoadingCompactSummary
                || o.ReportMode == MarketerReportMode.ItemsCostSummaryAcrossShipments)
            {
                string pbText = o.PriceBasis == MarketerPriceBasis.EstimatedOnly ? "تقديري"
                    : (o.PriceBasis == MarketerPriceBasis.ActualOnly ? "فعلي" : "تلقائي");
                parts.Add($"التسعير: {pbText}");

                if (o.ReportMode == MarketerReportMode.ShipmentLoadingDetailed)
                    parts.Add(o.ShowLaffaLabelForFractionalPrice ? "السعر الكسري: لفة" : "السعر الكسري: رقمي");
            }

            return string.Join("  |  ", parts);
        }

        private static object ToDbStr(string s) => string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();

        private static string GetStr(DataRow r, string col) =>
            r.Table.Columns.Contains(col) && r[col] != DBNull.Value ? r[col].ToString().Trim() : string.Empty;

        private static int GetInt(DataRow r, string col, int fallback = 0) =>
            r.Table.Columns.Contains(col) && r[col] != DBNull.Value ? Convert.ToInt32(r[col]) : fallback;

        private static decimal GetDec(DataRow r, string col) =>
            r.Table.Columns.Contains(col) && r[col] != DBNull.Value ? Convert.ToDecimal(r[col]) : 0m;

        private static bool GetBool(DataRow r, string col) =>
            r.Table.Columns.Contains(col) && r[col] != DBNull.Value && Convert.ToBoolean(r[col]);

        private static DateTime? GetDate(DataRow r, string col) =>
            r.Table.Columns.Contains(col) && r[col] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r[col]) : null;

        #endregion
    }
}
