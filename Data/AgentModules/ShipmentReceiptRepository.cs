using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public class ShipmentReceiptRepository
    {
        #region الاستعلامات الأساسية والبحث والتزامن

        public string GetShipmentsSearchQuery()
        {
            return $@"
                SELECT
                    H.{SystemConstants.Columns.Shipment_ID} AS [رقم الحمولة],
                    H.{SystemConstants.Columns.Shipment_Code} AS [رقم المستند],
                    H.{SystemConstants.Columns.Receipt_Date} AS [التاريخ],
                    H.{SystemConstants.Columns.Driver_Name} AS [اسم السائق],
                    ISNULL(S.Status_Name_Ar, H.Status_Code) AS [الحالة],
                    ISNULL(H.{SystemConstants.Columns.Total_Estimated_Value}, 0) AS [الإجمالي التقديري]
                FROM {SystemConstants.Tables.Shipment_Receipt_Headers} H
                LEFT JOIN dbo.Shipment_Statuses S ON H.Status_Code = S.Status_Code
                WHERE ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY H.{SystemConstants.Columns.Shipment_ID} DESC";
        }

        public async Task<string> GenerateNextShipmentCodeAsync(SqlTransaction trans = null)
        {
            string lockHint = trans != null ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;
            string query = $@"
                SELECT ISNULL(MAX(TRY_CAST({SystemConstants.Columns.Shipment_Code} AS INT)), 0) + 1
                FROM {SystemConstants.Tables.Shipment_Receipt_Headers}{lockHint}
                WHERE TRY_CAST({SystemConstants.Columns.Shipment_Code} AS INT) IS NOT NULL";

            object result = await DatabaseHelper.ExecuteScalarAsync(query, null, trans);
            return (result != null && result != DBNull.Value) ? result.ToString() : "1";
        }

        public async Task<int> GetNextExpectedShipmentIdAsync()
        {
            string query = $"SELECT ISNULL(MAX({SystemConstants.Columns.Shipment_ID}), 0) + 1 FROM {SystemConstants.Tables.Shipment_Receipt_Headers}";
            object result = await DatabaseHelper.ExecuteScalarAsync(query);
            return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 1;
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

        public async Task<(string DriverName, string PhoneNumber, string VehicleType)> GetDriverQuickInfoAsync(int driverId)
        {
            string sql = $@"
                SELECT TOP 1
                       {SystemConstants.Columns.Driver_Name},
                       ISNULL({SystemConstants.Columns.Phone_Number}, N'') AS Phone_Number,
                       ISNULL({SystemConstants.Columns.Vehicle_Type}, N'') AS Vehicle_Type
                FROM {SystemConstants.Tables.Drivers}
                WHERE {SystemConstants.Columns.Driver_ID} = @DriverID
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[]
            {
                new SqlParameter("@DriverID", SqlDbType.Int) { Value = driverId }
            });

            if (dt == null || dt.Rows.Count == 0)
                return (string.Empty, string.Empty, string.Empty);

            DataRow r = dt.Rows[0];
            return (
                r[SystemConstants.Columns.Driver_Name]?.ToString()?.Trim() ?? string.Empty,
                r["Phone_Number"]?.ToString()?.Trim() ?? string.Empty,
                r["Vehicle_Type"]?.ToString()?.Trim() ?? string.Empty
            );
        }

        public string GetDriversSearchQuery()
        {
            return $@"
                SELECT {SystemConstants.Columns.Driver_ID} AS [رقم السائق],
                       {SystemConstants.Columns.Driver_Name} AS [اسم السائق],
                       ISNULL({SystemConstants.Columns.Phone_Number}, N'') AS [رقم الهاتف],
                       ISNULL({SystemConstants.Columns.Vehicle_Type}, N'') AS [نوع المركبة]
                FROM {SystemConstants.Tables.Drivers}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY {SystemConstants.Columns.Driver_Name}";
        }

        public string GetFarmersSearchQuery(string searchText = "")
        {
            string safe = EscapeLikeSql(searchText);
            string filter = string.IsNullOrWhiteSpace(safe)
                ? string.Empty
                : $" AND (Supp_Name LIKE N'%{safe}%' OR Supp_ID LIKE N'%{safe}%')";

            return $@"
                SELECT Supp_ID AS [رقم المزارع], Supp_Name AS [اسم المزارع]
                FROM {SystemConstants.Tables.Suppliers}
                WHERE ISNULL(Is_Farmer, 0) = 1
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0{filter}
                ORDER BY Supp_Name";
        }

        public string GetItemsSearchQuery(string searchText = "")
        {
            string safe = EscapeLikeSql(searchText);
            string filter = string.IsNullOrWhiteSpace(safe)
                ? string.Empty
                : $" AND (Item_Name LIKE N'%{safe}%' OR CAST(Item_ID AS NVARCHAR(50)) LIKE N'%{safe}%')";

            return $@"
                SELECT Item_ID AS [رقم الصنف], Item_Name AS [اسم الصنف]
                FROM {SystemConstants.Tables.Items}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0{filter}
                ORDER BY Item_Name";
        }

        public string GetItemUnitsSearchQuery(int itemId, string searchText = "")
        {
            string safe = EscapeLikeSql(searchText);
            string searchFilter = string.IsNullOrWhiteSpace(safe)
                ? string.Empty
                : $" AND (CAST(U.Unit_ID AS NVARCHAR(50)) LIKE N'%{safe}%' OR U.Unit_Name LIKE N'%{safe}%')";

            return $@"
                SELECT
                    U.Unit_ID AS [رقم الوحدة],
                    U.Unit_Name AS [اسم الوحدة],
                    ISNULL(IU.Conversion_Factor, 1) AS [معامل التحويل],
                    CASE WHEN ISNULL(IU.Is_Default_Purchase, 0) = 1 THEN N'نعم' ELSE N'' END AS [افتراضي شراء]
                FROM {SystemConstants.Tables.Units} U
                INNER JOIN {SystemConstants.Tables.Items} I
                       ON I.Item_ID = {itemId}
                      AND ISNULL(I.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                LEFT JOIN Item_Units IU
                       ON IU.Unit_ID = U.Unit_ID
                      AND IU.Item_ID = I.Item_ID
                      AND ISNULL(IU.Is_Active, 1) = 1
                WHERE ISNULL(U.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                  AND (IU.Unit_ID IS NOT NULL OR U.Unit_ID = I.Base_Unit_ID)
                  {searchFilter}
                ORDER BY ISNULL(IU.Is_Default_Purchase, 0) DESC,
                         ISNULL(IU.Conversion_Factor, 1) ASC,
                         U.Unit_Name ASC";
        }

        private static string EscapeLikeSql(string input)
        {
            return (input ?? string.Empty).Trim().Replace("'", "''");
        }

        #endregion

        #region جلب اللقطة الكاملة والتقرير (RDLC)

        public async Task<ShipmentReceiptLoadSnapshot> GetShipmentSnapshotAsync(int shipmentId)
        {
            string headerSql = $@"
                SELECT
                    H.{SystemConstants.Columns.Shipment_ID},
                    H.{SystemConstants.Columns.Shipment_Code},
                    H.{SystemConstants.Columns.Receipt_Date},
                    H.{SystemConstants.Columns.Driver_Name},
                    H.{SystemConstants.Columns.Vehicle_Number},
                    H.{SystemConstants.Columns.Driver_Phone},
                    H.{SystemConstants.Columns.Notes},
                    H.Status_Code,
                    ISNULL(H.{SystemConstants.Columns.Total_Estimated_Value}, 0) AS Total_Estimated,
                    ISNULL(H.{SystemConstants.Columns.Total_Actual_Value}, 0) AS Total_Actual_Value,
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

            DataTable dtHeader = await DatabaseHelper.GetTableAsync(headerSql, new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId }
            });

            if (dtHeader == null || dtHeader.Rows.Count == 0) return null;

            DataRow hr = dtHeader.Rows[0];
            var snapshot = new ShipmentReceiptLoadSnapshot
            {
                Header = new ShipmentReceiptHeaderDto
                {
                    Shipment_ID = hr["Shipment_ID"] != DBNull.Value ? Convert.ToInt32(hr["Shipment_ID"]) : 0,
                    Shipment_Code = hr["Shipment_Code"] != DBNull.Value ? hr["Shipment_Code"].ToString() : string.Empty,
                    Shipment_Date = hr["Receipt_Date"] != DBNull.Value ? Convert.ToDateTime(hr["Receipt_Date"]) : DateTime.Now,
                    Driver_Name = hr["Driver_Name"] != DBNull.Value ? hr["Driver_Name"].ToString() : string.Empty,
                    Vehicle_Number = hr["Vehicle_Number"] != DBNull.Value ? hr["Vehicle_Number"].ToString() : string.Empty,
                    Driver_Phone = hr["Driver_Phone"] != DBNull.Value ? hr["Driver_Phone"].ToString() : string.Empty,
                    Notes = hr["Notes"] != DBNull.Value ? hr["Notes"].ToString() : string.Empty,
                    Status_Code = hr["Status_Code"] != DBNull.Value && !string.IsNullOrWhiteSpace(hr["Status_Code"].ToString())
                        ? hr["Status_Code"].ToString().Trim()
                        : "ESTIMATED",
                    Total_Estimated = hr["Total_Estimated"] != DBNull.Value ? Convert.ToDecimal(hr["Total_Estimated"]) : 0m,
                    Total_Actual_Value = hr["Total_Actual_Value"] != DBNull.Value ? Convert.ToDecimal(hr["Total_Actual_Value"]) : 0m
                },
                RowVersion = hr["RowVersion"] != DBNull.Value ? (byte[])hr["RowVersion"] : null,
                CreatedBy = hr[SystemConstants.AuditFields.CreatedBy] != DBNull.Value ? (int?)Convert.ToInt32(hr[SystemConstants.AuditFields.CreatedBy]) : null,
                CreatedByName = hr["CreatedByName"] != DBNull.Value ? hr["CreatedByName"].ToString() : string.Empty,
                CreatedAt = hr[SystemConstants.AuditFields.CreatedAt] != DBNull.Value ? (DateTime?)Convert.ToDateTime(hr[SystemConstants.AuditFields.CreatedAt]) : null,
                UpdatedBy = hr[SystemConstants.AuditFields.UpdatedBy] != DBNull.Value ? (int?)Convert.ToInt32(hr[SystemConstants.AuditFields.UpdatedBy]) : null,
                UpdatedByName = hr["UpdatedByName"] != DBNull.Value ? hr["UpdatedByName"].ToString() : string.Empty,
                UpdatedAt = hr[SystemConstants.AuditFields.UpdatedAt] != DBNull.Value ? (DateTime?)Convert.ToDateTime(hr[SystemConstants.AuditFields.UpdatedAt]) : null
            };

            string detailsSql = $@"
                SELECT
                    D.Detail_ID,
                    D.{SystemConstants.Columns.Farmer_ID},
                    ISNULL(S.Supp_Name, N'') AS Farmer_Name,
                    D.{SystemConstants.Columns.Item_ID},
                    ISNULL(I.Item_Name, N'') AS Item_Name,
                    D.{SystemConstants.Columns.Unit_ID},
                    ISNULL(U.Unit_Name, N'') AS Unit_Name,
                    ISNULL(D.{SystemConstants.Columns.Quantity}, 0) AS Quantity,
                    ISNULL(D.{SystemConstants.Columns.Estimated_Discount}, 0) AS Estimated_Discount,
                    ISNULL(D.{SystemConstants.Columns.Estimated_Price}, 0) AS Estimated_Price,
                    ISNULL(D.Estimated_Total, 0) AS Estimated_Total,
                    ISNULL(D.Actual_Price, 0) AS Actual_Price,
                    ISNULL(D.Is_Invoiced_To_Farmer, 0) AS Is_Invoiced_To_Farmer,
                    ISNULL(D.{SystemConstants.Columns.Notes}, N'') AS Notes
                FROM {SystemConstants.Tables.Shipment_Receipt_Details} D
                LEFT JOIN {SystemConstants.Tables.Suppliers} S ON D.{SystemConstants.Columns.Farmer_ID} = S.Supp_ID
                LEFT JOIN {SystemConstants.Tables.Items} I ON D.{SystemConstants.Columns.Item_ID} = I.Item_ID
                LEFT JOIN {SystemConstants.Tables.Units} U ON D.{SystemConstants.Columns.Unit_ID} = U.Unit_ID
                WHERE D.{SystemConstants.Columns.Shipment_ID} = @ShipmentID
                ORDER BY D.Detail_ID ASC";

            DataTable dtDetails = await DatabaseHelper.GetTableAsync(detailsSql, new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId }
            });

            if (dtDetails != null)
            {
                foreach (DataRow dr in dtDetails.Rows)
                {
                    decimal qty = Convert.ToDecimal(dr["Quantity"]);
                    decimal disc = Convert.ToDecimal(dr["Estimated_Discount"]);
                    decimal price = Convert.ToDecimal(dr["Estimated_Price"]);
                    decimal estTotal = Convert.ToDecimal(dr["Estimated_Total"]);
                    if (estTotal == 0m && qty > disc && price > 0m)
                        estTotal = Math.Round((qty - disc) * price, 2, MidpointRounding.AwayFromZero);

                    snapshot.Details.Add(new ShipmentReceiptLineItem
                    {
                        Detail_ID = Convert.ToInt32(dr["Detail_ID"]),
                        Farmer_ID = dr["Farmer_ID"]?.ToString() ?? string.Empty,
                        Farmer_Name = dr["Farmer_Name"]?.ToString() ?? string.Empty,
                        Item_ID = dr["Item_ID"] != DBNull.Value ? Convert.ToInt32(dr["Item_ID"]) : 0,
                        Item_Name = dr["Item_Name"]?.ToString() ?? string.Empty,
                        Unit_ID = dr["Unit_ID"] != DBNull.Value ? Convert.ToInt32(dr["Unit_ID"]) : 0,
                        Unit_Name = dr["Unit_Name"]?.ToString() ?? string.Empty,
                        Quantity = qty,
                        Estimated_Discount = disc,
                        Estimated_Price = price,
                        Estimated_Total = estTotal,
                        Actual_Price = Convert.ToDecimal(dr["Actual_Price"]),
                        Is_Invoiced_To_Farmer = Convert.ToBoolean(dr["Is_Invoiced_To_Farmer"]),
                        Notes = dr["Notes"]?.ToString() ?? string.Empty
                    });
                }
            }

            return snapshot;
        }

        public async Task<List<ShipmentReceiptReportDto>> GetShipmentReportDataAsync(int shipmentId)
        {
            string query = $@"
                SELECT
                    H.{SystemConstants.Columns.Shipment_ID},
                    H.{SystemConstants.Columns.Shipment_Code},
                    H.{SystemConstants.Columns.Receipt_Date},
                    H.Status_Code,
                    H.{SystemConstants.Columns.Driver_Name},
                    H.{SystemConstants.Columns.Vehicle_Number},
                    H.{SystemConstants.Columns.Driver_Phone},
                    H.{SystemConstants.Columns.Notes} AS Header_Notes,
                    H.{SystemConstants.Columns.Total_Estimated_Value},
                    D.{SystemConstants.Columns.Farmer_ID},
                    ISNULL(S.Supp_Name, N'') AS Farmer_Name,
                    D.{SystemConstants.Columns.Item_ID},
                    ISNULL(I.Item_Name, N'') AS Item_Name,
                    D.{SystemConstants.Columns.Unit_ID},
                    ISNULL(U.Unit_Name, N'') AS Unit_Name,
                    D.{SystemConstants.Columns.Quantity},
                    D.{SystemConstants.Columns.Estimated_Discount},
                    CASE WHEN (D.{SystemConstants.Columns.Quantity} - D.{SystemConstants.Columns.Estimated_Discount}) < 0
                         THEN 0
                         ELSE (D.{SystemConstants.Columns.Quantity} - D.{SystemConstants.Columns.Estimated_Discount})
                    END AS Net_Quantity,
                    D.{SystemConstants.Columns.Estimated_Price},
                    CASE WHEN ISNULL(D.Estimated_Total, 0) > 0
                         THEN D.Estimated_Total
                         ELSE (CASE WHEN (D.{SystemConstants.Columns.Quantity} - D.{SystemConstants.Columns.Estimated_Discount}) < 0
                                    THEN 0
                                    ELSE (D.{SystemConstants.Columns.Quantity} - D.{SystemConstants.Columns.Estimated_Discount})
                               END * D.{SystemConstants.Columns.Estimated_Price})
                    END AS Estimated_Total,
                    ISNULL(D.{SystemConstants.Columns.Notes}, N'') AS Line_Notes
                FROM {SystemConstants.Tables.Shipment_Receipt_Headers} H
                INNER JOIN {SystemConstants.Tables.Shipment_Receipt_Details} D
                        ON D.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID}
                LEFT JOIN {SystemConstants.Tables.Suppliers} S ON S.Supp_ID = D.{SystemConstants.Columns.Farmer_ID}
                LEFT JOIN {SystemConstants.Tables.Items} I ON I.Item_ID = D.{SystemConstants.Columns.Item_ID}
                LEFT JOIN {SystemConstants.Tables.Units} U ON U.Unit_ID = D.{SystemConstants.Columns.Unit_ID}
                WHERE H.{SystemConstants.Columns.Shipment_ID} = @ShipmentID
                  AND ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY I.Item_Name, S.Supp_Name, D.Detail_ID";

            DataTable dt = await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId }
            });

            var list = new List<ShipmentReceiptReportDto>();
            if (dt == null) return list;

            foreach (DataRow dr in dt.Rows)
            {
                list.Add(new ShipmentReceiptReportDto
                {
                    Shipment_ID = dr["Shipment_ID"] != DBNull.Value ? Convert.ToInt32(dr["Shipment_ID"]) : shipmentId,
                    Shipment_Code = dr["Shipment_Code"]?.ToString() ?? string.Empty,
                    Receipt_Date = dr["Receipt_Date"] != DBNull.Value ? Convert.ToDateTime(dr["Receipt_Date"]) : DateTime.Now,
                    Status_Code = dr["Status_Code"]?.ToString() ?? "ESTIMATED",
                    Driver_Name = dr["Driver_Name"]?.ToString() ?? string.Empty,
                    Vehicle_Number = dr["Vehicle_Number"]?.ToString() ?? string.Empty,
                    Driver_Phone = dr["Driver_Phone"]?.ToString() ?? string.Empty,
                    Header_Notes = dr["Header_Notes"]?.ToString() ?? string.Empty,
                    Total_Estimated_Value = dr["Total_Estimated_Value"] != DBNull.Value ? Convert.ToDecimal(dr["Total_Estimated_Value"]) : 0m,
                    Farmer_ID = dr["Farmer_ID"]?.ToString() ?? string.Empty,
                    Farmer_Name = dr["Farmer_Name"]?.ToString() ?? string.Empty,
                    Item_ID = dr["Item_ID"] != DBNull.Value ? Convert.ToInt32(dr["Item_ID"]) : 0,
                    Item_Name = dr["Item_Name"]?.ToString() ?? string.Empty,
                    Unit_ID = dr["Unit_ID"] != DBNull.Value ? Convert.ToInt32(dr["Unit_ID"]) : 0,
                    Unit_Name = dr["Unit_Name"]?.ToString() ?? string.Empty,
                    Quantity = dr["Quantity"] != DBNull.Value ? Convert.ToDecimal(dr["Quantity"]) : 0m,
                    Estimated_Discount = dr["Estimated_Discount"] != DBNull.Value ? Convert.ToDecimal(dr["Estimated_Discount"]) : 0m,
                    Net_Quantity = dr["Net_Quantity"] != DBNull.Value ? Convert.ToDecimal(dr["Net_Quantity"]) : 0m,
                    Estimated_Price = dr["Estimated_Price"] != DBNull.Value ? Convert.ToDecimal(dr["Estimated_Price"]) : 0m,
                    Estimated_Total = dr["Estimated_Total"] != DBNull.Value ? Convert.ToDecimal(dr["Estimated_Total"]) : 0m,
                    Line_Notes = dr["Line_Notes"]?.ToString() ?? string.Empty
                });
            }

            return list;
        }

        public async Task<ShipmentReceiptHeaderDto> GetShipmentHeaderDtoAsync(int shipmentId)
        {
            var snap = await GetShipmentSnapshotAsync(shipmentId);
            return snap?.Header;
        }

        public async Task<List<ShipmentReceiptDetailDto>> GetShipmentDetailsDtoAsync(int shipmentId)
        {
            var snap = await GetShipmentSnapshotAsync(shipmentId);
            if (snap == null) return new List<ShipmentReceiptDetailDto>();

            return snap.Details.Select(d => new ShipmentReceiptDetailDto
            {
                Shipment_ID = shipmentId,
                Farmer_ID = d.Farmer_ID,
                Farmer_Name = d.Farmer_Name,
                Item_ID = d.Item_ID,
                Item_Name = d.Item_Name,
                Unit_ID = d.Unit_ID,
                Unit_Name = d.Unit_Name,
                Quantity = d.Quantity,
                Estimated_Discount = d.Estimated_Discount,
                Estimated_Price = d.Estimated_Price,
                Estimated_Total = d.Estimated_Total,
                Actual_Price = d.Actual_Price,
                Is_Invoiced_To_Farmer = d.Is_Invoiced_To_Farmer,
                Notes = d.Notes
            }).ToList();
        }

        #endregion

        #region الحفظ التفاضلي الذري والحذف المنطقي الآمن (ACID + RowVersion + Smart Diff)

        public static string BuildShipmentAuditSummary(ShipmentReceiptSaveModel m)
        {
            if (m == null) return string.Empty;

            var sb = new StringBuilder();
            sb.Append($"حمولة: {m.Shipment_Code} (#{m.Shipment_ID}) | التاريخ: {m.Receipt_Date:yyyy/MM/dd} | ");
            sb.Append($"السائق: {m.Driver_Name} | اللوحة: {(string.IsNullOrWhiteSpace(m.Vehicle_Number) ? "-" : m.Vehicle_Number)} | ");
            sb.Append($"الحالة: {m.Status_Code} | الإجمالي التقديري: {m.Total_Estimated_Value:N2}");

            if (m.Details != null && m.Details.Count > 0)
            {
                sb.Append($" || السطور({m.Details.Count}): ");
                for (int i = 0; i < m.Details.Count; i++)
                {
                    var d = m.Details[i];
                    if (i > 0) sb.Append(" ; ");
                    sb.Append($"[مزارع={d.Farmer_ID}|صنف={d.Item_ID}|وحدة={d.Unit_ID}|كمية={d.Quantity:N2}|خصم={d.Estimated_Discount:N2}|سعر={d.Estimated_Price:0.####}|إجمالي={d.Estimated_Total:N2}]");
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// الحفظ الذري الموحد للحمولة (إدراج أو تحديث تفاضلي يحفظ Detail_ID وإجمالي اللفة الدقيق وبيانات التقييم الفعلي ويحمي السطور المفوترة)
        /// </summary>
        public async Task<(int ShipmentId, string ShipmentCode, string FinalStatusCode, decimal TotalEstimated)> SaveShipmentTransactionAsync(
            ShipmentReceiptSaveModel model,
            bool isNew,
            bool allowAutoNextCodeOnCollision,
            SqlTransaction trans)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));

            string cleanDriver = model.Driver_Name?.Trim() ?? string.Empty;
            string cleanVehicle = model.Vehicle_Number?.Trim() ?? string.Empty;
            string cleanPhone = model.Driver_Phone?.Trim() ?? string.Empty;
            string cleanNotes = model.Notes?.Trim() ?? string.Empty;
            string cleanCode = model.Shipment_Code?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cleanDriver))
                throw new InvalidOperationException("يجب إدخال اسم السائق.");
            if (cleanDriver.Length > 120)
                throw new InvalidOperationException("اسم السائق يتجاوز الحد الأقصى المسموح (120 حرفاً).");
            if (cleanVehicle.Length > 50)
                throw new InvalidOperationException("رقم لوحة المركبة يتجاوز الحد الأقصى المسموح (50 حرفاً).");
            if (cleanPhone.Length > 50)
                throw new InvalidOperationException("هاتف السائق يتجاوز الحد الأقصى المسموح (50 حرفاً).");
            if (cleanNotes.Length > 300)
                throw new InvalidOperationException("ملاحظات الحمولة تتجاوز الحد الأقصى المسموح (300 حرف).");

            if (model.Details == null || model.Details.Count == 0)
                throw new InvalidOperationException("لا يمكن حفظ حمولة فارغة؛ يجب إدخال سطر واحد على الأقل.");

            // التحقق المحاسبي للسطور مع الحفاظ على إجمالي اللفة الدقيق دون إعادة ضرب
            decimal totalEstimated = 0m;
            for (int i = 0; i < model.Details.Count; i++)
            {
                var d = model.Details[i];
                int rowNum = i + 1;

                if (string.IsNullOrWhiteSpace(d.Farmer_ID))
                    throw new InvalidOperationException($"السطر ({rowNum}): يرجى اختيار المزارع.");
                if (d.Item_ID <= 0)
                    throw new InvalidOperationException($"السطر ({rowNum}): يرجى اختيار الصنف.");
                if (d.Unit_ID <= 0)
                    throw new InvalidOperationException($"السطر ({rowNum}): يرجى اختيار الوحدة.");
                if (d.Quantity <= 0m)
                    throw new InvalidOperationException($"السطر ({rowNum}): يجب أن تكون الكمية أكبر من الصفر.");
                if (d.Estimated_Discount < 0m || d.Estimated_Discount > d.Quantity)
                    throw new InvalidOperationException($"السطر ({rowNum}): الخصم التقديري يجب أن يكون بين 0 وكمية السطر ({d.Quantity:N2}).");
                if (d.Estimated_Price < 0m)
                    throw new InvalidOperationException($"السطر ({rowNum}): السعر التقديري لا يمكن أن يكون سالباً.");
                if (d.Estimated_Total < 0m)
                    throw new InvalidOperationException($"السطر ({rowNum}): الإجمالي التقديري لا يمكن أن يكون سالباً.");

                decimal netQty = Math.Round(d.Quantity - d.Estimated_Discount, 2, MidpointRounding.AwayFromZero);
                if (netQty <= 0m)
                {
                    d.Estimated_Price = 0m;
                    d.Estimated_Total = 0m;
                }
                else if (d.Estimated_Total > 0m)
                {
                    d.Estimated_Total = Math.Round(d.Estimated_Total, 2, MidpointRounding.AwayFromZero);
                    d.Estimated_Price = d.Estimated_Price > 0m
                        ? Math.Round(d.Estimated_Price, 4, MidpointRounding.AwayFromZero)
                        : Math.Round(d.Estimated_Total / netQty, 4, MidpointRounding.AwayFromZero);
                }
                else
                {
                    d.Estimated_Price = Math.Round(d.Estimated_Price, 4, MidpointRounding.AwayFromZero);
                    d.Estimated_Total = Math.Round(netQty * d.Estimated_Price, 2, MidpointRounding.AwayFromZero);
                }

                totalEstimated += d.Estimated_Total;
            }

            totalEstimated = Math.Round(totalEstimated, 2, MidpointRounding.AwayFromZero);
            model.Total_Estimated_Value = totalEstimated;

            int shipmentId = model.Shipment_ID;
            string finalStatusCode;

            if (isNew)
            {
                if (string.IsNullOrWhiteSpace(cleanCode))
                {
                    cleanCode = await GenerateNextShipmentCodeAsync(trans);
                }
                else
                {
                    object dupCodeObj = await DatabaseHelper.ExecuteScalarAsync($@"
                        SELECT COUNT(1)
                        FROM {SystemConstants.Tables.Shipment_Receipt_Headers} WITH (UPDLOCK, HOLDLOCK)
                        WHERE LTRIM(RTRIM({SystemConstants.Columns.Shipment_Code})) = @Code
                          AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0",
                        new[] { new SqlParameter("@Code", SqlDbType.NVarChar, 30) { Value = cleanCode } }, trans);

                    if (dupCodeObj != null && dupCodeObj != DBNull.Value && Convert.ToInt32(dupCodeObj) > 0)
                    {
                        if (allowAutoNextCodeOnCollision)
                            cleanCode = await GenerateNextShipmentCodeAsync(trans);
                        else
                            throw new InvalidOperationException($"رقم الحمولة [{cleanCode}] مسجّل مسبقاً. يرجى اختيار رقم آخر.");
                    }
                }

                model.Shipment_Code = cleanCode;
                finalStatusCode = "ESTIMATED";

                string insertHeaderSql = $@"
                    INSERT INTO {SystemConstants.Tables.Shipment_Receipt_Headers}
                    ({SystemConstants.Columns.Shipment_Code},
                     {SystemConstants.Columns.Receipt_Date},
                     {SystemConstants.Columns.Driver_Name},
                     {SystemConstants.Columns.Vehicle_Number},
                     {SystemConstants.Columns.Driver_Phone},
                     Status_Code,
                     {SystemConstants.Columns.Total_Estimated_Value},
                     {SystemConstants.Columns.Total_Actual_Value},
                     {SystemConstants.Columns.Notes},
                     {SystemConstants.Columns.Is_Deleted},
                     {SystemConstants.AuditFields.CreatedBy},
                     {SystemConstants.AuditFields.CreatedAt})
                    VALUES
                    (@Code, @Date, @Driver, @Vehicle, @Phone, @StatusCode, @TotalEst, 0, @Notes, 0, @UserId, GETDATE());
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                object newIdObj = await DatabaseHelper.ExecuteScalarAsync(insertHeaderSql, new[]
                {
                    new SqlParameter("@Code", SqlDbType.NVarChar, 30) { Value = cleanCode },
                    new SqlParameter("@Date", SqlDbType.DateTime) { Value = model.Receipt_Date },
                    new SqlParameter("@Driver", SqlDbType.NVarChar, 120) { Value = cleanDriver },
                    new SqlParameter("@Vehicle", SqlDbType.NVarChar, 50) { Value = ToDbString(cleanVehicle) },
                    new SqlParameter("@Phone", SqlDbType.NVarChar, 50) { Value = ToDbString(cleanPhone) },
                    new SqlParameter("@StatusCode", SqlDbType.NVarChar, 40) { Value = finalStatusCode },
                    CreateDecimalParam("@TotalEst", totalEstimated),
                    new SqlParameter("@Notes", SqlDbType.NVarChar, 300) { Value = ToDbString(cleanNotes) },
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = model.UserId > 0 ? (object)model.UserId : DBNull.Value }
                }, trans);

                shipmentId = (newIdObj != null && newIdObj != DBNull.Value) ? Convert.ToInt32(newIdObj) : 0;
                model.Shipment_ID = shipmentId;

                foreach (var detail in model.Details)
                {
                    await InsertDetailRowAsync(shipmentId, detail, trans);
                }
            }
            else
            {
                DataTable dtHdr = await DatabaseHelper.GetTableAsync($@"
                    SELECT RowVersion, ISNULL(Status_Code, N'ESTIMATED') AS Status_Code, {SystemConstants.Columns.Shipment_Code}
                    FROM {SystemConstants.Tables.Shipment_Receipt_Headers} WITH (UPDLOCK, HOLDLOCK)
                    WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID
                      AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0",
                    new[] { new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId } }, trans);

                if (dtHdr == null || dtHdr.Rows.Count == 0)
                    throw new InvalidOperationException("تضارب بيانات: تم حذف هذه الحمولة من شاشة أخرى. يرجى التراجع.");

                byte[] liveRv = dtHdr.Rows[0]["RowVersion"] != DBNull.Value ? (byte[])dtHdr.Rows[0]["RowVersion"] : null;
                if (model.RowVersion != null && !AreRowVersionsEqual(model.RowVersion, liveRv))
                    throw new InvalidOperationException("تضارب بيانات: تم تعديل أو تقييم أو فوترة هذه الحمولة من قِبل مستخدم آخر أثناء عملك. يرجى التراجع وتحديث الشاشة.");

                cleanCode = dtHdr.Rows[0][SystemConstants.Columns.Shipment_Code]?.ToString()?.Trim() ?? cleanCode;
                model.Shipment_Code = cleanCode;

                DataTable dtExisting = await DatabaseHelper.GetTableAsync($@"
                    SELECT Detail_ID,
                           {SystemConstants.Columns.Farmer_ID},
                           {SystemConstants.Columns.Item_ID},
                           {SystemConstants.Columns.Unit_ID},
                           ISNULL({SystemConstants.Columns.Quantity}, 0) AS Quantity,
                           ISNULL({SystemConstants.Columns.Estimated_Discount}, 0) AS Estimated_Discount,
                           ISNULL({SystemConstants.Columns.Estimated_Price}, 0) AS Estimated_Price,
                           ISNULL(Estimated_Total, 0) AS Estimated_Total,
                           ISNULL(Is_Invoiced_To_Farmer, 0) AS Is_Invoiced_To_Farmer,
                           ISNULL(Actual_Price, 0) AS Actual_Price
                    FROM {SystemConstants.Tables.Shipment_Receipt_Details} WITH (UPDLOCK, HOLDLOCK)
                    WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID",
                    new[] { new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId } }, trans);

                var existingMap = new Dictionary<int, DataRow>();
                if (dtExisting != null)
                {
                    foreach (DataRow r in dtExisting.Rows)
                        existingMap[Convert.ToInt32(r["Detail_ID"])] = r;
                }

                var keptDetailIds = new HashSet<int>();

                foreach (var detail in model.Details)
                {
                    if (detail.Detail_ID > 0 && existingMap.TryGetValue(detail.Detail_ID, out DataRow oldRow))
                    {
                        keptDetailIds.Add(detail.Detail_ID);
                        bool isInvoicedInDb = Convert.ToBoolean(oldRow["Is_Invoiced_To_Farmer"]);

                        if (isInvoicedInDb)
                        {
                            bool coreChanged =
                                !string.Equals(oldRow["Farmer_ID"]?.ToString()?.Trim(), detail.Farmer_ID.Trim(), StringComparison.OrdinalIgnoreCase) ||
                                Convert.ToInt32(oldRow["Item_ID"]) != detail.Item_ID ||
                                Convert.ToInt32(oldRow["Unit_ID"]) != detail.Unit_ID ||
                                Convert.ToDecimal(oldRow["Quantity"]) != detail.Quantity;

                            if (coreChanged)
                                throw new InvalidOperationException($"حظر رقابي: السطر رقم ({detail.Detail_ID}) تم إنزاله في فاتورة مزارع ولا يمكن تعديل بياناته.");

                            continue;
                        }

                        await UpdateEstimatedDetailRowAsync(shipmentId, detail, trans);
                    }
                    else
                    {
                        await InsertDetailRowAsync(shipmentId, detail, trans);
                    }
                }

                foreach (var kvp in existingMap)
                {
                    int oldDetailId = kvp.Key;
                    if (keptDetailIds.Contains(oldDetailId)) continue;

                    bool isInvoicedInDb = Convert.ToBoolean(kvp.Value["Is_Invoiced_To_Farmer"]);
                    if (isInvoicedInDb)
                        throw new InvalidOperationException($"حظر رقابي: لا يمكن حذف السطر رقم ({oldDetailId}) لأنه تم إنزاله في فاتورة شراء مزارع.");

                    await DatabaseHelper.ExecuteNonQueryAsync(
                        $"DELETE FROM {SystemConstants.Tables.Shipment_Receipt_Details} WHERE Detail_ID = @DetailID AND {SystemConstants.Columns.Shipment_ID} = @ShipmentID AND ISNULL(Is_Invoiced_To_Farmer, 0) = 0",
                        new[]
                        {
                            new SqlParameter("@DetailID", SqlDbType.Int) { Value = oldDetailId },
                            new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId }
                        }, trans);
                }

                finalStatusCode = await ComputeShipmentStatusAsync(shipmentId, dtHdr.Rows[0]["Status_Code"]?.ToString(), trans);

                string updateHeaderSql = $@"
                    UPDATE {SystemConstants.Tables.Shipment_Receipt_Headers}
                    SET {SystemConstants.Columns.Receipt_Date} = @Date,
                        {SystemConstants.Columns.Driver_Name} = @Driver,
                        {SystemConstants.Columns.Vehicle_Number} = @Vehicle,
                        {SystemConstants.Columns.Driver_Phone} = @Phone,
                        Status_Code = @StatusCode,
                        {SystemConstants.Columns.Total_Estimated_Value} = @TotalEst,
                        {SystemConstants.Columns.Notes} = @Notes,
                        {SystemConstants.AuditFields.UpdatedBy} = @UserId,
                        {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                    WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID
                      AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                      AND RowVersion = @OldRowVersion";

                int rows = await DatabaseHelper.ExecuteNonQueryAsync(updateHeaderSql, new[]
                {
                    new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId },
                    new SqlParameter("@Date", SqlDbType.DateTime) { Value = model.Receipt_Date },
                    new SqlParameter("@Driver", SqlDbType.NVarChar, 120) { Value = cleanDriver },
                    new SqlParameter("@Vehicle", SqlDbType.NVarChar, 50) { Value = ToDbString(cleanVehicle) },
                    new SqlParameter("@Phone", SqlDbType.NVarChar, 50) { Value = ToDbString(cleanPhone) },
                    new SqlParameter("@StatusCode", SqlDbType.NVarChar, 40) { Value = finalStatusCode },
                    CreateDecimalParam("@TotalEst", totalEstimated),
                    new SqlParameter("@Notes", SqlDbType.NVarChar, 300) { Value = ToDbString(cleanNotes) },
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = model.UserId > 0 ? (object)model.UserId : DBNull.Value },
                    new SqlParameter("@OldRowVersion", SqlDbType.Timestamp) { Value = model.RowVersion ?? (object)liveRv ?? DBNull.Value }
                }, trans);

                if (rows == 0)
                    throw new InvalidOperationException("تضارب بيانات: تم تعديل هذه الحمولة من قِبل مستخدم آخر أثناء الحفظ.");
            }

            model.Status_Code = finalStatusCode;
            return (shipmentId, cleanCode, finalStatusCode, totalEstimated);
        }

        private async Task InsertDetailRowAsync(int shipmentId, ShipmentReceiptLineItem d, SqlTransaction trans)
        {
            string sql = $@"
                INSERT INTO {SystemConstants.Tables.Shipment_Receipt_Details}
                ({SystemConstants.Columns.Shipment_ID},
                 {SystemConstants.Columns.Farmer_ID},
                 {SystemConstants.Columns.Item_ID},
                 {SystemConstants.Columns.Unit_ID},
                 {SystemConstants.Columns.Quantity},
                 {SystemConstants.Columns.Estimated_Discount},
                 {SystemConstants.Columns.Estimated_Price},
                 Estimated_Total,
                 {SystemConstants.Columns.Notes})
                VALUES
                (@ShipmentID, @FarmerID, @ItemID, @UnitID, @Qty, @EstDisc, @EstPrice, @EstTotal, @Notes)";

            await DatabaseHelper.ExecuteNonQueryAsync(sql, new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId },
                new SqlParameter("@FarmerID", SqlDbType.NVarChar, 50) { Value = d.Farmer_ID.Trim() },
                new SqlParameter("@ItemID", SqlDbType.Int) { Value = d.Item_ID },
                new SqlParameter("@UnitID", SqlDbType.Int) { Value = d.Unit_ID },
                CreateDecimalParam("@Qty", d.Quantity),
                CreateDecimalParam("@EstDisc", d.Estimated_Discount),
                CreateDecimalParam("@EstPrice", d.Estimated_Price),
                CreateDecimalParam("@EstTotal", d.Estimated_Total),
                new SqlParameter("@Notes", SqlDbType.NVarChar, 250) { Value = ToDbString(d.Notes) }
            }, trans);
        }

        private async Task UpdateEstimatedDetailRowAsync(int shipmentId, ShipmentReceiptLineItem d, SqlTransaction trans)
        {
            string sql = $@"
                UPDATE {SystemConstants.Tables.Shipment_Receipt_Details}
                SET {SystemConstants.Columns.Farmer_ID} = @FarmerID,
                    {SystemConstants.Columns.Item_ID} = @ItemID,
                    {SystemConstants.Columns.Unit_ID} = @UnitID,
                    {SystemConstants.Columns.Quantity} = @Qty,
                    {SystemConstants.Columns.Estimated_Discount} = @EstDisc,
                    {SystemConstants.Columns.Estimated_Price} = @EstPrice,
                    Estimated_Total = @EstTotal,
                    {SystemConstants.Columns.Notes} = @Notes
                WHERE Detail_ID = @DetailID
                  AND {SystemConstants.Columns.Shipment_ID} = @ShipmentID
                  AND ISNULL(Is_Invoiced_To_Farmer, 0) = 0";

            await DatabaseHelper.ExecuteNonQueryAsync(sql, new[]
            {
                new SqlParameter("@DetailID", SqlDbType.Int) { Value = d.Detail_ID },
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId },
                new SqlParameter("@FarmerID", SqlDbType.NVarChar, 50) { Value = d.Farmer_ID.Trim() },
                new SqlParameter("@ItemID", SqlDbType.Int) { Value = d.Item_ID },
                new SqlParameter("@UnitID", SqlDbType.Int) { Value = d.Unit_ID },
                CreateDecimalParam("@Qty", d.Quantity),
                CreateDecimalParam("@EstDisc", d.Estimated_Discount),
                CreateDecimalParam("@EstPrice", d.Estimated_Price),
                CreateDecimalParam("@EstTotal", d.Estimated_Total),
                new SqlParameter("@Notes", SqlDbType.NVarChar, 250) { Value = ToDbString(d.Notes) }
            }, trans);
        }

        private async Task<string> ComputeShipmentStatusAsync(int shipmentId, string currentStatus, SqlTransaction trans)
        {
            DataTable dt = await DatabaseHelper.GetTableAsync($@"
                SELECT
                    COUNT(1) AS TotalRows,
                    SUM(CASE WHEN ISNULL(Is_Invoiced_To_Farmer, 0) = 1 THEN 1 ELSE 0 END) AS InvoicedRows,
                    SUM(CASE WHEN ISNULL(Actual_Price, 0) > 0 OR ISNULL(Net_Amount, 0) > 0 THEN 1 ELSE 0 END) AS EvaluatedRows
                FROM {SystemConstants.Tables.Shipment_Receipt_Details}
                WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID",
                new[] { new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId } }, trans);

            if (dt == null || dt.Rows.Count == 0)
                return "ESTIMATED";

            DataRow r = dt.Rows[0];
            int total = r["TotalRows"] != DBNull.Value ? Convert.ToInt32(r["TotalRows"]) : 0;
            int invoiced = r["InvoicedRows"] != DBNull.Value ? Convert.ToInt32(r["InvoicedRows"]) : 0;
            int evaluated = r["EvaluatedRows"] != DBNull.Value ? Convert.ToInt32(r["EvaluatedRows"]) : 0;

            if (total > 0 && invoiced == total) return "INVOICED";
            if (invoiced > 0) return "PARTIALLY_INVOICED";
            if (total > 0 && evaluated == total) return "EVALUATED";
            if (evaluated > 0) return "UNDER_EVALUATION";
            return "ESTIMATED";
        }

        public async Task<(bool CanDelete, string BlockingReason)> CheckShipmentDeleteDependenciesAsync(
                    int shipmentId, SqlTransaction trans = null)
        {
            if (shipmentId <= 0)
                return (false, "رقم الحمولة غير محدد.");

            string lockHint = trans != null ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;

            string sql = $@"
                SELECT
                    ISNULL(H.Status_Code, N'ESTIMATED') AS Status_Code,
                    ISNULL(H.{SystemConstants.Columns.Total_Actual_Value}, 0) AS Total_Actual_Value,
                    (SELECT COUNT(1)
                     FROM {SystemConstants.Tables.Shipment_Receipt_Details} D
                     WHERE D.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID}
                       AND ISNULL(D.Is_Invoiced_To_Farmer, 0) = 1) AS InvoicedLines,
                    (SELECT COUNT(1)
                     FROM dbo.Farmer_Invoices_Details FID
                     INNER JOIN {SystemConstants.Tables.Shipment_Receipt_Details} SRD
                             ON FID.Source_Shipment_Detail_ID = SRD.Detail_ID
                     INNER JOIN dbo.Farmer_Invoices_Header FIH
                             ON FID.Invoice_ID = FIH.Invoice_ID
                     WHERE SRD.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID}
                       AND ISNULL(FIH.Is_Deleted, 0) = 0) AS ActiveInvoiceLinks,
                    (SELECT COUNT(1)
                     FROM {SystemConstants.Tables.Shipment_Receipt_Details} D
                     WHERE D.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID}
                       AND (ISNULL(D.Actual_Price, 0) > 0
                         OR ISNULL(D.Actual_Total, 0) > 0
                         OR ISNULL(D.Net_Amount, 0) > 0
                         OR ISNULL(D.Agency_Discount_Amount, 0) > 0
                         OR ISNULL(D.Zakat_Amount, 0) > 0
                         OR ISNULL(D.Discount_Numeric, 0) > 0
                         OR ISNULL(D.Extra_Expense, 0) > 0)) AS EvaluatedLines
                FROM {SystemConstants.Tables.Shipment_Receipt_Headers} H{lockHint}
                WHERE H.{SystemConstants.Columns.Shipment_ID} = @ShipmentID
                  AND ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId }
            }, trans);

            if (dt == null || dt.Rows.Count == 0)
                return (false, "هذه الحمولة غير موجودة أو تم إلغاؤها مسبقاً.");

            DataRow r = dt.Rows[0];
            string statusCode = r["Status_Code"]?.ToString()?.Trim() ?? "ESTIMATED";
            decimal totalActual = r["Total_Actual_Value"] != DBNull.Value ? Convert.ToDecimal(r["Total_Actual_Value"]) : 0m;
            int invoicedLines = r["InvoicedLines"] != DBNull.Value ? Convert.ToInt32(r["InvoicedLines"]) : 0;
            int activeInvoiceLinks = r["ActiveInvoiceLinks"] != DBNull.Value ? Convert.ToInt32(r["ActiveInvoiceLinks"]) : 0;
            int evaluatedLines = r["EvaluatedLines"] != DBNull.Value ? Convert.ToInt32(r["EvaluatedLines"]) : 0;

            if (string.Equals(statusCode, "CANCELLED", StringComparison.OrdinalIgnoreCase))
                return (false, "هذه الحمولة ملغاة بالفعل.");

            if (invoicedLines > 0 || activeInvoiceLinks > 0 ||
                string.Equals(statusCode, "INVOICED", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(statusCode, "PARTIALLY_INVOICED", StringComparison.OrdinalIgnoreCase))
            {
                return (false,
                    "حظر رقابي: لا يمكن إلغاء هذه الحمولة لأن بعض أو كل سطورها مُنزّلة في فواتير شراء مزارعين.\n" +
                    "يجب عكس/حذف فواتير المزارعين المرتبطة أولاً.");
            }

            if (evaluatedLines > 0 || totalActual > 0m ||
                !string.Equals(statusCode, "ESTIMATED", StringComparison.OrdinalIgnoreCase))
            {
                return (false,
                    "حظر رقابي: لا يمكن إلغاء هذه الحمولة لأنها خضعت للتقييم الفعلي (كلياً أو جزئياً).\n" +
                    "يجب فك التقييم الفعلي أولاً عبر شاشة «مركز إدارة وإلغاء الحمولات».");
            }

            return (true, string.Empty);
        }

        public async Task<bool> DeleteShipmentReceiptAsync(int shipmentId, int currentUserId, SqlTransaction trans)
        {
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));

            var check = await CheckShipmentDeleteDependenciesAsync(shipmentId, trans);
            if (!check.CanDelete)
                throw new InvalidOperationException(check.BlockingReason);

            string sql = $@"
                UPDATE {SystemConstants.Tables.Shipment_Receipt_Headers}
                SET {SystemConstants.Columns.Is_Deleted} = 1,
                    Status_Code = N'CANCELLED',
                    {SystemConstants.AuditFields.UpdatedBy} = @UserId,
                    {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID
                  AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0";

            int rows = await DatabaseHelper.ExecuteNonQueryAsync(sql, new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId },
                new SqlParameter("@UserId", SqlDbType.Int) { Value = currentUserId > 0 ? (object)currentUserId : DBNull.Value }
            }, trans);

            if (rows == 0)
                throw new InvalidOperationException("تم حذف هذه الحمولة مسبقاً من شاشة أخرى.");

            return true;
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

        private static object ToDbString(string val) =>
            string.IsNullOrWhiteSpace(val) ? (object)DBNull.Value : val.Trim();

        #endregion
    }
}