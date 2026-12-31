using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Models;
using AlRowad_ERP.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public sealed class AuctionBuyerInvoiceRepository
    {
        private readonly AuctionReceiptRepository _receiptRepo = new AuctionReceiptRepository();

        public string GetInvoicesSearchQuery()
        {
            return $@"
                SELECT
                    H.Invoice_ID AS [المعرف],
                    H.Invoice_Code AS [رقم الفاتورة],
                    H.Invoice_Date AS [التاريخ],
                    ISNULL(C.Cust_Name, H.Buyer_ID) AS [المشتري],
                    ISNULL(H.Total_Amount, 0) AS [إجمالي البيع],
                    ISNULL(H.Commission_Amount, 0) AS [وكالة المشتري],
                    ISNULL(H.Extra_Charges, 0) AS [رسوم إضافية],
                    ISNULL(H.Final_Net_Amount, 0) AS [الصافي على المشتري],
                    H.Ledger_Journal_ID AS [رقم القيد],
                    CASE WHEN ISNULL(J.Is_Posted, 0) = 1 THEN N'مرحّل' ELSE N'مسوّدة' END AS [حالة القيد]
                FROM {SystemConstants.Tables.Auction_Buyer_Invoices_Header} H
                LEFT JOIN {SystemConstants.Tables.Customers} C ON RTRIM(H.Buyer_ID) = RTRIM(C.Cust_ID)
                LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                WHERE ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY H.Invoice_ID DESC";
        }

        public async Task<string> GetNextInvoiceCodeAsync(SqlTransaction trans = null)
        {
            object obj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT ISNULL(MAX(TRY_CAST(Invoice_Code AS INT)), 0) + 1
                FROM {SystemConstants.Tables.Auction_Buyer_Invoices_Header} WITH (UPDLOCK, HOLDLOCK)
                WHERE TRY_CAST(Invoice_Code AS INT) IS NOT NULL;",
                null, trans);
            int seq = obj != null && obj != DBNull.Value ? Convert.ToInt32(obj) : 1;
            return seq.ToString();
        }

        public async Task<List<AuctionAvailableSaleLineDto>> GetAvailableSaleLinesAsync(string buyerId, bool auctionBuyersOnly)
        {
            bool hasCols = await _receiptRepo.HasSettlementColumnsAsync();
            string modeSelect = hasCols ? "ISNULL(H.Settlement_Mode, N'AGGREGATED')" : "N'AGGREGATED'";
            string buyerFilter = string.IsNullOrWhiteSpace(buyerId) ? string.Empty : "AND RTRIM(D.Buyer_ID) = @BuyerId";
            string flagFilter = auctionBuyersOnly ? "AND ISNULL(C.Is_Auction_Buyer, 0) = 1" : string.Empty;

            var parameters = new List<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(buyerId))
                parameters.Add(new SqlParameter("@BuyerId", SqlDbType.NVarChar, 20) { Value = buyerId.Trim() });

            DataTable dt = await DatabaseHelper.GetTableAsync($@"
                SELECT D.Detail_ID, D.Receipt_ID, H.Receipt_Code, H.Receipt_Date,
                       {modeSelect} AS Settlement_Mode,
                       ISNULL(D.Is_Settled_To_Farmer, 0) AS Is_Settled_To_Farmer,
                       RTRIM(H.Farmer_ID) AS Farmer_ID, ISNULL(S.Supp_Name, H.Farmer_ID) AS Farmer_Name,
                       RTRIM(D.Buyer_ID) AS Buyer_ID, ISNULL(C.Cust_Name, D.Buyer_ID) AS Buyer_Name,
                       D.Item_ID, ISNULL(I.Item_Name, N'') AS Item_Name,
                       D.Unit_ID, ISNULL(U.Unit_Name, N'') AS Unit_Name,
                       D.Quantity, D.Unit_Price, ISNULL(D.Total_Amount, 0) AS Total_Amount,
                       ISNULL(D.Commission_Amount, 0) AS Commission_Amount,
                       ISNULL(D.Handling_Fee, 0) AS Handling_Fee,
                       ISNULL(D.Net_To_Farmer, 0) AS Net_To_Farmer
                FROM {SystemConstants.Tables.Auction_Sales_Details} D
                INNER JOIN {SystemConstants.Tables.Auction_Receipt_Headers} H ON D.Receipt_ID = H.Receipt_ID
                LEFT JOIN {SystemConstants.Tables.Suppliers} S ON RTRIM(H.Farmer_ID) = RTRIM(S.Supp_ID)
                LEFT JOIN {SystemConstants.Tables.Customers} C ON RTRIM(D.Buyer_ID) = RTRIM(C.Cust_ID)
                LEFT JOIN {SystemConstants.Tables.Items} I ON D.Item_ID = I.Item_ID
                LEFT JOIN {SystemConstants.Tables.Units} U ON D.Unit_ID = U.Unit_ID
                WHERE ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                  AND ISNULL(D.Is_Billed_To_Buyer, 0) = 0
                  {buyerFilter}
                  {flagFilter}
                ORDER BY H.Receipt_Date ASC, D.Detail_ID ASC;", parameters.ToArray());

            var list = new List<AuctionAvailableSaleLineDto>();
            if (dt == null) return list;
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new AuctionAvailableSaleLineDto
                {
                    IsSelected = false,
                    DetailId = Convert.ToInt32(r["Detail_ID"]),
                    ReceiptId = Convert.ToInt32(r["Receipt_ID"]),
                    ReceiptCode = ToStr(r["Receipt_Code"]),
                    ReceiptDate = Convert.ToDateTime(r["Receipt_Date"]),
                    SettlementMode = ToStr(r["Settlement_Mode"], AuctionSettlementModes.Aggregated),
                    IsSettledToFarmer = r["Is_Settled_To_Farmer"] != DBNull.Value && Convert.ToBoolean(r["Is_Settled_To_Farmer"]),
                    FarmerId = ToStr(r["Farmer_ID"]),
                    FarmerName = ToStr(r["Farmer_Name"]),
                    BuyerId = ToStr(r["Buyer_ID"]),
                    BuyerName = ToStr(r["Buyer_Name"]),
                    ItemId = Convert.ToInt32(r["Item_ID"]),
                    ItemName = ToStr(r["Item_Name"]),
                    UnitId = Convert.ToInt32(r["Unit_ID"]),
                    UnitName = ToStr(r["Unit_Name"]),
                    Quantity = ToDec(r["Quantity"]),
                    UnitPrice = ToDec(r["Unit_Price"]),
                    TotalAmount = ToDec(r["Total_Amount"]),
                    CommissionAmount = ToDec(r["Commission_Amount"]),
                    HandlingFee = ToDec(r["Handling_Fee"]),
                    NetToFarmer = ToDec(r["Net_To_Farmer"])
                });
            }
            return list;
        }

        public async Task<AuctionBuyerInvoiceDetailsDto> GetInvoiceDetailsAsync(int invoiceId)
        {
            DataTable dtH = await DatabaseHelper.GetTableAsync($@"
                SELECT H.Invoice_ID, H.Invoice_Code, H.Invoice_Date, RTRIM(H.Buyer_ID) AS Buyer_ID,
                       ISNULL(C.Cust_Name, H.Buyer_ID) AS Buyer_Name,
                       ISNULL(H.Total_Amount, 0) AS Total_Amount,
                       ISNULL(H.Commission_Amount, 0) AS Commission_Amount,
                       ISNULL(H.Extra_Charges, 0) AS Extra_Charges,
                       ISNULL(H.Final_Net_Amount, 0) AS Final_Net_Amount,
                       H.Ledger_Journal_ID, ISNULL(J.Is_Posted, 0) AS Is_Posted,
                       ISNULL(H.Notes, N'') AS Notes,
                       H.RowVersion, H.Created_By, H.Created_At, H.Updated_By, H.Updated_At,
                       ISNULL(UC.Full_Name, UC.Username) AS Created_By_Name,
                       ISNULL(UU.Full_Name, UU.Username) AS Updated_By_Name
                FROM {SystemConstants.Tables.Auction_Buyer_Invoices_Header} H
                LEFT JOIN {SystemConstants.Tables.Customers} C ON RTRIM(H.Buyer_ID) = RTRIM(C.Cust_ID)
                LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                LEFT JOIN dbo.Users UC ON H.Created_By = UC.User_ID
                LEFT JOIN dbo.Users UU ON H.Updated_By = UU.User_ID
                WHERE H.Invoice_ID = @Id AND ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0;",
                new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = invoiceId } });

            if (dtH == null || dtH.Rows.Count == 0)
                return null;

            DataRow h = dtH.Rows[0];
            var dto = new AuctionBuyerInvoiceDetailsDto
            {
                InvoiceId = Convert.ToInt32(h["Invoice_ID"]),
                InvoiceCode = ToStr(h["Invoice_Code"]),
                InvoiceDate = Convert.ToDateTime(h["Invoice_Date"]),
                BuyerId = ToStr(h["Buyer_ID"]),
                BuyerName = ToStr(h["Buyer_Name"]),
                TotalAmount = ToDec(h["Total_Amount"]),
                CommissionAmount = ToDec(h["Commission_Amount"]),
                ExtraCharges = ToDec(h["Extra_Charges"]),
                FinalNetAmount = ToDec(h["Final_Net_Amount"]),
                LedgerJournalId = h["Ledger_Journal_ID"] != DBNull.Value ? (int?)Convert.ToInt32(h["Ledger_Journal_ID"]) : null,
                IsJournalPosted = h["Is_Posted"] != DBNull.Value && Convert.ToBoolean(h["Is_Posted"]),
                Notes = ToStr(h["Notes"]),
                RowVersion = h["RowVersion"] != DBNull.Value ? (byte[])h["RowVersion"] : null,
                CreatedBy = h["Created_By"] != DBNull.Value ? (int?)Convert.ToInt32(h["Created_By"]) : null,
                CreatedByName = ToStr(h["Created_By_Name"]),
                CreatedAt = h["Created_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(h["Created_At"]) : null,
                UpdatedBy = h["Updated_By"] != DBNull.Value ? (int?)Convert.ToInt32(h["Updated_By"]) : null,
                UpdatedByName = ToStr(h["Updated_By_Name"]),
                UpdatedAt = h["Updated_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(h["Updated_At"]) : null
            };

            bool hasCols = await _receiptRepo.HasSettlementColumnsAsync();
            string modeSelect = hasCols ? "ISNULL(RH.Settlement_Mode, N'AGGREGATED')" : "N'AGGREGATED'";

            DataTable dtD = await DatabaseHelper.GetTableAsync($@"
                SELECT D.Detail_ID, D.Invoice_ID, D.Source_Auction_Detail_ID, D.Source_Receipt_ID,
                       ISNULL(RH.Receipt_Code, N'') AS Receipt_Code,
                       D.Item_ID, ISNULL(I.Item_Name, N'') AS Item_Name,
                       D.Unit_ID, ISNULL(U.Unit_Name, N'') AS Unit_Name,
                       D.Quantity, D.Unit_Price, D.Total_Amount,
                       RTRIM(D.Farmer_ID) AS Farmer_ID, ISNULL(S.Supp_Name, D.Farmer_ID) AS Farmer_Name,
                       ISNULL(AD.Commission_Amount, 0) AS Commission_Amount,
                       ISNULL(AD.Handling_Fee, 0) AS Handling_Fee,
                       ISNULL(AD.Net_To_Farmer, 0) AS Net_To_Farmer,
                       {modeSelect} AS Settlement_Mode,
                       ISNULL(AD.Is_Settled_To_Farmer, 0) AS Is_Settled_To_Farmer
                FROM {SystemConstants.Tables.Auction_Buyer_Invoices_Details} D
                LEFT JOIN {SystemConstants.Tables.Auction_Receipt_Headers} RH ON D.Source_Receipt_ID = RH.Receipt_ID
                LEFT JOIN {SystemConstants.Tables.Auction_Sales_Details} AD ON D.Source_Auction_Detail_ID = AD.Detail_ID
                LEFT JOIN {SystemConstants.Tables.Items} I ON D.Item_ID = I.Item_ID
                LEFT JOIN {SystemConstants.Tables.Units} U ON D.Unit_ID = U.Unit_ID
                LEFT JOIN {SystemConstants.Tables.Suppliers} S ON RTRIM(D.Farmer_ID) = RTRIM(S.Supp_ID)
                WHERE D.Invoice_ID = @Id
                ORDER BY D.Detail_ID ASC;",
                new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = invoiceId } });

            if (dtD != null)
            {
                foreach (DataRow r in dtD.Rows)
                {
                    dto.Details.Add(new AuctionBuyerInvoiceDetailDto
                    {
                        DetailId = Convert.ToInt32(r["Detail_ID"]),
                        InvoiceId = Convert.ToInt32(r["Invoice_ID"]),
                        SourceAuctionDetailId = Convert.ToInt32(r["Source_Auction_Detail_ID"]),
                        SourceReceiptId = Convert.ToInt32(r["Source_Receipt_ID"]),
                        ReceiptCode = ToStr(r["Receipt_Code"]),
                        ItemId = Convert.ToInt32(r["Item_ID"]),
                        ItemName = ToStr(r["Item_Name"]),
                        UnitId = Convert.ToInt32(r["Unit_ID"]),
                        UnitName = ToStr(r["Unit_Name"]),
                        Quantity = ToDec(r["Quantity"]),
                        UnitPrice = ToDec(r["Unit_Price"]),
                        TotalAmount = ToDec(r["Total_Amount"]),
                        FarmerId = ToStr(r["Farmer_ID"]),
                        FarmerName = ToStr(r["Farmer_Name"]),
                        CommissionAmount = ToDec(r["Commission_Amount"]),
                        HandlingFee = ToDec(r["Handling_Fee"]),
                        NetToFarmer = ToDec(r["Net_To_Farmer"]),
                        SettlementMode = ToStr(r["Settlement_Mode"], AuctionSettlementModes.Aggregated),
                        IsSettledToFarmer = r["Is_Settled_To_Farmer"] != DBNull.Value && Convert.ToBoolean(r["Is_Settled_To_Farmer"])
                    });
                }
            }

            return dto;
        }

        public async Task<(int InvoiceId, string InvoiceCode, int JournalId)> SaveInvoiceTransactionAsync(
            AuctionBuyerInvoiceSaveModel model,
            bool isNew,
            SqlTransaction trans)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));

            string buyerId = model.BuyerId?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(buyerId))
                throw new InvalidOperationException("يجب اختيار المشتري أولاً.");
            if (model.Details == null || model.Details.Count == 0)
                throw new InvalidOperationException("يجب اختيار سطر حراج واحد على الأقل للتجميع.");

            var sourceIds = model.Details.Select(d => d.SourceAuctionDetailId).ToList();
            if (sourceIds.Any(id => id <= 0) || sourceIds.Distinct().Count() != sourceIds.Count)
                throw new InvalidOperationException("توجد سطور مكررة أو غير صالحة داخل فاتورة تجميع الحراجات.");

            int invoiceId = model.InvoiceId;
            int? existingJournalId = null;

            if (!isNew)
            {
                DataTable dtCur = await DatabaseHelper.GetTableAsync($@"
                    SELECT H.Invoice_Code, H.RowVersion, H.Ledger_Journal_ID, ISNULL(J.Is_Posted, 0) AS Is_Posted
                    FROM {SystemConstants.Tables.Auction_Buyer_Invoices_Header} H WITH (UPDLOCK, HOLDLOCK)
                    LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                    WHERE H.Invoice_ID = @Id AND ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0;",
                    new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = invoiceId } }, trans);

                if (dtCur == null || dtCur.Rows.Count == 0)
                    throw new InvalidOperationException("الفاتورة غير موجودة أو محذوفة مسبقاً.");

                byte[] liveRv = dtCur.Rows[0]["RowVersion"] != DBNull.Value ? (byte[])dtCur.Rows[0]["RowVersion"] : null;
                if (model.RowVersion != null && !RowVersionsEqual(model.RowVersion, liveRv))
                    throw new InvalidOperationException("تضارب تزامن: تم تعديل الفاتورة من مستخدم آخر.");
                if (Convert.ToBoolean(dtCur.Rows[0]["Is_Posted"]))
                    throw new InvalidOperationException("لا يمكن تعديل فاتورة مرتبطة بقيد مُرحّل. فك الترحيل أولاً.");

                existingJournalId = dtCur.Rows[0]["Ledger_Journal_ID"] != DBNull.Value ? (int?)Convert.ToInt32(dtCur.Rows[0]["Ledger_Journal_ID"]) : null;

                // تحرير السطور السابقة داخل نفس المعاملة قبل إعادة ربط السطور المحددة
                await DatabaseHelper.ExecuteNonQueryAsync($@"
                    UPDATE {SystemConstants.Tables.Auction_Sales_Details}
                    SET Is_Billed_To_Buyer = 0, Buyer_Invoice_ID = NULL
                    WHERE Buyer_Invoice_ID = @Id;",
                    new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = invoiceId } }, trans);
                await DatabaseHelper.ExecuteNonQueryAsync(
                    $"DELETE FROM {SystemConstants.Tables.Auction_Buyer_Invoices_Details} WHERE Invoice_ID = @Id;",
                    new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = invoiceId } }, trans);
            }

            bool hasCols = await _receiptRepo.HasSettlementColumnsAsync(trans);
            string modeSelect = hasCols ? "ISNULL(RH.Settlement_Mode, N'AGGREGATED')" : "N'AGGREGATED'";

            var lockedLines = new List<AuctionBuyerInvoiceDetailDto>();
            var farmerJournalInputs = new List<(string FarmerAccId, decimal NetToFarmer, decimal CommissionAmount, decimal HandlingFee)>();
            var modesSeen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            decimal totalGross = 0m;
            decimal totalQty = 0m;
            foreach (int srcId in sourceIds)
            {
                DataTable dtSrc = await DatabaseHelper.GetTableAsync($@"
                    SELECT D.Detail_ID, D.Receipt_ID, D.Item_ID, D.Unit_ID, RTRIM(D.Buyer_ID) AS Buyer_ID,
                           D.Quantity, D.Unit_Price, ISNULL(D.Total_Amount, 0) AS Total_Amount,
                           ISNULL(D.Commission_Amount, 0) AS Commission_Amount,
                           ISNULL(D.Handling_Fee, 0) AS Handling_Fee,
                           ISNULL(D.Net_To_Farmer, 0) AS Net_To_Farmer,
                           ISNULL(D.Is_Billed_To_Buyer, 0) AS Is_Billed_To_Buyer,
                           ISNULL(D.Is_Settled_To_Farmer, 0) AS Is_Settled_To_Farmer,
                           RTRIM(RH.Farmer_ID) AS Farmer_ID, ISNULL(S.Acc_ID, N'') AS Farmer_Acc_ID,
                           {modeSelect} AS Settlement_Mode
                    FROM {SystemConstants.Tables.Auction_Sales_Details} D WITH (UPDLOCK, HOLDLOCK)
                    INNER JOIN {SystemConstants.Tables.Auction_Receipt_Headers} RH ON D.Receipt_ID = RH.Receipt_ID
                    LEFT JOIN {SystemConstants.Tables.Suppliers} S ON RTRIM(RH.Farmer_ID) = RTRIM(S.Supp_ID)
                    WHERE D.Detail_ID = @DetailId AND ISNULL(RH.{SystemConstants.Columns.Is_Deleted}, 0) = 0;",
                    new[] { new SqlParameter("@DetailId", SqlDbType.Int) { Value = srcId } }, trans);

                if (dtSrc == null || dtSrc.Rows.Count == 0)
                    throw new InvalidOperationException($"سطر الحراج رقم ({srcId}) غير موجود أو حُذف رأسه.");

                DataRow r = dtSrc.Rows[0];
                if (Convert.ToBoolean(r["Is_Billed_To_Buyer"]))
                    throw new InvalidOperationException($"سطر الحراج رقم ({srcId}) تم تجميعه مسبقاً في فاتورة مشتري أخرى.");
                if (!string.Equals(ToStr(r["Buyer_ID"]), buyerId, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"سطر الحراج رقم ({srcId}) يخص مشترياً مختلفاً ولا يمكن دمجه في نفس الفاتورة.");

                string lineMode = AuctionSettlementModes.Separate;
                bool settled = Convert.ToBoolean(r["Is_Settled_To_Farmer"]);

                decimal lineQty = ToDec(r["Quantity"]);
                decimal lineTotal = Math.Round(ToDec(r["Total_Amount"]), 2, MidpointRounding.AwayFromZero);
                decimal lineComm = Math.Round(ToDec(r["Commission_Amount"]), 2, MidpointRounding.AwayFromZero);
                decimal lineHand = Math.Round(ToDec(r["Handling_Fee"]), 2, MidpointRounding.AwayFromZero);
                decimal lineNet = Math.Round(ToDec(r["Net_To_Farmer"]), 2, MidpointRounding.AwayFromZero);
                totalQty += lineQty;
                totalGross += lineTotal;

                lockedLines.Add(new AuctionBuyerInvoiceDetailDto
                {
                    SourceAuctionDetailId = srcId,
                    SourceReceiptId = Convert.ToInt32(r["Receipt_ID"]),
                    ItemId = Convert.ToInt32(r["Item_ID"]),
                    UnitId = Convert.ToInt32(r["Unit_ID"]),
                    Quantity = lineQty,
                    UnitPrice = ToDec(r["Unit_Price"]),
                    TotalAmount = lineTotal,
                    FarmerId = ToStr(r["Farmer_ID"]),
                    CommissionAmount = lineComm,
                    HandlingFee = lineHand,
                    NetToFarmer = lineNet,
                    SettlementMode = lineMode,
                    IsSettledToFarmer = settled
                });
            }

            string activeMode = AuctionSettlementModes.Separate;
            var defaults = await _receiptRepo.GetAuctionPolicyDefaultsAsync(trans);
            var totals = AuctionPricingEngine.CalculateBuyerTotals(
                totalGross,
                model.ExtraCharges,
                defaults,
                overrideBuyerFee: defaults.AllowOverrideInInvoice,
                manualBuyerFee: model.CommissionAmount,
                totalQuantity: totalQty);

            object buyerAccObj = await DatabaseHelper.ExecuteScalarAsync(
                $"SELECT Acc_ID FROM {SystemConstants.Tables.Customers} WHERE RTRIM(Cust_ID) = @BuyerId AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0;",
                new[] { new SqlParameter("@BuyerId", SqlDbType.NVarChar, 20) { Value = buyerId } }, trans);
            string buyerAccId = ToStr(buyerAccObj);

            string cleanCode = model.InvoiceCode?.Trim() ?? string.Empty;
            if (isNew && string.IsNullOrWhiteSpace(cleanCode))
                cleanCode = await GetNextInvoiceCodeAsync(trans);

            var journalLines = AuctionPricingEngine.BuildSeparateBuyerJournalLines(
                cleanCode, buyerAccId, defaults.ClearingAccId,
                totals.TotalAmount, totals.BuyerFeeAmount, totals.ExtraCharges, defaults.BuyerFeeAccId);

            string cleanNotes = (model.Notes?.Trim() ?? string.Empty);
            if (cleanNotes.Length > 300) cleanNotes = cleanNotes.Substring(0, 300);

            int journalId = existingJournalId ?? 0;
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
                        new SqlParameter("@Date", SqlDbType.DateTime) { Value = model.InvoiceDate },
                        new SqlParameter("@Desc", SqlDbType.NVarChar, 500) { Value = $"قيد فاتورة تجميع حراجات رقم {cleanCode}" },
                        new SqlParameter("@RefNo", SqlDbType.NVarChar, 50) { Value = cleanCode },
                        new SqlParameter("@DocNo", SqlDbType.NVarChar, 50) { Value = cleanCode }
                    }, trans);
                journalId = Convert.ToInt32(jObj);
            }
            else
            {
                await DatabaseHelper.ExecuteNonQueryAsync(@"
                    UPDATE dbo.Journal_Entries
                    SET Entry_Date = @Date, Description = @Desc, Reference_No = @RefNo, Display_Doc_No = @DocNo
                    WHERE Journal_ID = @JId AND ISNULL(Is_Posted, 0) = 0;",
                    new[]
                    {
                        new SqlParameter("@JId", SqlDbType.Int) { Value = journalId },
                        new SqlParameter("@Date", SqlDbType.DateTime) { Value = model.InvoiceDate },
                        new SqlParameter("@Desc", SqlDbType.NVarChar, 500) { Value = $"قيد فاتورة تجميع حراجات رقم {cleanCode}" },
                        new SqlParameter("@RefNo", SqlDbType.NVarChar, 50) { Value = cleanCode },
                        new SqlParameter("@DocNo", SqlDbType.NVarChar, 50) { Value = cleanCode }
                    }, trans);
                await DatabaseHelper.ExecuteNonQueryAsync(
                    $"DELETE FROM {SystemConstants.Tables.Journal_Details} WHERE Journal_ID = @JId;",
                    new[] { new SqlParameter("@JId", SqlDbType.Int) { Value = journalId } }, trans);
            }

            foreach (var jl in journalLines)
            {
                await DatabaseHelper.ExecuteNonQueryAsync($@"
                    INSERT INTO {SystemConstants.Tables.Journal_Details}
                        (Journal_ID, Acc_ID, Debit, Credit, Description, Cur_ID, Exchange_Rate, Foreign_Debit, Foreign_Credit)
                    VALUES
                        (@JId, @AccId, @Debit, @Credit, @Desc, @CurId, 1.0000, @Debit, @Credit);",
                    new[]
                    {
                        new SqlParameter("@JId", SqlDbType.Int) { Value = journalId },
                        new SqlParameter("@AccId", SqlDbType.NVarChar, 100) { Value = jl.AccountId },
                        new SqlParameter("@Debit", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = jl.Debit },
                        new SqlParameter("@Credit", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = jl.Credit },
                        new SqlParameter("@Desc", SqlDbType.NVarChar, 250) { Value = jl.Description },
                        new SqlParameter("@CurId", SqlDbType.Int) { Value = localCurId }
                    }, trans);
            }

            if (isNew)
            {
                object idObj = await DatabaseHelper.ExecuteScalarAsync($@"
                    INSERT INTO {SystemConstants.Tables.Auction_Buyer_Invoices_Header}
                        (Invoice_Code, Invoice_Date, Buyer_ID, Total_Amount, Commission_Amount, Extra_Charges,
                         Final_Net_Amount, Ledger_Journal_ID, Notes, Created_By, Created_At, Is_Deleted)
                    VALUES
                        (@Code, @Date, @BuyerId, @Total, @Comm, @Extra,
                         @Final, @JId, @Notes, @UserId, GETDATE(), 0);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    new[]
                    {
                        new SqlParameter("@Code", SqlDbType.NVarChar, 30) { Value = cleanCode },
                        new SqlParameter("@Date", SqlDbType.DateTime) { Value = model.InvoiceDate },
                        new SqlParameter("@BuyerId", SqlDbType.NVarChar, 20) { Value = buyerId },
                        CreateDecParam("@Total", totals.TotalAmount),
                        CreateDecParam("@Comm", totals.BuyerFeeAmount),
                        CreateDecParam("@Extra", totals.ExtraCharges),
                        CreateDecParam("@Final", totals.FinalNetAmount),
                        new SqlParameter("@JId", SqlDbType.Int) { Value = journalId },
                        new SqlParameter("@Notes", SqlDbType.NVarChar, 300) { Value = ToDbStr(cleanNotes) },
                        new SqlParameter("@UserId", SqlDbType.Int) { Value = model.UserId > 0 ? (object)model.UserId : DBNull.Value }
                    }, trans);
                invoiceId = Convert.ToInt32(idObj);
            }
            else
            {
                await DatabaseHelper.ExecuteNonQueryAsync($@"
                    UPDATE {SystemConstants.Tables.Auction_Buyer_Invoices_Header}
                    SET Invoice_Date = @Date, Buyer_ID = @BuyerId, Total_Amount = @Total, Commission_Amount = @Comm,
                        Extra_Charges = @Extra, Final_Net_Amount = @Final, Ledger_Journal_ID = @JId,
                        Notes = @Notes, Updated_By = @UserId, Updated_At = GETDATE()
                    WHERE Invoice_ID = @Id;",
                    new[]
                    {
                        new SqlParameter("@Id", SqlDbType.Int) { Value = invoiceId },
                        new SqlParameter("@Date", SqlDbType.DateTime) { Value = model.InvoiceDate },
                        new SqlParameter("@BuyerId", SqlDbType.NVarChar, 20) { Value = buyerId },
                        CreateDecParam("@Total", totals.TotalAmount),
                        CreateDecParam("@Comm", totals.BuyerFeeAmount),
                        CreateDecParam("@Extra", totals.ExtraCharges),
                        CreateDecParam("@Final", totals.FinalNetAmount),
                        new SqlParameter("@JId", SqlDbType.Int) { Value = journalId },
                        new SqlParameter("@Notes", SqlDbType.NVarChar, 300) { Value = ToDbStr(cleanNotes) },
                        new SqlParameter("@UserId", SqlDbType.Int) { Value = model.UserId > 0 ? (object)model.UserId : DBNull.Value }
                    }, trans);
            }

            foreach (var d in lockedLines)
            {
                await DatabaseHelper.ExecuteNonQueryAsync($@"
                    INSERT INTO {SystemConstants.Tables.Auction_Buyer_Invoices_Details}
                        (Invoice_ID, Source_Auction_Detail_ID, Source_Receipt_ID, Item_ID, Unit_ID,
                         Quantity, Unit_Price, Total_Amount, Farmer_ID)
                    VALUES
                        (@InvId, @SrcDetailId, @SrcReceiptId, @ItemId, @UnitId,
                         @Qty, @Price, @Total, @FarmerId);",
                    new[]
                    {
                        new SqlParameter("@InvId", SqlDbType.Int) { Value = invoiceId },
                        new SqlParameter("@SrcDetailId", SqlDbType.Int) { Value = d.SourceAuctionDetailId },
                        new SqlParameter("@SrcReceiptId", SqlDbType.Int) { Value = d.SourceReceiptId },
                        new SqlParameter("@ItemId", SqlDbType.Int) { Value = d.ItemId },
                        new SqlParameter("@UnitId", SqlDbType.Int) { Value = d.UnitId },
                        CreateDecParam("@Qty", d.Quantity),
                        CreateDecParam("@Price", d.UnitPrice),
                        CreateDecParam("@Total", d.TotalAmount),
                        new SqlParameter("@FarmerId", SqlDbType.NVarChar, 50) { Value = d.FarmerId }
                    }, trans);

                await DatabaseHelper.ExecuteNonQueryAsync($@"
                    UPDATE {SystemConstants.Tables.Auction_Sales_Details}
                    SET Is_Billed_To_Buyer = 1, Buyer_Invoice_ID = @InvId
                    WHERE Detail_ID = @SrcDetailId;",
                    new[]
                    {
                        new SqlParameter("@InvId", SqlDbType.Int) { Value = invoiceId },
                        new SqlParameter("@SrcDetailId", SqlDbType.Int) { Value = d.SourceAuctionDetailId }
                    }, trans);
            }

            DatabaseHelper.LogAuditTransaction(
                trans,
                SystemConstants.Tables.Auction_Buyer_Invoices_Header,
                invoiceId.ToString(),
                isNew ? "INSERT" : "UPDATE",
                string.Empty,
                $"Code={cleanCode}; Buyer={buyerId}; Mode={activeMode}; Total={totals.TotalAmount:N2}; BuyerFee={totals.BuyerFeeAmount:N2}; Extra={totals.ExtraCharges:N2}; Final={totals.FinalNetAmount:N2}; Journal={journalId}",
                "حفظ فاتورة تجميع حراجات مع قيد مسوّدة (Is_Posted=0)",
                model.UserId > 0 ? (int?)model.UserId : null);

            return (invoiceId, cleanCode, journalId);
        }

        public async Task SoftDeleteInvoiceTransactionAsync(int invoiceId, byte[] expectedRowVersion, int userId, SqlTransaction trans)
        {
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));

            DataTable dt = await DatabaseHelper.GetTableAsync($@"
                SELECT H.Invoice_Code, H.RowVersion, H.Ledger_Journal_ID, ISNULL(J.Is_Posted, 0) AS Is_Posted
                FROM {SystemConstants.Tables.Auction_Buyer_Invoices_Header} H WITH (UPDLOCK, HOLDLOCK)
                LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                WHERE H.Invoice_ID = @Id AND ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0;",
                new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = invoiceId } }, trans);

            if (dt == null || dt.Rows.Count == 0)
                throw new InvalidOperationException("فاتورة التجميع غير موجودة أو محذوفة مسبقاً.");

            byte[] liveRv = dt.Rows[0]["RowVersion"] != DBNull.Value ? (byte[])dt.Rows[0]["RowVersion"] : null;
            if (expectedRowVersion != null && !RowVersionsEqual(expectedRowVersion, liveRv))
                throw new InvalidOperationException("تضارب تزامن: تم تعديل الفاتورة من مستخدم آخر.");
            if (Convert.ToBoolean(dt.Rows[0]["Is_Posted"]))
                throw new InvalidOperationException("لا يمكن حذف فاتورة مرتبطة بقيد مُرحّل. فك الترحيل أولاً.");

            int? journalId = dt.Rows[0]["Ledger_Journal_ID"] != DBNull.Value ? (int?)Convert.ToInt32(dt.Rows[0]["Ledger_Journal_ID"]) : null;

            await DatabaseHelper.ExecuteNonQueryAsync($@"
                UPDATE {SystemConstants.Tables.Auction_Sales_Details}
                SET Is_Billed_To_Buyer = 0, Buyer_Invoice_ID = NULL
                WHERE Buyer_Invoice_ID = @Id;",
                new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = invoiceId } }, trans);

            await DatabaseHelper.ExecuteNonQueryAsync($@"
                UPDATE {SystemConstants.Tables.Auction_Buyer_Invoices_Header}
                SET Is_Deleted = 1, Ledger_Journal_ID = NULL, Updated_By = @UserId, Updated_At = GETDATE()
                WHERE Invoice_ID = @Id;",
                new[]
                {
                    new SqlParameter("@Id", SqlDbType.Int) { Value = invoiceId },
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = userId > 0 ? (object)userId : DBNull.Value }
                }, trans);

            if (journalId.HasValue && journalId.Value > 0)
            {
                await DatabaseHelper.ExecuteNonQueryAsync(
                    $"DELETE FROM {SystemConstants.Tables.Journal_Details} WHERE Journal_ID = @JId;",
                    new[] { new SqlParameter("@JId", SqlDbType.Int) { Value = journalId.Value } }, trans);
                await DatabaseHelper.ExecuteNonQueryAsync(
                    "DELETE FROM dbo.Journal_Entries WHERE Journal_ID = @JId AND ISNULL(Is_Posted, 0) = 0;",
                    new[] { new SqlParameter("@JId", SqlDbType.Int) { Value = journalId.Value } }, trans);
            }

            DatabaseHelper.LogAuditTransaction(
                trans,
                SystemConstants.Tables.Auction_Buyer_Invoices_Header,
                invoiceId.ToString(),
                "SOFT_DELETE",
                $"Code={ToStr(dt.Rows[0]["Invoice_Code"])}; Journal={journalId}",
                "Is_Deleted=1",
                "حذف منطقي لفاتورة تجميع حراجات وإعادة فتح سطور البيع",
                userId > 0 ? (int?)userId : null);
        }

        private static async Task<int> GetLocalCurrencyIdAsync(SqlTransaction trans)
        {
            object res = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT TOP 1 Cur_ID FROM {SystemConstants.Tables.Currencies}
                WHERE ISNULL(Is_Deleted, 0) = 0 AND ISNULL(Is_Local_Currency, 0) = 1
                ORDER BY Cur_ID ASC;", null, trans);
            return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 1;
        }

        private static SqlParameter CreateDecParam(string name, decimal val) =>
            new SqlParameter(name, SqlDbType.Decimal) { Precision = 18, Scale = 4, Value = val };

        private static object ToDbStr(string s) =>
            string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();

        private static string ToStr(object o, string fallback = "") =>
            o == null || o == DBNull.Value ? fallback : o.ToString().Trim();

        private static decimal ToDec(object o) =>
            o == null || o == DBNull.Value ? 0m : Convert.ToDecimal(o);

        public async Task<List<AuctionBuyerInvoiceReportDto>> GetInvoiceReportDataAsync(int invoiceId)
        {
            var dto = await GetInvoiceDetailsAsync(invoiceId);
            if (dto == null || dto.Details == null || dto.Details.Count == 0)
                return new List<AuctionBuyerInvoiceReportDto>();

            string words = CurrencyTafqeetHelper.ConvertToWords(dto.FinalNetAmount);
            var rows = new List<AuctionBuyerInvoiceReportDto>(dto.Details.Count);
            int lineNo = 1;
            foreach (var d in dto.Details)
            {
                rows.Add(new AuctionBuyerInvoiceReportDto
                {
                    Invoice_ID = dto.InvoiceId,
                    Invoice_Code = dto.InvoiceCode ?? string.Empty,
                    Invoice_Date = dto.InvoiceDate,
                    Buyer_ID = dto.BuyerId ?? string.Empty,
                    Buyer_Name = dto.BuyerName ?? string.Empty,
                    Ledger_Journal_ID = dto.LedgerJournalId,
                    Header_Notes = dto.Notes ?? string.Empty,
                    Buyer_Fee_Amount = dto.CommissionAmount,
                    Extra_Charges = dto.ExtraCharges,
                    Final_Net_Amount = dto.FinalNetAmount,
                    Final_Net_Words = words,
                    Created_By = dto.CreatedByName ?? string.Empty,
                    Created_At = dto.CreatedAt,
                    Updated_By = dto.UpdatedByName ?? string.Empty,
                    Updated_At = dto.UpdatedAt,
                    Line_No = lineNo++,
                    Receipt_Code = d.ReceiptCode ?? string.Empty,
                    Receipt_Date = dto.InvoiceDate,
                    Farmer_Name = d.FarmerName ?? string.Empty,
                    Item_Name = d.ItemName ?? string.Empty,
                    Unit_Name = d.UnitName ?? string.Empty,
                    Quantity = d.Quantity,
                    Unit_Price = d.UnitPrice,
                    Total_Amount = d.TotalAmount
                });
            }
            return rows;
        }

        private static bool RowVersionsEqual(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
                if (a[i] != b[i]) return false;
            return true;
        }
    }
}
