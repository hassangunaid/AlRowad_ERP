using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Data
{
    public class ShipmentReceiptRepository
    {
        public string GetShipmentsSearchQuery()
        {
            return @"SELECT Shipment_ID AS [رقم الحمولة], 
                            Shipment_Code AS [رقم المستند], 
                            Receipt_Date AS [التاريخ], 
                            Driver_Name AS [اسم السائق] 
                     FROM Shipment_Receipt_Headers 
                     WHERE Is_Deleted = 0";
        }

        public async Task<string> GenerateNextShipmentCodeAsync()
        {
            string query = @"
                SELECT ISNULL(MAX(TRY_CAST(Shipment_Code AS INT)), 0) + 1 
                FROM Shipment_Receipt_Headers 
                WHERE TRY_CAST(Shipment_Code AS INT) IS NOT NULL";

            try
            {
                object result = await DatabaseHelper.ExecuteScalarAsync(query, null);
                if (result != null && result != DBNull.Value)
                {
                    return result.ToString();
                }
                return "1";
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ShipmentReceiptRepository.GenerateNextShipmentCode");
                MessageBox.Show("حدث خطأ طفيف أثناء جلب التسلسل التلقائي للمستند. سيتم استخدام رقم افتراضي مؤقتاً.", "تنبيه نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return "1";
            }
        }

        public async Task<int> GetNextExpectedShipmentIdAsync()
        {
            string query = $"ISNULL(MAX(Shipment_ID), 0) + 1 FROM {SystemConstants.Tables.Shipment_Receipt_Headers}";
            object result = await DatabaseHelper.ExecuteScalarAsync($"SELECT {query}");
            return Convert.ToInt32(result);
        }

        public async Task<int> SaveHeaderAsync(ShipmentReceiptHeaderDto header, bool isNew, SqlTransaction trans)
        {
            int currentShipmentId = header.Shipment_ID;
            string statusCode = string.IsNullOrWhiteSpace(header.Status_Code) ? "ESTIMATED" : header.Status_Code.Trim();
            SqlCommand cmd = new SqlCommand { Connection = trans.Connection, Transaction = trans };

            if (isNew)
            {
                cmd.CommandText = $@"
                    INSERT INTO {SystemConstants.Tables.Shipment_Receipt_Headers} 
                    ({SystemConstants.Columns.Shipment_Code}, {SystemConstants.Columns.Receipt_Date}, {SystemConstants.Columns.Driver_Name}, 
                     {SystemConstants.Columns.Vehicle_Number}, {SystemConstants.Columns.Driver_Phone}, Status_Code, 
                     {SystemConstants.Columns.Total_Estimated_Value}, {SystemConstants.Columns.Notes}, {SystemConstants.Columns.Created_By}, {SystemConstants.Columns.Created_At}) 
                    VALUES 
                    (@Code, @Date, @Driver, @Vehicle, @Phone, @StatusCode, @TotalEst, @Notes, @UserId, GETDATE());
                    SELECT SCOPE_IDENTITY();";
            }
            else
            {
                cmd.CommandText = $@"
                    UPDATE {SystemConstants.Tables.Shipment_Receipt_Headers} 
                    SET {SystemConstants.Columns.Receipt_Date} = @Date, 
                        {SystemConstants.Columns.Driver_Name} = @Driver, 
                        {SystemConstants.Columns.Vehicle_Number} = @Vehicle, 
                        {SystemConstants.Columns.Driver_Phone} = @Phone, 
                        Status_Code = @StatusCode,
                        {SystemConstants.Columns.Total_Estimated_Value} = @TotalEst, 
                        {SystemConstants.Columns.Notes} = @Notes, 
                        {SystemConstants.Columns.Updated_By} = @UserId, 
                        {SystemConstants.Columns.Updated_At} = GETDATE()
                    WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID";
                cmd.Parameters.AddWithValue("@ShipmentID", header.Shipment_ID);
            }

            cmd.Parameters.AddWithValue("@Code", header.Shipment_Code);
            cmd.Parameters.AddWithValue("@Date", header.Shipment_Date);
            cmd.Parameters.AddWithValue("@Driver", string.IsNullOrWhiteSpace(header.Driver_Name) ? (object)DBNull.Value : header.Driver_Name);
            cmd.Parameters.AddWithValue("@Vehicle", string.IsNullOrWhiteSpace(header.Vehicle_Number) ? (object)DBNull.Value : header.Vehicle_Number);
            cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(header.Driver_Phone) ? (object)DBNull.Value : header.Driver_Phone);
            cmd.Parameters.AddWithValue("@StatusCode", statusCode);
            cmd.Parameters.AddWithValue("@TotalEst", header.Total_Estimated);
            cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(header.Notes) ? (object)DBNull.Value : header.Notes);
            cmd.Parameters.AddWithValue("@UserId", isNew ? header.Created_By : header.Updated_By);

            if (isNew)
            {
                currentShipmentId = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
            else
            {
                await cmd.ExecuteNonQueryAsync();
                cmd.CommandText = $"DELETE FROM {SystemConstants.Tables.Shipment_Receipt_Details} WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID";
                await cmd.ExecuteNonQueryAsync();
            }

            return currentShipmentId;
        }

        public async Task<bool> SaveDetailsAsync(int headerId, List<ShipmentReceiptDetailDto> details, bool isNew, SqlTransaction trans)
        {
            if (details == null || details.Count == 0) return true;

            SqlCommand cmd = new SqlCommand { Connection = trans.Connection, Transaction = trans };
            cmd.CommandText = $@"
                INSERT INTO {SystemConstants.Tables.Shipment_Receipt_Details} 
                ({SystemConstants.Columns.Shipment_ID}, {SystemConstants.Columns.Farmer_ID}, {SystemConstants.Columns.Item_ID}, 
                 {SystemConstants.Columns.Unit_ID}, {SystemConstants.Columns.Quantity}, 
                 {SystemConstants.Columns.Estimated_Discount}, {SystemConstants.Columns.Estimated_Price}, {SystemConstants.Columns.Notes})
                VALUES 
                (@H_ShipmentID, @D_FarmerID, @D_ItemID, @D_UnitID, @D_Qty, @D_EstDisc, @D_EstPrice, @D_Notes)";

            cmd.Parameters.AddWithValue("@H_ShipmentID", headerId);
            cmd.Parameters.Add("@D_FarmerID", SqlDbType.NVarChar);
            cmd.Parameters.Add("@D_ItemID", SqlDbType.Int);
            cmd.Parameters.Add("@D_UnitID", SqlDbType.Int);
            cmd.Parameters.Add("@D_Qty", SqlDbType.Decimal);
            cmd.Parameters.Add("@D_EstDisc", SqlDbType.Decimal);
            cmd.Parameters.Add("@D_EstPrice", SqlDbType.Decimal);
            cmd.Parameters.Add("@D_Notes", SqlDbType.NVarChar);

            foreach (var detail in details)
            {
                cmd.Parameters["@D_FarmerID"].Value = detail.Farmer_ID;
                cmd.Parameters["@D_ItemID"].Value = detail.Item_ID;
                cmd.Parameters["@D_UnitID"].Value = detail.Unit_ID;
                cmd.Parameters["@D_Qty"].Value = detail.Quantity;
                cmd.Parameters["@D_EstDisc"].Value = detail.Estimated_Discount;
                cmd.Parameters["@D_EstPrice"].Value = detail.Estimated_Price;
                cmd.Parameters["@D_Notes"].Value = string.IsNullOrWhiteSpace(detail.Notes) ? (object)DBNull.Value : detail.Notes;

                await cmd.ExecuteNonQueryAsync();
            }

            return true;
        }
        // الجلب الجذري للرأس كـ DTO وفق البنية الفعلية لجدول Shipment_Receipt_Headers
        public async Task<ShipmentReceiptHeaderDto> GetShipmentHeaderDtoAsync(int shipmentId)
        {
            string query = $@"SELECT 
                                {SystemConstants.Columns.Shipment_ID}, 
                                {SystemConstants.Columns.Shipment_Code}, 
                                {SystemConstants.Columns.Receipt_Date}, 
                                {SystemConstants.Columns.Driver_Name}, 
                                {SystemConstants.Columns.Vehicle_Number}, 
                                {SystemConstants.Columns.Driver_Phone}, 
                                {SystemConstants.Columns.Notes}, 
                                Status_Code,
                                {SystemConstants.Columns.Total_Estimated_Value} AS Total_Estimated
                             FROM {SystemConstants.Tables.Shipment_Receipt_Headers} 
                             WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID AND Is_Deleted = 0";

            SqlParameter[] parameters = new[] { new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId } };
            DataTable dt = await DatabaseHelper.ExecuteQueryAsync(query, parameters);

            if (dt == null || dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];
            return new ShipmentReceiptHeaderDto
            {
                Shipment_ID = row["Shipment_ID"] != DBNull.Value ? Convert.ToInt32(row["Shipment_ID"]) : 0,
                Shipment_Code = row["Shipment_Code"] != DBNull.Value ? row["Shipment_Code"].ToString() : string.Empty,
                Shipment_Date = row["Receipt_Date"] != DBNull.Value ? Convert.ToDateTime(row["Receipt_Date"]) : DateTime.Now,
                Driver_Name = row["Driver_Name"] != DBNull.Value ? row["Driver_Name"].ToString() : string.Empty,
                Vehicle_Number = row["Vehicle_Number"] != DBNull.Value ? row["Vehicle_Number"].ToString() : string.Empty,
                Driver_Phone = row["Driver_Phone"] != DBNull.Value ? row["Driver_Phone"].ToString() : string.Empty,
                Notes = row["Notes"] != DBNull.Value ? row["Notes"].ToString() : string.Empty,
                Status_Code = row["Status_Code"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["Status_Code"].ToString())
                    ? row["Status_Code"].ToString().Trim()
                    : "ESTIMATED",
                Total_Estimated = row["Total_Estimated"] != DBNull.Value ? Convert.ToDecimal(row["Total_Estimated"]) : 0m
            };
        }
        // الجلب الجذري للتفاصيل كقائمة DTOs وفق البنية الفعلية لجداول التفاصيل والمزارعين والأصناف والوحدات
        public async Task<List<ShipmentReceiptDetailDto>> GetShipmentDetailsDtoAsync(int shipmentId)
        {
            string query = @"SELECT 
                                D.Farmer_ID,
                                S.Supp_Name AS Farmer_Name,
                                D.Item_ID,
                                I.Item_Name,
                                D.Unit_ID,
                                U.Unit_Name,
                                D.Quantity,
                                D.Estimated_Discount,
                                D.Estimated_Price,
                                D.Estimated_Total,
                                D.Notes
                             FROM Shipment_Receipt_Details D
                             LEFT JOIN Suppliers S ON D.Farmer_ID = S.Supp_ID
                             LEFT JOIN Items I ON D.Item_ID = I.Item_ID
                             LEFT JOIN Units U ON D.Unit_ID = U.Unit_ID
                             WHERE D.Shipment_ID = @ShipmentID
                             ORDER BY D.Detail_ID";

            SqlParameter[] parameters = new[] { new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId } };
            DataTable dt = await DatabaseHelper.ExecuteQueryAsync(query, parameters);

            var result = new List<ShipmentReceiptDetailDto>();
            if (dt == null) return result;

            foreach (DataRow dr in dt.Rows)
            {
                result.Add(new ShipmentReceiptDetailDto
                {
                    Shipment_ID = shipmentId,
                    Farmer_ID = dr["Farmer_ID"] != DBNull.Value ? dr["Farmer_ID"].ToString() : string.Empty,
                    Farmer_Name = dr["Farmer_Name"] != DBNull.Value ? dr["Farmer_Name"].ToString() : string.Empty,
                    Item_ID = dr["Item_ID"] != DBNull.Value ? Convert.ToInt32(dr["Item_ID"]) : 0,
                    Item_Name = dr["Item_Name"] != DBNull.Value ? dr["Item_Name"].ToString() : string.Empty,
                    Unit_ID = dr["Unit_ID"] != DBNull.Value ? Convert.ToInt32(dr["Unit_ID"]) : 0,
                    Unit_Name = dr["Unit_Name"] != DBNull.Value ? dr["Unit_Name"].ToString() : string.Empty,
                    Quantity = dr["Quantity"] != DBNull.Value ? Convert.ToDecimal(dr["Quantity"]) : 0m,
                    Estimated_Discount = dr["Estimated_Discount"] != DBNull.Value ? Convert.ToDecimal(dr["Estimated_Discount"]) : 0m,
                    Estimated_Price = dr["Estimated_Price"] != DBNull.Value ? Convert.ToDecimal(dr["Estimated_Price"]) : 0m,
                    Estimated_Total = dr["Estimated_Total"] != DBNull.Value ? Convert.ToDecimal(dr["Estimated_Total"]) : 0m,
                    Notes = dr["Notes"] != DBNull.Value ? dr["Notes"].ToString() : string.Empty
                });
            }

            return result;
        }

        public async Task<DataTable> GetShipmentHeaderAsync(int shipmentId)
        {
            string query = @"SELECT Shipment_ID, Shipment_Code, Receipt_Date, Driver_Name, Vehicle_Number, Driver_Phone, Notes, Total_Estimated 
                             FROM Shipment_Receipt_Headers 
                             WHERE Shipment_ID = @ShipmentID AND Is_Deleted = 0";
            SqlParameter[] parameters = new[] { new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId } };
            return await DatabaseHelper.ExecuteQueryAsync(query, parameters);
        }

        public async Task<DataTable> GetShipmentDetailsAsync(int shipmentId)
        {
            string query = @"SELECT D.Supp_ID, S.Supp_Name, D.Item_ID, I.Item_Name, D.Unit_ID, U.Unit_Name, D.Quantity, D.Estimated_Discount, D.Estimated_Price, D.Estimated_Total, D.Notes
                             FROM Shipment_Receipt_Details D
                             LEFT JOIN Suppliers S ON D.Supp_ID = S.Supp_ID
                             LEFT JOIN Items I ON D.Item_ID = I.Item_ID
                             LEFT JOIN Units U ON D.Unit_ID = U.Unit_ID
                             WHERE D.Shipment_ID = @ShipmentID";
            SqlParameter[] parameters = new[] { new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId } };
            return await DatabaseHelper.ExecuteQueryAsync(query, parameters);
        }

        public async Task<DataTable> GetItemUnitsDataTableAsync(int itemId)
        {
            string query = @"
                SELECT U.Unit_ID, U.Unit_Name 
                FROM Units U
                INNER JOIN Item_Units IU ON U.Unit_ID = IU.Unit_ID
                WHERE IU.Item_ID = @ItemID AND U.Is_Deleted = 0";
            SqlParameter[] parameters = new[] { new SqlParameter("@ItemID", SqlDbType.Int) { Value = itemId } };
            return await DatabaseHelper.ExecuteQueryAsync(query, parameters);
        }

        public DataTable GetItemUnitsDataTableSync(int itemId)
        {
            string query = @"
                SELECT U.Unit_ID, U.Unit_Name 
                FROM Units U
                INNER JOIN Item_Units IU ON U.Unit_ID = IU.Unit_ID
                WHERE IU.Item_ID = @ItemID AND U.Is_Deleted = 0";
            SqlParameter[] parameters = new[] { new SqlParameter("@ItemID", SqlDbType.Int) { Value = itemId } };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public string GetDriversSearchQuery()
        {
            return "SELECT Driver_ID AS [رقم السائق], Driver_Name AS [اسم السائق] FROM Drivers WHERE Is_Deleted = 0";
        }

        public string GetFarmersSearchQuery(string searchText = "")
        {
            string query = "SELECT Supp_ID AS [رقم المزارع], Supp_Name AS [اسم المزارع] FROM Suppliers WHERE Is_Farmer = 1 AND Is_Deleted = 0";
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query += $" AND Supp_Name LIKE N'%{searchText}%'";
            }
            return query;
        }

        public string GetItemsSearchQuery(string searchText = "")
        {
            string query = "SELECT Item_ID AS [رقم الصنف], Item_Name AS [اسم الصنف] FROM Items WHERE Is_Deleted = 0";
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query += $" AND Item_Name LIKE N'%{searchText}%'";
            }
            return query;
        }

        public string GetItemUnitsSearchQuery(int itemId, string searchText = "")
        {
            string safeSearch = (searchText ?? string.Empty).Replace("'", "''").Trim();
            string searchFilter = string.IsNullOrWhiteSpace(safeSearch)
                ? string.Empty
                : $" AND (CAST(U.Unit_ID AS NVARCHAR(50)) LIKE N'%{safeSearch}%' OR U.Unit_Name LIKE N'%{safeSearch}%')";

            return $@"
                SELECT 
                    U.Unit_ID AS [رقم الوحدة],
                    U.Unit_Name AS [اسم الوحدة],
                    ISNULL(IU.Conversion_Factor, 1) AS [معامل التحويل],
                    CASE WHEN ISNULL(IU.Is_Default_Purchase, 0) = 1 THEN N'نعم' ELSE N'' END AS [افتراضي شراء]
                FROM Units U
                INNER JOIN Items I 
                       ON I.Item_ID = {itemId}
                      AND I.Is_Deleted = 0
                LEFT JOIN Item_Units IU 
                       ON IU.Unit_ID = U.Unit_ID
                      AND IU.Item_ID = I.Item_ID
                WHERE U.Is_Deleted = 0
                  AND (IU.Unit_ID IS NOT NULL OR U.Unit_ID = I.Base_Unit_ID)
                  {searchFilter}
                ORDER BY ISNULL(IU.Is_Default_Purchase, 0) DESC,
                         ISNULL(IU.Conversion_Factor, 1) ASC,
                         U.Unit_Name ASC";
        }
        public async Task<DataTable> GetShipmentStatusesAsync()
        {
            string query = @"SELECT Status_Code, Status_Name_Ar
                             FROM Shipment_Statuses
                             WHERE Is_Active = 1
                             ORDER BY Sort_Order";

            return await DatabaseHelper.ExecuteQueryAsync(query, null);
        }

        public async Task<bool> DeleteShipmentReceiptAsync(int shipmentId, int currentUserId, SqlTransaction trans)
        {
            return true;
        }

        public DataTable GetUnitsDataTable()
        {
            string query = "SELECT Unit_ID, Unit_Name FROM Units WHERE Is_Deleted = 0";
            return DatabaseHelper.ExecuteQuery(query, null);
        }

        public async Task<DataTable> GetUnitsDataTableAsync()
        {
            string query = "SELECT Unit_ID, Unit_Name FROM Units WHERE Is_Deleted = 0";
            return await DatabaseHelper.GetTableAsync(query);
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
                    ISNULL(I.{SystemConstants.Columns.Item_Name}, N'') AS Item_Name,
                    D.{SystemConstants.Columns.Unit_ID},
                    ISNULL(U.{SystemConstants.Columns.Unit_Name}, N'') AS Unit_Name,
                    D.{SystemConstants.Columns.Quantity},
                    D.{SystemConstants.Columns.Estimated_Discount},
                    CASE WHEN (D.{SystemConstants.Columns.Quantity} - D.{SystemConstants.Columns.Estimated_Discount}) < 0 
                         THEN 0 
                         ELSE (D.{SystemConstants.Columns.Quantity} - D.{SystemConstants.Columns.Estimated_Discount}) 
                    END AS Net_Quantity,
                    D.{SystemConstants.Columns.Estimated_Price},
                    ISNULL(D.Estimated_Total, 
                        CASE WHEN (D.{SystemConstants.Columns.Quantity} - D.{SystemConstants.Columns.Estimated_Discount}) < 0 
                             THEN 0 
                             ELSE (D.{SystemConstants.Columns.Quantity} - D.{SystemConstants.Columns.Estimated_Discount}) 
                        END * D.{SystemConstants.Columns.Estimated_Price}) AS Estimated_Total,
                    ISNULL(D.{SystemConstants.Columns.Notes}, N'') AS Line_Notes
                FROM {SystemConstants.Tables.Shipment_Receipt_Headers} H
                INNER JOIN {SystemConstants.Tables.Shipment_Receipt_Details} D
                        ON D.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID}
                LEFT JOIN Suppliers S
                       ON S.Supp_ID = D.{SystemConstants.Columns.Farmer_ID}
                LEFT JOIN {SystemConstants.Tables.Items} I
                       ON I.{SystemConstants.Columns.Item_ID} = D.{SystemConstants.Columns.Item_ID}
                LEFT JOIN {SystemConstants.Tables.Units} U
                       ON U.{SystemConstants.Columns.Unit_ID} = D.{SystemConstants.Columns.Unit_ID}
                WHERE H.{SystemConstants.Columns.Shipment_ID} = @ShipmentID
                  AND H.{SystemConstants.Columns.Is_Deleted} = 0
                ORDER BY I.{SystemConstants.Columns.Item_Name}, S.Supp_Name, D.Detail_ID";

            SqlParameter[] parameters = new[] { new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId } };
            DataTable dt = await DatabaseHelper.ExecuteQueryAsync(query, parameters);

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

    }
}