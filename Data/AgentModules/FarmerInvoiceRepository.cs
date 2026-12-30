using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public partial class FarmerInvoiceRepository
    {
        #region الاستعلامات الأساسية والبحث والتزامن

        public string GetInvoicesSearchQuery()
        {
            return $@"
                SELECT
                    H.Invoice_ID AS [المعرف],
                    H.Invoice_Code AS [رقم الفاتورة],
                    H.Invoice_Date AS [التاريخ],
                    ISNULL(S.Supp_Name, H.Farmer_ID) AS [اسم المزارع],
                    ISNULL(H.Net_Payable_Amount, 0) AS [صافي المستحق],
                    H.Ledger_Journal_ID AS [رقم القيد],
                    CASE WHEN ISNULL(J.Is_Posted, 0) = 1 THEN N'مرحّل' ELSE N'غير مرحّل' END AS [حالة الترحيل]
                FROM dbo.Farmer_Invoices_Header H
                LEFT JOIN {SystemConstants.Tables.Suppliers} S ON H.Farmer_ID = S.Supp_ID
                LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                WHERE ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY H.Invoice_ID DESC";
        }

        public async Task<DataTable> GetAvailableEvaluatedLinesAsync(string farmerId)
        {
            string query = $@"
                SELECT
                    D.Detail_ID AS [Source_Shipment_Detail_ID],
                    H.Shipment_Code AS [رقم الحمولة],
                    H.Receipt_Date AS [تاريخ الحمولة],
                    H.Status_Code AS [حالة الحمولة],
                    H.Driver_Name AS [اسم السائق],
                    H.Vehicle_Number AS [رقم المركبة],
                    I.Item_Name AS [الصنف],
                    D.Item_ID,
                    U.Unit_Name AS [الوحدة],
                    D.Unit_ID,
                    D.Quantity AS [الكمية],
                    ISNULL(D.Discount_Numeric, 0) AS [خصم_فعلي],
                    D.Actual_Price AS [السعر الفعلي],
                    ISNULL(D.Actual_Total, 0) AS [الإجمالي الفعلي],
                    ISNULL(D.Agency_Discount_Amount, 0) AS [الوكالة],
                    ISNULL(D.Zakat_Amount, 0) AS [الزكاة],
                    D.Net_Amount AS [الصافي],
                    ISNULL(D.Notes, N'') AS [ملاحظات السطر]
                FROM {SystemConstants.Tables.Shipment_Receipt_Details} D
                INNER JOIN {SystemConstants.Tables.Shipment_Receipt_Headers} H ON D.Shipment_ID = H.Shipment_ID
                LEFT JOIN {SystemConstants.Tables.Items} I ON D.Item_ID = I.Item_ID
                LEFT JOIN {SystemConstants.Tables.Units} U ON D.Unit_ID = U.Unit_ID
                WHERE D.Farmer_ID = @FarmerID
                  AND ISNULL(D.Is_Invoiced_To_Farmer, 0) = 0
                  AND (ISNULL(D.Actual_Price, 0) > 0 OR ISNULL(D.Actual_Total, 0) > 0 OR ISNULL(D.Net_Amount, 0) > 0)
                  AND H.Status_Code IN (N'EVALUATED', N'PARTIALLY_INVOICED', N'UNDER_EVALUATION')
                  AND ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY D.Detail_ID ASC";

            return await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@FarmerID", SqlDbType.NVarChar, 100) { Value = farmerId?.Trim() ?? string.Empty }
            });
        }

        public async Task<List<AvailableEvaluatedLineDto>> GetAvailableEvaluatedLineDtosAsync(string farmerId)
        {
            DataTable dt = await GetAvailableEvaluatedLinesAsync(farmerId);
            var list = new List<AvailableEvaluatedLineDto>();
            if (dt == null || dt.Rows.Count == 0)
                return list;

            foreach (DataRow row in dt.Rows)
            {
                decimal qty = dt.Columns.Contains("الكمية") && row["الكمية"] != DBNull.Value
                    ? Convert.ToDecimal(row["الكمية"]) : 0m;
                decimal countDisc = dt.Columns.Contains("خصم_فعلي") && row["خصم_فعلي"] != DBNull.Value
                    ? Convert.ToDecimal(row["خصم_فعلي"])
                    : (dt.Columns.Contains("الخصم") && row["الخصم"] != DBNull.Value ? Convert.ToDecimal(row["الخصم"]) : 0m);
                decimal actualPrice = dt.Columns.Contains("السعر الفعلي") && row["السعر الفعلي"] != DBNull.Value
                    ? Convert.ToDecimal(row["السعر الفعلي"]) : 0m;
                decimal agencyDisc = dt.Columns.Contains("الوكالة") && row["الوكالة"] != DBNull.Value
                    ? Convert.ToDecimal(row["الوكالة"]) : 0m;
                decimal zakatAmt = dt.Columns.Contains("الزكاة") && row["الزكاة"] != DBNull.Value
                    ? Convert.ToDecimal(row["الزكاة"])
                    : (dt.Columns.Contains("مصاريف") && row["مصاريف"] != DBNull.Value ? Convert.ToDecimal(row["مصاريف"]) : 0m);
                decimal netAmount = dt.Columns.Contains("الصافي") && row["الصافي"] != DBNull.Value
                    ? Convert.ToDecimal(row["الصافي"]) : 0m;

                decimal lineGross = dt.Columns.Contains("الإجمالي الفعلي") && row["الإجمالي الفعلي"] != DBNull.Value
                    ? Convert.ToDecimal(row["الإجمالي الفعلي"]) : 0m;
                if (lineGross <= 0m && (netAmount > 0m || agencyDisc > 0m || zakatAmt > 0m))
                    lineGross = Math.Round(netAmount + agencyDisc + zakatAmt, 2, MidpointRounding.AwayFromZero);

                list.Add(new AvailableEvaluatedLineDto
                {
                    Source_Shipment_Detail_ID = dt.Columns.Contains("Source_Shipment_Detail_ID") && row["Source_Shipment_Detail_ID"] != DBNull.Value
                        ? Convert.ToInt32(row["Source_Shipment_Detail_ID"]) : 0,
                    Shipment_Code = dt.Columns.Contains("رقم الحمولة") && row["رقم الحمولة"] != DBNull.Value ? row["رقم الحمولة"].ToString() : string.Empty,
                    Receipt_Date = dt.Columns.Contains("تاريخ الحمولة") && row["تاريخ الحمولة"] != DBNull.Value ? Convert.ToDateTime(row["تاريخ الحمولة"]) : DateTime.Today,
                    Status_Code = dt.Columns.Contains("حالة الحمولة") && row["حالة الحمولة"] != DBNull.Value ? row["حالة الحمولة"].ToString() : string.Empty,
                    Driver_Name = dt.Columns.Contains("اسم السائق") && row["اسم السائق"] != DBNull.Value ? row["اسم السائق"].ToString() : string.Empty,
                    Vehicle_Number = dt.Columns.Contains("رقم المركبة") && row["رقم المركبة"] != DBNull.Value ? row["رقم المركبة"].ToString() : string.Empty,
                    Item_ID = dt.Columns.Contains("Item_ID") && row["Item_ID"] != DBNull.Value ? Convert.ToInt32(row["Item_ID"]) : 0,
                    Item_Name = dt.Columns.Contains("الصنف") && row["الصنف"] != DBNull.Value ? row["الصنف"].ToString() : string.Empty,
                    Unit_ID = dt.Columns.Contains("Unit_ID") && row["Unit_ID"] != DBNull.Value ? Convert.ToInt32(row["Unit_ID"]) : 0,
                    Unit_Name = dt.Columns.Contains("الوحدة") && row["الوحدة"] != DBNull.Value ? row["الوحدة"].ToString() : string.Empty,
                    Quantity = qty,
                    Count_Discount = countDisc,
                    Actual_Price = actualPrice,
                    Line_Gross_Amount = lineGross,
                    Agency_Discount_Amount = agencyDisc,
                    Zakat_Amount = zakatAmt,
                    Net_Amount = netAmount,
                    Notes = dt.Columns.Contains("ملاحظات السطر") && row["ملاحظات السطر"] != DBNull.Value ? row["ملاحظات السطر"].ToString() : string.Empty
                });
            }

            return list;
        }

        public async Task<string> GetNextInvoiceNumberAsync(SqlTransaction trans = null)
        {
            string lockHint = trans != null ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;
            string query = $@"
                SELECT ISNULL(MAX(
                    CASE
                        WHEN TRY_CAST(Invoice_Code AS BIGINT) IS NOT NULL
                        THEN TRY_CAST(Invoice_Code AS BIGINT)
                        ELSE 0
                    END
                ), 0) + 1
                FROM dbo.Farmer_Invoices_Header{lockHint}";

            object result = await DatabaseHelper.ExecuteScalarAsync(query, null, trans);
            long nextNum = (result != null && result != DBNull.Value) ? Convert.ToInt64(result) : 1L;
            return nextNum.ToString();
        }

        public async Task<(bool Exists, string FarmerId, string FarmerName, bool IsFarmer)> GetFarmerByIdAsync(string farmerId)
        {
            string cleanId = farmerId?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(cleanId))
                return (false, string.Empty, string.Empty, false);

            string sql = $@"
                SELECT TOP 1 Supp_ID, Supp_Name, ISNULL(Is_Farmer, 0) AS Is_Farmer
                FROM {SystemConstants.Tables.Suppliers}
                WHERE LTRIM(RTRIM(Supp_ID)) = @SuppId
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[]
            {
                new SqlParameter("@SuppId", SqlDbType.NVarChar, 100) { Value = cleanId }
            });

            if (dt == null || dt.Rows.Count == 0)
                return (false, cleanId, string.Empty, false);

            DataRow r = dt.Rows[0];
            return (
                true,
                r["Supp_ID"]?.ToString()?.Trim() ?? cleanId,
                r["Supp_Name"]?.ToString()?.Trim() ?? string.Empty,
                r["Is_Farmer"] != DBNull.Value && Convert.ToBoolean(r["Is_Farmer"])
            );
        }

        public async Task<(string ItemName, string UnitName)> ResolveItemAndUnitNamesAsync(int itemId, int unitId)
        {
            string itemName = itemId > 0 ? itemId.ToString() : string.Empty;
            string unitName = unitId > 0 ? unitId.ToString() : string.Empty;

            if (itemId > 0)
            {
                object obj = await DatabaseHelper.ExecuteScalarAsync(
                    $"SELECT TOP 1 Item_Name FROM {SystemConstants.Tables.Items} WHERE Item_ID = @Id",
                    new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = itemId } });
                if (obj != null && obj != DBNull.Value && !string.IsNullOrWhiteSpace(obj.ToString()))
                    itemName = obj.ToString().Trim();
            }

            if (unitId > 0)
            {
                object obj = await DatabaseHelper.ExecuteScalarAsync(
                    $"SELECT TOP 1 Unit_Name FROM {SystemConstants.Tables.Units} WHERE Unit_ID = @Id",
                    new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = unitId } });
                if (obj != null && obj != DBNull.Value && !string.IsNullOrWhiteSpace(obj.ToString()))
                    unitName = obj.ToString().Trim();
            }

            return (itemName, unitName);
        }

        public async Task<(bool Exists, bool IsPosted, byte[] RowVersion, DateTime InvoiceDate)> GetInvoiceConcurrencyStateAsync(int invoiceId)
        {
            if (invoiceId <= 0) return (false, false, null, DateTime.MinValue);

            string sql = @"
                SELECT H.RowVersion, H.Invoice_Date, ISNULL(J.Is_Posted, 0) AS Is_Posted
                FROM dbo.Farmer_Invoices_Header H
                LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                WHERE H.Invoice_ID = @InvoiceID
                  AND ISNULL(H.Is_Deleted, 0) = 0";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[]
            {
                new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId }
            });

            if (dt == null || dt.Rows.Count == 0)
                return (false, false, null, DateTime.MinValue);

            DataRow r = dt.Rows[0];
            return (
                true,
                r["Is_Posted"] != DBNull.Value && Convert.ToBoolean(r["Is_Posted"]),
                r["RowVersion"] != DBNull.Value ? (byte[])r["RowVersion"] : null,
                r["Invoice_Date"] != DBNull.Value ? Convert.ToDateTime(r["Invoice_Date"]) : DateTime.Today
            );
        }

        public static bool AreRowVersionsEqual(byte[] current, byte[] latest)
        {
            if (current == null && latest == null) return true;
            if (current == null || latest == null || current.Length != latest.Length) return false;

            for (int i = 0; i < current.Length; i++)
            {
                if (current[i] != latest[i]) return false;
            }
            return true;
        }

        #endregion

        #region جلب اللقطة الكاملة والتقرير (RDLC)

        public async Task<DataTable> GetInvoiceHeaderByIdAsync(int invoiceId)
        {
            string query = $@"
                SELECT H.*,
                       ISNULL(S.Supp_Name, H.Farmer_ID) AS Farmer_Name,
                       ISNULL(J.Is_Posted, 0) AS Is_Posted,
                       ISNULL(U1.Full_Name, U1.Username) AS Created_By_Name,
                       ISNULL(U2.Full_Name, U2.Username) AS Updated_By_Name
                FROM dbo.Farmer_Invoices_Header H
                LEFT JOIN {SystemConstants.Tables.Suppliers} S ON H.Farmer_ID = S.Supp_ID
                LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                LEFT JOIN dbo.Users U1 ON H.Created_By = U1.User_ID
                LEFT JOIN dbo.Users U2 ON H.Updated_By = U2.User_ID
                WHERE H.Invoice_ID = @InvoiceID
                  AND ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0";

            return await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId }
            });
        }

        public async Task<DataTable> GetInvoiceDetailsByIdAsync(int invoiceId)
        {
            string query = $@"
                SELECT D.*, I.Item_Name, U.Unit_Name
                FROM dbo.Farmer_Invoices_Details D
                LEFT JOIN {SystemConstants.Tables.Items} I ON D.Item_ID = I.Item_ID
                LEFT JOIN {SystemConstants.Tables.Units} U ON D.Unit_ID = U.Unit_ID
                WHERE D.Invoice_ID = @InvoiceID
                ORDER BY D.Detail_ID ASC";

            return await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId }
            });
        }

        public async Task<FarmerInvoiceLoadSnapshot> GetInvoiceSnapshotAsync(int invoiceId)
        {
            DataTable dtHeader = await GetInvoiceHeaderByIdAsync(invoiceId);
            if (dtHeader == null || dtHeader.Rows.Count == 0)
                return null;

            DataRow h = dtHeader.Rows[0];
            var snap = new FarmerInvoiceLoadSnapshot
            {
                Invoice_ID = Convert.ToInt32(h["Invoice_ID"]),
                Invoice_Code = h["Invoice_Code"]?.ToString()?.Trim() ?? string.Empty,
                Invoice_Date = h["Invoice_Date"] != DBNull.Value ? Convert.ToDateTime(h["Invoice_Date"]) : DateTime.Today,
                Farmer_ID = h["Farmer_ID"]?.ToString()?.Trim() ?? string.Empty,
                Farmer_Name = h["Farmer_Name"]?.ToString()?.Trim() ?? string.Empty,
                Ledger_Journal_ID = h["Ledger_Journal_ID"] != DBNull.Value ? (int?)Convert.ToInt32(h["Ledger_Journal_ID"]) : null,
                Is_Posted = h.Table.Columns.Contains("Is_Posted") && h["Is_Posted"] != DBNull.Value && Convert.ToBoolean(h["Is_Posted"]),
                Notes = h["Notes"]?.ToString()?.Trim() ?? string.Empty,

                Total_Gross_Amount = h["Total_Gross_Amount"] != DBNull.Value ? Convert.ToDecimal(h["Total_Gross_Amount"]) : 0m,
                Agency_Discount_Amount = h.Table.Columns.Contains("Agency_Discount_Amount") && h["Agency_Discount_Amount"] != DBNull.Value
                    ? Convert.ToDecimal(h["Agency_Discount_Amount"])
                    : (h["Total_Discounts"] != DBNull.Value ? Convert.ToDecimal(h["Total_Discounts"]) : 0m),
                Zakat_Amount = h.Table.Columns.Contains("Zakat_Amount") && h["Zakat_Amount"] != DBNull.Value
                    ? Convert.ToDecimal(h["Zakat_Amount"])
                    : (h["Total_Extra_Expenses"] != DBNull.Value ? Convert.ToDecimal(h["Total_Extra_Expenses"]) : 0m),
                Office_Discount_Amount = h.Table.Columns.Contains("Office_Discount_Amount") && h["Office_Discount_Amount"] != DBNull.Value
                    ? Convert.ToDecimal(h["Office_Discount_Amount"]) : 0m,
                Other_Discount_Amount = h.Table.Columns.Contains("Other_Discount_Amount") && h["Other_Discount_Amount"] != DBNull.Value
                    ? Convert.ToDecimal(h["Other_Discount_Amount"]) : 0m,
                Net_Payable_Amount = h["Net_Payable_Amount"] != DBNull.Value ? Convert.ToDecimal(h["Net_Payable_Amount"]) : 0m,

                RowVersion = h.Table.Columns.Contains("RowVersion") && h["RowVersion"] != DBNull.Value ? (byte[])h["RowVersion"] : null,
                CreatedBy = h["Created_By"] != DBNull.Value ? (int?)Convert.ToInt32(h["Created_By"]) : null,
                CreatedByName = h.Table.Columns.Contains("Created_By_Name") && h["Created_By_Name"] != DBNull.Value ? h["Created_By_Name"].ToString().Trim() : string.Empty,
                CreatedAt = h["Created_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(h["Created_At"]) : null,
                UpdatedBy = h["Updated_By"] != DBNull.Value ? (int?)Convert.ToInt32(h["Updated_By"]) : null,
                UpdatedByName = h.Table.Columns.Contains("Updated_By_Name") && h["Updated_By_Name"] != DBNull.Value ? h["Updated_By_Name"].ToString().Trim() : string.Empty,
                UpdatedAt = h["Updated_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(h["Updated_At"]) : null
            };

            DataTable dtDetails = await GetInvoiceDetailsByIdAsync(invoiceId);
            if (dtDetails != null)
            {
                foreach (DataRow d in dtDetails.Rows)
                {
                    int? srcId = (d.Table.Columns.Contains("Source_Shipment_Detail_ID") &&
                                  d["Source_Shipment_Detail_ID"] != DBNull.Value &&
                                  int.TryParse(d["Source_Shipment_Detail_ID"].ToString(), out int parsedSrc) &&
                                  parsedSrc > 0)
                        ? parsedSrc
                        : (int?)null;

                    decimal qty = d["Quantity"] != DBNull.Value ? Convert.ToDecimal(d["Quantity"]) : 0m;
                    decimal countDisc = d.Table.Columns.Contains("Count_Discount") && d["Count_Discount"] != DBNull.Value
                        ? Convert.ToDecimal(d["Count_Discount"])
                        : (d.Table.Columns.Contains("Discount_Numeric") && d["Discount_Numeric"] != DBNull.Value ? Convert.ToDecimal(d["Discount_Numeric"]) : 0m);
                    decimal actPrice = d["Actual_Price"] != DBNull.Value ? Convert.ToDecimal(d["Actual_Price"]) : 0m;
                    decimal agencyLine = d.Table.Columns.Contains("Agency_Discount_Amount") && d["Agency_Discount_Amount"] != DBNull.Value ? Convert.ToDecimal(d["Agency_Discount_Amount"]) : 0m;
                    decimal zakatLine = d.Table.Columns.Contains("Zakat_Amount") && d["Zakat_Amount"] != DBNull.Value
                        ? Convert.ToDecimal(d["Zakat_Amount"])
                        : (d.Table.Columns.Contains("Extra_Expense") && d["Extra_Expense"] != DBNull.Value ? Convert.ToDecimal(d["Extra_Expense"]) : 0m);
                    decimal netLine = d["Net_Amount"] != DBNull.Value ? Convert.ToDecimal(d["Net_Amount"]) : 0m;

                    decimal lineGross = d.Table.Columns.Contains("Line_Gross_Amount") && d["Line_Gross_Amount"] != DBNull.Value
                        ? Convert.ToDecimal(d["Line_Gross_Amount"])
                        : 0m;

                    if (lineGross <= 0m)
                    {
                        lineGross = (netLine > 0m || agencyLine > 0m || zakatLine > 0m)
                            ? Math.Round(netLine + agencyLine + zakatLine, 2, MidpointRounding.AwayFromZero)
                            : Math.Round(Math.Max(0m, qty - countDisc) * actPrice, 2, MidpointRounding.AwayFromZero);
                    }

                    snap.Details.Add(new FarmerInvoiceDetailDto
                    {
                        Detail_ID = d["Detail_ID"] != DBNull.Value ? Convert.ToInt32(d["Detail_ID"]) : 0,
                        Source_Shipment_Detail_ID = srcId,
                        Item_ID = d["Item_ID"] != DBNull.Value ? Convert.ToInt32(d["Item_ID"]) : 0,
                        Item_Name = d.Table.Columns.Contains("Item_Name") && d["Item_Name"] != DBNull.Value ? d["Item_Name"].ToString().Trim() : string.Empty,
                        Unit_ID = d["Unit_ID"] != DBNull.Value ? Convert.ToInt32(d["Unit_ID"]) : 0,
                        Unit_Name = d.Table.Columns.Contains("Unit_Name") && d["Unit_Name"] != DBNull.Value ? d["Unit_Name"].ToString().Trim() : string.Empty,
                        Driver_Name = d.Table.Columns.Contains("Driver_Name") && d["Driver_Name"] != DBNull.Value ? d["Driver_Name"].ToString().Trim() : string.Empty,
                        Vehicle_Number = d.Table.Columns.Contains("Vehicle_Number") && d["Vehicle_Number"] != DBNull.Value ? d["Vehicle_Number"].ToString().Trim() : string.Empty,
                        Quantity = qty,
                        Count_Discount = countDisc,
                        Discount_Numeric = countDisc,
                        Actual_Price = actPrice,
                        Line_Gross_Amount = lineGross,
                        Agency_Discount_Amount = agencyLine,
                        Zakat_Amount = zakatLine,
                        Extra_Expense = zakatLine,
                        Net_Amount = netLine,
                        Notes = d.Table.Columns.Contains("Notes") && d["Notes"] != DBNull.Value ? d["Notes"].ToString().Trim() : string.Empty
                    });
                }
            }

            return snap;
        }

        public async Task<List<FarmerInvoiceReportDto>> GetFarmerInvoiceReportDataAsync(int invoiceId)
        {
            string query = $@"
                SELECT
                    H.Invoice_ID,
                    ISNULL(H.Invoice_Code, N'') AS Invoice_Code,
                    H.Invoice_Date,
                    ISNULL(H.Farmer_ID, N'') AS Farmer_ID,
                    ISNULL(S.Supp_Name, H.Farmer_ID) AS Farmer_Name,
                    H.Ledger_Journal_ID,
                    ISNULL(H.Notes, N'') AS Header_Notes,
                    ISNULL(NULLIF(LTRIM(RTRIM(U1.Full_Name)), N''), ISNULL(CAST(H.Created_By AS NVARCHAR(50)), N'')) AS Created_By,
                    H.Created_At,
                    ISNULL(NULLIF(LTRIM(RTRIM(U2.Full_Name)), N''), ISNULL(CAST(H.Updated_By AS NVARCHAR(50)), N'')) AS Updated_By,
                    H.Updated_At,

                    ISNULL(H.Total_Gross_Amount, 0) AS Total_Gross_Amount,
                    ISNULL(H.Total_Discounts, 0) AS Total_Discounts,
                    ISNULL(H.Total_Extra_Expenses, 0) AS Total_Extra_Expenses,
                    ISNULL(H.Agency_Discount_Amount, ISNULL(H.Total_Discounts, 0)) AS Header_Agency_Discount_Amount,
                    ISNULL(H.Zakat_Amount, ISNULL(H.Total_Extra_Expenses, 0)) AS Header_Zakat_Amount,
                    ISNULL(H.Office_Discount_Amount, 0) AS Office_Discount_Amount,
                    ISNULL(H.Other_Discount_Amount, 0) AS Other_Discount_Amount,
                    ISNULL(H.Net_Payable_Amount, 0) AS Net_Payable_Amount,

                    D.Source_Shipment_Detail_ID,
                    D.Item_ID,
                    ISNULL(I.Item_Name, CAST(D.Item_ID AS NVARCHAR(50))) AS Item_Name,
                    D.Unit_ID,
                    ISNULL(U.Unit_Name, CAST(D.Unit_ID AS NVARCHAR(50))) AS Unit_Name,
                    ISNULL(D.Driver_Name, N'') AS Driver_Name,
                    ISNULL(D.Vehicle_Number, N'') AS Vehicle_Number,
                    ISNULL(D.Quantity, 0) AS Quantity,
                    ISNULL(D.Count_Discount, ISNULL(D.Discount_Numeric, 0)) AS Count_Discount,
                    ISNULL(D.Discount_Numeric, ISNULL(D.Count_Discount, 0)) AS Discount_Numeric,
                    ISNULL(D.Actual_Price, 0) AS Actual_Price,
                    ISNULL(D.Line_Gross_Amount, 0) AS Line_Gross_Amount,
                    ISNULL(D.Agency_Discount_Amount, 0) AS Agency_Discount_Amount,
                    ISNULL(D.Zakat_Amount, ISNULL(D.Extra_Expense, 0)) AS Zakat_Amount,
                    ISNULL(D.Net_Amount, 0) AS Net_Amount,
                    ISNULL(D.Notes, N'') AS Line_Notes
                FROM dbo.Farmer_Invoices_Header H
                INNER JOIN dbo.Farmer_Invoices_Details D ON H.Invoice_ID = D.Invoice_ID
                LEFT JOIN {SystemConstants.Tables.Suppliers} S ON H.Farmer_ID = S.Supp_ID
                LEFT JOIN {SystemConstants.Tables.Items} I ON D.Item_ID = I.Item_ID
                LEFT JOIN {SystemConstants.Tables.Units} U ON D.Unit_ID = U.Unit_ID
                LEFT JOIN dbo.Users U1 ON H.Created_By = U1.User_ID
                LEFT JOIN dbo.Users U2 ON H.Updated_By = U2.User_ID
                WHERE H.Invoice_ID = @InvoiceID
                  AND ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY D.Detail_ID ASC";

            DataTable dt = await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId }
            });

            var list = new List<FarmerInvoiceReportDto>();
            if (dt == null || dt.Rows.Count == 0) return list;

            foreach (DataRow r in dt.Rows)
            {
                int? srcDetailId = r["Source_Shipment_Detail_ID"] != DBNull.Value ? Convert.ToInt32(r["Source_Shipment_Detail_ID"]) : (int?)null;
                bool isImported = srcDetailId.HasValue && srcDetailId.Value > 0;
                decimal qty = r["Quantity"] != DBNull.Value ? Convert.ToDecimal(r["Quantity"]) : 0m;
                decimal countDisc = r["Count_Discount"] != DBNull.Value ? Convert.ToDecimal(r["Count_Discount"]) : 0m;
                decimal discNum = r["Discount_Numeric"] != DBNull.Value ? Convert.ToDecimal(r["Discount_Numeric"]) : countDisc;
                decimal netQty = Math.Max(0m, Math.Round(qty - countDisc, 2, MidpointRounding.AwayFromZero));
                decimal price = r["Actual_Price"] != DBNull.Value ? Convert.ToDecimal(r["Actual_Price"]) : 0m;
                decimal storedGross = r["Line_Gross_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Line_Gross_Amount"]) : 0m;
                decimal lineGross = storedGross > 0m ? storedGross : Math.Round(netQty * price, 2, MidpointRounding.AwayFromZero);

                list.Add(new FarmerInvoiceReportDto
                {
                    Invoice_ID = Convert.ToInt32(r["Invoice_ID"]),
                    Invoice_Code = r["Invoice_Code"]?.ToString() ?? string.Empty,
                    Invoice_Date = r["Invoice_Date"] != DBNull.Value ? Convert.ToDateTime(r["Invoice_Date"]) : DateTime.Today,
                    Farmer_ID = r["Farmer_ID"]?.ToString() ?? string.Empty,
                    Farmer_Name = r["Farmer_Name"]?.ToString() ?? string.Empty,
                    Ledger_Journal_ID = r["Ledger_Journal_ID"] != DBNull.Value ? Convert.ToInt32(r["Ledger_Journal_ID"]) : (int?)null,
                    Header_Notes = r["Header_Notes"]?.ToString() ?? string.Empty,
                    Created_By = r["Created_By"]?.ToString() ?? string.Empty,
                    Created_At = r["Created_At"] != DBNull.Value ? Convert.ToDateTime(r["Created_At"]) : (DateTime?)null,
                    Updated_By = r["Updated_By"]?.ToString() ?? string.Empty,
                    Updated_At = r["Updated_At"] != DBNull.Value ? Convert.ToDateTime(r["Updated_At"]) : (DateTime?)null,

                    Source_Shipment_Detail_ID = isImported ? srcDetailId : null,
                    Source_Type_Label = isImported ? "تقييم فعلي" : "إدخال مباشر",
                    Item_ID = r["Item_ID"] != DBNull.Value ? Convert.ToInt32(r["Item_ID"]) : 0,
                    Item_Name = r["Item_Name"]?.ToString() ?? string.Empty,
                    Unit_ID = r["Unit_ID"] != DBNull.Value ? Convert.ToInt32(r["Unit_ID"]) : 0,
                    Unit_Name = r["Unit_Name"]?.ToString() ?? string.Empty,
                    Driver_Name = r["Driver_Name"]?.ToString() ?? string.Empty,
                    Vehicle_Number = r["Vehicle_Number"]?.ToString() ?? string.Empty,
                    Quantity = qty,
                    Count_Discount = countDisc,
                    Discount_Numeric = discNum,
                    Net_Quantity = netQty,
                    Actual_Price = price,
                    Line_Gross_Amount = lineGross,
                    Agency_Discount_Amount = r["Agency_Discount_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Agency_Discount_Amount"]) : 0m,
                    Zakat_Amount = r["Zakat_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Zakat_Amount"]) : 0m,
                    Net_Amount = r["Net_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Net_Amount"]) : 0m,
                    Line_Notes = r["Line_Notes"]?.ToString() ?? string.Empty,

                    Total_Gross_Amount = r["Total_Gross_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Total_Gross_Amount"]) : 0m,
                    Total_Discounts = r["Total_Discounts"] != DBNull.Value ? Convert.ToDecimal(r["Total_Discounts"]) : 0m,
                    Total_Extra_Expenses = r["Total_Extra_Expenses"] != DBNull.Value ? Convert.ToDecimal(r["Total_Extra_Expenses"]) : 0m,
                    Header_Agency_Discount_Amount = r["Header_Agency_Discount_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Header_Agency_Discount_Amount"]) : 0m,
                    Header_Zakat_Amount = r["Header_Zakat_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Header_Zakat_Amount"]) : 0m,
                    Office_Discount_Amount = r["Office_Discount_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Office_Discount_Amount"]) : 0m,
                    Other_Discount_Amount = r["Other_Discount_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Other_Discount_Amount"]) : 0m,
                    Net_Payable_Amount = r["Net_Payable_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Net_Payable_Amount"]) : 0m
                });
            }

            return list;
        }

        #endregion
    }
}
