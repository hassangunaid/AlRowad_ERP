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
                    ISNULL(D.Agency_Discount_Amount, 0) AS [الوكالة],
                    ISNULL(D.Zakat_Amount, 0) AS [الزكاة],
                    D.Net_Amount AS [الصافي],
                    ISNULL(D.Notes, N'') AS [ملاحظات السطر]
                FROM {SystemConstants.Tables.Shipment_Receipt_Details} D
                INNER JOIN {SystemConstants.Tables.Shipment_Receipt_Headers} H ON D.Shipment_ID = H.Shipment_ID
                LEFT JOIN dbo.Items I ON D.Item_ID = I.Item_ID
                LEFT JOIN dbo.Units U ON D.Unit_ID = U.Unit_ID
                WHERE D.Farmer_ID = @FarmerID 
                  AND ISNULL(D.Is_Invoiced_To_Farmer, 0) = 0
                  AND (ISNULL(D.Actual_Price, 0) > 0 OR ISNULL(D.Net_Amount, 0) > 0)
                  AND H.Status_Code IN ('EVALUATED', 'PARTIALLY_INVOICED')
                  AND ISNULL(H.Is_Deleted, 0) = 0
                ORDER BY D.Detail_ID ASC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@FarmerID", SqlDbType.NVarChar, 100) { Value = farmerId }
            };

            return await DatabaseHelper.ExecuteQueryAsync(query, parameters);
        }

        // ==========================================
        // 2. جلب الرقم التسلسلي العادي القادم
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
                FROM dbo.Farmer_Invoices_Header";

            object result = await DatabaseHelper.ExecuteScalarAsync(query, null);
            long nextNum = (result != null && result != DBNull.Value) ? Convert.ToInt64(result) : 1L;
            return nextNum.ToString();
        }

        // ==========================================
        // 3. حفظ رأس الفاتورة (إدخال أو تعديل)
        // ==========================================
        public async Task<int> SaveInvoiceHeaderAsync(FarmerInvoiceHeaderDto header, bool isNew, SqlTransaction trans)
        {
            if (trans == null || trans.Connection == null)
                throw new ArgumentNullException(nameof(trans));

            int currentInvoiceId = header.Invoice_ID;

            if (isNew)
            {
                string insertSql = @"
                    INSERT INTO dbo.Farmer_Invoices_Header 
                    (Invoice_Code, Invoice_Date, Farmer_ID, Total_Gross_Amount, Total_Discounts, 
                     Total_Extra_Expenses, Agency_Discount_Amount, Zakat_Amount,
                     Office_Discount_Amount, Other_Discount_Amount,
                     Net_Payable_Amount, Notes, Created_By, Created_At, Is_Deleted) 
                    VALUES 
                    (@Code, @Date, @FarmerID, @Gross, @Disc, @Exp, @AgencyDisc, @ZakatAmt,
                     @OfficeDisc, @OtherDisc, @Net, @Notes, @UserId, GETDATE(), 0);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (var cmd = new SqlCommand(insertSql, trans.Connection, trans))
                {
                    cmd.Parameters.Add("@Code", SqlDbType.NVarChar, 60).Value = header.Invoice_Code ?? string.Empty;
                    cmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = header.Invoice_Date;
                    cmd.Parameters.Add("@FarmerID", SqlDbType.NVarChar, 100).Value = header.Farmer_ID ?? string.Empty;
                    cmd.Parameters.Add("@Gross", SqlDbType.Decimal).Value = header.Total_Gross_Amount;
                    cmd.Parameters.Add("@Disc", SqlDbType.Decimal).Value = header.Total_Discounts;
                    cmd.Parameters.Add("@Exp", SqlDbType.Decimal).Value = header.Total_Extra_Expenses;
                    cmd.Parameters.Add("@AgencyDisc", SqlDbType.Decimal).Value = header.Agency_Discount_Amount;
                    cmd.Parameters.Add("@ZakatAmt", SqlDbType.Decimal).Value = header.Zakat_Amount;
                    cmd.Parameters.Add("@OfficeDisc", SqlDbType.Decimal).Value = header.Office_Discount_Amount;
                    cmd.Parameters.Add("@OtherDisc", SqlDbType.Decimal).Value = header.Other_Discount_Amount;
                    cmd.Parameters.Add("@Net", SqlDbType.Decimal).Value = header.Net_Payable_Amount;
                    cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 600).Value =
                        string.IsNullOrWhiteSpace(header.Notes) ? (object)DBNull.Value : header.Notes.Trim();
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = header.Created_By;

                    object idObj = await cmd.ExecuteScalarAsync();
                    currentInvoiceId = (idObj != null && idObj != DBNull.Value) ? Convert.ToInt32(idObj) : 0;
                }
            }
            else
            {
                string updateSql = @"
                    UPDATE dbo.Farmer_Invoices_Header 
                    SET Invoice_Date = @Date,
                        Farmer_ID = @FarmerID,
                        Total_Gross_Amount = @Gross,
                        Total_Discounts = @Disc,
                        Total_Extra_Expenses = @Exp,
                        Agency_Discount_Amount = @AgencyDisc,
                        Zakat_Amount = @ZakatAmt,
                        Office_Discount_Amount = @OfficeDisc,
                        Other_Discount_Amount = @OtherDisc,
                        Net_Payable_Amount = @Net,
                        Notes = @Notes,
                        Updated_By = @UserId,
                        Updated_At = GETDATE()
                    WHERE Invoice_ID = @InvoiceID";

                using (var cmd = new SqlCommand(updateSql, trans.Connection, trans))
                {
                    cmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = header.Invoice_ID;
                    cmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = header.Invoice_Date;
                    cmd.Parameters.Add("@FarmerID", SqlDbType.NVarChar, 100).Value = header.Farmer_ID ?? string.Empty;
                    cmd.Parameters.Add("@Gross", SqlDbType.Decimal).Value = header.Total_Gross_Amount;
                    cmd.Parameters.Add("@Disc", SqlDbType.Decimal).Value = header.Total_Discounts;
                    cmd.Parameters.Add("@Exp", SqlDbType.Decimal).Value = header.Total_Extra_Expenses;
                    cmd.Parameters.Add("@AgencyDisc", SqlDbType.Decimal).Value = header.Agency_Discount_Amount;
                    cmd.Parameters.Add("@ZakatAmt", SqlDbType.Decimal).Value = header.Zakat_Amount;
                    cmd.Parameters.Add("@OfficeDisc", SqlDbType.Decimal).Value = header.Office_Discount_Amount;
                    cmd.Parameters.Add("@OtherDisc", SqlDbType.Decimal).Value = header.Other_Discount_Amount;
                    cmd.Parameters.Add("@Net", SqlDbType.Decimal).Value = header.Net_Payable_Amount;
                    cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 600).Value =
                        string.IsNullOrWhiteSpace(header.Notes) ? (object)DBNull.Value : header.Notes.Trim();
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = header.Updated_By;

                    await cmd.ExecuteNonQueryAsync();
                }

                await ReleaseInvoicedShipmentLinesAsync(currentInvoiceId, trans);

                using (var delCmd = new SqlCommand("DELETE FROM dbo.Farmer_Invoices_Details WHERE Invoice_ID = @InvoiceID", trans.Connection, trans))
                {
                    delCmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = currentInvoiceId;
                    await delCmd.ExecuteNonQueryAsync();
                }
            }

            return currentInvoiceId;
        }

        // ==========================================
        // 4. حفظ تفاصيل الفاتورة (الإنزال من حمولة أو الإدخال المباشر)
        // ==========================================
        public async Task<bool> SaveInvoiceDetailsAsync(int invoiceId, string farmerId, List<FarmerInvoiceDetailDto> details, SqlTransaction trans)
        {
            if (trans == null || trans.Connection == null)
                throw new ArgumentNullException(nameof(trans));

            if (details == null || details.Count == 0) return true;

            string insertSql = @"
                INSERT INTO dbo.Farmer_Invoices_Details 
                (Invoice_ID, Source_Shipment_Detail_ID, Item_ID, Unit_ID, Quantity,
                 Count_Discount, Actual_Price, Agency_Discount_Amount, Zakat_Amount,
                 Discount_Numeric, Extra_Expense, Net_Amount, Driver_Name, Vehicle_Number, Notes)
                VALUES 
                (@InvoiceID, @SourceDetailID, @ItemID, @UnitID, @Qty,
                 @CountDisc, @Price, @AgencyDisc, @ZakatAmt,
                 @Disc, @Exp, @Net, @Driver, @Vehicle, @Notes)";

            string lockSql = $@"
                UPDATE {SystemConstants.Tables.Shipment_Receipt_Details} 
                SET Is_Invoiced_To_Farmer = 1, Farmer_Invoice_ID = @InvID 
                WHERE Detail_ID = @SourceID 
                  AND ISNULL(Is_Invoiced_To_Farmer, 0) = 0 
                  AND Farmer_ID = @FarmerID";

            HashSet<int> affectedShipmentHeaders = new HashSet<int>();

            using (var insertCmd = new SqlCommand(insertSql, trans.Connection, trans))
            using (var lockCmd = new SqlCommand(lockSql, trans.Connection, trans))
            {
                insertCmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;
                var pSrc = insertCmd.Parameters.Add("@SourceDetailID", SqlDbType.Int);
                var pItem = insertCmd.Parameters.Add("@ItemID", SqlDbType.Int);
                var pUnit = insertCmd.Parameters.Add("@UnitID", SqlDbType.Int);
                var pQty = insertCmd.Parameters.Add("@Qty", SqlDbType.Decimal);
                var pCountDisc = insertCmd.Parameters.Add("@CountDisc", SqlDbType.Decimal);
                var pPrice = insertCmd.Parameters.Add("@Price", SqlDbType.Decimal);
                var pAgency = insertCmd.Parameters.Add("@AgencyDisc", SqlDbType.Decimal);
                var pZakat = insertCmd.Parameters.Add("@ZakatAmt", SqlDbType.Decimal);
                var pDisc = insertCmd.Parameters.Add("@Disc", SqlDbType.Decimal);
                var pExp = insertCmd.Parameters.Add("@Exp", SqlDbType.Decimal);
                var pNet = insertCmd.Parameters.Add("@Net", SqlDbType.Decimal);
                var pDriver = insertCmd.Parameters.Add("@Driver", SqlDbType.NVarChar, 240);
                var pVehicle = insertCmd.Parameters.Add("@Vehicle", SqlDbType.NVarChar, 100);
                var pNotes = insertCmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 500);

                lockCmd.Parameters.Add("@InvID", SqlDbType.Int).Value = invoiceId;
                lockCmd.Parameters.Add("@FarmerID", SqlDbType.NVarChar, 100).Value =
                    string.IsNullOrWhiteSpace(farmerId) ? (object)DBNull.Value : farmerId.Trim();
                var pLockSrc = lockCmd.Parameters.Add("@SourceID", SqlDbType.Int);

                foreach (var detail in details)
                {
                    bool isImportedLine = detail.Source_Shipment_Detail_ID.HasValue && detail.Source_Shipment_Detail_ID.Value > 0;

                    if (isImportedLine)
                    {
                        pLockSrc.Value = detail.Source_Shipment_Detail_ID.Value;
                        int lockedRows = await lockCmd.ExecuteNonQueryAsync();
                        if (lockedRows == 0)
                        {
                            throw new InvalidOperationException(
                                $"سطر الحمولة رقم ({detail.Source_Shipment_Detail_ID.Value}) غير متاح أو تم إنزاله في فاتورة أخرى.");
                        }

                        int shipmentId = await GetShipmentHeaderIdByDetailIdAsync(detail.Source_Shipment_Detail_ID.Value, trans);
                        if (shipmentId > 0) affectedShipmentHeaders.Add(shipmentId);
                    }

                    pSrc.Value = isImportedLine ? (object)detail.Source_Shipment_Detail_ID.Value : DBNull.Value;
                    pItem.Value = detail.Item_ID;
                    pUnit.Value = detail.Unit_ID;
                    pQty.Value = detail.Quantity;
                    pCountDisc.Value = detail.Count_Discount;
                    pPrice.Value = detail.Actual_Price;
                    pAgency.Value = detail.Agency_Discount_Amount;
                    pZakat.Value = detail.Zakat_Amount;
                    pDisc.Value = detail.Discount_Numeric > 0m ? detail.Discount_Numeric : detail.Count_Discount;
                    pExp.Value = detail.Extra_Expense > 0m ? detail.Extra_Expense : detail.Zakat_Amount;
                    pNet.Value = detail.Net_Amount;
                    pDriver.Value = string.IsNullOrWhiteSpace(detail.Driver_Name) ? (object)DBNull.Value : detail.Driver_Name.Trim();
                    pVehicle.Value = string.IsNullOrWhiteSpace(detail.Vehicle_Number) ? (object)DBNull.Value : detail.Vehicle_Number.Trim();
                    pNotes.Value = string.IsNullOrWhiteSpace(detail.Notes) ? (object)DBNull.Value : detail.Notes.Trim();

                    await insertCmd.ExecuteNonQueryAsync();
                }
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
                INNER JOIN dbo.Farmer_Invoices_Details F ON S.Detail_ID = F.Source_Shipment_Detail_ID
                WHERE F.Invoice_ID = @InvoiceID
                  AND F.Source_Shipment_Detail_ID IS NOT NULL";

            List<int> affectedHeaders = new List<int>();
            using (var getCmd = new SqlCommand(getHeadersQuery, trans.Connection, trans))
            {
                getCmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;
                using (var reader = await getCmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        affectedHeaders.Add(reader.GetInt32(0));
                    }
                }
            }

            string releaseQuery = $@"
                UPDATE {SystemConstants.Tables.Shipment_Receipt_Details}
                SET Is_Invoiced_To_Farmer = 0, Farmer_Invoice_ID = NULL
                WHERE Farmer_Invoice_ID = @InvoiceID";

            using (var releaseCmd = new SqlCommand(releaseQuery, trans.Connection, trans))
            {
                releaseCmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;
                await releaseCmd.ExecuteNonQueryAsync();
            }

            foreach (int shipmentId in affectedHeaders)
            {
                await UpdateShipmentStatusAfterInvoicingAsync(shipmentId, trans);
            }
        }

        private async Task<int> GetShipmentHeaderIdByDetailIdAsync(int detailId, SqlTransaction trans)
        {
            string sql = $"SELECT Shipment_ID FROM {SystemConstants.Tables.Shipment_Receipt_Details} WHERE Detail_ID = @DetailID";
            using (var cmd = new SqlCommand(sql, trans.Connection, trans))
            {
                cmd.Parameters.Add("@DetailID", SqlDbType.Int).Value = detailId;
                object result = await cmd.ExecuteScalarAsync();
                return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
            }
        }

        private async Task UpdateShipmentStatusAfterInvoicingAsync(int shipmentId, SqlTransaction trans)
        {
            string totalLinesSql = $@"
                SELECT
                    COUNT(*) AS TotalLines,
                    SUM(CASE WHEN ISNULL(Is_Invoiced_To_Farmer, 0) = 1 THEN 1 ELSE 0 END) AS InvoicedLines
                FROM {SystemConstants.Tables.Shipment_Receipt_Details}
                WHERE Shipment_ID = @ShipmentID";

            int totalLines = 0;
            int invoicedLines = 0;

            using (var cmd = new SqlCommand(totalLinesSql, trans.Connection, trans))
            {
                cmd.Parameters.Add("@ShipmentID", SqlDbType.Int).Value = shipmentId;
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
                updateCmd.Parameters.Add("@Status", SqlDbType.NVarChar, 40).Value = newStatus;
                updateCmd.Parameters.Add("@ShipmentID", SqlDbType.Int).Value = shipmentId;
                await updateCmd.ExecuteNonQueryAsync();
            }
        }

        // ==========================================
        // 5. إنشاء أو تحديث القيد المحاسبي الموحّد والمتوازن
        // ==========================================
        private async Task<string> ValidateAndResolveActiveAccountAsync(string accId, string fieldLabel, SqlTransaction trans)
        {
            if (string.IsNullOrWhiteSpace(accId))
                return string.Empty;

            string sql = @"
                SELECT TOP 1 Acc_ID
                FROM dbo.Accounts
                WHERE Acc_ID = @AccId
                  AND ISNULL(Is_Stopped, 0) = 0";

            using (var cmd = new SqlCommand(sql, trans.Connection, trans))
            {
                cmd.Parameters.Add("@AccId", SqlDbType.NVarChar, 200).Value = accId.Trim();
                object res = await cmd.ExecuteScalarAsync();
                string resolved = (res != null && res != DBNull.Value) ? res.ToString().Trim() : string.Empty;

                if (string.IsNullOrWhiteSpace(resolved))
                    throw new InvalidOperationException($"الحساب المرتبط بـ ({fieldLabel}) برقم [{accId}] غير موجود أو موقوف في دليل الحسابات.");

                return resolved;
            }
        }

        public async Task<int> LinkJournalEntryToInvoiceAsync(
            int invoiceId,
            string invoiceCode,
            DateTime invoiceDate,
            string farmerId,
            decimal grossAmount,
            decimal agencyDiscountAmount,
            decimal zakatAmount,
            decimal officeDiscountAmount,
            decimal otherDiscountAmount,
            decimal netPayableAmount,
            int userId,
            SqlTransaction trans)
        {
            if (trans == null || trans.Connection == null)
                throw new ArgumentNullException(nameof(trans));

            string checkSql = @"
                SELECT H.Ledger_Journal_ID, ISNULL(J.Is_Posted, 0) AS Is_Posted
                FROM dbo.Farmer_Invoices_Header H
                LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                WHERE H.Invoice_ID = @InvoiceID";

            int? existingJournalId = null;
            bool isPosted = false;

            using (var checkCmd = new SqlCommand(checkSql, trans.Connection, trans))
            {
                checkCmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;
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
                throw new InvalidOperationException("الفاتورة مرتبطة بقيد محاسبي مُرحّل؛ يجب فك الترحيل أولاً قبل تعديلها.");

            string settingsSql = "SELECT TOP 1 * FROM dbo.Agency_Settings ORDER BY Agency_ID ASC";
            DataTable dtSettings = new DataTable();
            using (var sCmd = new SqlCommand(settingsSql, trans.Connection, trans))
            using (var adapter = new SqlDataAdapter(sCmd))
            {
                adapter.SelectCommand.Transaction = trans;
                adapter.Fill(dtSettings);
            }

            if (dtSettings.Rows.Count == 0)
                throw new InvalidOperationException("لم يتم العثور على إعدادات الوكالة في جدول Agency_Settings.");

            DataRow sRow = dtSettings.Rows[0];
            string GetColStr(string col) => dtSettings.Columns.Contains(col) && sRow[col] != DBNull.Value ? sRow[col].ToString().Trim() : string.Empty;

            string tradingAccId = await ValidateAndResolveActiveAccountAsync(GetColStr("Marketer_Trading_Acc_ID"), "حساب المتاجرة", trans);
            if (string.IsNullOrWhiteSpace(tradingAccId))
                throw new InvalidOperationException("يجب تحديد حساب المتاجرة (Marketer_Trading_Acc_ID) وتفعيله في شاشة إعدادات الوكالة.");

            string agencyDiscAcc = await ValidateAndResolveActiveAccountAsync(GetColStr("Marketer_Agency_Discount_Acc_ID"), "حساب خصم الوكالة", trans);
            string officeDiscAcc = await ValidateAndResolveActiveAccountAsync(GetColStr("Marketer_Office_Discount_Acc_ID"), "حساب خدمات المكتب", trans);
            string otherDiscAcc = await ValidateAndResolveActiveAccountAsync(GetColStr("Marketer_Other_Discount_Acc_ID"), "حساب خصم آخر", trans);
            string zakatAccId = await ValidateAndResolveActiveAccountAsync(GetColStr("Zakat_Acc_ID"), "حساب الزكاة", trans);

            string farmerAccId = string.Empty;
            using (var fCmd = new SqlCommand("SELECT Acc_ID FROM dbo.Suppliers WHERE Supp_ID = @FarmerID", trans.Connection, trans))
            {
                fCmd.Parameters.Add("@FarmerID", SqlDbType.NVarChar, 100).Value = farmerId;
                object fObj = await fCmd.ExecuteScalarAsync();
                farmerAccId = (fObj != null && fObj != DBNull.Value) ? fObj.ToString().Trim() : string.Empty;
            }

            if (string.IsNullOrWhiteSpace(farmerAccId))
                throw new InvalidOperationException("لم يتم العثور على حساب مالي مرتبط بالمزارع في دليل الموردين.");

            farmerAccId = await ValidateAndResolveActiveAccountAsync(farmerAccId, "حساب المزارع", trans);

            decimal totalDeductions = Math.Round(
                Math.Max(0m, agencyDiscountAmount) +
                Math.Max(0m, zakatAmount) +
                Math.Max(0m, officeDiscountAmount) +
                Math.Max(0m, otherDiscountAmount),
                2, MidpointRounding.AwayFromZero);

            decimal baseForEntry = grossAmount > 0m
                ? Math.Round(grossAmount, 2, MidpointRounding.AwayFromZero)
                : Math.Round(Math.Max(0m, netPayableAmount) + totalDeductions, 2, MidpointRounding.AwayFromZero);

            if (totalDeductions > baseForEntry)
                throw new InvalidOperationException("إجمالي الخصومات والزكاة تجاوز إجمالي الفاتورة.");

            decimal computedFarmerCredit = Math.Round(baseForEntry - totalDeductions, 2, MidpointRounding.AwayFromZero);
            decimal farmerCredit = netPayableAmount > 0m && Math.Abs(computedFarmerCredit - netPayableAmount) <= 0.05m
                ? Math.Round(netPayableAmount, 2, MidpointRounding.AwayFromZero)
                : computedFarmerCredit;

            int journalId = existingJournalId ?? 0;
            string notesText = $"قيد فاتورة شراء مزارع رقم: {invoiceCode} - مزارع: {farmerId}";
            string refNoText = string.IsNullOrWhiteSpace(invoiceCode) ? invoiceId.ToString() : invoiceCode;

            if (journalId <= 0)
            {
                string insertEntrySql = @"
                    INSERT INTO dbo.Journal_Entries
                    (Entry_Date, Description, Reference_No, Entry_Type, Is_Posted, Display_Doc_No)
                    VALUES
                    (@Date, @Desc, @RefNo, 1, 0, @DocNo);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (var jCmd = new SqlCommand(insertEntrySql, trans.Connection, trans))
                {
                    jCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = invoiceDate;
                    jCmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 1000).Value = notesText;
                    jCmd.Parameters.Add("@RefNo", SqlDbType.NVarChar, 100).Value = refNoText;
                    jCmd.Parameters.Add("@DocNo", SqlDbType.NVarChar, 100).Value = invoiceCode ?? string.Empty;
                    journalId = Convert.ToInt32(await jCmd.ExecuteScalarAsync());
                }
            }
            else
            {
                string updateEntrySql = @"
                    UPDATE dbo.Journal_Entries
                    SET Entry_Date = @Date,
                        Description = @Desc,
                        Reference_No = @RefNo,
                        Display_Doc_No = @DocNo
                    WHERE Journal_ID = @JournalID";

                using (var jCmd = new SqlCommand(updateEntrySql, trans.Connection, trans))
                {
                    jCmd.Parameters.Add("@JournalID", SqlDbType.Int).Value = journalId;
                    jCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = invoiceDate;
                    jCmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 1000).Value = notesText;
                    jCmd.Parameters.Add("@RefNo", SqlDbType.NVarChar, 100).Value = refNoText;
                    jCmd.Parameters.Add("@DocNo", SqlDbType.NVarChar, 100).Value = invoiceCode ?? string.Empty;
                    await jCmd.ExecuteNonQueryAsync();
                }

                using (var delCmd = new SqlCommand("DELETE FROM dbo.Journal_Details WHERE Journal_ID = @JournalID", trans.Connection, trans))
                {
                    delCmd.Parameters.Add("@JournalID", SqlDbType.Int).Value = journalId;
                    await delCmd.ExecuteNonQueryAsync();
                }
            }

            var lines = new List<(string AccId, decimal Debit, decimal Credit, string Desc)>
            {
                (tradingAccId, baseForEntry, 0m, $"إجمالي فاتورة مزارع رقم {invoiceCode}")
            };

            void AddDeductionCreditLine(string accId, decimal amt, string label)
            {
                if (amt > 0m && !string.IsNullOrWhiteSpace(accId))
                    lines.Add((accId, 0m, Math.Round(amt, 2, MidpointRounding.AwayFromZero), $"{label} - فاتورة رقم {invoiceCode}"));
            }

            AddDeductionCreditLine(agencyDiscAcc, agencyDiscountAmount, "خصم الوكالة");
            AddDeductionCreditLine(zakatAccId, zakatAmount, "الزكاة");
            AddDeductionCreditLine(officeDiscAcc, officeDiscountAmount, "خدمات المكتب");
            AddDeductionCreditLine(otherDiscAcc, otherDiscountAmount, "خصم آخر");

            decimal actualCreditsWithoutFarmer = 0m;
            foreach (var l in lines) actualCreditsWithoutFarmer += l.Credit;

            decimal finalFarmerCredit = Math.Max(0m, Math.Round(baseForEntry - actualCreditsWithoutFarmer, 2, MidpointRounding.AwayFromZero));
            lines.Add((farmerAccId, 0m, finalFarmerCredit, $"مستحق للمزارع عن فاتورة رقم {invoiceCode}"));

            string insertDetailSql = @"
                INSERT INTO dbo.Journal_Details
                (Journal_ID, Acc_ID, Debit, Credit, Description, Cur_ID, Exchange_Rate)
                VALUES
                (@JournalID, @AccID, @Debit, @Credit, @Desc, 1, 1)";

            using (var dCmd = new SqlCommand(insertDetailSql, trans.Connection, trans))
            {
                dCmd.Parameters.Add("@JournalID", SqlDbType.Int).Value = journalId;
                var pAcc = dCmd.Parameters.Add("@AccID", SqlDbType.NVarChar, 200);
                var pDeb = dCmd.Parameters.Add("@Debit", SqlDbType.Decimal);
                var pCrd = dCmd.Parameters.Add("@Credit", SqlDbType.Decimal);
                var pDsc = dCmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 500);

                foreach (var line in lines)
                {
                    pAcc.Value = line.AccId;
                    pDeb.Value = line.Debit;
                    pCrd.Value = line.Credit;
                    pDsc.Value = line.Desc;
                    await dCmd.ExecuteNonQueryAsync();
                }
            }

            using (var linkCmd = new SqlCommand(
                "UPDATE dbo.Farmer_Invoices_Header SET Ledger_Journal_ID = @JournalID WHERE Invoice_ID = @InvoiceID",
                trans.Connection, trans))
            {
                linkCmd.Parameters.Add("@JournalID", SqlDbType.Int).Value = journalId;
                linkCmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;
                await linkCmd.ExecuteNonQueryAsync();
            }

            return journalId;
        }

        // ==========================================
        // 6. الحذف العكسي الكامل للفاتورة وفك قفل سطور الحمولة
        // ==========================================
        public async Task<bool> DeleteInvoiceReverseAsync(int invoiceId, int userId, SqlTransaction trans)
        {
            if (trans == null || trans.Connection == null)
                throw new ArgumentNullException(nameof(trans));

            int? linkedJournalId = null;
            bool isPosted = false;
            string invoiceCode = string.Empty;

            string headerCheckSql = @"
                SELECT H.Invoice_Code, H.Ledger_Journal_ID, ISNULL(J.Is_Posted, 0) AS Is_Posted
                FROM dbo.Farmer_Invoices_Header H
                LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                WHERE H.Invoice_ID = @InvoiceID AND H.Is_Deleted = 0";

            using (var cmd = new SqlCommand(headerCheckSql, trans.Connection, trans))
            {
                cmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;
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
                throw new InvalidOperationException("لا يمكن حذف فاتورة مرتبطة بقيد محاسبي مُرحّل؛ قم بفك الترحيل أولاً.");

            await ReleaseInvoicedShipmentLinesAsync(invoiceId, trans);

            using (var delDetCmd = new SqlCommand("DELETE FROM dbo.Farmer_Invoices_Details WHERE Invoice_ID = @InvoiceID", trans.Connection, trans))
            {
                delDetCmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;
                await delDetCmd.ExecuteNonQueryAsync();
            }

            using (var delHdrCmd = new SqlCommand(@"
                UPDATE dbo.Farmer_Invoices_Header
                SET Is_Deleted = 1,
                    Ledger_Journal_ID = NULL,
                    Updated_By = @UserId,
                    Updated_At = GETDATE()
                WHERE Invoice_ID = @InvoiceID", trans.Connection, trans))
            {
                delHdrCmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;
                delHdrCmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                await delHdrCmd.ExecuteNonQueryAsync();
            }

            if (linkedJournalId.HasValue && linkedJournalId.Value > 0)
            {
                using (var delJDet = new SqlCommand("DELETE FROM dbo.Journal_Details WHERE Journal_ID = @Jid", trans.Connection, trans))
                {
                    delJDet.Parameters.Add("@Jid", SqlDbType.Int).Value = linkedJournalId.Value;
                    await delJDet.ExecuteNonQueryAsync();
                }

                using (var delJHdr = new SqlCommand("DELETE FROM dbo.Journal_Entries WHERE Journal_ID = @Jid AND ISNULL(Is_Posted, 0) = 0", trans.Connection, trans))
                {
                    delJHdr.Parameters.Add("@Jid", SqlDbType.Int).Value = linkedJournalId.Value;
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
        // 7. التسجيل في سجل التدقيق System_Audit_Log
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
                INSERT INTO dbo.System_Audit_Log
                (Table_Name, Record_ID, Action_Type, User_ID, Action_Timestamp, Old_Values, New_Values, Notes)
                VALUES
                (@TableName, @RecordID, @ActionType, @UserId, GETDATE(), @OldValues, @NewValues, @Notes)";

            using (var cmd = new SqlCommand(sql, trans.Connection, trans))
            {
                cmd.Parameters.Add("@TableName", SqlDbType.NVarChar, 200).Value = tableName;
                cmd.Parameters.Add("@RecordID", SqlDbType.NVarChar, 200).Value = recordId;
                cmd.Parameters.Add("@ActionType", SqlDbType.NVarChar, 40).Value = actionType;
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@OldValues", SqlDbType.NVarChar).Value =
                    string.IsNullOrWhiteSpace(oldValues) ? (object)DBNull.Value : oldValues;
                cmd.Parameters.Add("@NewValues", SqlDbType.NVarChar).Value =
                    string.IsNullOrWhiteSpace(newValues) ? (object)DBNull.Value : newValues;
                cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value =
                    string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes;
                await cmd.ExecuteNonQueryAsync();
            }
        }

        // ==========================================
        // 8. جلب بيانات الفاتورة المحفوظة (رأس وتفاصيل)
        // ==========================================
        public async Task<DataTable> GetInvoiceHeaderByIdAsync(int invoiceId)
        {
            string query = @"
                SELECT H.*, S.Supp_Name AS Farmer_Name, ISNULL(J.Is_Posted, 0) AS Is_Posted,
                       U1.Full_Name AS Created_By_Name, U2.Full_Name AS Updated_By_Name
                FROM dbo.Farmer_Invoices_Header H
                LEFT JOIN dbo.Suppliers S ON H.Farmer_ID = S.Supp_ID
                LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                LEFT JOIN dbo.Users U1 ON H.Created_By = U1.User_ID
                LEFT JOIN dbo.Users U2 ON H.Updated_By = U2.User_ID
                WHERE H.Invoice_ID = @InvoiceID AND H.Is_Deleted = 0";

            SqlParameter[] parameters = { new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId } };
            return await DatabaseHelper.ExecuteQueryAsync(query, parameters);
        }

        public async Task<DataTable> GetInvoiceDetailsByIdAsync(int invoiceId)
        {
            string query = @"
                SELECT D.*, I.Item_Name, U.Unit_Name
                FROM dbo.Farmer_Invoices_Details D
                LEFT JOIN dbo.Items I ON D.Item_ID = I.Item_ID
                LEFT JOIN dbo.Units U ON D.Unit_ID = U.Unit_ID
                WHERE D.Invoice_ID = @InvoiceID
                ORDER BY D.Detail_ID ASC";

            SqlParameter[] parameters = { new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId } };
            return await DatabaseHelper.ExecuteQueryAsync(query, parameters);
        }
        // ==========================================
        // 9. جلب بيانات التقرير المهيأة لـ RDLC
        // ==========================================
        public async Task<List<FarmerInvoiceReportDto>> GetFarmerInvoiceReportDataAsync(int invoiceId)
        {
            string query = @"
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
                    ISNULL(D.Agency_Discount_Amount, 0) AS Agency_Discount_Amount,
                    ISNULL(D.Zakat_Amount, ISNULL(D.Extra_Expense, 0)) AS Zakat_Amount,
                    ISNULL(D.Net_Amount, 0) AS Net_Amount,
                    ISNULL(D.Notes, N'') AS Line_Notes
                FROM dbo.Farmer_Invoices_Header H
                INNER JOIN dbo.Farmer_Invoices_Details D ON H.Invoice_ID = D.Invoice_ID
                LEFT JOIN dbo.Suppliers S ON H.Farmer_ID = S.Supp_ID
                LEFT JOIN dbo.Items I ON D.Item_ID = I.Item_ID
                LEFT JOIN dbo.Units U ON D.Unit_ID = U.Unit_ID
                LEFT JOIN dbo.Users U1 ON H.Created_By = U1.User_ID
                LEFT JOIN dbo.Users U2 ON H.Updated_By = U2.User_ID
                WHERE H.Invoice_ID = @InvoiceID
                  AND ISNULL(H.Is_Deleted, 0) = 0
                ORDER BY D.Detail_ID ASC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId }
            };

            DataTable dt = await DatabaseHelper.ExecuteQueryAsync(query, parameters);
            var list = new List<FarmerInvoiceReportDto>();
            if (dt == null || dt.Rows.Count == 0) return list;

            foreach (DataRow r in dt.Rows)
            {
                int? srcDetailId = r["Source_Shipment_Detail_ID"] != DBNull.Value
                    ? Convert.ToInt32(r["Source_Shipment_Detail_ID"])
                    : (int?)null;

                bool isImported = srcDetailId.HasValue && srcDetailId.Value > 0;
                decimal qty = r["Quantity"] != DBNull.Value ? Convert.ToDecimal(r["Quantity"]) : 0m;
                decimal countDisc = r["Count_Discount"] != DBNull.Value ? Convert.ToDecimal(r["Count_Discount"]) : 0m;
                decimal discNum = r["Discount_Numeric"] != DBNull.Value ? Convert.ToDecimal(r["Discount_Numeric"]) : countDisc;
                decimal netQty = Math.Max(0m, Math.Round(qty - countDisc, 2, MidpointRounding.AwayFromZero));
                decimal price = r["Actual_Price"] != DBNull.Value ? Convert.ToDecimal(r["Actual_Price"]) : 0m;
                decimal lineGross = Math.Round(netQty * price, 2, MidpointRounding.AwayFromZero);
                decimal agencyLine = r["Agency_Discount_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Agency_Discount_Amount"]) : 0m;
                decimal zakatLine = r["Zakat_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Zakat_Amount"]) : 0m;
                decimal netLine = r["Net_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Net_Amount"]) : 0m;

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
                    Agency_Discount_Amount = agencyLine,
                    Zakat_Amount = zakatLine,
                    Net_Amount = netLine,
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
    }
}