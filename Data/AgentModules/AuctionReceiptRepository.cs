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
    public sealed class AuctionReceiptRepository
    {
        public string GetReceiptsSearchQuery()
        {
            return $@"
                SELECT
                    H.Receipt_ID AS [المعرف],
                    H.Receipt_Code AS [رقم الحراج],
                    H.Receipt_Date AS [التاريخ],
                    ISNULL(S.Supp_Name, H.Farmer_ID) AS [المزارع],
                    ISNULL(H.Total_Gross_Amount, 0) AS [إجمالي البيع],
                    ISNULL(H.Total_Commission_Amount, 0) AS [وكالة الرعوي],
                    ISNULL(H.Total_Handling_Fee, 0) AS [الخصم الإضافي],
                    ISNULL(H.Net_Payable_To_Farmer, 0) AS [صافي المزارع],
                    CASE WHEN ISNULL(H.Is_Settled, 0) = 1 THEN N'مسوّى' ELSE N'غير مسوّى' END AS [الحالة]
                FROM {SystemConstants.Tables.Auction_Receipt_Headers} H
                LEFT JOIN {SystemConstants.Tables.Suppliers} S ON RTRIM(H.Farmer_ID) = RTRIM(S.Supp_ID)
                WHERE ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY H.Receipt_ID DESC";
        }

        public async Task<bool> HasSettlementColumnsAsync(SqlTransaction trans = null)
        {
            object res = await DatabaseHelper.ExecuteScalarAsync(
                @"SELECT CASE
                    WHEN COL_LENGTH(N'dbo.Auction_Receipt_Headers', N'Ledger_Journal_ID') IS NOT NULL
                     AND COL_LENGTH(N'dbo.Auction_Receipt_Headers', N'Settlement_Mode') IS NOT NULL
                     AND COL_LENGTH(N'dbo.Agency_Settings', N'Auction_Clearing_Acc_ID') IS NOT NULL
                    THEN 1 ELSE 0 END;",
                null, trans);
            return res != null && res != DBNull.Value && Convert.ToInt32(res) == 1;
        }

        public async Task<bool> HasZakatColumnsAsync(SqlTransaction trans = null)
        {
            object res = await DatabaseHelper.ExecuteScalarAsync(
                @"SELECT CASE
                    WHEN COL_LENGTH(N'dbo.Auction_Receipt_Headers', N'Total_Zakat_Amount') IS NOT NULL
                     AND COL_LENGTH(N'dbo.Auction_Sales_Details', N'Zakat_Amount') IS NOT NULL
                    THEN 1 ELSE 0 END;",
                null, trans);
            return res != null && res != DBNull.Value && Convert.ToInt32(res) == 1;
        }

        public async Task<AuctionPolicyDefaultsDto> GetAuctionPolicyDefaultsAsync(SqlTransaction trans = null)
        {
            bool hasClearing = await HasSettlementColumnsAsync(trans);
            string clearingSelect = hasClearing
                ? "ISNULL(Auction_Clearing_Acc_ID, N'') AS Auction_Clearing_Acc_ID"
                : "N'' AS Auction_Clearing_Acc_ID";

            DataTable dt = await DatabaseHelper.GetTableAsync($@"
                SELECT TOP 1
                    ISNULL(Farmer_Commission_Percent, ISNULL(Default_Farmer_Commission, 0)) AS Farmer_Commission_Value,
                    ISNULL(Farmer_Commission_Type, N'PERCENT') AS Farmer_Commission_Type,
                    ISNULL(Acc_Farmer_Commission, ISNULL(Commission_Income_Account_ID, N'')) AS Farmer_Commission_Acc_ID,
                    ISNULL(Buyer_Fee_Per_Package, ISNULL(Default_Buyer_Commission, 0)) AS Buyer_Fee_Value,
                    ISNULL(Buyer_Fee_Type, N'FIXED') AS Buyer_Fee_Type,
                    ISNULL(Acc_Buyer_Fee, N'') AS Buyer_Fee_Acc_ID,
                    ISNULL(Office_Service_Fee, ISNULL(Default_Handling_Fee, 0)) AS Handling_Fee_Value,
                    ISNULL(Office_Service_Fee_Type, N'FIXED') AS Handling_Fee_Type,
                    ISNULL(Acc_Additional_Discount, ISNULL(Handling_Payable_Account_ID, N'')) AS Handling_Fee_Acc_ID,
                    ISNULL(Zakat_Percent, 0) AS Zakat_Value,
                    ISNULL(Zakat_Type, N'PERCENT') AS Zakat_Type,
                    ISNULL(Zakat_Acc_ID, N'') AS Zakat_Acc_ID,
                    ISNULL(Allow_Override_In_Invoice, 0) AS Allow_Override_In_Invoice,
                    {clearingSelect}
                FROM {SystemConstants.Tables.Agency_Settings}
                ORDER BY {SystemConstants.Columns.Agency_ID} ASC;", null, trans);

            if (dt == null || dt.Rows.Count == 0)
                return new AuctionPolicyDefaultsDto();

            DataRow r = dt.Rows[0];
            return new AuctionPolicyDefaultsDto
            {
                FarmerCommissionValue = ToDec(r["Farmer_Commission_Value"]),
                FarmerCommissionType = ToStr(r["Farmer_Commission_Type"], "PERCENT"),
                FarmerCommissionAccId = ToStr(r["Farmer_Commission_Acc_ID"]),
                BuyerFeeValue = ToDec(r["Buyer_Fee_Value"]),
                BuyerFeeType = ToStr(r["Buyer_Fee_Type"], "FIXED"),
                BuyerFeeAccId = ToStr(r["Buyer_Fee_Acc_ID"]),
                HandlingFeeValue = ToDec(r["Handling_Fee_Value"]),
                HandlingFeeType = ToStr(r["Handling_Fee_Type"], "FIXED"),
                HandlingFeeAccId = ToStr(r["Handling_Fee_Acc_ID"]),
                ZakatValue = ToDec(r["Zakat_Value"]),
                ZakatType = ToStr(r["Zakat_Type"], "PERCENT"),
                ZakatAccId = ToStr(r["Zakat_Acc_ID"]),
                AllowOverrideInInvoice = r["Allow_Override_In_Invoice"] != DBNull.Value && Convert.ToBoolean(r["Allow_Override_In_Invoice"]),
                ClearingAccId = ToStr(r["Auction_Clearing_Acc_ID"])
            };
        }

        public async Task<List<CodeNameLookupDto>> GetFarmersLookupAsync()
        {
            DataTable dt = await DatabaseHelper.GetTableAsync($@"
                SELECT RTRIM(Supp_ID) AS Code, Supp_Name AS Name
                FROM {SystemConstants.Tables.Suppliers}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY Supp_Name;");
            return MapCodeName(dt);
        }

        public async Task<List<CodeNameLookupDto>> GetBuyersLookupAsync(bool auctionBuyersOnly)
        {
            string filter = auctionBuyersOnly ? "AND ISNULL(Is_Auction_Buyer, 0) = 1" : string.Empty;
            DataTable dt = await DatabaseHelper.GetTableAsync($@"
                SELECT RTRIM(Cust_ID) AS Code, Cust_Name AS Name
                FROM {SystemConstants.Tables.Customers}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                  {filter}
                ORDER BY Cust_Name;");
            return MapCodeName(dt);
        }

        public async Task<List<IntNameLookupDto>> GetItemsLookupAsync()
        {
            DataTable dt = await DatabaseHelper.GetTableAsync($@"
                SELECT Item_ID AS Id, Item_Name AS Name
                FROM {SystemConstants.Tables.Items}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY Item_Name;");
            return MapIntName(dt);
        }

        public async Task<List<IntNameLookupDto>> GetUnitsLookupAsync()
        {
            DataTable dt = await DatabaseHelper.GetTableAsync($@"
                SELECT Unit_ID AS Id, Unit_Name AS Name
                FROM {SystemConstants.Tables.Units}
                WHERE ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                ORDER BY Unit_Name;");
            return MapIntName(dt);
        }

        public async Task<string> GetNextReceiptCodeAsync(SqlTransaction trans = null)
        {
            object obj = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT ISNULL(MAX(TRY_CAST(Receipt_Code AS INT)), 0) + 1
                FROM {SystemConstants.Tables.Auction_Receipt_Headers} WITH (UPDLOCK, HOLDLOCK)
                WHERE TRY_CAST(Receipt_Code AS INT) IS NOT NULL;",
                null, trans);
            int seq = obj != null && obj != DBNull.Value ? Convert.ToInt32(obj) : 1;
            return seq.ToString();
        }

        public async Task<AuctionReceiptDetailsDto> GetReceiptDetailsAsync(int receiptId)
        {
            bool hasCols = await HasSettlementColumnsAsync();
            string modeSelect = hasCols ? "ISNULL(H.Settlement_Mode, N'AGGREGATED')" : "N'AGGREGATED'";
            string journalSelect = hasCols ? "H.Ledger_Journal_ID" : "CAST(NULL AS INT)";
            string journalJoin = hasCols ? "LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID" : string.Empty;
            string postedSelect = hasCols ? "ISNULL(J.Is_Posted, 0)" : "CAST(0 AS BIT)";

            bool hasZakatCols = await HasZakatColumnsAsync();
            string headerZakatSelect = hasZakatCols ? "ISNULL(H.Total_Zakat_Amount, 0) AS Total_Zakat_Amount" : "CAST(0 AS DECIMAL(18,4)) AS Total_Zakat_Amount";
            string detailZakatSelect = hasZakatCols ? "ISNULL(D.Zakat_Amount, 0) AS Zakat_Amount" : "CAST(0 AS DECIMAL(18,4)) AS Zakat_Amount";

            DataTable dtH = await DatabaseHelper.GetTableAsync($@"
                SELECT H.Receipt_ID, H.Receipt_Code, H.Receipt_Date, H.Farmer_ID,
                       ISNULL(S.Supp_Name, H.Farmer_ID) AS Farmer_Name,
                       ISNULL(H.Vehicle_Number, N'') AS Vehicle_Number,
                       ISNULL(H.Driver_Name, N'') AS Driver_Name,
                       ISNULL(H.Is_Settled, 0) AS Is_Settled,
                       {modeSelect} AS Settlement_Mode,
                       {journalSelect} AS Ledger_Journal_ID,
                       {postedSelect} AS Is_Journal_Posted,
                       ISNULL(H.Total_Gross_Amount, 0) AS Total_Gross_Amount,
                       ISNULL(H.Total_Commission_Amount, 0) AS Total_Commission_Amount,
                       {headerZakatSelect},
                       ISNULL(H.Total_Handling_Fee, 0) AS Total_Handling_Fee,
                       ISNULL(H.Net_Payable_To_Farmer, 0) AS Net_Payable_To_Farmer,
                       ISNULL(H.Notes, N'') AS Notes,
                       H.RowVersion, H.Created_By, H.Created_At, H.Updated_By, H.Updated_At,
                       ISNULL(UC.Full_Name, UC.Username) AS Created_By_Name,
                       ISNULL(UU.Full_Name, UU.Username) AS Updated_By_Name
                FROM {SystemConstants.Tables.Auction_Receipt_Headers} H
                LEFT JOIN {SystemConstants.Tables.Suppliers} S ON RTRIM(H.Farmer_ID) = RTRIM(S.Supp_ID)
                LEFT JOIN dbo.Users UC ON H.Created_By = UC.User_ID
                LEFT JOIN dbo.Users UU ON H.Updated_By = UU.User_ID
                {journalJoin}
                WHERE H.Receipt_ID = @Id AND ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0;",
                new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId } });

            if (dtH == null || dtH.Rows.Count == 0)
                return null;

            DataRow h = dtH.Rows[0];
            var dto = new AuctionReceiptDetailsDto
            {
                ReceiptId = Convert.ToInt32(h["Receipt_ID"]),
                ReceiptCode = ToStr(h["Receipt_Code"]),
                ReceiptDate = Convert.ToDateTime(h["Receipt_Date"]),
                FarmerId = ToStr(h["Farmer_ID"]),
                FarmerName = ToStr(h["Farmer_Name"]),
                VehicleNumber = ToStr(h["Vehicle_Number"]),
                DriverName = ToStr(h["Driver_Name"]),
                IsSettled = h["Is_Settled"] != DBNull.Value && Convert.ToBoolean(h["Is_Settled"]),
                SettlementMode = ToStr(h["Settlement_Mode"], AuctionSettlementModes.Aggregated),
                LedgerJournalId = h["Ledger_Journal_ID"] != DBNull.Value ? (int?)Convert.ToInt32(h["Ledger_Journal_ID"]) : null,
                IsJournalPosted = h["Is_Journal_Posted"] != DBNull.Value && Convert.ToBoolean(h["Is_Journal_Posted"]),
                TotalGrossAmount = ToDec(h["Total_Gross_Amount"]),
                TotalCommissionAmount = ToDec(h["Total_Commission_Amount"]),
                TotalZakatAmount = ToDec(h["Total_Zakat_Amount"]),
                TotalHandlingFee = ToDec(h["Total_Handling_Fee"]),
                NetPayableToFarmer = ToDec(h["Net_Payable_To_Farmer"]),
                Notes = ToStr(h["Notes"]),
                RowVersion = h["RowVersion"] != DBNull.Value ? (byte[])h["RowVersion"] : null,
                CreatedBy = h["Created_By"] != DBNull.Value ? (int?)Convert.ToInt32(h["Created_By"]) : null,
                CreatedByName = ToStr(h["Created_By_Name"]),
                CreatedAt = h["Created_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(h["Created_At"]) : null,
                UpdatedBy = h["Updated_By"] != DBNull.Value ? (int?)Convert.ToInt32(h["Updated_By"]) : null,
                UpdatedByName = ToStr(h["Updated_By_Name"]),
                UpdatedAt = h["Updated_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(h["Updated_At"]) : null
            };

            DataTable dtL = await DatabaseHelper.GetTableAsync($@"
                SELECT D.Detail_ID, D.Receipt_ID, D.Item_ID, ISNULL(I.Item_Name, N'') AS Item_Name,
                       D.Unit_ID, ISNULL(U.Unit_Name, N'') AS Unit_Name,
                       RTRIM(D.Buyer_ID) AS Buyer_ID, ISNULL(C.Cust_Name, D.Buyer_ID) AS Buyer_Name,
                       D.Quantity, D.Unit_Price, ISNULL(D.Total_Amount, 0) AS Total_Amount,
                       ISNULL(D.Commission_Rate, 0) AS Commission_Rate,
                       ISNULL(D.Commission_Amount, 0) AS Commission_Amount,
                       ISNULL(D.Handling_Fee, 0) AS Handling_Fee,
                       {detailZakatSelect},
                       ISNULL(D.Net_To_Farmer, 0) AS Net_To_Farmer,
                       ISNULL(D.Is_Settled_To_Farmer, 0) AS Is_Settled_To_Farmer,
                       ISNULL(D.Is_Billed_To_Buyer, 0) AS Is_Billed_To_Buyer,
                       D.Buyer_Invoice_ID
                FROM {SystemConstants.Tables.Auction_Sales_Details} D
                LEFT JOIN {SystemConstants.Tables.Items} I ON D.Item_ID = I.Item_ID
                LEFT JOIN {SystemConstants.Tables.Units} U ON D.Unit_ID = U.Unit_ID
                LEFT JOIN {SystemConstants.Tables.Customers} C ON RTRIM(D.Buyer_ID) = RTRIM(C.Cust_ID)
                WHERE D.Receipt_ID = @Id
                ORDER BY D.Detail_ID ASC;",
                new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId } });

            if (dtL != null)
            {
                foreach (DataRow r in dtL.Rows)
                {
                    dto.Lines.Add(new AuctionSaleLineDto
                    {
                        DetailId = Convert.ToInt32(r["Detail_ID"]),
                        ReceiptId = Convert.ToInt32(r["Receipt_ID"]),
                        ItemId = Convert.ToInt32(r["Item_ID"]),
                        ItemName = ToStr(r["Item_Name"]),
                        UnitId = Convert.ToInt32(r["Unit_ID"]),
                        UnitName = ToStr(r["Unit_Name"]),
                        BuyerId = ToStr(r["Buyer_ID"]),
                        BuyerName = ToStr(r["Buyer_Name"]),
                        Quantity = ToDec(r["Quantity"]),
                        UnitPrice = ToDec(r["Unit_Price"]),
                        TotalAmount = ToDec(r["Total_Amount"]),
                        CommissionRate = ToDec(r["Commission_Rate"]),
                        CommissionAmount = ToDec(r["Commission_Amount"]),
                        HandlingFee = ToDec(r["Handling_Fee"]),
                        ZakatAmount = ToDec(r["Zakat_Amount"]),
                        NetToFarmer = ToDec(r["Net_To_Farmer"]),
                        IsSettledToFarmer = r["Is_Settled_To_Farmer"] != DBNull.Value && Convert.ToBoolean(r["Is_Settled_To_Farmer"]),
                        IsBilledToBuyer = r["Is_Billed_To_Buyer"] != DBNull.Value && Convert.ToBoolean(r["Is_Billed_To_Buyer"]),
                        BuyerInvoiceId = r["Buyer_Invoice_ID"] != DBNull.Value ? (int?)Convert.ToInt32(r["Buyer_Invoice_ID"]) : null
                    });
                }
            }

            return dto;
        }

        public async Task<(int ReceiptId, string ReceiptCode)> SaveReceiptTransactionAsync(
            AuctionReceiptSaveModel model,
            bool isNew,
            SqlTransaction trans,
            bool allowEditWithBilledLines = false)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));

            string farmerId = model.FarmerId?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(farmerId))
                throw new InvalidOperationException("يجب اختيار المزارع (الرعوي) أولاً.");
            if (model.Lines == null)
                model.Lines = new List<AuctionSaleLineDto>();
            if (isNew && model.Lines.Count == 0)
                throw new InvalidOperationException("يجب إدخال سطر بيع واحد على الأقل في فاتورة الحراج.");

            string mode = AuctionSettlementModes.Separate;

            bool hasCols = await HasSettlementColumnsAsync(trans);
            if (!hasCols)
                throw new InvalidOperationException("النظام الموحّد للحراجات يتطلب تشغيل الترحيل 006_Add_Auction_Settlement_Columns.sql أولاً.");

            var defaults = await GetAuctionPolicyDefaultsAsync(trans);
            if (string.IsNullOrWhiteSpace(defaults.ClearingAccId))
                throw new InvalidOperationException("يرجى ربط «حساب وسيط الحراجات (Auction_Clearing_Acc_ID)» في تبويب تهيئة الحراجات بشاشة إعدادات الوكلاء قبل حفظ فاتورة الحراج.");

            object farmerAccObj = await DatabaseHelper.ExecuteScalarAsync(
                $"SELECT Acc_ID FROM {SystemConstants.Tables.Suppliers} WHERE RTRIM(Supp_ID) = @FarmerId AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0;",
                new[] { new SqlParameter("@FarmerId", SqlDbType.NVarChar, 50) { Value = farmerId } }, trans);
            string farmerAccId = ToStr(farmerAccObj);
            if (string.IsNullOrWhiteSpace(farmerAccId))
                throw new InvalidOperationException("المزارع المحدد غير مربوط بحساب مالي نشط في دليل الحسابات.");
            bool hasZakatCols = await HasZakatColumnsAsync(trans);
            decimal totalGross = 0m, totalComm = 0m, totalZakat = 0m, totalLineNet = 0m;

            for (int i = 0; i < model.Lines.Count; i++)
            {
                var line = model.Lines[i];
                int rowNum = i + 1;
                if (line.ItemId <= 0) throw new InvalidOperationException($"السطر ({rowNum}): يرجى اختيار الصنف.");
                if (line.UnitId <= 0) throw new InvalidOperationException($"السطر ({rowNum}): يرجى اختيار الوحدة.");
                if (string.IsNullOrWhiteSpace(line.BuyerId)) throw new InvalidOperationException($"السطر ({rowNum}): يرجى اختيار المشتري.");
                if (line.Quantity <= 0m) throw new InvalidOperationException($"السطر ({rowNum}): الكمية يجب أن تكون أكبر من الصفر.");
                if (line.UnitPrice <= 0m) throw new InvalidOperationException($"السطر ({rowNum}): سعر الوحدة يجب أن يكون أكبر من الصفر.");

                var priced = AuctionPricingEngine.CalculateSaleLine(
                    line.Quantity,
                    line.UnitPrice,
                    defaults,
                    overrideAmounts: defaults.AllowOverrideInInvoice,
                    manualCommission: line.CommissionAmount,
                    manualHandlingFee: 0m,
                    manualZakat: line.ZakatAmount);

                line.TotalAmount = priced.GrossTotal;
                line.CommissionRate = priced.CommissionRate;
                line.CommissionAmount = priced.CommissionAmount;
                line.HandlingFee = 0m;
                line.ZakatAmount = priced.ZakatAmount;
                line.NetToFarmer = priced.NetToFarmer;

                totalGross += priced.GrossTotal;
                totalComm += priced.CommissionAmount;
                totalZakat += priced.ZakatAmount;
                totalLineNet += priced.NetToFarmer;
            }

            totalGross = Math.Round(totalGross, 2, MidpointRounding.AwayFromZero);
            totalComm = Math.Round(totalComm, 2, MidpointRounding.AwayFromZero);
            totalZakat = Math.Round(totalZakat, 2, MidpointRounding.AwayFromZero);
            totalLineNet = Math.Round(totalLineNet, 2, MidpointRounding.AwayFromZero);

            string cleanCode = model.ReceiptCode?.Trim() ?? string.Empty;
            string cleanNotes = (model.Notes?.Trim() ?? string.Empty);
            if (cleanNotes.Length > 300) cleanNotes = cleanNotes.Substring(0, 300);

            int receiptId = model.ReceiptId;
            int existingJournalId = 0;
            string oldSnapshot = string.Empty;

            decimal headerHandling;
            decimal netFarmer;

            if (isNew)
            {
                headerHandling = defaults.AllowOverrideInInvoice
                    ? Math.Round(Math.Max(0m, model.TotalHandlingFee), 2, MidpointRounding.AwayFromZero)
                    : AuctionPricingEngine.CalculateConfiguredAmount(totalGross, defaults.HandlingFeeValue, defaults.HandlingFeeType);
                netFarmer = Math.Round(totalGross - totalComm - totalZakat - headerHandling, 2, MidpointRounding.AwayFromZero);
                if (netFarmer < 0m)
                    throw new InvalidOperationException("مجموع العمولات والزكاة والخصم الإضافي يتجاوز إجمالي الحراج.");

                if (string.IsNullOrWhiteSpace(cleanCode))
                    cleanCode = await GetNextReceiptCodeAsync(trans);

                string zakatCol = hasZakatCols ? ", Total_Zakat_Amount" : string.Empty;
                string zakatVal = hasZakatCols ? ", @ZakatTotal" : string.Empty;

                var insertParams = new List<SqlParameter>
                {
                    new SqlParameter("@Code", SqlDbType.NVarChar, 30) { Value = cleanCode },
                    new SqlParameter("@Date", SqlDbType.DateTime) { Value = model.ReceiptDate },
                    new SqlParameter("@FarmerId", SqlDbType.NVarChar, 50) { Value = farmerId },
                    new SqlParameter("@Vehicle", SqlDbType.NVarChar, 50) { Value = ToDbStr(model.VehicleNumber) },
                    new SqlParameter("@Driver", SqlDbType.NVarChar, 120) { Value = ToDbStr(model.DriverName) },
                    CreateDecParam("@Gross", totalGross),
                    CreateDecParam("@Comm", totalComm),
                    CreateDecParam("@Handling", headerHandling),
                    CreateDecParam("@Net", netFarmer),
                    new SqlParameter("@Notes", SqlDbType.NVarChar, 300) { Value = ToDbStr(cleanNotes) },
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = model.UserId > 0 ? (object)model.UserId : DBNull.Value },
                    new SqlParameter("@Mode", SqlDbType.NVarChar, 20) { Value = mode }
                };
                if (hasZakatCols) insertParams.Add(CreateDecParam("@ZakatTotal", totalZakat));

                object idObj = await DatabaseHelper.ExecuteScalarAsync($@"
                    INSERT INTO {SystemConstants.Tables.Auction_Receipt_Headers}
                        (Receipt_Code, Receipt_Date, Farmer_ID, Vehicle_Number, Driver_Name, Is_Settled,
                         Total_Gross_Amount, Total_Commission_Amount, Total_Handling_Fee, Net_Payable_To_Farmer,
                         Notes, Created_By, Created_At, Is_Deleted, Settlement_Mode{zakatCol})
                    VALUES
                        (@Code, @Date, @FarmerId, @Vehicle, @Driver, 1,
                         @Gross, @Comm, @Handling, @Net,
                         @Notes, @UserId, GETDATE(), 0, @Mode{zakatVal});
                    SELECT CAST(SCOPE_IDENTITY() AS INT);", insertParams.ToArray(), trans);

                receiptId = Convert.ToInt32(idObj);
            }
            else
            {
                DataTable dtCur = await DatabaseHelper.GetTableAsync($@"
                    SELECT H.RowVersion, H.Receipt_Code, H.Ledger_Journal_ID, ISNULL(J.Is_Posted, 0) AS Is_Journal_Posted,
                           ISNULL(H.Total_Gross_Amount, 0) AS Total_Gross_Amount, ISNULL(H.Net_Payable_To_Farmer, 0) AS Net_Payable_To_Farmer
                    FROM {SystemConstants.Tables.Auction_Receipt_Headers} H WITH (UPDLOCK, HOLDLOCK)
                    LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                    WHERE H.Receipt_ID = @Id AND ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0;",
                    new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId } }, trans);

                if (dtCur == null || dtCur.Rows.Count == 0)
                    throw new InvalidOperationException("السجل غير موجود أو تم حذفه من مستخدم آخر.");

                byte[] liveRv = dtCur.Rows[0]["RowVersion"] != DBNull.Value ? (byte[])dtCur.Rows[0]["RowVersion"] : null;
                if (model.RowVersion != null && !RowVersionsEqual(model.RowVersion, liveRv))
                    throw new InvalidOperationException("تضارب تزامن: تم تعديل فاتورة الحراج من مستخدم آخر. يرجى إعادة التحميل.");

                if (Convert.ToBoolean(dtCur.Rows[0]["Is_Journal_Posted"]))
                    throw new InvalidOperationException("لا يمكن تعديل فاتورة حراج قيدها مُرحّل. يرجى فك ترحيل القيد أولاً.");

                existingJournalId = dtCur.Rows[0]["Ledger_Journal_ID"] != DBNull.Value
                    ? Convert.ToInt32(dtCur.Rows[0]["Ledger_Journal_ID"])
                    : 0;

                string lockedZakatSelect = hasZakatCols
                    ? "ISNULL(SUM(Zakat_Amount), 0) AS Locked_Zakat"
                    : "CAST(0 AS DECIMAL(18,4)) AS Locked_Zakat";

                DataTable dtLocked = await DatabaseHelper.GetTableAsync($@"
                    SELECT COUNT(1) AS Billed_Count,
                           ISNULL(SUM(Total_Amount), 0) AS Locked_Gross,
                           ISNULL(SUM(Commission_Amount), 0) AS Locked_Comm,
                           {lockedZakatSelect}
                    FROM {SystemConstants.Tables.Auction_Sales_Details}
                    WHERE Receipt_ID = @Id
                      AND ISNULL(Is_Billed_To_Buyer, 0) = 1;",
                    new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId } }, trans);

                int billedCount = (dtLocked != null && dtLocked.Rows.Count > 0) ? Convert.ToInt32(dtLocked.Rows[0]["Billed_Count"]) : 0;

                if (billedCount > 0 && !allowEditWithBilledLines)
                    throw new InvalidOperationException("لا يمكن تعديل فاتورة حراج تحتوي سطوراً تم تجميعها في فاتورة مشتري بالفعل.");

                if (billedCount + model.Lines.Count == 0)
                    throw new InvalidOperationException("يجب إدخال سطر بيع واحد على الأقل في فاتورة الحراج.");

                if (billedCount > 0)
                {
                    totalGross = Math.Round(totalGross + ToDec(dtLocked.Rows[0]["Locked_Gross"]), 2, MidpointRounding.AwayFromZero);
                    totalComm = Math.Round(totalComm + ToDec(dtLocked.Rows[0]["Locked_Comm"]), 2, MidpointRounding.AwayFromZero);
                    totalZakat = Math.Round(totalZakat + ToDec(dtLocked.Rows[0]["Locked_Zakat"]), 2, MidpointRounding.AwayFromZero);
                }

                headerHandling = defaults.AllowOverrideInInvoice
                    ? Math.Round(Math.Max(0m, model.TotalHandlingFee), 2, MidpointRounding.AwayFromZero)
                    : AuctionPricingEngine.CalculateConfiguredAmount(totalGross, defaults.HandlingFeeValue, defaults.HandlingFeeType);
                netFarmer = Math.Round(totalGross - totalComm - totalZakat - headerHandling, 2, MidpointRounding.AwayFromZero);
                if (netFarmer < 0m)
                    throw new InvalidOperationException("مجموع العمولات والزكاة والخصم الإضافي يتجاوز إجمالي الحراج.");

                oldSnapshot = $"Code={ToStr(dtCur.Rows[0]["Receipt_Code"])}; Gross={ToDec(dtCur.Rows[0]["Total_Gross_Amount"]):N2}; Net={ToDec(dtCur.Rows[0]["Net_Payable_To_Farmer"]):N2}";
                cleanCode = string.IsNullOrWhiteSpace(cleanCode) ? ToStr(dtCur.Rows[0]["Receipt_Code"]) : cleanCode;

                string zakatSet = hasZakatCols ? ", Total_Zakat_Amount = @ZakatTotal" : string.Empty;
                var updParams = new List<SqlParameter>
                {
                    new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId },
                    new SqlParameter("@Date", SqlDbType.DateTime) { Value = model.ReceiptDate },
                    new SqlParameter("@FarmerId", SqlDbType.NVarChar, 50) { Value = farmerId },
                    new SqlParameter("@Vehicle", SqlDbType.NVarChar, 50) { Value = ToDbStr(model.VehicleNumber) },
                    new SqlParameter("@Driver", SqlDbType.NVarChar, 120) { Value = ToDbStr(model.DriverName) },
                    CreateDecParam("@Gross", totalGross),
                    CreateDecParam("@Comm", totalComm),
                    CreateDecParam("@Handling", headerHandling),
                    CreateDecParam("@Net", netFarmer),
                    new SqlParameter("@Notes", SqlDbType.NVarChar, 300) { Value = ToDbStr(cleanNotes) },
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = model.UserId > 0 ? (object)model.UserId : DBNull.Value },
                    new SqlParameter("@Mode", SqlDbType.NVarChar, 20) { Value = mode }
                };
                if (hasZakatCols) updParams.Add(CreateDecParam("@ZakatTotal", totalZakat));

                await DatabaseHelper.ExecuteNonQueryAsync($@"
                    UPDATE {SystemConstants.Tables.Auction_Receipt_Headers}
                    SET Receipt_Date = @Date, Farmer_ID = @FarmerId, Vehicle_Number = @Vehicle, Driver_Name = @Driver,
                        Total_Gross_Amount = @Gross, Total_Commission_Amount = @Comm, Total_Handling_Fee = @Handling,
                        Net_Payable_To_Farmer = @Net, Notes = @Notes, Is_Settled = 1, Settlement_Mode = @Mode,
                        Updated_By = @UserId, Updated_At = GETDATE(){zakatSet}
                    WHERE Receipt_ID = @Id;", updParams.ToArray(), trans);

                await DatabaseHelper.ExecuteNonQueryAsync($@"
                    DELETE FROM {SystemConstants.Tables.Auction_Sales_Details}
                    WHERE Receipt_ID = @Id
                      AND ISNULL(Is_Billed_To_Buyer, 0) = 0;",
                    new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId } }, trans);
            }

            string detailZakatCol = hasZakatCols ? ", Zakat_Amount" : string.Empty;
            string detailZakatVal = hasZakatCols ? ", @Zakat" : string.Empty;
            foreach (var line in model.Lines)
            {
                var lineParams = new List<SqlParameter>
                {
                    new SqlParameter("@ReceiptId", SqlDbType.Int) { Value = receiptId },
                    new SqlParameter("@ItemId", SqlDbType.Int) { Value = line.ItemId },
                    new SqlParameter("@UnitId", SqlDbType.Int) { Value = line.UnitId },
                    new SqlParameter("@BuyerId", SqlDbType.NVarChar, 20) { Value = line.BuyerId.Trim() },
                    CreateDecParam("@Qty", line.Quantity),
                    CreateDecParam("@Price", line.UnitPrice),
                    new SqlParameter("@CommRate", SqlDbType.Decimal) { Precision = 5, Scale = 2, Value = line.CommissionRate },
                    CreateDecParam("@CommAmt", line.CommissionAmount),
                    CreateDecParam("@Handling", 0m),
                    CreateDecParam("@Net", line.NetToFarmer),
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = model.UserId > 0 ? (object)model.UserId : DBNull.Value }
                };
                if (hasZakatCols) lineParams.Add(CreateDecParam("@Zakat", line.ZakatAmount));

                await DatabaseHelper.ExecuteNonQueryAsync($@"
                    INSERT INTO {SystemConstants.Tables.Auction_Sales_Details}
                        (Receipt_ID, Item_ID, Unit_ID, Buyer_ID, Quantity, Unit_Price,
                         Commission_Rate, Commission_Amount, Handling_Fee, Net_To_Farmer,
                         Is_Settled_To_Farmer, Is_Billed_To_Buyer, Created_By, Created_At{detailZakatCol})
                    VALUES
                        (@ReceiptId, @ItemId, @UnitId, @BuyerId, @Qty, @Price,
                         @CommRate, @CommAmt, @Handling, @Net,
                         1, 0, @UserId, GETDATE(){detailZakatVal});",
                    lineParams.ToArray(), trans);
            }

            // توليد أو تحديث قيد المزارع التلقائي (مسوّدة Is_Posted = 0) مقابل حساب وسيط الحراجات
            var jLines = AuctionPricingEngine.BuildSeparateFarmerSettlementJournalLines(
                cleanCode,
                defaults.ClearingAccId,
                farmerAccId,
                totalGross,
                totalComm,
                headerHandling,
                defaults.FarmerCommissionAccId,
                defaults.HandlingFeeAccId,
                totalZakat,
                defaults.ZakatAccId);

            int localCurId = await GetLocalCurrencyIdAsync(trans);
            int journalId = existingJournalId;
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
                        new SqlParameter("@Date", SqlDbType.DateTime) { Value = model.ReceiptDate },
                        new SqlParameter("@Desc", SqlDbType.NVarChar, 500) { Value = $"قيد مزارع حراج فوري رقم {cleanCode}" },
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
                        new SqlParameter("@Date", SqlDbType.DateTime) { Value = model.ReceiptDate },
                        new SqlParameter("@Desc", SqlDbType.NVarChar, 500) { Value = $"قيد مزارع حراج فوري رقم {cleanCode}" },
                        new SqlParameter("@RefNo", SqlDbType.NVarChar, 50) { Value = cleanCode },
                        new SqlParameter("@DocNo", SqlDbType.NVarChar, 50) { Value = cleanCode }
                    }, trans);

                await DatabaseHelper.ExecuteNonQueryAsync(
                    $"DELETE FROM {SystemConstants.Tables.Journal_Details} WHERE Journal_ID = @JId;",
                    new[] { new SqlParameter("@JId", SqlDbType.Int) { Value = journalId } }, trans);
            }

            foreach (var jl in jLines)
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

            await DatabaseHelper.ExecuteNonQueryAsync($@"
                UPDATE {SystemConstants.Tables.Auction_Receipt_Headers}
                SET Is_Settled = 1, Ledger_Journal_ID = @JId
                WHERE Receipt_ID = @Id;",
                new[]
                {
                    new SqlParameter("@JId", SqlDbType.Int) { Value = journalId },
                    new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId }
                }, trans);

            string newSnapshot = $"Code={cleanCode}; Farmer={farmerId}; Mode={mode}; Gross={totalGross:N2}; Comm={totalComm:N2}; Zakat={totalZakat:N2}; Handling={headerHandling:N2}; Net={netFarmer:N2}; Lines={model.Lines.Count}; Journal={journalId}"; DatabaseHelper.LogAuditTransaction(
                trans,
                SystemConstants.Tables.Auction_Receipt_Headers,
                receiptId.ToString(),
                isNew ? "INSERT" : "UPDATE",
                oldSnapshot,
                newSnapshot,
                "حفظ فاتورة حراج فوري مع قيد المزارع التلقائي (مسوّدة)",
                model.UserId > 0 ? (int?)model.UserId : null);

            return (receiptId, cleanCode);
        }

        public async Task SoftDeleteReceiptTransactionAsync(int receiptId, byte[] expectedRowVersion, int userId, SqlTransaction trans)
        {
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));

            DataTable dt = await DatabaseHelper.GetTableAsync($@"
                SELECT H.Receipt_Code, H.RowVersion, H.Ledger_Journal_ID, ISNULL(J.Is_Posted, 0) AS Is_Posted
                FROM {SystemConstants.Tables.Auction_Receipt_Headers} H WITH (UPDLOCK, HOLDLOCK)
                LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                WHERE H.Receipt_ID = @Id AND ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0;",
                new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId } }, trans);

            if (dt == null || dt.Rows.Count == 0)
                throw new InvalidOperationException("فاتورة الحراج غير موجودة أو محذوفة مسبقاً.");

            byte[] liveRv = dt.Rows[0]["RowVersion"] != DBNull.Value ? (byte[])dt.Rows[0]["RowVersion"] : null;
            if (expectedRowVersion != null && !RowVersionsEqual(expectedRowVersion, liveRv))
                throw new InvalidOperationException("تضارب تزامن: تم تعديل الفاتورة من مستخدم آخر.");

            if (Convert.ToBoolean(dt.Rows[0]["Is_Posted"]))
                throw new InvalidOperationException("لا يمكن حذف فاتورة حراج قيدها مُرحّل. يرجى فك الترحيل أولاً.");

            object billedCnt = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT COUNT(1) FROM {SystemConstants.Tables.Auction_Sales_Details}
                WHERE Receipt_ID = @Id AND ISNULL(Is_Billed_To_Buyer, 0) = 1;",
                new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId } }, trans);
            if (billedCnt != null && Convert.ToInt32(billedCnt) > 0)
                throw new InvalidOperationException("لا يمكن حذف فاتورة حراج تحتوي سطوراً تم تجميعها في فاتورة مشتري.");

            int? journalId = dt.Rows[0]["Ledger_Journal_ID"] != DBNull.Value ? (int?)Convert.ToInt32(dt.Rows[0]["Ledger_Journal_ID"]) : null;

            await DatabaseHelper.ExecuteNonQueryAsync($@"
                UPDATE {SystemConstants.Tables.Auction_Receipt_Headers}
                SET Is_Deleted = 1, Is_Settled = 0, Ledger_Journal_ID = NULL, Updated_By = @UserId, Updated_At = GETDATE()
                WHERE Receipt_ID = @Id;",
                new[]
                {
                    new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId },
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
                SystemConstants.Tables.Auction_Receipt_Headers,
                receiptId.ToString(),
                "SOFT_DELETE",
                $"Code={ToStr(dt.Rows[0]["Receipt_Code"])}; Journal={journalId}",
                "Is_Deleted=1",
                "حذف منطقي لفاتورة حراج فوري وحذف قيدها المسوّدة",
                userId > 0 ? (int?)userId : null);
        }

        public async Task<List<AuctionSettlementSummaryDto>> GetSeparateModeReceiptsAsync()
        {
            bool hasCols = await HasSettlementColumnsAsync();
            if (!hasCols)
                return new List<AuctionSettlementSummaryDto>();

            DataTable dt = await DatabaseHelper.GetTableAsync($@"
                SELECT H.Receipt_ID, H.Receipt_Code, H.Receipt_Date, H.Farmer_ID,
                       ISNULL(S.Supp_Name, H.Farmer_ID) AS Farmer_Name,
                       ISNULL(H.Settlement_Mode, N'AGGREGATED') AS Settlement_Mode,
                       ISNULL(H.Is_Settled, 0) AS Is_Settled,
                       H.Ledger_Journal_ID,
                       ISNULL(J.Is_Posted, 0) AS Is_Journal_Posted,
                       ISNULL(H.Total_Gross_Amount, 0) AS Total_Gross_Amount,
                       ISNULL(H.Total_Commission_Amount, 0) AS Total_Commission_Amount,
                       ISNULL(H.Total_Handling_Fee, 0) AS Total_Handling_Fee,
                       ISNULL(H.Net_Payable_To_Farmer, 0) AS Net_Payable_To_Farmer,
                       (SELECT COUNT(1) FROM {SystemConstants.Tables.Auction_Sales_Details} D WHERE D.Receipt_ID = H.Receipt_ID) AS Line_Count
                FROM {SystemConstants.Tables.Auction_Receipt_Headers} H
                LEFT JOIN {SystemConstants.Tables.Suppliers} S ON RTRIM(H.Farmer_ID) = RTRIM(S.Supp_ID)
                LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                WHERE ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0
                  AND ISNULL(H.Settlement_Mode, N'AGGREGATED') = N'SEPARATE'
                ORDER BY H.Receipt_ID DESC;");

            var list = new List<AuctionSettlementSummaryDto>();
            if (dt == null) return list;
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new AuctionSettlementSummaryDto
                {
                    ReceiptId = Convert.ToInt32(r["Receipt_ID"]),
                    ReceiptCode = ToStr(r["Receipt_Code"]),
                    ReceiptDate = Convert.ToDateTime(r["Receipt_Date"]),
                    FarmerId = ToStr(r["Farmer_ID"]),
                    FarmerName = ToStr(r["Farmer_Name"]),
                    SettlementMode = ToStr(r["Settlement_Mode"], AuctionSettlementModes.Separate),
                    IsSettled = r["Is_Settled"] != DBNull.Value && Convert.ToBoolean(r["Is_Settled"]),
                    LedgerJournalId = r["Ledger_Journal_ID"] != DBNull.Value ? (int?)Convert.ToInt32(r["Ledger_Journal_ID"]) : null,
                    IsJournalPosted = r["Is_Journal_Posted"] != DBNull.Value && Convert.ToBoolean(r["Is_Journal_Posted"]),
                    TotalGrossAmount = ToDec(r["Total_Gross_Amount"]),
                    TotalCommissionAmount = ToDec(r["Total_Commission_Amount"]),
                    TotalHandlingFee = ToDec(r["Total_Handling_Fee"]),
                    NetPayableToFarmer = ToDec(r["Net_Payable_To_Farmer"]),
                    LineCount = Convert.ToInt32(r["Line_Count"])
                });
            }
            return list;
        }

        public async Task<int> SettleFarmerReceiptTransactionAsync(int receiptId, int userId, SqlTransaction trans)
        {
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));
            if (!await HasSettlementColumnsAsync(trans))
                throw new InvalidOperationException("يرجى تشغيل الترحيل 006_Add_Auction_Settlement_Columns.sql أولاً لتفعيل التسوية المنفصلة.");

            DataTable dt = await DatabaseHelper.GetTableAsync($@"
                SELECT H.Receipt_Code, H.Receipt_Date, H.Farmer_ID,
                       ISNULL(H.Settlement_Mode, N'AGGREGATED') AS Settlement_Mode,
                       ISNULL(H.Is_Settled, 0) AS Is_Settled,
                       ISNULL(H.Total_Gross_Amount, 0) AS Total_Gross_Amount,
                       ISNULL(H.Total_Commission_Amount, 0) AS Total_Commission_Amount,
                       ISNULL(H.Total_Handling_Fee, 0) AS Total_Handling_Fee,
                       S.Acc_ID AS Farmer_Acc_ID
                FROM {SystemConstants.Tables.Auction_Receipt_Headers} H WITH (UPDLOCK, HOLDLOCK)
                LEFT JOIN {SystemConstants.Tables.Suppliers} S ON RTRIM(H.Farmer_ID) = RTRIM(S.Supp_ID)
                WHERE H.Receipt_ID = @Id AND ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0;",
                new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId } }, trans);

            if (dt == null || dt.Rows.Count == 0)
                throw new InvalidOperationException("فاتورة الحراج غير موجودة.");

            DataRow r = dt.Rows[0];
            if (!string.Equals(ToStr(r["Settlement_Mode"]), AuctionSettlementModes.Separate, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("هذه الفاتورة مضبوطة على الوضع المجمّع (AGGREGATED) — قيدها يُنشأ تلقائياً عند تجميع الحراجات.");
            if (Convert.ToBoolean(r["Is_Settled"]))
                throw new InvalidOperationException("تمت تسوية هذه الفاتورة للمزارع مسبقاً.");

            var defaults = await GetAuctionPolicyDefaultsAsync(trans);
            string receiptCode = ToStr(r["Receipt_Code"]);
            var jLines = AuctionPricingEngine.BuildSeparateFarmerSettlementJournalLines(
                receiptCode,
                defaults.ClearingAccId,
                ToStr(r["Farmer_Acc_ID"]),
                ToDec(r["Total_Gross_Amount"]),
                ToDec(r["Total_Commission_Amount"]),
                ToDec(r["Total_Handling_Fee"]),
                defaults.FarmerCommissionAccId,
                defaults.HandlingFeeAccId);

            int localCurId = await GetLocalCurrencyIdAsync(trans);
            object jObj = await DatabaseHelper.ExecuteScalarAsync(@"
                INSERT INTO dbo.Journal_Entries
                    (Entry_Date, Description, Reference_No, Entry_Type, Is_Posted, Display_Doc_No)
                VALUES
                    (@Date, @Desc, @RefNo, 1, 0, @DocNo);
                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new[]
                {
                    new SqlParameter("@Date", SqlDbType.DateTime) { Value = Convert.ToDateTime(r["Receipt_Date"]) },
                    new SqlParameter("@Desc", SqlDbType.NVarChar, 500) { Value = $"قيد تسوية مزارع - حراج فوري رقم {receiptCode}" },
                    new SqlParameter("@RefNo", SqlDbType.NVarChar, 50) { Value = receiptCode },
                    new SqlParameter("@DocNo", SqlDbType.NVarChar, 50) { Value = receiptCode }
                }, trans);
            int journalId = Convert.ToInt32(jObj);

            foreach (var jl in jLines)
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

            await DatabaseHelper.ExecuteNonQueryAsync($@"
                UPDATE {SystemConstants.Tables.Auction_Receipt_Headers}
                SET Is_Settled = 1, Ledger_Journal_ID = @JId, Updated_By = @UserId, Updated_At = GETDATE()
                WHERE Receipt_ID = @Id;",
                new[]
                {
                    new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId },
                    new SqlParameter("@JId", SqlDbType.Int) { Value = journalId },
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = userId > 0 ? (object)userId : DBNull.Value }
                }, trans);

            await DatabaseHelper.ExecuteNonQueryAsync($@"
                UPDATE {SystemConstants.Tables.Auction_Sales_Details}
                SET Is_Settled_To_Farmer = 1
                WHERE Receipt_ID = @Id;",
                new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId } }, trans);

            DatabaseHelper.LogAuditTransaction(
                trans,
                SystemConstants.Tables.Auction_Receipt_Headers,
                receiptId.ToString(),
                "SETTLE_FARMER",
                "Is_Settled=0",
                $"Is_Settled=1; Journal_ID={journalId}",
                "تسوية مزارع في الوضع المنفصل (قيد مسوّدة Is_Posted=0)",
                userId > 0 ? (int?)userId : null);

            return journalId;
        }

        public async Task UnsettleFarmerReceiptTransactionAsync(int receiptId, int userId, SqlTransaction trans)
        {
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));
            if (!await HasSettlementColumnsAsync(trans))
                throw new InvalidOperationException("يرجى تشغيل الترحيل 006_Add_Auction_Settlement_Columns.sql أولاً.");

            DataTable dt = await DatabaseHelper.GetTableAsync($@"
                SELECT H.Receipt_Code, H.Ledger_Journal_ID, ISNULL(H.Is_Settled, 0) AS Is_Settled, ISNULL(J.Is_Posted, 0) AS Is_Posted
                FROM {SystemConstants.Tables.Auction_Receipt_Headers} H WITH (UPDLOCK, HOLDLOCK)
                LEFT JOIN dbo.Journal_Entries J ON H.Ledger_Journal_ID = J.Journal_ID
                WHERE H.Receipt_ID = @Id AND ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = 0;",
                new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId } }, trans);

            if (dt == null || dt.Rows.Count == 0)
                throw new InvalidOperationException("فاتورة الحراج غير موجودة.");
            DataRow r = dt.Rows[0];
            if (!Convert.ToBoolean(r["Is_Settled"]))
                throw new InvalidOperationException("هذه الفاتورة غير مسوّاة أصلاً.");
            if (Convert.ToBoolean(r["Is_Posted"]))
                throw new InvalidOperationException("قيد تسوية المزارع مُرحّل؛ يجب فك الترحيل أولاً قبل إلغاء التسوية.");

            object billedCnt = await DatabaseHelper.ExecuteScalarAsync($@"
                SELECT COUNT(1) FROM {SystemConstants.Tables.Auction_Sales_Details}
                WHERE Receipt_ID = @Id AND ISNULL(Is_Billed_To_Buyer, 0) = 1;",
                new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId } }, trans);
            if (billedCnt != null && Convert.ToInt32(billedCnt) > 0)
                throw new InvalidOperationException("لا يمكن إلغاء تسوية المزارع بعد تجميع سطورها في فاتورة مشتري.");

            int? journalId = r["Ledger_Journal_ID"] != DBNull.Value ? (int?)Convert.ToInt32(r["Ledger_Journal_ID"]) : null;

            await DatabaseHelper.ExecuteNonQueryAsync($@"
                UPDATE {SystemConstants.Tables.Auction_Receipt_Headers}
                SET Is_Settled = 0, Ledger_Journal_ID = NULL, Updated_By = @UserId, Updated_At = GETDATE()
                WHERE Receipt_ID = @Id;",
                new[]
                {
                    new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId },
                    new SqlParameter("@UserId", SqlDbType.Int) { Value = userId > 0 ? (object)userId : DBNull.Value }
                }, trans);

            await DatabaseHelper.ExecuteNonQueryAsync($@"
                UPDATE {SystemConstants.Tables.Auction_Sales_Details}
                SET Is_Settled_To_Farmer = 0
                WHERE Receipt_ID = @Id;",
                new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = receiptId } }, trans);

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
                SystemConstants.Tables.Auction_Receipt_Headers,
                receiptId.ToString(),
                "UNSETTLE_FARMER",
                $"Is_Settled=1; Journal_ID={journalId}",
                "Is_Settled=0",
                "إلغاء تسوية المزارع وحذف قيد المسوّدة",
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

        private static List<CodeNameLookupDto> MapCodeName(DataTable dt)
        {
            var list = new List<CodeNameLookupDto>();
            if (dt == null) return list;
            foreach (DataRow r in dt.Rows)
                list.Add(new CodeNameLookupDto { Code = ToStr(r["Code"]), Name = ToStr(r["Name"]) });
            return list;
        }

        private static List<IntNameLookupDto> MapIntName(DataTable dt)
        {
            var list = new List<IntNameLookupDto>();
            if (dt == null) return list;
            foreach (DataRow r in dt.Rows)
                list.Add(new IntNameLookupDto { Id = Convert.ToInt32(r["Id"]), Name = ToStr(r["Name"]) });
            return list;
        }

        private static SqlParameter CreateDecParam(string name, decimal val) =>
            new SqlParameter(name, SqlDbType.Decimal) { Precision = 18, Scale = 4, Value = val };

        private static object ToDbStr(string s) =>
            string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();

        private static string ToStr(object o, string fallback = "") =>
            o == null || o == DBNull.Value ? fallback : o.ToString().Trim();

        private static decimal ToDec(object o) =>
            o == null || o == DBNull.Value ? 0m : Convert.ToDecimal(o);

        public async Task<List<AuctionReceiptReportDto>> GetReceiptReportDataAsync(int receiptId)
        {
            var dto = await GetReceiptDetailsAsync(receiptId);
            if (dto == null || dto.Lines == null || dto.Lines.Count == 0)
                return new List<AuctionReceiptReportDto>();

            decimal headerNet = dto.Lines.Sum(l => l.TotalAmount)
                - dto.Lines.Sum(l => l.CommissionAmount)
                - dto.Lines.Sum(l => l.ZakatAmount)
                - dto.TotalHandlingFee;
            string words = CurrencyTafqeetHelper.ConvertToWords(headerNet);

            var rows = new List<AuctionReceiptReportDto>(dto.Lines.Count);
            int lineNo = 1;
            foreach (var line in dto.Lines)
            {
                rows.Add(new AuctionReceiptReportDto
                {
                    Receipt_ID = dto.ReceiptId,
                    Receipt_Code = dto.ReceiptCode ?? string.Empty,
                    Receipt_Date = dto.ReceiptDate,
                    Farmer_ID = dto.FarmerId ?? string.Empty,
                    Farmer_Name = dto.FarmerName ?? string.Empty,
                    Vehicle_Number = dto.VehicleNumber ?? string.Empty,
                    Driver_Name = dto.DriverName ?? string.Empty,
                    Ledger_Journal_ID = dto.LedgerJournalId,
                    Header_Notes = dto.Notes ?? string.Empty,
                    Header_Handling_Fee = dto.TotalHandlingFee,
                    Total_Zakat_Amount = dto.TotalZakatAmount,
                    Header_Net_Payable = headerNet,
                    Net_Payable_Words = words,
                    Created_By = dto.CreatedByName ?? string.Empty,
                    Created_At = dto.CreatedAt,
                    Updated_By = dto.UpdatedByName ?? string.Empty,
                    Updated_At = dto.UpdatedAt,
                    Line_No = lineNo++,
                    Item_Name = line.ItemName ?? string.Empty,
                    Unit_Name = line.UnitName ?? string.Empty,
                    Buyer_Name = line.BuyerName ?? string.Empty,
                    Quantity = line.Quantity,
                    Unit_Price = line.UnitPrice,
                    Total_Amount = line.TotalAmount,
                    Commission_Amount = line.CommissionAmount,
                    Zakat_Amount = line.ZakatAmount,
                    Net_To_Farmer = line.NetToFarmer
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
