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
    public class ShipmentEvaluationRepository
    {
        #region الاستعلامات المرجعية والبحث والتزامن

        public async Task<DataTable> GetShipmentStatusesAsync()
        {
            string query = @"
                SELECT Status_Code, Status_Name_Ar
                FROM dbo.Shipment_Statuses
                WHERE ISNULL(Is_Active, 1) = 1
                ORDER BY Sort_Order";

            return await DatabaseHelper.GetTableAsync(query);
        }

        public async Task<List<ShipmentStatusLookupDto>> GetShipmentStatusLookupsAsync()
        {
            DataTable dt = await GetShipmentStatusesAsync();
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

        public async Task<AgencyDeductionDefaultsDto> GetAgencyDeductionDefaultsAsync()
        {
            var dto = new AgencyDeductionDefaultsDto();
            string sql = $"SELECT TOP 1 * FROM {SystemConstants.Tables.Agency_Settings} ORDER BY {SystemConstants.Columns.Agency_ID} ASC";
            DataTable dt = await DatabaseHelper.GetTableAsync(sql);

            if (dt == null || dt.Rows.Count == 0)
                return dto;

            DataRow r = dt.Rows[0];
            decimal GetDec(string col) => dt.Columns.Contains(col) && r[col] != DBNull.Value ? Convert.ToDecimal(r[col]) : 0m;
            string GetStr(string col, string fallback) => dt.Columns.Contains(col) && r[col] != DBNull.Value && !string.IsNullOrWhiteSpace(r[col].ToString()) ? r[col].ToString().Trim() : fallback;
            bool GetBool(string col, bool fallback) => dt.Columns.Contains(col) && r[col] != DBNull.Value ? Convert.ToBoolean(r[col]) : fallback;

            dto.AgencyDiscountValue = GetDec("Marketer_Agency_Discount");
            dto.AgencyDiscountType = GetStr("Marketer_Agency_Discount_Type", "PERCENT");
            dto.ZakatValue = GetDec("Zakat_Percent");
            dto.ZakatType = GetStr("Zakat_Type", "PERCENT");
            dto.OfficeDiscountValue = GetDec("Marketer_Office_Service_Discount");
            dto.OfficeDiscountType = GetStr("Marketer_Office_Service_Discount_Type", "FIXED");
            dto.OtherDiscountValue = GetDec("Marketer_Other_Discount");
            dto.OtherDiscountType = GetStr("Marketer_Other_Discount_Type", "FIXED");
            dto.AllowOverrideInInvoice = GetBool("Allow_Override_In_Invoice", true);

            return dto;
        }

        public static decimal CalculateConfiguredAmount(decimal baseAmount, decimal configuredValue, string calcType)
        {
            if (baseAmount <= 0m || configuredValue <= 0m)
                return 0m;

            if (string.Equals(calcType?.Trim(), "PERCENT", StringComparison.OrdinalIgnoreCase))
                return Math.Round(baseAmount * (configuredValue / 100m), 2, MidpointRounding.AwayFromZero);

            return Math.Round(configuredValue, 2, MidpointRounding.AwayFromZero);
        }

        public string GetShipmentsForEvaluationSearchQuery()
        {
            return $@"
                SELECT
                    H.{SystemConstants.Columns.Shipment_ID} AS [المعرف],
                    H.{SystemConstants.Columns.Shipment_Code} AS [رقم الحمولة],
                    H.{SystemConstants.Columns.Receipt_Date} AS [التاريخ],
                    H.{SystemConstants.Columns.Driver_Name} AS [اسم السائق],
                    CASE
                        WHEN ISNULL(Agg.TotalLines, 0) > 0 AND ISNULL(Agg.InvoicedLines, 0) = Agg.TotalLines
                            THEN N'تم الإنزال كلياً (INVOICED)'
                        WHEN ISNULL(Agg.InvoicedLines, 0) > 0 OR H.Status_Code = N'PARTIALLY_INVOICED'
                            THEN N'إنزال جزئي (PARTIALLY_INVOICED)'
                        WHEN H.Status_Code = N'EVALUATED'
                            THEN N'مقيّم فعلياً (EVALUATED)'
                        WHEN H.Status_Code = N'UNDER_EVALUATION'
                            THEN N'تحت التقييم (UNDER_EVALUATION)'
                        WHEN H.Status_Code = N'CANCELLED'
                            THEN N'ملغى (CANCELLED)'
                        ELSE N'تقديري (ESTIMATED)'
                    END AS [حالة التقييم والإنزال],
                    ISNULL(H.{SystemConstants.Columns.Total_Actual_Value}, 0) AS [الإجمالي الفعلي]
                FROM {SystemConstants.Tables.Shipment_Receipt_Headers} H
                OUTER APPLY (
                    SELECT
                        COUNT(1) AS TotalLines,
                        SUM(CASE WHEN ISNULL(D.Is_Invoiced_To_Farmer, 0) = 1 THEN 1 ELSE 0 END) AS InvoicedLines
                    FROM {SystemConstants.Tables.Shipment_Receipt_Details} D
                    WHERE D.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID}
                ) Agg
                WHERE ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY H.{SystemConstants.Columns.Shipment_ID} DESC";
        }

        public async Task<(bool Exists, byte[] RowVersion, string StatusCode, int TotalRows, int InvoicedRows)> GetShipmentConcurrencyStateAsync(int shipmentId)
        {
            if (shipmentId <= 0) return (false, null, string.Empty, 0, 0);

            string sql = $@"
                SELECT
                    H.RowVersion,
                    ISNULL(H.Status_Code, N'ESTIMATED') AS Status_Code,
                    (SELECT COUNT(1) FROM {SystemConstants.Tables.Shipment_Receipt_Details} D WHERE D.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID}) AS TotalRows,
                    (SELECT COUNT(1) FROM {SystemConstants.Tables.Shipment_Receipt_Details} D WHERE D.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID} AND ISNULL(D.Is_Invoiced_To_Farmer, 0) = 1) AS InvoicedRows
                FROM {SystemConstants.Tables.Shipment_Receipt_Headers} H
                WHERE H.{SystemConstants.Columns.Shipment_ID} = @ShipmentID
                  AND ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId }
            });

            if (dt == null || dt.Rows.Count == 0)
                return (false, null, string.Empty, 0, 0);

            DataRow r = dt.Rows[0];
            return (
                true,
                r["RowVersion"] != DBNull.Value ? (byte[])r["RowVersion"] : null,
                r["Status_Code"]?.ToString()?.Trim() ?? "ESTIMATED",
                r["TotalRows"] != DBNull.Value ? Convert.ToInt32(r["TotalRows"]) : 0,
                r["InvoicedRows"] != DBNull.Value ? Convert.ToInt32(r["InvoicedRows"]) : 0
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

        #region جلب الرأس والتفاصيل والتقرير (RDLC)

        public async Task<ShipmentEvaluationHeaderSnapshot> GetShipmentHeaderSnapshotAsync(int shipmentId)
        {
            string query = $@"
                SELECT
                    H.{SystemConstants.Columns.Shipment_ID},
                    H.{SystemConstants.Columns.Shipment_Code},
                    H.{SystemConstants.Columns.Receipt_Date},
                    H.{SystemConstants.Columns.Driver_Name},
                    H.{SystemConstants.Columns.Vehicle_Number},
                    H.{SystemConstants.Columns.Driver_Phone},
                    H.{SystemConstants.Columns.Notes},
                    H.{SystemConstants.Columns.Total_Actual_Value},
                    H.Status_Code,
                    H.RowVersion,
                    H.{SystemConstants.AuditFields.CreatedBy},
                    H.{SystemConstants.AuditFields.CreatedAt},
                    H.{SystemConstants.AuditFields.UpdatedBy},
                    H.{SystemConstants.AuditFields.UpdatedAt},
                    ISNULL(UC.Full_Name, UC.Username) AS CreatedByName,
                    ISNULL(UU.Full_Name, UU.Username) AS UpdatedByName
                FROM {SystemConstants.Tables.Shipment_Receipt_Headers} H
                LEFT JOIN Users UC ON H.{SystemConstants.AuditFields.CreatedBy} = UC.User_ID
                LEFT JOIN Users UU ON H.{SystemConstants.AuditFields.UpdatedBy} = UU.User_ID
                WHERE H.{SystemConstants.Columns.Shipment_ID} = @ShipmentID
                  AND ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0";

            DataTable dt = await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId }
            });

            if (dt == null || dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];
            return new ShipmentEvaluationHeaderSnapshot
            {
                Header = new ShipmentReceiptHeaderDto
                {
                    Shipment_ID = row["Shipment_ID"] != DBNull.Value ? Convert.ToInt32(row["Shipment_ID"]) : 0,
                    Shipment_Code = row["Shipment_Code"] != DBNull.Value ? row["Shipment_Code"].ToString() : string.Empty,
                    Shipment_Date = row["Receipt_Date"] != DBNull.Value ? Convert.ToDateTime(row["Receipt_Date"]) : DateTime.Now,
                    Driver_Name = row["Driver_Name"] != DBNull.Value ? row["Driver_Name"].ToString() : string.Empty,
                    Vehicle_Number = row["Vehicle_Number"] != DBNull.Value ? row["Vehicle_Number"].ToString() : string.Empty,
                    Driver_Phone = row["Driver_Phone"] != DBNull.Value ? row["Driver_Phone"].ToString() : string.Empty,
                    Notes = row["Notes"] != DBNull.Value ? row["Notes"].ToString() : string.Empty,
                    Total_Actual_Value = row["Total_Actual_Value"] != DBNull.Value ? Convert.ToDecimal(row["Total_Actual_Value"]) : 0m,
                    Status_Code = row["Status_Code"] != DBNull.Value ? row["Status_Code"].ToString() : "ESTIMATED"
                },
                RowVersion = row["RowVersion"] != DBNull.Value ? (byte[])row["RowVersion"] : null,
                CreatedBy = row[SystemConstants.AuditFields.CreatedBy] != DBNull.Value ? (int?)Convert.ToInt32(row[SystemConstants.AuditFields.CreatedBy]) : null,
                CreatedByName = row["CreatedByName"] != DBNull.Value ? row["CreatedByName"].ToString() : string.Empty,
                CreatedAt = row[SystemConstants.AuditFields.CreatedAt] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row[SystemConstants.AuditFields.CreatedAt]) : null,
                UpdatedBy = row[SystemConstants.AuditFields.UpdatedBy] != DBNull.Value ? (int?)Convert.ToInt32(row[SystemConstants.AuditFields.UpdatedBy]) : null,
                UpdatedByName = row["UpdatedByName"] != DBNull.Value ? row["UpdatedByName"].ToString() : string.Empty,
                UpdatedAt = row[SystemConstants.AuditFields.UpdatedAt] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row[SystemConstants.AuditFields.UpdatedAt]) : null
            };
        }

        public async Task<ShipmentReceiptHeaderDto> GetShipmentHeaderDtoAsync(int shipmentId)
        {
            var snap = await GetShipmentHeaderSnapshotAsync(shipmentId);
            return snap?.Header;
        }

        public async Task<List<ShipmentEvaluationDetailDto>> GetShipmentEvaluationDetailsDtoAsync(int shipmentId)
        {
            string query = $@"
                SELECT
                    D.Detail_ID,
                    D.Shipment_ID,
                    D.Farmer_ID,
                    S.Supp_Name AS Farmer_Name,
                    D.Item_ID,
                    I.Item_Name,
                    D.Unit_ID,
                    U.Unit_Name,
                    D.Quantity,
                    D.Estimated_Price,
                    ISNULL(D.Actual_Price, 0) AS Actual_Price,
                    ISNULL(D.Actual_Total, 0) AS Actual_Total,
                    ISNULL(D.Agency_Discount_Amount, 0) AS Agency_Discount_Amount,
                    ISNULL(D.Zakat_Amount, 0) AS Zakat_Amount,
                    ISNULL(D.Discount_Numeric, 0) AS Discount_Numeric,
                    ISNULL(D.Extra_Expense, 0) AS Extra_Expense,
                    ISNULL(D.Net_Amount, 0) AS Net_Amount,
                    ISNULL(D.Is_Invoiced_To_Farmer, 0) AS Is_Invoiced_To_Farmer,
                    D.Notes
                FROM {SystemConstants.Tables.Shipment_Receipt_Details} D
                LEFT JOIN {SystemConstants.Tables.Suppliers} S ON D.Farmer_ID = S.Supp_ID
                LEFT JOIN {SystemConstants.Tables.Items} I ON D.Item_ID = I.Item_ID
                LEFT JOIN {SystemConstants.Tables.Units} U ON D.Unit_ID = U.Unit_ID
                WHERE D.Shipment_ID = @ShipmentID
                ORDER BY D.Detail_ID ASC";

            DataTable dt = await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId }
            });

            var details = new List<ShipmentEvaluationDetailDto>();
            if (dt == null) return details;

            foreach (DataRow row in dt.Rows)
            {
                decimal qty = row["Quantity"] != DBNull.Value ? Convert.ToDecimal(row["Quantity"]) : 0m;
                decimal disc = row["Discount_Numeric"] != DBNull.Value ? Convert.ToDecimal(row["Discount_Numeric"]) : 0m;
                decimal actPrice = row["Actual_Price"] != DBNull.Value ? Convert.ToDecimal(row["Actual_Price"]) : 0m;
                decimal actTotal = row["Actual_Total"] != DBNull.Value ? Convert.ToDecimal(row["Actual_Total"]) : 0m;
                decimal agency = row["Agency_Discount_Amount"] != DBNull.Value ? Convert.ToDecimal(row["Agency_Discount_Amount"]) : 0m;
                decimal zakat = row["Zakat_Amount"] != DBNull.Value ? Convert.ToDecimal(row["Zakat_Amount"]) : 0m;
                decimal extra = row["Extra_Expense"] != DBNull.Value ? Convert.ToDecimal(row["Extra_Expense"]) : 0m;
                decimal net = row["Net_Amount"] != DBNull.Value ? Convert.ToDecimal(row["Net_Amount"]) : 0m;

                if (actTotal <= 0m && (net > 0m || agency > 0m || zakat > 0m))
                    actTotal = Math.Round(net + agency + zakat + extra, 2, MidpointRounding.AwayFromZero);

                details.Add(new ShipmentEvaluationDetailDto
                {
                    Detail_ID = row["Detail_ID"] != DBNull.Value ? Convert.ToInt32(row["Detail_ID"]) : 0,
                    Shipment_ID = row["Shipment_ID"] != DBNull.Value ? Convert.ToInt32(row["Shipment_ID"]) : 0,
                    Item_ID = row["Item_ID"] != DBNull.Value ? Convert.ToInt32(row["Item_ID"]) : 0,
                    Unit_ID = row["Unit_ID"] != DBNull.Value ? Convert.ToInt32(row["Unit_ID"]) : 0,
                    Farmer_ID = row["Farmer_ID"] != DBNull.Value ? row["Farmer_ID"].ToString() : string.Empty,
                    Farmer_Name = row["Farmer_Name"] != DBNull.Value ? row["Farmer_Name"].ToString() : string.Empty,
                    Item_Name = row["Item_Name"] != DBNull.Value ? row["Item_Name"].ToString() : string.Empty,
                    Unit_Name = row["Unit_Name"] != DBNull.Value ? row["Unit_Name"].ToString() : string.Empty,
                    Notes = row["Notes"] != DBNull.Value ? row["Notes"].ToString() : string.Empty,
                    Quantity = qty,
                    Estimated_Price = row["Estimated_Price"] != DBNull.Value ? Convert.ToDecimal(row["Estimated_Price"]) : 0m,
                    Actual_Price = actPrice,
                    Actual_Total = actTotal,
                    Agency_Discount_Amount = agency,
                    Zakat_Amount = zakat,
                    Discount_Numeric = disc,
                    Extra_Expense = extra,
                    Net_Amount = net,
                    Is_Invoiced_To_Farmer = row["Is_Invoiced_To_Farmer"] != DBNull.Value && Convert.ToBoolean(row["Is_Invoiced_To_Farmer"])
                });
            }
            return details;
        }

        public async Task<List<ShipmentEvaluationReportDto>> GetShipmentEvaluationReportDataAsync(int shipmentId)
        {
            string query = $@"
                SELECT
                    H.Shipment_ID, H.Shipment_Code, H.Receipt_Date, H.Status_Code,
                    H.Driver_Name, H.Vehicle_Number, H.Driver_Phone, H.Notes AS Header_Notes,
                    H.Total_Actual_Value,
                    D.Farmer_ID, S.Supp_Name AS Farmer_Name,
                    D.Item_ID, I.Item_Name,
                    D.Unit_ID, U.Unit_Name,
                    D.Quantity,
                    ISNULL(D.Actual_Price, 0) AS Actual_Price,
                    ISNULL(D.Discount_Numeric, 0) + ISNULL(D.Agency_Discount_Amount, 0) + ISNULL(D.Zakat_Amount, 0) AS Discount_Numeric,
                    ISNULL(D.Extra_Expense, 0) AS Extra_Expense,
                    ISNULL(D.Net_Amount, 0) AS Net_Amount,
                    D.Notes AS Line_Notes
                FROM {SystemConstants.Tables.Shipment_Receipt_Headers} H
                INNER JOIN {SystemConstants.Tables.Shipment_Receipt_Details} D ON H.Shipment_ID = D.Shipment_ID
                LEFT JOIN {SystemConstants.Tables.Suppliers} S ON D.Farmer_ID = S.Supp_ID
                LEFT JOIN {SystemConstants.Tables.Items} I ON D.Item_ID = I.Item_ID
                LEFT JOIN {SystemConstants.Tables.Units} U ON D.Unit_ID = U.Unit_ID
                WHERE H.Shipment_ID = @ShipmentID
                  AND ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY D.Detail_ID ASC";

            DataTable dt = await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId }
            });

            var reportData = new List<ShipmentEvaluationReportDto>();
            if (dt == null) return reportData;

            foreach (DataRow row in dt.Rows)
            {
                reportData.Add(new ShipmentEvaluationReportDto
                {
                    Shipment_ID = row["Shipment_ID"] != DBNull.Value ? Convert.ToInt32(row["Shipment_ID"]) : 0,
                    Shipment_Code = row["Shipment_Code"] != DBNull.Value ? row["Shipment_Code"].ToString() : string.Empty,
                    Receipt_Date = row["Receipt_Date"] != DBNull.Value ? Convert.ToDateTime(row["Receipt_Date"]) : DateTime.Now,
                    Status_Code = row["Status_Code"] != DBNull.Value ? row["Status_Code"].ToString() : string.Empty,
                    Driver_Name = row["Driver_Name"] != DBNull.Value ? row["Driver_Name"].ToString() : string.Empty,
                    Vehicle_Number = row["Vehicle_Number"] != DBNull.Value ? row["Vehicle_Number"].ToString() : string.Empty,
                    Driver_Phone = row["Driver_Phone"] != DBNull.Value ? row["Driver_Phone"].ToString() : string.Empty,
                    Header_Notes = row["Header_Notes"] != DBNull.Value ? row["Header_Notes"].ToString() : string.Empty,
                    Total_Actual_Value = row["Total_Actual_Value"] != DBNull.Value ? Convert.ToDecimal(row["Total_Actual_Value"]) : 0m,
                    Farmer_ID = row["Farmer_ID"] != DBNull.Value ? row["Farmer_ID"].ToString() : string.Empty,
                    Farmer_Name = row["Farmer_Name"] != DBNull.Value ? row["Farmer_Name"].ToString() : string.Empty,
                    Item_ID = row["Item_ID"] != DBNull.Value ? Convert.ToInt32(row["Item_ID"]) : 0,
                    Item_Name = row["Item_Name"] != DBNull.Value ? row["Item_Name"].ToString() : string.Empty,
                    Unit_ID = row["Unit_ID"] != DBNull.Value ? Convert.ToInt32(row["Unit_ID"]) : 0,
                    Unit_Name = row["Unit_Name"] != DBNull.Value ? row["Unit_Name"].ToString() : string.Empty,
                    Quantity = row["Quantity"] != DBNull.Value ? Convert.ToDecimal(row["Quantity"]) : 0m,
                    Actual_Price = row["Actual_Price"] != DBNull.Value ? Convert.ToDecimal(row["Actual_Price"]) : 0m,
                    Discount_Numeric = row["Discount_Numeric"] != DBNull.Value ? Convert.ToDecimal(row["Discount_Numeric"]) : 0m,
                    Extra_Expense = row["Extra_Expense"] != DBNull.Value ? Convert.ToDecimal(row["Extra_Expense"]) : 0m,
                    Net_Amount = row["Net_Amount"] != DBNull.Value ? Convert.ToDecimal(row["Net_Amount"]) : 0m,
                    Line_Notes = row["Line_Notes"] != DBNull.Value ? row["Line_Notes"].ToString() : string.Empty
                });
            }
            return reportData;
        }

        #endregion

        #region الحفظ الذري الموحد (ACID + RowVersion + UPDLOCK + حفظ إجمالي اللفة الدقيق)

        public static string BuildEvaluationAuditSummary(
            string shipmentCode,
            string statusCode,
            decimal totalActualValue,
            string headerNotes,
            List<ShipmentEvaluationDetailDto> details)
        {
            var sb = new StringBuilder();
            sb.Append($"حمولة: {shipmentCode} | الحالة: {statusCode} | الإجمالي الفعلي: {totalActualValue:N2}");
            if (!string.IsNullOrWhiteSpace(headerNotes))
                sb.Append($" | ملاحظات: {headerNotes.Trim()}");

            if (details != null && details.Count > 0)
            {
                sb.Append($" || السطور({details.Count}): ");
                for (int i = 0; i < details.Count; i++)
                {
                    var d = details[i];
                    if (i > 0) sb.Append(" ; ");
                    sb.Append($"[#{d.Detail_ID}: كمية={d.Quantity:N2}|خصم={d.Discount_Numeric:N2}|سعر={d.Actual_Price:N4}|إجمالي={d.Actual_Total:N2}|وكالة={d.Agency_Discount_Amount:N2}|زكاة={d.Zakat_Amount:N2}|صافي={d.Net_Amount:N2}|مفوتر={(d.Is_Invoiced_To_Farmer ? "نعم" : "لا")}]");
                }
            }
            return sb.ToString();
        }

        public async Task<(string StatusCode, decimal TotalActualValue)> SaveEvaluationTransactionAsync(
            int shipmentId,
            string headerNotes,
            byte[] oldRowVersion,
            int userId,
            List<ShipmentEvaluationDetailDto> details,
            SqlTransaction trans)
        {
            if (shipmentId <= 0)
                throw new InvalidOperationException("رقم الحمولة غير صالح.");
            if (details == null || details.Count == 0)
                throw new InvalidOperationException("لا توجد تفاصيل للحمولة لتقييمها.");
            if (trans == null || trans.Connection == null)
                throw new ArgumentNullException(nameof(trans));

            DataTable dtHeader = await DatabaseHelper.GetTableAsync($@"
                SELECT RowVersion, ISNULL(Status_Code, N'ESTIMATED') AS Status_Code
                FROM {SystemConstants.Tables.Shipment_Receipt_Headers} WITH (UPDLOCK, HOLDLOCK)
                WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0",
                new[] { new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId } }, trans);

            if (dtHeader == null || dtHeader.Rows.Count == 0)
                throw new InvalidOperationException("تضارب بيانات: تم حذف هذه الحمولة من شاشة أخرى أو من قِبل مستخدم آخر. يرجى التراجع.");

            byte[] liveRv = dtHeader.Rows[0]["RowVersion"] != DBNull.Value ? (byte[])dtHeader.Rows[0]["RowVersion"] : null;
            if (oldRowVersion != null && !AreRowVersionsEqual(oldRowVersion, liveRv))
                throw new InvalidOperationException("تضارب بيانات: تم تعديل هذه الحمولة أو فوترة بعض سطورها من قِبل مستخدم آخر أثناء عملك. يرجى التراجع وتحديث الشاشة.");

            // حفظ Actual_Total الدقيق مباشرةً دون إعادة ضرب Quantity * Actual_Price لحماية هللات اللفة
            string updateDetailSql = $@"
                UPDATE {SystemConstants.Tables.Shipment_Receipt_Details}
                SET
                    Actual_Price = @ActualPrice,
                    Actual_Total = @ActualTotal,
                    Agency_Discount_Amount = @AgencyDisc,
                    Zakat_Amount = @ZakatAmt,
                    Discount_Numeric = @DiscountNumeric,
                    Extra_Expense = @ExtraExpense,
                    Net_Amount = @NetAmount,
                    Notes = @Notes
                WHERE Detail_ID = @DetailID
                  AND {SystemConstants.Columns.Shipment_ID} = @ShipmentID
                  AND ISNULL(Is_Invoiced_To_Farmer, 0) = 0";

            foreach (var detail in details)
            {
                if (detail.Is_Invoiced_To_Farmer || detail.Detail_ID <= 0)
                    continue;

                if (detail.Actual_Price < 0m || detail.Actual_Total < 0m || detail.Net_Amount < 0m)
                    throw new InvalidOperationException($"السعر أو الإجمالي أو الصافي للسطر ({detail.Detail_ID}) لا يمكن أن يكون سالباً.");
                if (detail.Discount_Numeric < 0m || detail.Discount_Numeric > detail.Quantity)
                    throw new InvalidOperationException($"خصم العدد للسطر ({detail.Detail_ID}) يجب أن يكون بين 0 وكمية السطر ({detail.Quantity:N2}).");
                if (detail.Agency_Discount_Amount < 0m || detail.Zakat_Amount < 0m || detail.Extra_Expense < 0m)
                    throw new InvalidOperationException($"قيم الوكالة والزكاة والمصاريف للسطر ({detail.Detail_ID}) لا يمكن أن تكون سالبة.");

                decimal netQty = Math.Round(detail.Quantity - detail.Discount_Numeric, 2, MidpointRounding.AwayFromZero);
                decimal lineGross;

                if (netQty <= 0m)
                {
                    if (detail.Actual_Total > 0m || detail.Net_Amount > 0m)
                        throw new InvalidOperationException($"السطر ({detail.Detail_ID}): لا يمكن تسجيل إجمالي أو صافي عندما تكون الكمية الصافية صفراً.");

                    detail.Actual_Price = 0m;
                    lineGross = 0m;
                }
                else if (detail.Actual_Total > 0m)
                {
                    lineGross = Math.Round(detail.Actual_Total, 2, MidpointRounding.AwayFromZero);
                    detail.Actual_Price = detail.Actual_Price > 0m
                        ? Math.Round(detail.Actual_Price, 4, MidpointRounding.AwayFromZero)
                        : Math.Round(lineGross / netQty, 4, MidpointRounding.AwayFromZero);
                }
                else
                {
                    detail.Actual_Price = Math.Round(detail.Actual_Price, 4, MidpointRounding.AwayFromZero);
                    lineGross = Math.Round(netQty * detail.Actual_Price, 2, MidpointRounding.AwayFromZero);
                }

                detail.Actual_Total = lineGross;

                if (lineGross == 0m && (detail.Agency_Discount_Amount > 0m || detail.Zakat_Amount > 0m))
                    throw new InvalidOperationException($"السطر ({detail.Detail_ID}): لا يمكن تسجيل خصم وكالة أو زكاة دون إدخال السعر الفعلي أو الإجمالي.");

                if (lineGross > 0m && (detail.Agency_Discount_Amount + detail.Zakat_Amount + detail.Extra_Expense) > lineGross)
                    throw new InvalidOperationException($"السطر ({detail.Detail_ID}): مجموع الخصومات ({(detail.Agency_Discount_Amount + detail.Zakat_Amount + detail.Extra_Expense):N2}) يتجاوز إجمالي السطر ({lineGross:N2}).");

                decimal verifiedNet = Math.Round(lineGross - detail.Agency_Discount_Amount - detail.Zakat_Amount - detail.Extra_Expense, 2, MidpointRounding.AwayFromZero);
                if (verifiedNet < 0m) verifiedNet = 0m;
                detail.Net_Amount = verifiedNet;

                SqlParameter[] detailParams =
                {
                    new SqlParameter("@DetailID", SqlDbType.Int) { Value = detail.Detail_ID },
                    new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId },
                    CreateDecimalParam("@ActualPrice", detail.Actual_Price),
                    CreateDecimalParam("@ActualTotal", lineGross),
                    CreateDecimalParam("@AgencyDisc", detail.Agency_Discount_Amount),
                    CreateDecimalParam("@ZakatAmt", detail.Zakat_Amount),
                    CreateDecimalParam("@DiscountNumeric", detail.Discount_Numeric),
                    CreateDecimalParam("@ExtraExpense", detail.Extra_Expense),
                    CreateDecimalParam("@NetAmount", verifiedNet),
                    new SqlParameter("@Notes", SqlDbType.NVarChar, 250) { Value = string.IsNullOrWhiteSpace(detail.Notes) ? (object)DBNull.Value : detail.Notes.Trim() }
                };

                int updatedRow = await DatabaseHelper.ExecuteNonQueryAsync(updateDetailSql, detailParams, trans);
                if (updatedRow == 0)
                {
                    throw new InvalidOperationException(
                        $"تضارب تزامن على السطر رقم ({detail.Detail_ID}): ربما تم إنزاله في فاتورة مزارع أو حذفه من شاشة أخرى أثناء التقييم. يرجى التراجع وتحديث الشاشة.");
                }
            }

            var computed = await ComputeStatusAndTotalAsync(shipmentId, trans);

            string cleanHeaderNotes = headerNotes?.Trim() ?? string.Empty;
            if (cleanHeaderNotes.Length > 300)
                throw new InvalidOperationException("ملاحظات الحمولة تتجاوز الحد الأقصى المسموح (300 حرف).");

            string updateHeaderSql = $@"
                UPDATE {SystemConstants.Tables.Shipment_Receipt_Headers}
                SET
                    {SystemConstants.Columns.Total_Actual_Value} = @TotalActual,
                    Status_Code = @StatusCode,
                    {SystemConstants.Columns.Notes} = @Notes,
                    {SystemConstants.AuditFields.UpdatedBy} = @UpdatedBy,
                    {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  AND RowVersion = @OldRowVersion";

            int headerAffected = await DatabaseHelper.ExecuteNonQueryAsync(updateHeaderSql, new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId },
                CreateDecimalParam("@TotalActual", computed.TotalActualValue),
                new SqlParameter("@StatusCode", SqlDbType.NVarChar, 40) { Value = computed.StatusCode },
                new SqlParameter("@Notes", SqlDbType.NVarChar, 300) { Value = string.IsNullOrWhiteSpace(cleanHeaderNotes) ? (object)DBNull.Value : cleanHeaderNotes },
                new SqlParameter("@UpdatedBy", SqlDbType.Int) { Value = userId > 0 ? (object)userId : DBNull.Value },
                new SqlParameter("@OldRowVersion", SqlDbType.Timestamp) { Value = oldRowVersion ?? (object)liveRv ?? DBNull.Value }
            }, trans);

            if (headerAffected == 0)
                throw new InvalidOperationException("تضارب بيانات: تم تعديل الحمولة من قِبل مستخدم آخر أثناء الحفظ. يرجى التراجع وتحديث الشاشة.");

            return computed;
        }

        private async Task<(string StatusCode, decimal TotalActualValue)> ComputeStatusAndTotalAsync(int shipmentId, SqlTransaction trans)
        {
            string sql = $@"
                SELECT
                    COUNT(1) AS TotalRows,
                    SUM(CASE WHEN ISNULL(Is_Invoiced_To_Farmer, 0) = 1 THEN 1 ELSE 0 END) AS InvoicedRows,
                    SUM(CASE WHEN ISNULL(Actual_Price, 0) > 0 OR ISNULL(Actual_Total, 0) > 0 OR ISNULL(Net_Amount, 0) > 0 THEN 1 ELSE 0 END) AS EvaluatedRows,
                    ISNULL(SUM(ISNULL(Net_Amount, 0)), 0) AS TotalNetAmount
                FROM {SystemConstants.Tables.Shipment_Receipt_Details}
                WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId }
            }, trans);

            int totalRows = 0, invoicedRows = 0, evaluatedRows = 0;
            decimal totalNet = 0m;

            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                totalRows = r["TotalRows"] != DBNull.Value ? Convert.ToInt32(r["TotalRows"]) : 0;
                invoicedRows = r["InvoicedRows"] != DBNull.Value ? Convert.ToInt32(r["InvoicedRows"]) : 0;
                evaluatedRows = r["EvaluatedRows"] != DBNull.Value ? Convert.ToInt32(r["EvaluatedRows"]) : 0;
                totalNet = r["TotalNetAmount"] != DBNull.Value ? Convert.ToDecimal(r["TotalNetAmount"]) : 0m;
            }

            string status;
            if (totalRows > 0 && invoicedRows == totalRows) status = "INVOICED";
            else if (invoicedRows > 0) status = "PARTIALLY_INVOICED";
            else if (totalRows > 0 && evaluatedRows == totalRows) status = "EVALUATED";
            else status = "UNDER_EVALUATION";

            return (status, Math.Round(totalNet, 2, MidpointRounding.AwayFromZero));
        }

        private static SqlParameter CreateDecimalParam(string name, decimal value)
        {
            return new SqlParameter(name, SqlDbType.Decimal)
            {
                Precision = 18,
                Scale = 4,
                Value = value
            };
        }

        public async Task<int> SaveEvaluationHeaderAsync(ShipmentReceiptHeaderDto header, SqlTransaction trans)
        {
            string query = $@"
                UPDATE {SystemConstants.Tables.Shipment_Receipt_Headers}
                SET
                    {SystemConstants.Columns.Total_Actual_Value} = @TotalActual,
                    Status_Code = @StatusCode,
                    {SystemConstants.AuditFields.UpdatedBy} = @UpdatedBy,
                    {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID";

            await DatabaseHelper.ExecuteNonQueryAsync(query, new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = header.Shipment_ID },
                CreateDecimalParam("@TotalActual", header.Total_Actual_Value),
                new SqlParameter("@StatusCode", SqlDbType.NVarChar, 40) { Value = header.Status_Code },
                new SqlParameter("@UpdatedBy", SqlDbType.Int) { Value = header.Updated_By }
            }, trans);

            return header.Shipment_ID;
        }

        public async Task<string> SaveEvaluationDetailsAsync(int headerId, List<ShipmentEvaluationDetailDto> details, SqlTransaction trans)
        {
            var res = await SaveEvaluationTransactionAsync(headerId, null, null, 0, details, trans);
            return res.StatusCode;
        }

        public async Task<List<ShipmentEvaluationAssistantRowDto>> GetEvaluationAssistantRowsAsync()
        {
            string query = $@"
                SELECT
                    H.{SystemConstants.Columns.Shipment_ID} AS Shipment_ID,
                    H.{SystemConstants.Columns.Shipment_Code} AS Shipment_Code,
                    H.{SystemConstants.Columns.Receipt_Date} AS Receipt_Date,
                    ISNULL(H.{SystemConstants.Columns.Driver_Name}, N'') AS Driver_Name,
                    ISNULL(H.{SystemConstants.Columns.Vehicle_Number}, N'') AS Vehicle_Number,
                    ISNULL(H.Status_Code, N'ESTIMATED') AS Status_Code,
                    ISNULL(ST.Status_Name_Ar, ISNULL(H.Status_Code, N'')) AS Status_Name_Ar,
                    D.{SystemConstants.Columns.Detail_ID} AS Detail_ID,
                    RTRIM(ISNULL(D.{SystemConstants.Columns.Farmer_ID}, N'')) AS Farmer_ID,
                    ISNULL(S.Supp_Name, ISNULL(D.{SystemConstants.Columns.Farmer_ID}, N'')) AS Farmer_Name,
                    D.Item_ID,
                    ISNULL(I.Item_Name, N'') AS Item_Name,
                    D.Unit_ID,
                    ISNULL(U.Unit_Name, N'') AS Unit_Name,
                    ISNULL(D.Quantity, 0) AS Quantity,
                    ISNULL(D.{SystemConstants.Columns.Estimated_Price}, 0) AS Estimated_Price,
                    ISNULL(D.{SystemConstants.Columns.Estimated_Total}, 0) AS Estimated_Total,
                    ISNULL(D.{SystemConstants.Columns.Actual_Price}, 0) AS Actual_Price,
                    ISNULL(D.{SystemConstants.Columns.Actual_Total}, 0) AS Actual_Total,
                    ISNULL(D.{SystemConstants.Columns.Discount_Numeric}, 0) AS Discount_Numeric,
                    ISNULL(D.Agency_Discount_Amount, 0) AS Agency_Discount_Amount,
                    ISNULL(D.Zakat_Amount, 0) AS Zakat_Amount,
                    ISNULL(D.{SystemConstants.Columns.Net_Amount}, 0) AS Net_Amount,
                    ISNULL(D.{SystemConstants.Columns.Is_Invoiced_To_Farmer}, 0) AS Is_Invoiced_To_Farmer
                FROM {SystemConstants.Tables.Shipment_Receipt_Details} D
                INNER JOIN {SystemConstants.Tables.Shipment_Receipt_Headers} H ON D.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID}
                LEFT JOIN dbo.Shipment_Statuses ST ON H.Status_Code = ST.Status_Code
                LEFT JOIN {SystemConstants.Tables.Suppliers} S ON RTRIM(D.{SystemConstants.Columns.Farmer_ID}) = RTRIM(S.Supp_ID)
                LEFT JOIN {SystemConstants.Tables.Items} I ON D.Item_ID = I.Item_ID
                LEFT JOIN {SystemConstants.Tables.Units} U ON D.Unit_ID = U.Unit_ID
                WHERE ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY H.{SystemConstants.Columns.Receipt_Date} DESC, H.{SystemConstants.Columns.Shipment_ID} DESC, D.{SystemConstants.Columns.Detail_ID} ASC;";

            DataTable dt = await DatabaseHelper.GetTableAsync(query);
            var list = new List<ShipmentEvaluationAssistantRowDto>();
            if (dt == null || dt.Rows.Count == 0)
                return list;

            foreach (DataRow r in dt.Rows)
            {
                list.Add(new ShipmentEvaluationAssistantRowDto
                {
                    ShipmentId = Convert.ToInt32(r["Shipment_ID"]),
                    ShipmentCode = r["Shipment_Code"]?.ToString()?.Trim() ?? string.Empty,
                    ReceiptDate = r["Receipt_Date"] != DBNull.Value ? Convert.ToDateTime(r["Receipt_Date"]) : DateTime.Today,
                    DriverName = r["Driver_Name"]?.ToString()?.Trim() ?? string.Empty,
                    VehicleNumber = r["Vehicle_Number"]?.ToString()?.Trim() ?? string.Empty,
                    StatusCode = r["Status_Code"]?.ToString()?.Trim() ?? string.Empty,
                    StatusNameAr = r["Status_Name_Ar"]?.ToString()?.Trim() ?? string.Empty,
                    DetailId = Convert.ToInt32(r["Detail_ID"]),
                    FarmerId = r["Farmer_ID"]?.ToString()?.Trim() ?? string.Empty,
                    FarmerName = r["Farmer_Name"]?.ToString()?.Trim() ?? string.Empty,
                    ItemId = r["Item_ID"] != DBNull.Value ? Convert.ToInt32(r["Item_ID"]) : 0,
                    ItemName = r["Item_Name"]?.ToString()?.Trim() ?? string.Empty,
                    UnitId = r["Unit_ID"] != DBNull.Value ? Convert.ToInt32(r["Unit_ID"]) : 0,
                    UnitName = r["Unit_Name"]?.ToString()?.Trim() ?? string.Empty,
                    Quantity = r["Quantity"] != DBNull.Value ? Convert.ToDecimal(r["Quantity"]) : 0m,
                    EstimatedPrice = r["Estimated_Price"] != DBNull.Value ? Convert.ToDecimal(r["Estimated_Price"]) : 0m,
                    EstimatedTotal = r["Estimated_Total"] != DBNull.Value ? Convert.ToDecimal(r["Estimated_Total"]) : 0m,
                    ActualPrice = r["Actual_Price"] != DBNull.Value ? Convert.ToDecimal(r["Actual_Price"]) : 0m,
                    ActualTotal = r["Actual_Total"] != DBNull.Value ? Convert.ToDecimal(r["Actual_Total"]) : 0m,
                    DiscountNumeric = r["Discount_Numeric"] != DBNull.Value ? Convert.ToDecimal(r["Discount_Numeric"]) : 0m,
                    AgencyDiscountAmount = r["Agency_Discount_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Agency_Discount_Amount"]) : 0m,
                    ZakatAmount = r["Zakat_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Zakat_Amount"]) : 0m,
                    NetAmount = r["Net_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Net_Amount"]) : 0m,
                    IsInvoicedToFarmer = r["Is_Invoiced_To_Farmer"] != DBNull.Value && Convert.ToBoolean(r["Is_Invoiced_To_Farmer"])
                });
            }

            return list;
        }

        #endregion
    }
}