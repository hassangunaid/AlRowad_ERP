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
        #region الحفظ الذري الموحد والقيد المتوازن والحذف العكسي (ACID + RowVersion + UPDLOCK)

        public static string BuildInvoiceAuditSummary(FarmerInvoiceSaveModel m)
        {
            if (m == null) return string.Empty;

            var sb = new StringBuilder();
            sb.Append($"فاتورة: {m.Invoice_Code} (#{m.Invoice_ID}) | التاريخ: {m.Invoice_Date:yyyy/MM/dd} | ");
            sb.Append($"المزارع: {m.Farmer_ID} | القيد: {m.Ledger_Journal_ID} | ");
            sb.Append($"الإجمالي: {m.Total_Gross_Amount:N2} | الوكالة: {m.Agency_Discount_Amount:N2} | ");
            sb.Append($"الزكاة: {m.Zakat_Amount:N2} | المكتب: {m.Office_Discount_Amount:N2} | ");
            sb.Append($"آخر: {m.Other_Discount_Amount:N2} | الصافي: {m.Net_Payable_Amount:N2} | ");
            sb.Append($"عدد السطور: {m.Details?.Count ?? 0}");
            return sb.ToString();
        }

        public async Task<(int InvoiceId, string InvoiceCode, int JournalId)> SaveInvoiceTransactionAsync(
            FarmerInvoiceSaveModel model,
            bool isNew,
            bool allowAutoNextCodeOnCollision,
            SqlTransaction trans)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));

            string cleanFarmerId = model.Farmer_ID?.Trim() ?? string.Empty;
            string cleanCode = model.Invoice_Code?.Trim() ?? string.Empty;
            string cleanNotes = model.Notes?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cleanFarmerId))
                throw new InvalidOperationException("يجب اختيار المزارع أولاً.");
            if (cleanNotes.Length > 300)
                throw new InvalidOperationException("ملاحظات الفاتورة تتجاوز الحد الأقصى المسموح (300 حرف).");
            if (model.Details == null || model.Details.Count == 0)
                throw new InvalidOperationException("يجب إدخال أو إنزال سطر واحد على الأقل للفاتورة.");
            if (model.Office_Discount_Amount < 0m || model.Other_Discount_Amount < 0m)
                throw new InvalidOperationException("قيم خدمات المكتب والخصم الآخر لا يمكن أن تكون سالبة.");

            decimal grossTotal = 0m;
            decimal agencyTotal = 0m;
            decimal zakatTotal = 0m;
            decimal linesNetTotal = 0m;
            var seenSourceIds = new HashSet<int>();

            for (int i = 0; i < model.Details.Count; i++)
            {
                var d = model.Details[i];
                int rowNum = i + 1;

                if (d.Item_ID <= 0)
                    throw new InvalidOperationException($"السطر ({rowNum}): يرجى تحديد الصنف.");
                if (d.Unit_ID <= 0)
                    throw new InvalidOperationException($"السطر ({rowNum}): يرجى تحديد الوحدة.");
                if (d.Quantity <= 0m)
                    throw new InvalidOperationException($"السطر ({rowNum}): يجب أن تكون الكمية أكبر من الصفر.");
                if (d.Count_Discount < 0m || d.Count_Discount > d.Quantity)
                    throw new InvalidOperationException($"السطر ({rowNum}): خصم العدد يجب أن يكون بين 0 وكمية السطر.");
                if (d.Actual_Price < 0m || d.Line_Gross_Amount < 0m || d.Net_Amount < 0m)
                    throw new InvalidOperationException($"السطر ({rowNum}): السعر أو الإجمالي أو الصافي لا يمكن أن يكون سالباً.");
                if (d.Agency_Discount_Amount < 0m || d.Zakat_Amount < 0m)
                    throw new InvalidOperationException($"السطر ({rowNum}): قيم الوكالة والزكاة لا يمكن أن تكون سالبة.");

                if (d.Source_Shipment_Detail_ID.HasValue && d.Source_Shipment_Detail_ID.Value > 0)
                {
                    if (!seenSourceIds.Add(d.Source_Shipment_Detail_ID.Value))
                        throw new InvalidOperationException($"سطر الحمولة رقم ({d.Source_Shipment_Detail_ID.Value}) مكرر داخل نفس الفاتورة.");
                }

                decimal netQty = Math.Round(d.Quantity - d.Count_Discount, 2, MidpointRounding.AwayFromZero);
                if (netQty <= 0m)
                    throw new InvalidOperationException($"السطر ({rowNum}): صافي الكمية بعد الخصم يجب أن يكون أكبر من الصفر.");

                // الحفاظ على إجمالي اللفة الدقيق دون إعادة ضرب
                decimal lineGross;
                if (d.Line_Gross_Amount > 0m)
                {
                    lineGross = Math.Round(d.Line_Gross_Amount, 2, MidpointRounding.AwayFromZero);
                    d.Actual_Price = d.Actual_Price > 0m
                        ? Math.Round(d.Actual_Price, 4, MidpointRounding.AwayFromZero)
                        : Math.Round(lineGross / netQty, 4, MidpointRounding.AwayFromZero);
                }
                else if (d.Actual_Price > 0m)
                {
                    d.Actual_Price = Math.Round(d.Actual_Price, 4, MidpointRounding.AwayFromZero);
                    lineGross = Math.Round(netQty * d.Actual_Price, 2, MidpointRounding.AwayFromZero);
                }
                else
                {
                    throw new InvalidOperationException($"السطر ({rowNum}): يجب أن يكون السعر الفعلي أو الإجمالي أكبر من الصفر.");
                }

                d.Line_Gross_Amount = lineGross;

                if (d.Agency_Discount_Amount + d.Zakat_Amount > lineGross)
                    throw new InvalidOperationException($"السطر ({rowNum}): مجموع الوكالة والزكاة يتجاوز إجمالي السطر ({lineGross:N2}).");

                decimal lineNet = Math.Round(lineGross - d.Agency_Discount_Amount - d.Zakat_Amount, 2, MidpointRounding.AwayFromZero);
                d.Net_Amount = lineNet;
                d.Discount_Numeric = d.Count_Discount;
                d.Extra_Expense = d.Zakat_Amount;

                grossTotal += lineGross;
                agencyTotal += d.Agency_Discount_Amount;
                zakatTotal += d.Zakat_Amount;
                linesNetTotal += lineNet;
            }

            grossTotal = Math.Round(grossTotal, 2, MidpointRounding.AwayFromZero);
            agencyTotal = Math.Round(agencyTotal, 2, MidpointRounding.AwayFromZero);
            zakatTotal = Math.Round(zakatTotal, 2, MidpointRounding.AwayFromZero);
            decimal officeDisc = Math.Round(model.Office_Discount_Amount, 2, MidpointRounding.AwayFromZero);
            decimal otherDisc = Math.Round(model.Other_Discount_Amount, 2, MidpointRounding.AwayFromZero);

            if (grossTotal <= 0m)
                throw new InvalidOperationException("إجمالي الفاتورة يجب أن يكون أكبر من الصفر.");

            if (officeDisc + otherDisc > linesNetTotal)
                throw new InvalidOperationException($"مجموع خدمات المكتب والخصم الآخر ({(officeDisc + otherDisc):N2}) يتجاوز صافي السطور ({linesNetTotal:N2}).");

            decimal netPayable = Math.Round(linesNetTotal - officeDisc - otherDisc, 2, MidpointRounding.AwayFromZero);

            model.Total_Gross_Amount = grossTotal;
            model.Agency_Discount_Amount = agencyTotal;
            model.Zakat_Amount = zakatTotal;
            model.Net_Payable_Amount = netPayable;

            int invoiceId = model.Invoice_ID;

            if (isNew)
            {
                if (string.IsNullOrWhiteSpace(cleanCode))
                {
                    cleanCode = await GetNextInvoiceNumberAsync(trans);
                }
                else
                {
                    object dupCodeObj = await DatabaseHelper.ExecuteScalarAsync(@"
                        SELECT COUNT(1)
                        FROM dbo.Farmer_Invoices_Header WITH (UPDLOCK, HOLDLOCK)
                        WHERE LTRIM(RTRIM(Invoice_Code)) = @Code
                          AND ISNULL(Is_Deleted, 0) = 0",
                        new[] { new SqlParameter("@Code", SqlDbType.NVarChar, 60) { Value = cleanCode } }, trans);

                    if (dupCodeObj != null && dupCodeObj != DBNull.Value && Convert.ToInt32(dupCodeObj) > 0)
                    {
                        if (allowAutoNextCodeOnCollision)
                            cleanCode = await GetNextInvoiceNumberAsync(trans);
                        else
                            throw new InvalidOperationException($"رقم الفاتورة [{cleanCode}] مسجّل مسبقاً. يرجى اختيار رقم آخر.");
                    }
                }

                model.Invoice_Code = cleanCode;

                string insertSql = @"
                    INSERT INTO dbo.Farmer_Invoices_Header
                    (Invoice_Code, Invoice_Date, Farmer_ID, Total_Gross_Amount, Total_Discounts,
                     Total_Extra_Expenses, Agency_Discount_Amount, Zakat_Amount,
                     Office_Discount_Amount, Other_Discount_Amount,
                     Net_Payable_Amount, Notes, Created_By, Created_At, Is_Deleted)
                    VALUES
                    (@Code, @Date, @FarmerID, @Gross, @Disc,
                     @Exp, @AgencyDisc, @ZakatAmt,
                     @OfficeDisc, @OtherDisc,
                     @Net, @Notes, @UserId, GETDATE(), 0);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                object idObj = await DatabaseHelper.ExecuteScalarAsync(insertSql, new[]
                {
                    new SqlParameter("@Code", SqlDbType.NVarChar, 60) { Value = cleanCode },
                    new SqlParameter("@Date", SqlDbType.DateTime) { Value = model.Invoice_Date },
                    new SqlParameter("@FarmerID", SqlDbType.NVarChar, 100) { Value = cleanFarmerId },
                    CreateDecimalParam("@Gross", grossTotal),
                    CreateDecimalParam("@Disc", agencyTotal),
                    CreateDecimalParam("@Exp", zakatTotal),
                    CreateDecimalParam("@AgencyDisc", agencyTotal),
                    CreateDecimalParam("@ZakatAmt", zakatTotal),
                    CreateDecimalParam("@OfficeDisc", officeDisc),
                    CreateDecimalParam("@OtherDisc", otherDisc),
                    CreateDecimalParam("@Net", netPayable),
                    new SqlParameter("@Notes", SqlDbType.NVarChar, 300) { Value = ToDbString(cleanNotes) },
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = model.UserId > 0 ? (object)model.UserId : DBNull.Value }
                }, trans);

                invoiceId = (idObj != null && idObj != DBNull.Value) ? Convert.ToInt32(idObj) : 0;
                model.Invoice_ID = invoiceId;
            }
            else
            {
                DataTable dtHdr = await DatabaseHelper.GetTableAsync(@"
                    SELECT H.RowVersion, H.Invoice_Code, ISNULL(J.Is_Posted, 0) AS Is_Posted
                    FROM dbo.Farmer_Invoices_Header H WITH (UPDLOCK, HOLDLOCK)
                    LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                    WHERE H.Invoice_ID = @InvoiceID
                      AND ISNULL(H.Is_Deleted, 0) = 0",
                    new[] { new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId } }, trans);

                if (dtHdr == null || dtHdr.Rows.Count == 0)
                    throw new InvalidOperationException("تضارب بيانات: تم حذف هذه الفاتورة من شاشة أخرى. يرجى التراجع.");

                if (Convert.ToBoolean(dtHdr.Rows[0]["Is_Posted"]))
                    throw new InvalidOperationException("حظر رقابي: الفاتورة مرتبطة بقيد محاسبي مُرحّل؛ يجب فك الترحيل أولاً.");

                byte[] liveRv = dtHdr.Rows[0]["RowVersion"] != DBNull.Value ? (byte[])dtHdr.Rows[0]["RowVersion"] : null;
                if (model.RowVersion != null && !AreRowVersionsEqual(model.RowVersion, liveRv))
                    throw new InvalidOperationException("تضارب بيانات: تم تعديل هذه الفاتورة من قِبل مستخدم آخر أثناء عملك. يرجى التراجع وتحديث الشاشة.");

                cleanCode = dtHdr.Rows[0]["Invoice_Code"]?.ToString()?.Trim() ?? cleanCode;
                model.Invoice_Code = cleanCode;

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
                    WHERE Invoice_ID = @InvoiceID
                      AND ISNULL(Is_Deleted, 0) = 0
                      AND RowVersion = @OldRowVersion";

                int rows = await DatabaseHelper.ExecuteNonQueryAsync(updateSql, new[]
                {
                    new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId },
                    new SqlParameter("@Date", SqlDbType.DateTime) { Value = model.Invoice_Date },
                    new SqlParameter("@FarmerID", SqlDbType.NVarChar, 100) { Value = cleanFarmerId },
                    CreateDecimalParam("@Gross", grossTotal),
                    CreateDecimalParam("@Disc", agencyTotal),
                    CreateDecimalParam("@Exp", zakatTotal),
                    CreateDecimalParam("@AgencyDisc", agencyTotal),
                    CreateDecimalParam("@ZakatAmt", zakatTotal),
                    CreateDecimalParam("@OfficeDisc", officeDisc),
                    CreateDecimalParam("@OtherDisc", otherDisc),
                    CreateDecimalParam("@Net", netPayable),
                    new SqlParameter("@Notes", SqlDbType.NVarChar, 300) { Value = ToDbString(cleanNotes) },
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = model.UserId > 0 ? (object)model.UserId : DBNull.Value },
                    new SqlParameter("@OldRowVersion", SqlDbType.Timestamp) { Value = model.RowVersion ?? (object)liveRv ?? DBNull.Value }
                }, trans);

                if (rows == 0)
                    throw new InvalidOperationException("تضارب بيانات: تم تعديل هذه الفاتورة من قِبل مستخدم آخر أثناء الحفظ.");

                await ReleaseInvoicedShipmentLinesAsync(invoiceId, trans);

                await DatabaseHelper.ExecuteNonQueryAsync(
                    "DELETE FROM dbo.Farmer_Invoices_Details WHERE Invoice_ID = @InvoiceID",
                    new[] { new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId } }, trans);
            }

            await SaveInvoiceDetailsAsync(invoiceId, cleanFarmerId, model.Details, trans);

            int journalId = await LinkJournalEntryToInvoiceAsync(
                invoiceId: invoiceId,
                invoiceCode: cleanCode,
                invoiceDate: model.Invoice_Date,
                farmerId: cleanFarmerId,
                grossAmount: grossTotal,
                agencyDiscountAmount: agencyTotal,
                zakatAmount: zakatTotal,
                officeDiscountAmount: officeDisc,
                otherDiscountAmount: otherDisc,
                netPayableAmount: netPayable,
                userId: model.UserId,
                trans: trans);

            model.Ledger_Journal_ID = journalId;

            return (invoiceId, cleanCode, journalId);
        }

        public async Task<bool> SaveInvoiceDetailsAsync(int invoiceId, string farmerId, List<FarmerInvoiceDetailDto> details, SqlTransaction trans)
        {
            if (trans == null || trans.Connection == null)
                throw new ArgumentNullException(nameof(trans));

            if (details == null || details.Count == 0) return true;

            string insertSql = @"
                INSERT INTO dbo.Farmer_Invoices_Details
                (Invoice_ID, Source_Shipment_Detail_ID, Item_ID, Unit_ID, Quantity,
                 Count_Discount, Actual_Price, Line_Gross_Amount, Agency_Discount_Amount, Zakat_Amount,
                 Discount_Numeric, Extra_Expense, Net_Amount, Driver_Name, Vehicle_Number, Notes)
                VALUES
                (@InvoiceID, @SourceDetailID, @ItemID, @UnitID, @Qty,
                 @CountDisc, @Price, @LineGross, @AgencyDisc, @ZakatAmt,
                 @Disc, @Exp, @Net, @Driver, @Vehicle, @Notes)";

            string lockSql = $@"
                UPDATE {SystemConstants.Tables.Shipment_Receipt_Details}
                SET Is_Invoiced_To_Farmer = 1, Farmer_Invoice_ID = @InvID
                WHERE Detail_ID = @SourceID
                  AND ISNULL(Is_Invoiced_To_Farmer, 0) = 0
                  AND LTRIM(RTRIM(Farmer_ID)) = @FarmerID";

            var affectedShipmentHeaders = new HashSet<int>();

            foreach (var detail in details)
            {
                bool isImportedLine = detail.Source_Shipment_Detail_ID.HasValue && detail.Source_Shipment_Detail_ID.Value > 0;

                if (isImportedLine)
                {
                    int lockedRows = await DatabaseHelper.ExecuteNonQueryAsync(lockSql, new[]
                    {
                        new SqlParameter("@InvID", SqlDbType.Int) { Value = invoiceId },
                        new SqlParameter("@FarmerID", SqlDbType.NVarChar, 100) { Value = farmerId?.Trim() ?? string.Empty },
                        new SqlParameter("@SourceID", SqlDbType.Int) { Value = detail.Source_Shipment_Detail_ID.Value }
                    }, trans);

                    if (lockedRows == 0)
                        throw new InvalidOperationException($"سطر الحمولة رقم ({detail.Source_Shipment_Detail_ID.Value}) غير متاح أو تم إنزاله في فاتورة أخرى أو يخص مزارعاً مختلفاً.");

                    int shipmentId = await GetShipmentHeaderIdByDetailIdAsync(detail.Source_Shipment_Detail_ID.Value, trans);
                    if (shipmentId > 0) affectedShipmentHeaders.Add(shipmentId);
                }

                decimal lineGrossToSave = detail.Line_Gross_Amount > 0m
                    ? detail.Line_Gross_Amount
                    : Math.Round(detail.Net_Amount + detail.Agency_Discount_Amount + detail.Zakat_Amount, 2, MidpointRounding.AwayFromZero);

                await DatabaseHelper.ExecuteNonQueryAsync(insertSql, new[]
                {
                    new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId },
                    new SqlParameter("@SourceDetailID", SqlDbType.Int) { Value = isImportedLine ? (object)detail.Source_Shipment_Detail_ID.Value : DBNull.Value },
                    new SqlParameter("@ItemID", SqlDbType.Int) { Value = detail.Item_ID },
                    new SqlParameter("@UnitID", SqlDbType.Int) { Value = detail.Unit_ID },
                    CreateDecimalParam("@Qty", detail.Quantity),
                    CreateDecimalParam("@CountDisc", detail.Count_Discount),
                    CreateDecimalParam("@Price", detail.Actual_Price),
                    CreateDecimalParam("@LineGross", lineGrossToSave),
                    CreateDecimalParam("@AgencyDisc", detail.Agency_Discount_Amount),
                    CreateDecimalParam("@ZakatAmt", detail.Zakat_Amount),
                    CreateDecimalParam("@Disc", detail.Discount_Numeric > 0m ? detail.Discount_Numeric : detail.Count_Discount),
                    CreateDecimalParam("@Exp", detail.Extra_Expense > 0m ? detail.Extra_Expense : detail.Zakat_Amount),
                    CreateDecimalParam("@Net", detail.Net_Amount),
                    new SqlParameter("@Driver", SqlDbType.NVarChar, 120) { Value = ToDbString(detail.Driver_Name) },
                    new SqlParameter("@Vehicle", SqlDbType.NVarChar, 50) { Value = ToDbString(detail.Vehicle_Number) },
                    new SqlParameter("@Notes", SqlDbType.NVarChar, 250) { Value = ToDbString(detail.Notes) }
                }, trans);
            }

            foreach (int shipmentId in affectedShipmentHeaders)
                await UpdateShipmentStatusAfterInvoicingAsync(shipmentId, trans);

            return true;
        }

        private async Task ReleaseInvoicedShipmentLinesAsync(int invoiceId, SqlTransaction trans)
        {
            string getHeadersQuery = $@"
                SELECT DISTINCT S.Shipment_ID
                FROM {SystemConstants.Tables.Shipment_Receipt_Details} S
                INNER JOIN dbo.Farmer_Invoices_Details F ON S.Detail_ID = F.Source_Shipment_Detail_ID
                WHERE F.Invoice_ID = @InvoiceID
                  AND F.Source_Shipment_Detail_ID IS NOT NULL";

            DataTable dtHeaders = await DatabaseHelper.GetTableAsync(getHeadersQuery, new[]
            {
                new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId }
            }, trans);

            var affectedHeaders = new List<int>();
            if (dtHeaders != null)
            {
                foreach (DataRow r in dtHeaders.Rows)
                {
                    if (r["Shipment_ID"] != DBNull.Value)
                        affectedHeaders.Add(Convert.ToInt32(r["Shipment_ID"]));
                }
            }

            string releaseQuery = $@"
                UPDATE {SystemConstants.Tables.Shipment_Receipt_Details}
                SET Is_Invoiced_To_Farmer = 0, Farmer_Invoice_ID = NULL
                WHERE Farmer_Invoice_ID = @InvoiceID";

            await DatabaseHelper.ExecuteNonQueryAsync(releaseQuery, new[]
            {
                new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId }
            }, trans);

            foreach (int shipmentId in affectedHeaders)
                await UpdateShipmentStatusAfterInvoicingAsync(shipmentId, trans);
        }

        private async Task<int> GetShipmentHeaderIdByDetailIdAsync(int detailId, SqlTransaction trans)
        {
            object res = await DatabaseHelper.ExecuteScalarAsync(
                $"SELECT Shipment_ID FROM {SystemConstants.Tables.Shipment_Receipt_Details} WHERE Detail_ID = @DetailID",
                new[] { new SqlParameter("@DetailID", SqlDbType.Int) { Value = detailId } }, trans);
            return (res != null && res != DBNull.Value) ? Convert.ToInt32(res) : 0;
        }

        private async Task UpdateShipmentStatusAfterInvoicingAsync(int shipmentId, SqlTransaction trans)
        {
            string sql = $@"
                SELECT
                    COUNT(1) AS TotalLines,
                    SUM(CASE WHEN ISNULL(Is_Invoiced_To_Farmer, 0) = 1 THEN 1 ELSE 0 END) AS InvoicedLines,
                    SUM(CASE WHEN ISNULL(Actual_Price, 0) > 0 OR ISNULL(Actual_Total, 0) > 0 OR ISNULL(Net_Amount, 0) > 0 THEN 1 ELSE 0 END) AS EvaluatedLines
                FROM {SystemConstants.Tables.Shipment_Receipt_Details}
                WHERE Shipment_ID = @ShipmentID";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId }
            }, trans);

            int totalLines = 0, invoicedLines = 0, evaluatedLines = 0;
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                totalLines = r["TotalLines"] != DBNull.Value ? Convert.ToInt32(r["TotalLines"]) : 0;
                invoicedLines = r["InvoicedLines"] != DBNull.Value ? Convert.ToInt32(r["InvoicedLines"]) : 0;
                evaluatedLines = r["EvaluatedLines"] != DBNull.Value ? Convert.ToInt32(r["EvaluatedLines"]) : 0;
            }

            string newStatus;
            if (totalLines > 0 && invoicedLines == totalLines) newStatus = "INVOICED";
            else if (invoicedLines > 0) newStatus = "PARTIALLY_INVOICED";
            else if (totalLines > 0 && evaluatedLines == totalLines) newStatus = "EVALUATED";
            else if (evaluatedLines > 0) newStatus = "UNDER_EVALUATION";
            else newStatus = "ESTIMATED";

            await DatabaseHelper.ExecuteNonQueryAsync($@"
                UPDATE {SystemConstants.Tables.Shipment_Receipt_Headers}
                SET Status_Code = @Status
                WHERE Shipment_ID = @ShipmentID",
                new[]
                {
                    new SqlParameter("@Status", SqlDbType.NVarChar, 40) { Value = newStatus },
                    new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId }
                }, trans);
        }

        private async Task<string> ValidateAndResolveActiveAccountAsync(string accId, string fieldLabel, SqlTransaction trans)
        {
            if (string.IsNullOrWhiteSpace(accId))
                return string.Empty;

            object res = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT TOP 1 {SystemConstants.Columns.Acc_ID}
                FROM {SystemConstants.Tables.Accounts}
                WHERE LTRIM(RTRIM({SystemConstants.Columns.Acc_ID})) = @AccId
                  AND ISNULL(Is_Stopped, 0) = 0",
                new[] { new SqlParameter("@AccId", SqlDbType.NVarChar, 200) { Value = accId.Trim() } }, trans);

            string resolved = (res != null && res != DBNull.Value) ? res.ToString().Trim() : string.Empty;
            if (string.IsNullOrWhiteSpace(resolved))
                throw new InvalidOperationException($"الحساب المرتبط بـ ({fieldLabel}) برقم [{accId}] غير موجود أو موقوف في دليل الحسابات.");

            return resolved;
        }

        private async Task<int> GetLocalCurrencyIdAsync(SqlTransaction trans)
        {
            object res = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT TOP 1 Cur_ID
                FROM {SystemConstants.Tables.Currencies}
                WHERE ISNULL(Is_Deleted, 0) = 0
                  AND ISNULL(Is_Local_Currency, 0) = 1
                ORDER BY Cur_ID ASC", null, trans);

            return (res != null && res != DBNull.Value) ? Convert.ToInt32(res) : 1;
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

            DataTable dtCheck = await DatabaseHelper.GetTableAsync(@"
                SELECT H.Ledger_Journal_ID, ISNULL(J.Is_Posted, 0) AS Is_Posted
                FROM dbo.Farmer_Invoices_Header H
                LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                WHERE H.Invoice_ID = @InvoiceID",
                new[] { new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId } }, trans);

            int? existingJournalId = null;
            bool isPosted = false;
            if (dtCheck != null && dtCheck.Rows.Count > 0)
            {
                if (dtCheck.Rows[0]["Ledger_Journal_ID"] != DBNull.Value)
                    existingJournalId = Convert.ToInt32(dtCheck.Rows[0]["Ledger_Journal_ID"]);
                if (dtCheck.Rows[0]["Is_Posted"] != DBNull.Value)
                    isPosted = Convert.ToBoolean(dtCheck.Rows[0]["Is_Posted"]);
            }

            if (isPosted)
                throw new InvalidOperationException("الفاتورة مرتبطة بقيد محاسبي مُرحّل؛ يجب فك الترحيل أولاً قبل تعديلها.");

            DataTable dtSettings = await DatabaseHelper.GetTableAsync(
                $"SELECT TOP 1 * FROM {SystemConstants.Tables.Agency_Settings} ORDER BY {SystemConstants.Columns.Agency_ID} ASC",
                null, trans);

            if (dtSettings == null || dtSettings.Rows.Count == 0)
                throw new InvalidOperationException("لم يتم العثور على إعدادات الوكالة في جدول Agency_Settings.");

            DataRow sRow = dtSettings.Rows[0];
            string GetColStr(string col) => dtSettings.Columns.Contains(col) && sRow[col] != DBNull.Value ? sRow[col].ToString().Trim() : string.Empty;

            string tradingAccId = await ValidateAndResolveActiveAccountAsync(GetColStr("Marketer_Trading_Acc_ID"), "حساب المتاجرة", trans);
            if (string.IsNullOrWhiteSpace(tradingAccId))
                throw new InvalidOperationException("يجب تحديد حساب المتاجرة (Marketer_Trading_Acc_ID) وتفعيله في شاشة إعدادات نظام الوكلاء.");

            string agencyDiscAcc = await ValidateAndResolveActiveAccountAsync(GetColStr("Marketer_Agency_Discount_Acc_ID"), "حساب خصم الوكالة", trans);
            string officeDiscAcc = await ValidateAndResolveActiveAccountAsync(GetColStr("Marketer_Office_Discount_Acc_ID"), "حساب خدمات المكتب", trans);
            string otherDiscAcc = await ValidateAndResolveActiveAccountAsync(GetColStr("Marketer_Other_Discount_Acc_ID"), "حساب خصم آخر", trans);
            string zakatAccId = await ValidateAndResolveActiveAccountAsync(GetColStr("Zakat_Acc_ID"), "حساب الزكاة", trans);

            if (agencyDiscountAmount > 0m && string.IsNullOrWhiteSpace(agencyDiscAcc))
                throw new InvalidOperationException("يوجد خصم وكالة في الفاتورة ولم يتم ربط «حساب خصم الوكالة» في شاشة إعدادات نظام الوكلاء.");
            if (zakatAmount > 0m && string.IsNullOrWhiteSpace(zakatAccId))
                throw new InvalidOperationException("يوجد مبلغ زكاة في الفاتورة ولم يتم ربط «حساب الزكاة» في شاشة إعدادات نظام الوكلاء.");
            if (officeDiscountAmount > 0m && string.IsNullOrWhiteSpace(officeDiscAcc))
                throw new InvalidOperationException("يوجد مبلغ خدمات مكتب في الفاتورة ولم يتم ربط «حساب خدمة المكتب» في شاشة إعدادات نظام الوكلاء.");
            if (otherDiscountAmount > 0m && string.IsNullOrWhiteSpace(otherDiscAcc))
                throw new InvalidOperationException("يوجد خصم آخر في الفاتورة ولم يتم ربط «حساب الخصم الآخر» في شاشة إعدادات نظام الوكلاء.");

            object fObj = await DatabaseHelper.ExecuteScalarAsync(
                $"SELECT Acc_ID FROM {SystemConstants.Tables.Suppliers} WHERE LTRIM(RTRIM(Supp_ID)) = @FarmerID",
                new[] { new SqlParameter("@FarmerID", SqlDbType.NVarChar, 100) { Value = farmerId.Trim() } }, trans);

            string farmerAccId = (fObj != null && fObj != DBNull.Value) ? fObj.ToString().Trim() : string.Empty;
            if (string.IsNullOrWhiteSpace(farmerAccId))
                throw new InvalidOperationException("لم يتم العثور على حساب مالي مرتبط بالمزارع في دليل الموردين.");

            farmerAccId = await ValidateAndResolveActiveAccountAsync(farmerAccId, "حساب المزارع", trans);

            decimal agencyR = Math.Round(Math.Max(0m, agencyDiscountAmount), 2, MidpointRounding.AwayFromZero);
            decimal zakatR = Math.Round(Math.Max(0m, zakatAmount), 2, MidpointRounding.AwayFromZero);
            decimal officeR = Math.Round(Math.Max(0m, officeDiscountAmount), 2, MidpointRounding.AwayFromZero);
            decimal otherR = Math.Round(Math.Max(0m, otherDiscountAmount), 2, MidpointRounding.AwayFromZero);
            decimal totalDeductions = Math.Round(agencyR + zakatR + officeR + otherR, 2, MidpointRounding.AwayFromZero);
            decimal baseForEntry = Math.Round(grossAmount, 2, MidpointRounding.AwayFromZero);

            if (totalDeductions > baseForEntry)
                throw new InvalidOperationException("إجمالي الخصومات والزكاة تجاوز إجمالي الفاتورة.");

            decimal finalFarmerCredit = Math.Round(baseForEntry - totalDeductions, 2, MidpointRounding.AwayFromZero);

            int journalId = existingJournalId ?? 0;
            string notesText = $"قيد فاتورة شراء مزارع رقم: {invoiceCode} - مزارع: {farmerId}";
            string refNoText = string.IsNullOrWhiteSpace(invoiceCode) ? invoiceId.ToString() : invoiceCode;
            int localCurId = await GetLocalCurrencyIdAsync(trans);

            if (journalId <= 0)
            {
                object jObj = await DatabaseHelper.ExecuteScalarAsync(@"
                    INSERT INTO dbo.Journal_Entries
                    (Entry_Date, Description, Reference_No, Entry_Type, Is_Posted, Display_Doc_No)
                    VALUES
                    (@Date, @Desc, @RefNo, 1, 0, @DocNo);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    new[]
                    {
                        new SqlParameter("@Date", SqlDbType.DateTime) { Value = invoiceDate },
                        new SqlParameter("@Desc", SqlDbType.NVarChar, 1000) { Value = notesText },
                        new SqlParameter("@RefNo", SqlDbType.NVarChar, 100) { Value = refNoText },
                        new SqlParameter("@DocNo", SqlDbType.NVarChar, 100) { Value = invoiceCode ?? string.Empty }
                    }, trans);

                journalId = Convert.ToInt32(jObj);
            }
            else
            {
                await DatabaseHelper.ExecuteNonQueryAsync(@"
                    UPDATE dbo.Journal_Entries
                    SET Entry_Date = @Date,
                        Description = @Desc,
                        Reference_No = @RefNo,
                        Display_Doc_No = @DocNo
                    WHERE Journal_ID = @JournalID
                      AND ISNULL(Is_Posted, 0) = 0",
                    new[]
                    {
                        new SqlParameter("@JournalID", SqlDbType.Int) { Value = journalId },
                        new SqlParameter("@Date", SqlDbType.DateTime) { Value = invoiceDate },
                        new SqlParameter("@Desc", SqlDbType.NVarChar, 1000) { Value = notesText },
                        new SqlParameter("@RefNo", SqlDbType.NVarChar, 100) { Value = refNoText },
                        new SqlParameter("@DocNo", SqlDbType.NVarChar, 100) { Value = invoiceCode ?? string.Empty }
                    }, trans);

                await DatabaseHelper.ExecuteNonQueryAsync(
                    $"DELETE FROM {SystemConstants.Tables.Journal_Details} WHERE Journal_ID = @JournalID",
                    new[] { new SqlParameter("@JournalID", SqlDbType.Int) { Value = journalId } }, trans);
            }

            var lines = new List<(string AccId, decimal Debit, decimal Credit, string Desc)>
            {
                (tradingAccId, baseForEntry, 0m, $"إجمالي فاتورة مزارع رقم {invoiceCode}")
            };

            if (agencyR > 0m) lines.Add((agencyDiscAcc, 0m, agencyR, $"خصم الوكالة - فاتورة رقم {invoiceCode}"));
            if (zakatR > 0m) lines.Add((zakatAccId, 0m, zakatR, $"الزكاة - فاتورة رقم {invoiceCode}"));
            if (officeR > 0m) lines.Add((officeDiscAcc, 0m, officeR, $"خدمات المكتب - فاتورة رقم {invoiceCode}"));
            if (otherR > 0m) lines.Add((otherDiscAcc, 0m, otherR, $"خصم آخر - فاتورة رقم {invoiceCode}"));
            if (finalFarmerCredit > 0m) lines.Add((farmerAccId, 0m, finalFarmerCredit, $"مستحق للمزارع عن فاتورة رقم {invoiceCode}"));

            decimal sumDebit = 0m, sumCredit = 0m;
            foreach (var l in lines) { sumDebit += l.Debit; sumCredit += l.Credit; }
            if (sumDebit != sumCredit)
                throw new InvalidOperationException($"خلل توازن القيد المحاسبي: المدين ({sumDebit:N2}) لا يساوي الدائن ({sumCredit:N2}).");

            string insertDetailSql = $@"
                INSERT INTO {SystemConstants.Tables.Journal_Details}
                (Journal_ID, Acc_ID, Debit, Credit, Description, Cur_ID, Exchange_Rate)
                VALUES
                (@JournalID, @AccID, @Debit, @Credit, @Desc, @CurID, 1)";

            foreach (var line in lines)
            {
                await DatabaseHelper.ExecuteNonQueryAsync(insertDetailSql, new[]
                {
                    new SqlParameter("@JournalID", SqlDbType.Int) { Value = journalId },
                    new SqlParameter("@AccID", SqlDbType.NVarChar, 200) { Value = line.AccId },
                    CreateDecimalParam("@Debit", line.Debit),
                    CreateDecimalParam("@Credit", line.Credit),
                    new SqlParameter("@Desc", SqlDbType.NVarChar, 500) { Value = line.Desc },
                    new SqlParameter("@CurID", SqlDbType.Int) { Value = localCurId }
                }, trans);
            }

            await DatabaseHelper.ExecuteNonQueryAsync(
                "UPDATE dbo.Farmer_Invoices_Header SET Ledger_Journal_ID = @JournalID WHERE Invoice_ID = @InvoiceID",
                new[]
                {
                    new SqlParameter("@JournalID", SqlDbType.Int) { Value = journalId },
                    new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId }
                }, trans);

            return journalId;
        }

        public async Task<bool> DeleteInvoiceReverseAsync(int invoiceId, int userId, SqlTransaction trans)
        {
            if (trans == null || trans.Connection == null)
                throw new ArgumentNullException(nameof(trans));

            DataTable dtCheck = await DatabaseHelper.GetTableAsync(@"
                SELECT H.Invoice_Code, H.Ledger_Journal_ID, ISNULL(J.Is_Posted, 0) AS Is_Posted
                FROM dbo.Farmer_Invoices_Header H WITH (UPDLOCK, HOLDLOCK)
                LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                WHERE H.Invoice_ID = @InvoiceID
                  AND ISNULL(H.Is_Deleted, 0) = 0",
                new[] { new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId } }, trans);

            if (dtCheck == null || dtCheck.Rows.Count == 0)
                throw new InvalidOperationException("تم حذف هذه الفاتورة مسبقاً من شاشة أخرى.");

            DataRow r = dtCheck.Rows[0];
            bool isPosted = r["Is_Posted"] != DBNull.Value && Convert.ToBoolean(r["Is_Posted"]);
            if (isPosted)
                throw new InvalidOperationException("لا يمكن حذف فاتورة مرتبطة بقيد محاسبي مُرحّل؛ قم بفك الترحيل أولاً.");

            int? linkedJournalId = r["Ledger_Journal_ID"] != DBNull.Value ? (int?)Convert.ToInt32(r["Ledger_Journal_ID"]) : null;

            await ReleaseInvoicedShipmentLinesAsync(invoiceId, trans);

            await DatabaseHelper.ExecuteNonQueryAsync(
                "DELETE FROM dbo.Farmer_Invoices_Details WHERE Invoice_ID = @InvoiceID",
                new[] { new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId } }, trans);

            await DatabaseHelper.ExecuteNonQueryAsync(@"
                UPDATE dbo.Farmer_Invoices_Header
                SET Is_Deleted = 1,
                    Ledger_Journal_ID = NULL,
                    Updated_By = @UserId,
                    Updated_At = GETDATE()
                WHERE Invoice_ID = @InvoiceID
                  AND ISNULL(Is_Deleted, 0) = 0",
                new[]
                {
                    new SqlParameter("@InvoiceID", SqlDbType.Int) { Value = invoiceId },
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = userId > 0 ? (object)userId : DBNull.Value }
                }, trans);

            if (linkedJournalId.HasValue && linkedJournalId.Value > 0)
            {
                await DatabaseHelper.ExecuteNonQueryAsync(
                    $"DELETE FROM {SystemConstants.Tables.Journal_Details} WHERE Journal_ID = @Jid",
                    new[] { new SqlParameter("@Jid", SqlDbType.Int) { Value = linkedJournalId.Value } }, trans);

                await DatabaseHelper.ExecuteNonQueryAsync(
                    "DELETE FROM dbo.Journal_Entries WHERE Journal_ID = @Jid AND ISNULL(Is_Posted, 0) = 0",
                    new[] { new SqlParameter("@Jid", SqlDbType.Int) { Value = linkedJournalId.Value } }, trans);
            }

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
