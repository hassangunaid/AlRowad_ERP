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

            SqlParameter[] parameters =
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
            if (trans == null || trans.Connection == null)
                throw new ArgumentNullException(nameof(trans));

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
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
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
                object idObj = await cmd.ExecuteScalarAsync();
                currentInvoiceId = (idObj != null && idObj != DBNull.Value) ? Convert.ToInt32(idObj) : 0;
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
        // 4. احتساب الخصومات/الزكاة والتحقق من الحسابات وإنشاء/تحديث القيد المحاسبي
        // ==========================================
        private static decimal CalculateConfiguredAmount(decimal baseAmount, decimal configuredValue, string calcType)
        {
            if (baseAmount <= 0m || configuredValue <= 0m)
                return 0m;

            if (string.Equals(calcType?.Trim(), "PERCENT", StringComparison.OrdinalIgnoreCase))
                return Math.Round(baseAmount * (configuredValue / 100m), 2, MidpointRounding.AwayFromZero);

            return Math.Round(configuredValue, 2, MidpointRounding.AwayFromZero);
        }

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
            decimal netPayableAmount,
            int userId,
            SqlTransaction trans)
        {
            if (trans == null || trans.Connection == null)
                throw new ArgumentNullException(nameof(trans));

            // 1. التحقق من عدم ترحيل القيد السابق إن وجد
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

            // 2. قراءة إعدادات الوكالة والخصومات وأنواع الاحتساب والزكاة من Agency_Settings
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
            decimal GetColDec(string col) => dtSettings.Columns.Contains(col) && sRow[col] != DBNull.Value ? Convert.ToDecimal(sRow[col]) : 0m;

            string tradingAccId = await ValidateAndResolveActiveAccountAsync(GetColStr("Marketer_Trading_Acc_ID"), "حساب المتاجرة", trans);
            if (string.IsNullOrWhiteSpace(tradingAccId))
                throw new InvalidOperationException("يجب تحديد حساب المتاجرة (Marketer_Trading_Acc_ID) وتفعيله في شاشة إعدادات الوكالة.");

            string agencyDiscAcc = await ValidateAndResolveActiveAccountAsync(GetColStr("Marketer_Agency_Discount_Acc_ID"), "حساب خصم الوكالة", trans);
            string officeDiscAcc = await ValidateAndResolveActiveAccountAsync(GetColStr("Marketer_Office_Discount_Acc_ID"), "حساب خدمة مكتب", trans);
            string otherDiscAcc = await ValidateAndResolveActiveAccountAsync(GetColStr("Marketer_Other_Discount_Acc_ID"), "حساب خصم آخر", trans);
            string buyerCommAcc = await ValidateAndResolveActiveAccountAsync(GetColStr("Marketer_Buyer_Commission_Acc_ID"), "حساب وكالة المشتري", trans);
            string extra1Acc = await ValidateAndResolveActiveAccountAsync(GetColStr("Marketer_Extra_Discount_1_Acc_ID"), "حساب خصم إضافي 1", trans);
            string extra2Acc = await ValidateAndResolveActiveAccountAsync(GetColStr("Marketer_Extra_Discount_2_Acc_ID"), "حساب خصم إضافي 2", trans);
            string zakatAccId = await ValidateAndResolveActiveAccountAsync(GetColStr("Zakat_Acc_ID"), "حساب الزكاة", trans);

            decimal baseForEntry = grossAmount > 0m ? grossAmount : netPayableAmount;

            decimal agencyDiscAmt = CalculateConfiguredAmount(baseForEntry, GetColDec("Marketer_Agency_Discount"), GetColStr("Marketer_Agency_Discount_Type"));
            decimal officeDiscAmt = CalculateConfiguredAmount(baseForEntry, GetColDec("Marketer_Office_Service_Discount"), GetColStr("Marketer_Office_Service_Discount_Type"));
            decimal otherDiscAmt = CalculateConfiguredAmount(baseForEntry, GetColDec("Marketer_Other_Discount"), GetColStr("Marketer_Other_Discount_Type"));
            decimal buyerCommAmt = CalculateConfiguredAmount(baseForEntry, GetColDec("Marketer_Buyer_Commission"), GetColStr("Marketer_Buyer_Commission_Type"));
            decimal extra1Amt = CalculateConfiguredAmount(baseForEntry, GetColDec("Marketer_Extra_Discount_1"), GetColStr("Marketer_Extra_Discount_1_Type"));
            decimal extra2Amt = CalculateConfiguredAmount(baseForEntry, GetColDec("Marketer_Extra_Discount_2"), GetColStr("Marketer_Extra_Discount_2_Type"));
            decimal zakatAmt = CalculateConfiguredAmount(baseForEntry, GetColDec("Zakat_Percent"), GetColStr("Zakat_Type"));

            // 3. جلب حساب المزارع والتحقق من فاعليته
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

            // 4. إنشاء أو تحديث رأس القيد في dbo.Journal_Entries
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

            // 5. إدراج سطور القيد المتوازنة في dbo.Journal_Details
            var lines = new List<(string AccId, decimal Debit, decimal Credit, string Desc)>();
            lines.Add((tradingAccId, baseForEntry, 0m, $"إجمالي فاتورة مزارع رقم {invoiceCode}"));

            void AddDeductionCreditLine(string accId, decimal amt, string label)
            {
                if (amt > 0m && !string.IsNullOrWhiteSpace(accId))
                    lines.Add((accId, 0m, amt, $"{label} - فاتورة رقم {invoiceCode}"));
            }

            AddDeductionCreditLine(agencyDiscAcc, agencyDiscAmt, "خصم الوكالة");
            AddDeductionCreditLine(officeDiscAcc, officeDiscAmt, "خدمة مكتب");
            AddDeductionCreditLine(otherDiscAcc, otherDiscAmt, "خصم آخر");
            AddDeductionCreditLine(buyerCommAcc, buyerCommAmt, "وكالة المشتري");
            AddDeductionCreditLine(extra1Acc, extra1Amt, "خصم إضافي 1");
            AddDeductionCreditLine(extra2Acc, extra2Amt, "خصم إضافي 2");
            AddDeductionCreditLine(zakatAccId, zakatAmt, "الزكاة");

            decimal totalCreditsSoFar = 0m;
            foreach (var l in lines) totalCreditsSoFar += l.Credit;

            if (totalCreditsSoFar > baseForEntry)
                throw new InvalidOperationException("إجمالي الخصومات والزكاة المحتسبة تجاوز إجمالي الفاتورة؛ راجع إعدادات الوكالة.");

            decimal farmerCredit = Math.Round(baseForEntry - totalCreditsSoFar, 2, MidpointRounding.AwayFromZero);
            lines.Add((farmerAccId, 0m, farmerCredit, $"مستحق للمزارع عن فاتورة رقم {invoiceCode}"));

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

            // 6. ربط رقم القيد برأس الفاتورة
            using (var linkCmd = new SqlCommand("UPDATE dbo.Farmer_Invoices_Header SET Ledger_Journal_ID = @JournalID WHERE Invoice_ID = @InvoiceID", trans.Connection, trans))
            {
                linkCmd.Parameters.Add("@JournalID", SqlDbType.Int).Value = journalId;
                linkCmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;
                await linkCmd.ExecuteNonQueryAsync();
            }

            return journalId;
        }

        // ==========================================
        // 5. الحذف العكسي الكامل للفاتورة وفك قفل سطور الحمولة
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
                using (var delJDet = new SqlCommand("DELETE FROM dbo.Journal_Details WHERE Journal_ID = @Jid", trans.Connection, trans))
                {
                    delJDet.Parameters.AddWithValue("@Jid", linkedJournalId.Value);
                    await delJDet.ExecuteNonQueryAsync();
                }

                using (var delJHdr = new SqlCommand("DELETE FROM dbo.Journal_Entries WHERE Journal_ID = @Jid AND ISNULL(Is_Posted, 0) = 0", trans.Connection, trans))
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
                WHERE D.Invoice_ID = @InvoiceID";

            SqlParameter[] parameters = { new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId } };
            return await DatabaseHelper.ExecuteQueryAsync(query, parameters);
        }
    }
}