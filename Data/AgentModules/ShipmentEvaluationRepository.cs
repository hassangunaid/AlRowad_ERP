using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public class ShipmentEvaluationRepository
    {
        // 1. جلب حالات الحمولة (نفس دالة الاستلام لكن نستخدمها للتقييم)
        public async Task<DataTable> GetShipmentStatusesAsync()
        {
            string query = @"SELECT Status_Code, Status_Name_Ar
                             FROM Shipment_Statuses
                             WHERE Is_Active = 1
                             ORDER BY Sort_Order";

            return await DatabaseHelper.ExecuteQueryAsync(query, null);
        }
        // 2. استعلام البحث عن حمولات جاهزة للتقييم (التقديرية، والمقيمة، وتحت التقييم)
        public string GetShipmentsForEvaluationSearchQuery()
        {
            return $@"
                SELECT 
                    H.{SystemConstants.Columns.Shipment_ID} AS [المعرف],
                    H.{SystemConstants.Columns.Shipment_Code} AS [رقم الحمولة],
                    H.{SystemConstants.Columns.Receipt_Date} AS [التاريخ],
                    H.{SystemConstants.Columns.Driver_Name} AS [اسم السائق],
                    CASE 
                        WHEN (
                            SELECT COUNT(*) 
                            FROM {SystemConstants.Tables.Shipment_Receipt_Details} D 
                            WHERE D.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID}
                        ) > 0
                        AND (
                            SELECT COUNT(*) 
                            FROM {SystemConstants.Tables.Shipment_Receipt_Details} D 
                            WHERE D.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID} 
                              AND ISNULL(D.Is_Invoiced_To_Farmer, 0) = 1
                        ) = (
                            SELECT COUNT(*) 
                            FROM {SystemConstants.Tables.Shipment_Receipt_Details} D 
                            WHERE D.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID}
                        )
                        THEN N'تم الإنزال كلياً (INVOICED)'
                        WHEN EXISTS (
                            SELECT 1 
                            FROM {SystemConstants.Tables.Shipment_Receipt_Details} D 
                            WHERE D.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID} 
                              AND ISNULL(D.Is_Invoiced_To_Farmer, 0) = 1
                        ) OR H.Status_Code = N'PARTIALLY_INVOICED'
                        THEN N'إنزال جزئي (PARTIALLY_INVOICED)'
                        WHEN H.Status_Code = N'EVALUATED'
                        THEN N'مقيّم فعلياً (EVALUATED)'
                        WHEN H.Status_Code = N'UNDER_EVALUATION'
                        THEN N'تحت التقييم (UNDER_EVALUATION)'
                        ELSE N'تقديري (ESTIMATED)'
                    END AS [حالة التقييم والإنزال],
                    ISNULL(H.{SystemConstants.Columns.Total_Actual_Value}, 0) AS [الإجمالي الفعلي]
                FROM {SystemConstants.Tables.Shipment_Receipt_Headers} H
                WHERE ISNULL(H.Is_Deleted, 0) = 0
                ORDER BY H.{SystemConstants.Columns.Shipment_ID} DESC";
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
                    D.Actual_Price, D.Discount_Numeric, D.Extra_Expense, D.Net_Amount,
                    D.Notes AS Line_Notes
                FROM {SystemConstants.Tables.Shipment_Receipt_Headers} H
                INNER JOIN {SystemConstants.Tables.Shipment_Receipt_Details} D ON H.Shipment_ID = D.Shipment_ID
                LEFT JOIN Suppliers S ON D.Farmer_ID = S.Supp_ID
                LEFT JOIN Items I ON D.Item_ID = I.Item_ID
                LEFT JOIN Units U ON D.Unit_ID = U.Unit_ID
                WHERE H.Shipment_ID = @ShipmentID AND H.Is_Deleted = 0";

            SqlParameter[] parameters = new[] { new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId } };
            DataTable dt = await DatabaseHelper.ExecuteQueryAsync(query, parameters);

            var reportData = new List<ShipmentEvaluationReportDto>();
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


        // 3. جلب رأس الحمولة (نستخدم نفس HeaderDto الخاص بالاستلام لأنه يحمل الإجمالي الفعلي أيضاً)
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
                                {SystemConstants.Columns.Total_Actual_Value},
                                Status_Code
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
                Total_Actual_Value = row["Total_Actual_Value"] != DBNull.Value ? Convert.ToDecimal(row["Total_Actual_Value"]) : 0m,
                Status_Code = row["Status_Code"] != DBNull.Value ? row["Status_Code"].ToString() : "ESTIMATED"
            };
        }

        // 4. جلب تفاصيل الحمولة (مخصصة للتقييم الفعلي)
        public async Task<List<ShipmentEvaluationDetailDto>> GetShipmentEvaluationDetailsDtoAsync(int shipmentId)
        {
            string query = $@"
                SELECT 
                    D.Shipment_ID, 
                    D.Farmer_ID, 
                    S.Supp_Name AS Farmer_Name,
                    D.Item_ID, 
                    I.Item_Name,
                    D.Unit_ID, 
                    U.Unit_Name,
                    D.Quantity, 
                    D.Estimated_Price,
                    D.Actual_Price, 
                    D.Discount_Numeric, 
                    D.Extra_Expense, 
                    D.Net_Amount, 
                    D.Notes
                FROM {SystemConstants.Tables.Shipment_Receipt_Details} D
                LEFT JOIN Suppliers S ON D.Farmer_ID = S.Supp_ID
                LEFT JOIN Items I ON D.Item_ID = I.Item_ID
                LEFT JOIN Units U ON D.Unit_ID = U.Unit_ID
                WHERE D.Shipment_ID = @ShipmentID";

            SqlParameter[] parameters = new[] { new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId } };
            DataTable dt = await DatabaseHelper.ExecuteQueryAsync(query, parameters);

            var details = new List<ShipmentEvaluationDetailDto>();
            foreach (DataRow row in dt.Rows)
            {
                details.Add(new ShipmentEvaluationDetailDto
                {
                    // 1. تأمين الحقول العددية (Primary Keys & FKs)
                    Shipment_ID = row["Shipment_ID"] != DBNull.Value ? Convert.ToInt32(row["Shipment_ID"]) : 0,
                    Item_ID = row["Item_ID"] != DBNull.Value ? Convert.ToInt32(row["Item_ID"]) : 0,
                    Unit_ID = row["Unit_ID"] != DBNull.Value ? Convert.ToInt32(row["Unit_ID"]) : 0,

                    // 2. تأمين الحقول النصية (Strings) بالطريقة الصحيحة لـ DataRow
                    Farmer_ID = row["Farmer_ID"] != DBNull.Value ? row["Farmer_ID"].ToString() : string.Empty,
                    Farmer_Name = row["Farmer_Name"] != DBNull.Value ? row["Farmer_Name"].ToString() : string.Empty,
                    Item_Name = row["Item_Name"] != DBNull.Value ? row["Item_Name"].ToString() : string.Empty,
                    Unit_Name = row["Unit_Name"] != DBNull.Value ? row["Unit_Name"].ToString() : string.Empty,
                    Notes = row["Notes"] != DBNull.Value ? row["Notes"].ToString() : string.Empty,

                    // 3. تأمين الحقول المالية والكميات (Decimals)
                    Quantity = row["Quantity"] != DBNull.Value ? Convert.ToDecimal(row["Quantity"]) : 0m,
                    Estimated_Price = row["Estimated_Price"] != DBNull.Value ? Convert.ToDecimal(row["Estimated_Price"]) : 0m,
                    Actual_Price = row["Actual_Price"] != DBNull.Value ? Convert.ToDecimal(row["Actual_Price"]) : 0m,
                    Discount_Numeric = row["Discount_Numeric"] != DBNull.Value ? Convert.ToDecimal(row["Discount_Numeric"]) : 0m,
                    Extra_Expense = row["Extra_Expense"] != DBNull.Value ? Convert.ToDecimal(row["Extra_Expense"]) : 0m,
                    Net_Amount = row["Net_Amount"] != DBNull.Value ? Convert.ToDecimal(row["Net_Amount"]) : 0m
                });
            }
            return details;
        }
        // 5. حفظ/تحديث الرأس (التقييم الفعلي يحدّث الإجمالي والحالة فقط)
        public async Task<int> SaveEvaluationHeaderAsync(ShipmentReceiptHeaderDto header, SqlTransaction trans)
        {
            string query = $@"
                UPDATE {SystemConstants.Tables.Shipment_Receipt_Headers}
                SET 
                    {SystemConstants.Columns.Total_Actual_Value} = @TotalActual,
                    Status_Code = @StatusCode,
                    Updated_By = @UpdatedBy,
                    Updated_At = GETDATE()
                WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = header.Shipment_ID },
                new SqlParameter("@TotalActual", SqlDbType.Decimal) { Value = header.Total_Actual_Value },
                new SqlParameter("@StatusCode", SqlDbType.NVarChar) { Value = header.Status_Code },
                new SqlParameter("@UpdatedBy", SqlDbType.Int) { Value = header.Updated_By }
            };

            await DatabaseHelper.ExecuteNonQueryAsync(query, parameters, trans);
            return header.Shipment_ID;
        }

        // 6. حفظ/تحديث التفاصيل (يحدّث حقول التقييم الفعلي فقط)
        // حفظ/تحديث التفاصيل (يحدّث حقول التقييم الفعلي فقط)
        // أصبحت الدالة ترجع (string) يمثل الحالة التي يجب أن يكون عليها الرأس
        // 6. حفظ/تحديث التفاصيل وإرجاع حالة المستند الناتجة
        public async Task<string> SaveEvaluationDetailsAsync(int headerId, List<ShipmentEvaluationDetailDto> details, SqlTransaction trans)
        {
            string query = $@"
                UPDATE {SystemConstants.Tables.Shipment_Receipt_Details}
                SET 
                    Actual_Price = @ActualPrice,
                    Actual_Total = Quantity * @ActualPrice, 
                    Discount_Numeric = @DiscountNumeric,
                    Extra_Expense = @ExtraExpense,
                    Net_Amount = @NetAmount,
                    Notes = @Notes
                WHERE Shipment_ID = @ShipmentID 
                  AND Farmer_ID = @FarmerID 
                  AND Item_ID = @ItemID";

            bool isFullyEvaluated = true; // الافتراضي أن التقييم مكتمل

            foreach (var detail in details)
            {
                // إذا كان الصافي والسعر الفعلي كلاهما صفر (أو أقل)، فالتقييم غير مكتمل
                if (detail.Net_Amount <= 0 && detail.Actual_Price <= 0)
                {
                    isFullyEvaluated = false;
                }

                SqlParameter[] parameters = new[]
                {
                    new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = headerId },
                    new SqlParameter("@FarmerID", SqlDbType.NVarChar) { Value = detail.Farmer_ID },
                    new SqlParameter("@ItemID", SqlDbType.Int) { Value = detail.Item_ID },
                    new SqlParameter("@ActualPrice", SqlDbType.Decimal) { Value = detail.Actual_Price },
                    new SqlParameter("@DiscountNumeric", SqlDbType.Decimal) { Value = detail.Discount_Numeric },
                    new SqlParameter("@ExtraExpense", SqlDbType.Decimal) { Value = detail.Extra_Expense },
                    new SqlParameter("@NetAmount", SqlDbType.Decimal) { Value = detail.Net_Amount },
                    new SqlParameter("@Notes", SqlDbType.NVarChar) { Value = detail.Notes }
                };

                await DatabaseHelper.ExecuteNonQueryAsync(query, parameters, trans);
            }

            // إرجاع الحالة الناتجة بناءً على فحص الأسطر
            return isFullyEvaluated ? "EVALUATED" : "UNDER_EVALUATION";
        }

    }
}