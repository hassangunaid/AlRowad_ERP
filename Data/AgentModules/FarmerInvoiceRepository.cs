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
    public class FarmerInvoiceRepository
    {
        // ==========================================
        // 1. جلب السطور المقيمة المتاحة للإنزال
        // ==========================================
        public async Task<DataTable> GetAvailableEvaluatedLinesAsync(string farmerId)
        {
            string query = $@"
                SELECT 
                    D.Detail_ID AS [Source_Shipment_Detail_ID],
                    H.Shipment_Code AS [رقم الحمولة],
                    H.Driver_Name AS [اسم السائق],
                    H.Vehicle_Number AS [رقم المركبة],
                    I.Item_Name AS [الصنف],
                    D.Item_ID,
                    U.Unit_Name AS [الوحدة],
                    D.Unit_ID,
                    D.Quantity AS [الكمية],
                    D.Actual_Price AS [السعر الفعلي],
                    D.Discount_Numeric AS [الخصم],
                    D.Extra_Expense AS [مصاريف],
                    D.Net_Amount AS [الصافي]
                FROM {SystemConstants.Tables.Shipment_Receipt_Details} D
                INNER JOIN {SystemConstants.Tables.Shipment_Receipt_Headers} H ON D.Shipment_ID = H.Shipment_ID
                LEFT JOIN Items I ON D.Item_ID = I.Item_ID
                LEFT JOIN Units U ON D.Unit_ID = U.Unit_ID
                WHERE D.Farmer_ID = @FarmerID 
                  AND D.Is_Invoiced_To_Farmer = 0 
                  AND H.Status_Code IN ('EVALUATED', 'PARTIALLY_INVOICED')
                  AND H.Is_Deleted = 0";
            SqlParameter[] parameters = new[]
                {
        new SqlParameter("@FarmerID", SqlDbType.NVarChar) { Value = farmerId }
    };

            return await DatabaseHelper.ExecuteQueryAsync(query, parameters);
              }

        // ==========================================
        // 2. حفظ رأس الفاتورة
        // ==========================================
        public async Task<int> SaveInvoiceHeaderAsync(FarmerInvoiceHeaderDto header, bool isNew, SqlTransaction trans)
        {
            int currentInvoiceId = header.Invoice_ID;
            SqlCommand cmd = new SqlCommand { Connection = trans.Connection, Transaction = trans };

            if (isNew)
            {
                cmd.CommandText = @"
                    INSERT INTO Farmer_Invoices_Header 
                    (Invoice_Code, Invoice_Date, Farmer_ID, Total_Gross_Amount, Total_Discounts, 
                     Total_Extra_Expenses, Net_Payable_Amount, Notes, Created_By, Created_At) 
                    VALUES 
                    (@Code, @Date, @FarmerID, @Gross, @Disc, @Exp, @Net, @Notes, @UserId, GETDATE());
                    SELECT SCOPE_IDENTITY();";
            }
            else
            {
                cmd.CommandText = @"
                    UPDATE Farmer_Invoices_Header 
                    SET Invoice_Date = @Date, Total_Gross_Amount = @Gross, Total_Discounts = @Disc, 
                        Total_Extra_Expenses = @Exp, Net_Payable_Amount = @Net, Notes = @Notes, 
                        Updated_By = @UserId, Updated_At = GETDATE()
                    WHERE Invoice_ID = @InvoiceID";
                cmd.Parameters.AddWithValue("@InvoiceID", header.Invoice_ID);
            }

            cmd.Parameters.AddWithValue("@Code", header.Invoice_Code);
            cmd.Parameters.AddWithValue("@Date", header.Invoice_Date);
            cmd.Parameters.AddWithValue("@FarmerID", header.Farmer_ID);
            cmd.Parameters.AddWithValue("@Gross", header.Total_Gross_Amount);
            cmd.Parameters.AddWithValue("@Disc", header.Total_Discounts);
            cmd.Parameters.AddWithValue("@Exp", header.Total_Extra_Expenses);
            cmd.Parameters.AddWithValue("@Net", header.Net_Payable_Amount);
            cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(header.Notes) ? (object)DBNull.Value : header.Notes);
            cmd.Parameters.AddWithValue("@UserId", isNew ? header.Created_By : header.Updated_By);

            if (isNew)
            {
                currentInvoiceId = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
            else
            {
                await cmd.ExecuteNonQueryAsync();
                await ReleaseInvoicedShipmentLinesAsync(currentInvoiceId, trans);

                cmd.CommandText = "DELETE FROM Farmer_Invoices_Details WHERE Invoice_ID = @InvoiceID";
                await cmd.ExecuteNonQueryAsync();
            }

            return currentInvoiceId;
        }

        // ==========================================
        // جلب الرقم التسلسلي العادي القادم (1, 2, 3...)
        // ==========================================
        public async Task<string> GetNextInvoiceNumberAsync()
        {
            string query = @"
                SELECT ISNULL(MAX(
                    CASE 
                        WHEN TRY_CAST(Invoice_Code AS BIGINT) IS NOT NULL 
                        THEN TRY_CAST(Invoice_Code AS BIGINT) 
                        ELSE 0 
                    END
                ), 0) + 1
                FROM Farmer_Invoices_Header";

            object result = await DatabaseHelper.ExecuteScalarAsync(query, null);
            long nextNum = (result != null && result != DBNull.Value) ? Convert.ToInt64(result) : 1L;
            return nextNum.ToString();
        }



        // ==========================================
        // 3. حفظ تفاصيل الفاتورة وإقفال سطور الحمولة
        // ==========================================
        public async Task<bool> SaveInvoiceDetailsAsync(int invoiceId, string farmerId, List<FarmerInvoiceDetailDto> details, SqlTransaction trans)
        {
            if (details == null || details.Count == 0) return true;

            SqlCommand insertCmd = new SqlCommand { Connection = trans.Connection, Transaction = trans };
            insertCmd.CommandText = @"
                INSERT INTO Farmer_Invoices_Details 
                (Invoice_ID, Source_Shipment_Detail_ID, Item_ID, Unit_ID, Quantity, Actual_Price, 
                 Discount_Numeric, Extra_Expense, Net_Amount, Driver_Name, Vehicle_Number)
                VALUES 
                (@InvoiceID, @SourceDetailID, @ItemID, @UnitID, @Qty, @Price, @Disc, @Exp, @Net, @Driver, @Vehicle)";

            insertCmd.Parameters.AddWithValue("@InvoiceID", invoiceId);
            insertCmd.Parameters.Add("@SourceDetailID", SqlDbType.Int);
            insertCmd.Parameters.Add("@ItemID", SqlDbType.Int);
            insertCmd.Parameters.Add("@UnitID", SqlDbType.Int);
            insertCmd.Parameters.Add("@Qty", SqlDbType.Decimal);
            insertCmd.Parameters.Add("@Price", SqlDbType.Decimal);
            insertCmd.Parameters.Add("@Disc", SqlDbType.Decimal);
            insertCmd.Parameters.Add("@Exp", SqlDbType.Decimal);
            insertCmd.Parameters.Add("@Net", SqlDbType.Decimal);
            insertCmd.Parameters.Add("@Driver", SqlDbType.NVarChar);
            insertCmd.Parameters.Add("@Vehicle", SqlDbType.NVarChar);

            SqlCommand lockCmd = new SqlCommand { Connection = trans.Connection, Transaction = trans };
            lockCmd.CommandText = $@"
                UPDATE {SystemConstants.Tables.Shipment_Receipt_Details} 
                SET Is_Invoiced_To_Farmer = 1, Farmer_Invoice_ID = @InvID 
                WHERE Detail_ID = @SourceID 
                  AND Is_Invoiced_To_Farmer = 0 
                  AND Farmer_ID = @FarmerID";
            lockCmd.Parameters.AddWithValue("@InvID", invoiceId);
            lockCmd.Parameters.AddWithValue("@FarmerID", string.IsNullOrWhiteSpace(farmerId) ? (object)DBNull.Value : farmerId.Trim());
            lockCmd.Parameters.Add("@SourceID", SqlDbType.Int);

            HashSet<int> affectedShipmentHeaders = new HashSet<int>();

            foreach (var detail in details)
            {
                lockCmd.Parameters["@SourceID"].Value = detail.Source_Shipment_Detail_ID;
                int lockedRows = await lockCmd.ExecuteNonQueryAsync();
                if (lockedRows == 0)
                {
                    throw new InvalidOperationException($"سطر الحمولة رقم ({detail.Source_Shipment_Detail_ID}) غير متاح أو تم إنزاله في فاتورة أخرى.");
                }

                insertCmd.Parameters["@SourceDetailID"].Value = detail.Source_Shipment_Detail_ID;
                insertCmd.Parameters["@ItemID"].Value = detail.Item_ID;
                insertCmd.Parameters["@UnitID"].Value = detail.Unit_ID;
                insertCmd.Parameters["@Qty"].Value = detail.Quantity;
                insertCmd.Parameters["@Price"].Value = detail.Actual_Price;
                insertCmd.Parameters["@Disc"].Value = detail.Discount_Numeric;
                insertCmd.Parameters["@Exp"].Value = detail.Extra_Expense;
                insertCmd.Parameters["@Net"].Value = detail.Net_Amount;
                insertCmd.Parameters["@Driver"].Value = string.IsNullOrWhiteSpace(detail.Driver_Name) ? (object)DBNull.Value : detail.Driver_Name;
                insertCmd.Parameters["@Vehicle"].Value = string.IsNullOrWhiteSpace(detail.Vehicle_Number) ? (object)DBNull.Value : detail.Vehicle_Number;
                await insertCmd.ExecuteNonQueryAsync();

                int shipmentId = await GetShipmentHeaderIdByDetailIdAsync(detail.Source_Shipment_Detail_ID, trans);
                if (shipmentId > 0) affectedShipmentHeaders.Add(shipmentId);
            }

            foreach (int shipmentId in affectedShipmentHeaders)
            {
                await UpdateShipmentStatusAfterInvoicingAsync(shipmentId, trans);
            }

            return true;
        }

        // ==========================================
        // دوال مساعدة لفك وإعادة احتساب الحالات
        // ==========================================
        private async Task ReleaseInvoicedShipmentLinesAsync(int invoiceId, SqlTransaction trans)
        {
            string getHeadersQuery = $@"
                SELECT DISTINCT S.Shipment_ID
                FROM {SystemConstants.Tables.Shipment_Receipt_Details} S
                INNER JOIN Farmer_Invoices_Details F ON S.Detail_ID = F.Source_Shipment_Detail_ID
                WHERE F.Invoice_ID = @InvoiceID";

            SqlCommand getCmd = new SqlCommand(getHeadersQuery, trans.Connection, trans);
            getCmd.Parameters.AddWithValue("@InvoiceID", invoiceId);

            List<int> affectedHeaders = new List<int>();
            using (var reader = await getCmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    affectedHeaders.Add(reader.GetInt32(0));
                }
            }

            string releaseQuery = $@"
                UPDATE {SystemConstants.Tables.Shipment_Receipt_Details}
                SET Is_Invoiced_To_Farmer = 0, Farmer_Invoice_ID = NULL
                WHERE Farmer_Invoice_ID = @InvoiceID";
            SqlCommand releaseCmd = new SqlCommand(releaseQuery, trans.Connection, trans);
            releaseCmd.Parameters.AddWithValue("@InvoiceID", invoiceId);
            await releaseCmd.ExecuteNonQueryAsync();

            foreach (int shipmentId in affectedHeaders)
            {
                await UpdateShipmentStatusAfterInvoicingAsync(shipmentId, trans);
            }
        }

        private async Task<int> GetShipmentHeaderIdByDetailIdAsync(int detailId, SqlTransaction trans)
        {
            SqlCommand cmd = new SqlCommand($"SELECT Shipment_ID FROM {SystemConstants.Tables.Shipment_Receipt_Details} WHERE Detail_ID = @DetailID", trans.Connection, trans);
            cmd.Parameters.AddWithValue("@DetailID", detailId);
            object result = await cmd.ExecuteScalarAsync();
            return result != null ? Convert.ToInt32(result) : 0;
        }

        private async Task UpdateShipmentStatusAfterInvoicingAsync(int shipmentId, SqlTransaction trans)
        {
            string totalLinesSql = $@"
                SELECT
                    COUNT(*) AS TotalLines,
                    SUM(CASE WHEN Is_Invoiced_To_Farmer = 1 THEN 1 ELSE 0 END) AS InvoicedLines
                FROM {SystemConstants.Tables.Shipment_Receipt_Details}
                WHERE Shipment_ID = @ShipmentID";

            int totalLines = 0;
            int invoicedLines = 0;

            using (var cmd = new SqlCommand(totalLinesSql, trans.Connection, trans))
            {
                cmd.Parameters.AddWithValue("@ShipmentID", shipmentId);
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        totalLines = reader["TotalLines"] != DBNull.Value ? Convert.ToInt32(reader["TotalLines"]) : 0;
                        invoicedLines = reader["InvoicedLines"] != DBNull.Value ? Convert.ToInt32(reader["InvoicedLines"]) : 0;
                    }
                }
            }

            string newStatus;
            if (totalLines > 0 && invoicedLines == totalLines)
                newStatus = "INVOICED";
            else if (invoicedLines > 0)
                newStatus = "PARTIALLY_INVOICED";
            else
                newStatus = "EVALUATED";

            string updateQuery = $@"
                UPDATE {SystemConstants.Tables.Shipment_Receipt_Headers}
                SET Status_Code = @Status
                WHERE Shipment_ID = @ShipmentID";

            using (var updateCmd = new SqlCommand(updateQuery, trans.Connection, trans))
            {
                updateCmd.Parameters.AddWithValue("@Status", newStatus);
                updateCmd.Parameters.AddWithValue("@ShipmentID", shipmentId);
                await updateCmd.ExecuteNonQueryAsync();
            }
        }

        // ==========================================
        // 4. إنشاء/تحديث القيد المحاسبي وربطه برأس الفاتورة
        // ==========================================
        public async Task<int> LinkJournalEntryToInvoiceAsync(
            int invoiceId,
            string invoiceCode,
            DateTime invoiceDate,
            string farmerId,
            decimal netPayableAmount,
            int userId,
            SqlTransaction trans)
        {
            string checkSql = @"
                SELECT H.Ledger_Journal_ID, ISNULL(J.Is_Posted, 0) AS Is_Posted
                FROM Farmer_Invoices_Header H
                LEFT JOIN Journal_Header J ON H.Ledger_Journal_ID = J.Journal_ID
                WHERE H.Invoice_ID = @InvoiceID";

            int? existingJournalId = null;
            bool isPosted = false;

            using (var checkCmd = new SqlCommand(checkSql, trans.Connection, trans))
            {
                checkCmd.Parameters.AddWithValue("@InvoiceID", invoiceId);
                using (var reader = await checkCmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        if (reader["Ledger_Journal_ID"] != DBNull.Value)
                            existingJournalId = Convert.ToInt32(reader["Ledger_Journal_ID"]);
                        if (reader["Is_Posted"] != DBNull.Value)
                            isPosted = Convert.ToBoolean(reader["Is_Posted"]);
                    }
                }
            }

            if (isPosted)
            {
                throw new InvalidOperationException("الفاتورة مرتبطة بقيد محاسبي مُرحّل؛ يجب فك الترحيل أولاً قبل تعديلها.");
            }

            int journalId = existingJournalId ?? 0;

            if (journalId <= 0)
            {
                string insertHeaderSql = @"
        INSERT INTO dbo.Journal_Entries
        (Entry_Date, Description, Reference_No, Entry_Type, Is_Posted, Display_Doc_No)
        VALUES
        (@Date, @Notes, @RefNo, @EntryType, 0, @DocNo);
        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (var jCmd = new SqlCommand(insertHeaderSql, trans.Connection, trans))
                {
                    jCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = invoiceDate;
                    jCmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = $"قيد فاتورة شراء مزارع رقم: {invoiceCode} - مزارع: {farmerId}";
                    jCmd.Parameters.Add("@RefNo", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(invoiceCode) ? invoiceId.ToString() : invoiceCode;
                    jCmd.Parameters.Add("@EntryType", SqlDbType.Int).Value = 1;
                    jCmd.Parameters.Add("@DocNo", SqlDbType.NVarChar, 100).Value = invoiceCode ?? string.Empty;
                    journalId = Convert.ToInt32(await jCmd.ExecuteScalarAsync());
                }
            }
            else
            {
                string updateHeaderSql = @"
        UPDATE dbo.Journal_Entries
        SET Entry_Date = @Date,
            Description = @Notes,
            Reference_No = @RefNo,
            Display_Doc_No = @DocNo
        WHERE Journal_ID = @JournalID";

                using (var jCmd = new SqlCommand(updateHeaderSql, trans.Connection, trans))
                {
                    jCmd.Parameters.Add("@JournalID", SqlDbType.Int).Value = journalId;
                    jCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = invoiceDate;
                    jCmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = $"قيد فاتورة شراء مزارع رقم: {invoiceCode} - مزارع: {farmerId}";
                    jCmd.Parameters.Add("@RefNo", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(invoiceCode) ? invoiceId.ToString() : invoiceCode;
                    jCmd.Parameters.Add("@DocNo", SqlDbType.NVarChar, 100).Value = invoiceCode ?? string.Empty;
                    await jCmd.ExecuteNonQueryAsync();
                }

                using (var delLinesCmd = new SqlCommand("DELETE FROM dbo.Journal_Details WHERE Journal_ID = @JournalID", trans.Connection, trans))
                {
                    delLinesCmd.Parameters.Add("@JournalID", SqlDbType.Int).Value = journalId;
                    await delLinesCmd.ExecuteNonQueryAsync();
                }
            }

            string farmerAccId = string.Empty;
            using (var accCmd = new SqlCommand("SELECT Acc_ID FROM Suppliers WHERE Supp_ID = @FarmerID", trans.Connection, trans))
            {
                accCmd.Parameters.AddWithValue("@FarmerID", farmerId);
                object accObj = await accCmd.ExecuteScalarAsync();
                farmerAccId = accObj != null && accObj != DBNull.Value ? accObj.ToString() : string.Empty;
            }

            if (string.IsNullOrWhiteSpace(farmerAccId))
            {
                throw new InvalidOperationException("لم يتم العثور على حساب مالي مرتبط بالمزارع في دليل الموردين.");
            }

            string purchasesAccId = "PURCHASES_FARMERS";
            string insertDetailSql = @"
                INSERT INTO Journal_Details
                (Journal_ID, Acc_ID, Debit, Credit, Description, Cur_ID, Exchange_Rate)
                VALUES
                (@JournalID, @AccID, @Debit, @Credit, @Desc, 1, 1)";

            using (var dCmd = new SqlCommand(insertDetailSql, trans.Connection, trans))
            {
                dCmd.Parameters.AddWithValue("@JournalID", journalId);
                dCmd.Parameters.Add("@AccID", SqlDbType.NVarChar);
                dCmd.Parameters.Add("@Debit", SqlDbType.Decimal);
                dCmd.Parameters.Add("@Credit", SqlDbType.Decimal);
                dCmd.Parameters.Add("@Desc", SqlDbType.NVarChar);

                dCmd.Parameters["@AccID"].Value = purchasesAccId;
                dCmd.Parameters["@Debit"].Value = netPayableAmount;
                dCmd.Parameters["@Credit"].Value = 0m;
                dCmd.Parameters["@Desc"].Value = $"فاتورة مزارع رقم {invoiceCode}";
                await dCmd.ExecuteNonQueryAsync();

                dCmd.Parameters["@AccID"].Value = farmerAccId;
                dCmd.Parameters["@Debit"].Value = 0m;
                dCmd.Parameters["@Credit"].Value = netPayableAmount;
                dCmd.Parameters["@Desc"].Value = $"مستحق للمزارع عن فاتورة رقم {invoiceCode}";
                await dCmd.ExecuteNonQueryAsync();
            }

            using (var linkCmd = new SqlCommand("UPDATE Farmer_Invoices_Header SET Ledger_Journal_ID = @JournalID WHERE Invoice_ID = @InvoiceID", trans.Connection, trans))
            {
                linkCmd.Parameters.AddWithValue("@JournalID", journalId);
                linkCmd.Parameters.AddWithValue("@InvoiceID", invoiceId);
                await linkCmd.ExecuteNonQueryAsync();
            }

            return journalId;
        }

        // ==========================================
        // 5. الحذف العكسي الكامل للفاتورة وفك قفل سطور الحمولة
        // ==========================================
        public async Task<bool> DeleteInvoiceReverseAsync(int invoiceId, int userId, SqlTransaction trans)
        {
            int? linkedJournalId = null;
            bool isPosted = false;
            string invoiceCode = string.Empty;

            string headerCheckSql = @"
                SELECT H.Invoice_Code, H.Ledger_Journal_ID, ISNULL(J.Is_Posted, 0) AS Is_Posted
                FROM Farmer_Invoices_Header H
                LEFT JOIN Journal_Header J ON H.Ledger_Journal_ID = J.Journal_ID
                WHERE H.Invoice_ID = @InvoiceID AND H.Is_Deleted = 0";

            using (var cmd = new SqlCommand(headerCheckSql, trans.Connection, trans))
            {
                cmd.Parameters.AddWithValue("@InvoiceID", invoiceId);
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (!await reader.ReadAsync()) return false;
                    invoiceCode = reader["Invoice_Code"]?.ToString() ?? string.Empty;
                    if (reader["Ledger_Journal_ID"] != DBNull.Value)
                        linkedJournalId = Convert.ToInt32(reader["Ledger_Journal_ID"]);
                    if (reader["Is_Posted"] != DBNull.Value)
                        isPosted = Convert.ToBoolean(reader["Is_Posted"]);
                }
            }

            if (isPosted)
            {
                throw new InvalidOperationException("لا يمكن حذف فاتورة مرتبطة بقيد محاسبي مُرحّل؛ قم بفك الترحيل أولاً.");
            }

            await ReleaseInvoicedShipmentLinesAsync(invoiceId, trans);

            using (var delDetCmd = new SqlCommand("DELETE FROM Farmer_Invoices_Details WHERE Invoice_ID = @InvoiceID", trans.Connection, trans))
            {
                delDetCmd.Parameters.AddWithValue("@InvoiceID", invoiceId);
                await delDetCmd.ExecuteNonQueryAsync();
            }

            using (var delHdrCmd = new SqlCommand(@"
                UPDATE Farmer_Invoices_Header
                SET Is_Deleted = 1,
                    Ledger_Journal_ID = NULL,
                    Updated_By = @UserId,
                    Updated_At = GETDATE()
                WHERE Invoice_ID = @InvoiceID", trans.Connection, trans))
            {
                delHdrCmd.Parameters.AddWithValue("@InvoiceID", invoiceId);
                delHdrCmd.Parameters.AddWithValue("@UserId", userId);
                await delHdrCmd.ExecuteNonQueryAsync();
            }

            if (linkedJournalId.HasValue && linkedJournalId.Value > 0)
            {
                using (var delJDet = new SqlCommand("DELETE FROM Journal_Details WHERE Journal_ID = @Jid", trans.Connection, trans))
                {
                    delJDet.Parameters.AddWithValue("@Jid", linkedJournalId.Value);
                    await delJDet.ExecuteNonQueryAsync();
                }

                using (var delJHdr = new SqlCommand("DELETE FROM Journal_Header WHERE Journal_ID = @Jid AND ISNULL(Is_Posted, 0) = 0", trans.Connection, trans))
                {
                    delJHdr.Parameters.AddWithValue("@Jid", linkedJournalId.Value);
                    await delJHdr.ExecuteNonQueryAsync();
                }
            }

            await WriteAuditLogAsync(
                tableName: "Farmer_Invoices_Header",
                recordId: invoiceId.ToString(),
                actionType: "REVERSE_DELETE",
                userId: userId,
                oldValues: $"Invoice_Code={invoiceCode}; Journal_ID={linkedJournalId}",
                newValues: "Is_Deleted=1; ShipmentLinesUnlocked=True",
                notes: "عكس فاتورة شراء مزارع وإعادة فتح سطور الحمولة المرتبطة",
                trans: trans);

            return true;
        }

        // ==========================================
        // 6. التسجيل في سجل التدقيق System_Audit_Log
        // ==========================================
        public async Task WriteAuditLogAsync(
            string tableName,
            string recordId,
            string actionType,
            int userId,
            string oldValues,
            string newValues,
            string notes,
            SqlTransaction trans)
        {
            string sql = @"
                INSERT INTO System_Audit_Log
                (Table_Name, Record_ID, Action_Type, User_ID, Action_Timestamp, Old_Values, New_Values, Notes)
                VALUES
                (@TableName, @RecordID, @ActionType, @UserId, GETDATE(), @OldValues, @NewValues, @Notes)";

            using (var cmd = new SqlCommand(sql, trans.Connection, trans))
            {
                cmd.Parameters.AddWithValue("@TableName", tableName);
                cmd.Parameters.AddWithValue("@RecordID", recordId);
                cmd.Parameters.AddWithValue("@ActionType", actionType);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@OldValues", string.IsNullOrWhiteSpace(oldValues) ? (object)DBNull.Value : oldValues);
                cmd.Parameters.AddWithValue("@NewValues", string.IsNullOrWhiteSpace(newValues) ? (object)DBNull.Value : newValues);
                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes);
                await cmd.ExecuteNonQueryAsync();
            }
        }
        // ==========================================
        // 7. جلب بيانات الفاتورة المحفوظة (رأس وتفاصيل)
        // ==========================================
        public async Task<DataTable> GetInvoiceHeaderByIdAsync(int invoiceId)
        {
            string query = @"
                SELECT H.*, S.Supp_Name AS Farmer_Name, ISNULL(J.Is_Posted, 0) AS Is_Posted,
                       U1.Full_Name AS Created_By_Name, U2.Full_Name AS Updated_By_Name
                FROM Farmer_Invoices_Header H
                LEFT JOIN Suppliers S ON H.Farmer_ID = S.Supp_ID
                LEFT JOIN Journal_Header J ON H.Ledger_Journal_ID = J.Journal_ID
                LEFT JOIN Users U1 ON H.Created_By = U1.User_ID
                LEFT JOIN Users U2 ON H.Updated_By = U2.User_ID
                WHERE H.Invoice_ID = @InvoiceID AND H.Is_Deleted = 0";

            SqlParameter[] parameters = { new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId } };
            return await DatabaseHelper.ExecuteQueryAsync(query, parameters);
        }

        public async Task<DataTable> GetInvoiceDetailsByIdAsync(int invoiceId)
        {
            string query = @"
                SELECT D.*, I.Item_Name, U.Unit_Name
                FROM Farmer_Invoices_Details D
                LEFT JOIN Items I ON D.Item_ID = I.Item_ID
                LEFT JOIN Units U ON D.Unit_ID = U.Unit_ID
                WHERE D.Invoice_ID = @InvoiceID";

            SqlParameter[] parameters = { new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId } };
            return await DatabaseHelper.ExecuteQueryAsync(query, parameters);
        }
    }
}