using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public class AgencySettingsRepository
    {
        public async Task<DataTable> GetAllAgenciesAsync()
        {
            string query = $@"
                SELECT A.{SystemConstants.Columns.Agency_ID}, 
                       A.{SystemConstants.Columns.Agency_Name}, 
                       A.{SystemConstants.Columns.Farmer_Commission_Percent},
                       A.{SystemConstants.Columns.Buyer_Fee_Per_Package},
                       (ISNULL(C.Full_Name, C.Username) + ISNULL(' | ' + FORMAT(A.{SystemConstants.Columns.Created_At}, 'yyyy/MM/dd hh:mm tt'), '')) AS CreatedInfo,
                       (ISNULL(M.Full_Name, M.Username) + ISNULL(' | ' + FORMAT(A.{SystemConstants.Columns.Updated_At}, 'yyyy/MM/dd hh:mm tt'), '')) AS UpdatedInfo
                FROM {SystemConstants.Tables.Agency_Settings} A
                LEFT JOIN Users C ON A.{SystemConstants.Columns.Created_By} = C.User_ID
                LEFT JOIN Users M ON A.{SystemConstants.Columns.Updated_By} = M.User_ID";
            return await DatabaseHelper.GetTableAsync(query, null);
        }

        public async Task<DataTable> GetAgencyByIdAsync(int agencyId)
        {
            string query = $@"
                SELECT A.*, 
                       Acc1.{SystemConstants.Columns.Acc_Name} AS FarmerAccName,
                       Acc2.{SystemConstants.Columns.Acc_Name} AS BuyerAccName,
                       Acc3.{SystemConstants.Columns.Acc_Name} AS OfficeAccName,
                       A_MktTrade.{SystemConstants.Columns.Acc_Name} AS MarketerTradingAccName,
                       A_MktAgency.{SystemConstants.Columns.Acc_Name} AS MarketerAgencyDiscAccName,
                       A_MktOffice.{SystemConstants.Columns.Acc_Name} AS MarketerOfficeDiscAccName,
                       A_MktOther.{SystemConstants.Columns.Acc_Name} AS MarketerOtherDiscAccName,
                       A_MktBuyer.{SystemConstants.Columns.Acc_Name} AS MarketerBuyerCommAccName,
                       A_MktEx1.{SystemConstants.Columns.Acc_Name} AS MarketerExtraDisc1AccName,
                       A_MktEx2.{SystemConstants.Columns.Acc_Name} AS MarketerExtraDisc2AccName,
                       A_Zakat.{SystemConstants.Columns.Acc_Name} AS ZakatAccName,
                       ISNULL(C.Full_Name, C.Username) AS CreatedByName,
                       ISNULL(M.Full_Name, M.Username) AS UpdatedByName
                FROM {SystemConstants.Tables.Agency_Settings} A
                LEFT JOIN {SystemConstants.Tables.Accounts} Acc1 ON A.{SystemConstants.Columns.Acc_Farmer_Commission} = Acc1.{SystemConstants.Columns.Acc_ID}
                LEFT JOIN {SystemConstants.Tables.Accounts} Acc2 ON A.{SystemConstants.Columns.Acc_Buyer_Fee} = Acc2.{SystemConstants.Columns.Acc_ID}
                LEFT JOIN {SystemConstants.Tables.Accounts} Acc3 ON A.{SystemConstants.Columns.Acc_Additional_Discount} = Acc3.{SystemConstants.Columns.Acc_ID}
                LEFT JOIN {SystemConstants.Tables.Accounts} A_MktTrade ON A.Marketer_Trading_Acc_ID = A_MktTrade.{SystemConstants.Columns.Acc_ID}
                LEFT JOIN {SystemConstants.Tables.Accounts} A_MktAgency ON A.Marketer_Agency_Discount_Acc_ID = A_MktAgency.{SystemConstants.Columns.Acc_ID}
                LEFT JOIN {SystemConstants.Tables.Accounts} A_MktOffice ON A.Marketer_Office_Discount_Acc_ID = A_MktOffice.{SystemConstants.Columns.Acc_ID}
                LEFT JOIN {SystemConstants.Tables.Accounts} A_MktOther ON A.Marketer_Other_Discount_Acc_ID = A_MktOther.{SystemConstants.Columns.Acc_ID}
                LEFT JOIN {SystemConstants.Tables.Accounts} A_MktBuyer ON A.Marketer_Buyer_Commission_Acc_ID = A_MktBuyer.{SystemConstants.Columns.Acc_ID}
                LEFT JOIN {SystemConstants.Tables.Accounts} A_MktEx1 ON A.Marketer_Extra_Discount_1_Acc_ID = A_MktEx1.{SystemConstants.Columns.Acc_ID}
                LEFT JOIN {SystemConstants.Tables.Accounts} A_MktEx2 ON A.Marketer_Extra_Discount_2_Acc_ID = A_MktEx2.{SystemConstants.Columns.Acc_ID}
                LEFT JOIN {SystemConstants.Tables.Accounts} A_Zakat ON A.Zakat_Acc_ID = A_Zakat.{SystemConstants.Columns.Acc_ID}
                LEFT JOIN Users C ON A.{SystemConstants.Columns.Created_By} = C.User_ID
                LEFT JOIN Users M ON A.{SystemConstants.Columns.Updated_By} = M.User_ID
                WHERE A.{SystemConstants.Columns.Agency_ID} = @ID";

            return await DatabaseHelper.GetTableAsync(query, new[] { new SqlParameter("@ID", agencyId) });
        }

        public async Task<bool> CheckIfAgencyHasMovementsAsync(int agencyId)
        {
            if (agencyId <= 0) return false;

            string query = @"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM Farmer_Invoices_Header WHERE ISNULL(Is_Deleted, 0) = 0
                ) OR EXISTS (
                    SELECT 1 FROM Auction_Buyer_Invoices_Header WHERE ISNULL(Is_Deleted, 0) = 0
                ) THEN 1 ELSE 0 END";

            try
            {
                object result = await DatabaseHelper.ExecuteScalarAsync(query, null);
                return result != null && result != DBNull.Value && Convert.ToInt32(result) == 1;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> SaveAgencySettingsAsync(
                    int agencyId,
                    string agencyName,
                    string engAgencyName,
                    string phone1,
                    string phone2,
                    string address,
                    string engAddress,
                    string notes,
                    string engNotes,
                    decimal farmerComm,
                    string farmerCommType,
                    decimal buyerFee,
                    string buyerFeeType,
                    decimal officeFee,
                    string officeFeeType,
                    bool allowOverride,
                    string accFarmerId,
                    string accBuyerId,
                    string accOfficeId,
                    decimal marketerAgencyDiscount,
                    string marketerAgencyDiscountType,
                    decimal marketerOfficeServiceDiscount,
                    string marketerOfficeServiceDiscountType,
                    decimal marketerOtherDiscount,
                    string marketerOtherDiscountType,
                    decimal marketerBuyerCommission,
                    string marketerBuyerCommissionType,
                    decimal marketerExtraDiscount1,
                    string marketerExtraDiscount1Type,
                    decimal marketerExtraDiscount2,
                    string marketerExtraDiscount2Type,
                    string marketerTradingAccId,
                    string marketerAgencyDiscountAccId,
                    string marketerOfficeDiscountAccId,
                    string marketerOtherDiscountAccId,
                    string marketerBuyerCommissionAccId,
                    string marketerExtraDiscount1AccId,
                    string marketerExtraDiscount2AccId,
                    decimal zakatPercent,
                    string zakatType,
                    string zakatAccId,
                    int userId,
                    bool isNew,
                    SqlTransaction transaction)
        {
            if (transaction == null || transaction.Connection == null)
                throw new ArgumentNullException(nameof(transaction));

            object ToDbString(string val) => string.IsNullOrWhiteSpace(val) ? (object)DBNull.Value : val.Trim();
            string NormalizeType(string typeVal, string fallback) =>
                string.Equals(typeVal?.Trim(), "PERCENT", StringComparison.OrdinalIgnoreCase) ? "PERCENT" :
                string.Equals(typeVal?.Trim(), "FIXED", StringComparison.OrdinalIgnoreCase) ? "FIXED" : fallback;

            string sqlQuery;
            SqlCommand cmd = new SqlCommand { Connection = transaction.Connection, Transaction = transaction };

            if (isNew)
            {
                sqlQuery = $@"INSERT INTO {SystemConstants.Tables.Agency_Settings} 
                              ({SystemConstants.Columns.Agency_Name}, {SystemConstants.Columns.Eng_Agency_Name},
                               {SystemConstants.Columns.Agency_Phone1}, {SystemConstants.Columns.Agency_Phone2}, 
                               {SystemConstants.Columns.Agency_Address}, {SystemConstants.Columns.Eng_Agency_Address},
                               {SystemConstants.Columns.Agency_Notes}, {SystemConstants.Columns.Eng_Agency_Notes},
                               {SystemConstants.Columns.Farmer_Commission_Percent}, Farmer_Commission_Type,
                               {SystemConstants.Columns.Buyer_Fee_Per_Package}, Buyer_Fee_Type,
                               {SystemConstants.Columns.Office_Service_Fee}, Office_Service_Fee_Type,
                               {SystemConstants.Columns.Allow_Override_In_Invoice},
                               {SystemConstants.Columns.Acc_Farmer_Commission}, {SystemConstants.Columns.Acc_Buyer_Fee}, {SystemConstants.Columns.Acc_Additional_Discount},
                               Marketer_Agency_Discount, Marketer_Agency_Discount_Type,
                               Marketer_Office_Service_Discount, Marketer_Office_Service_Discount_Type,
                               Marketer_Other_Discount, Marketer_Other_Discount_Type,
                               Marketer_Buyer_Commission, Marketer_Buyer_Commission_Type,
                               Marketer_Extra_Discount_1, Marketer_Extra_Discount_1_Type,
                               Marketer_Extra_Discount_2, Marketer_Extra_Discount_2_Type,
                               Marketer_Trading_Acc_ID, Marketer_Agency_Discount_Acc_ID, Marketer_Office_Discount_Acc_ID,
                               Marketer_Other_Discount_Acc_ID, Marketer_Buyer_Commission_Acc_ID,
                               Marketer_Extra_Discount_1_Acc_ID, Marketer_Extra_Discount_2_Acc_ID,
                               Zakat_Percent, Zakat_Type, Zakat_Acc_ID,
                               {SystemConstants.Columns.Created_By}, {SystemConstants.Columns.Created_At}) 
                              VALUES (@Name, @EngName, @Phone1, @Phone2, @Address, @EngAddress, @Notes, @EngNotes,
                                      @FarmerComm, @FarmerCommType,
                                      @BuyerFee, @BuyerFeeType,
                                      @OfficeFee, @OfficeFeeType,
                                      @AllowOverride, 
                                      @AccFarmer, @AccBuyer, @AccOffice,
                                      @MktAgencyDisc, @MktAgencyType,
                                      @MktOfficeDisc, @MktOfficeType,
                                      @MktOtherDisc, @MktOtherType,
                                      @MktBuyerComm, @MktBuyerType,
                                      @MktExtra1, @MktExtra1Type,
                                      @MktExtra2, @MktExtra2Type,
                                      @MktTradingAcc, @MktAgencyAcc, @MktOfficeAcc,
                                      @MktOtherAcc, @MktBuyerAcc,
                                      @MktExtra1Acc, @MktExtra2Acc,
                                      @ZakatPercent, @ZakatType, @ZakatAcc,
                                      @UserId, GETDATE());
                              SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
            else
            {
                sqlQuery = $@"UPDATE {SystemConstants.Tables.Agency_Settings} 
                              SET {SystemConstants.Columns.Agency_Name} = @Name, 
                                  {SystemConstants.Columns.Eng_Agency_Name} = @EngName,
                                  {SystemConstants.Columns.Agency_Phone1} = @Phone1, 
                                  {SystemConstants.Columns.Agency_Phone2} = @Phone2, 
                                  {SystemConstants.Columns.Agency_Address} = @Address, 
                                  {SystemConstants.Columns.Eng_Agency_Address} = @EngAddress,
                                  {SystemConstants.Columns.Agency_Notes} = @Notes, 
                                  {SystemConstants.Columns.Eng_Agency_Notes} = @EngNotes,
                                  {SystemConstants.Columns.Farmer_Commission_Percent} = @FarmerComm, 
                                  Farmer_Commission_Type = @FarmerCommType,
                                  {SystemConstants.Columns.Buyer_Fee_Per_Package} = @BuyerFee, 
                                  Buyer_Fee_Type = @BuyerFeeType,
                                  {SystemConstants.Columns.Office_Service_Fee} = @OfficeFee,
                                  Office_Service_Fee_Type = @OfficeFeeType,
                                  {SystemConstants.Columns.Allow_Override_In_Invoice} = @AllowOverride,
                                  {SystemConstants.Columns.Acc_Farmer_Commission} = @AccFarmer,
                                  {SystemConstants.Columns.Acc_Buyer_Fee} = @AccBuyer,
                                  {SystemConstants.Columns.Acc_Additional_Discount} = @AccOffice,
                                  Marketer_Agency_Discount = @MktAgencyDisc,
                                  Marketer_Agency_Discount_Type = @MktAgencyType,
                                  Marketer_Office_Service_Discount = @MktOfficeDisc,
                                  Marketer_Office_Service_Discount_Type = @MktOfficeType,
                                  Marketer_Other_Discount = @MktOtherDisc,
                                  Marketer_Other_Discount_Type = @MktOtherType,
                                  Marketer_Buyer_Commission = @MktBuyerComm,
                                  Marketer_Buyer_Commission_Type = @MktBuyerType,
                                  Marketer_Extra_Discount_1 = @MktExtra1,
                                  Marketer_Extra_Discount_1_Type = @MktExtra1Type,
                                  Marketer_Extra_Discount_2 = @MktExtra2,
                                  Marketer_Extra_Discount_2_Type = @MktExtra2Type,
                                  Marketer_Trading_Acc_ID = @MktTradingAcc,
                                  Marketer_Agency_Discount_Acc_ID = @MktAgencyAcc,
                                  Marketer_Office_Discount_Acc_ID = @MktOfficeAcc,
                                  Marketer_Other_Discount_Acc_ID = @MktOtherAcc,
                                  Marketer_Buyer_Commission_Acc_ID = @MktBuyerAcc,
                                  Marketer_Extra_Discount_1_Acc_ID = @MktExtra1Acc,
                                  Marketer_Extra_Discount_2_Acc_ID = @MktExtra2Acc,
                                  Zakat_Percent = @ZakatPercent,
                                  Zakat_Type = @ZakatType,
                                  Zakat_Acc_ID = @ZakatAcc,
                                  {SystemConstants.Columns.Updated_By} = @UserId, 
                                  {SystemConstants.Columns.Updated_At} = GETDATE() 
                              WHERE {SystemConstants.Columns.Agency_ID} = @ID";
                cmd.Parameters.AddWithValue("@ID", agencyId);
            }

            cmd.CommandText = sqlQuery;
            cmd.Parameters.AddWithValue("@Name", agencyName.Trim());
            cmd.Parameters.AddWithValue("@EngName", ToDbString(engAgencyName));
            cmd.Parameters.AddWithValue("@Phone1", ToDbString(phone1));
            cmd.Parameters.AddWithValue("@Phone2", ToDbString(phone2));
            cmd.Parameters.AddWithValue("@Address", ToDbString(address));
            cmd.Parameters.AddWithValue("@EngAddress", ToDbString(engAddress));
            cmd.Parameters.AddWithValue("@Notes", ToDbString(notes));
            cmd.Parameters.AddWithValue("@EngNotes", ToDbString(engNotes));

            cmd.Parameters.AddWithValue("@FarmerComm", farmerComm);
            cmd.Parameters.AddWithValue("@FarmerCommType", NormalizeType(farmerCommType, "PERCENT"));
            cmd.Parameters.AddWithValue("@BuyerFee", buyerFee);
            cmd.Parameters.AddWithValue("@BuyerFeeType", NormalizeType(buyerFeeType, "FIXED"));
            cmd.Parameters.AddWithValue("@OfficeFee", officeFee);
            cmd.Parameters.AddWithValue("@OfficeFeeType", NormalizeType(officeFeeType, "FIXED"));
            cmd.Parameters.AddWithValue("@AllowOverride", allowOverride);

            cmd.Parameters.AddWithValue("@AccFarmer", ToDbString(accFarmerId));
            cmd.Parameters.AddWithValue("@AccBuyer", ToDbString(accBuyerId));
            cmd.Parameters.AddWithValue("@AccOffice", ToDbString(accOfficeId));

            cmd.Parameters.AddWithValue("@MktAgencyDisc", marketerAgencyDiscount);
            cmd.Parameters.AddWithValue("@MktAgencyType", NormalizeType(marketerAgencyDiscountType, "PERCENT"));

            cmd.Parameters.AddWithValue("@MktOfficeDisc", marketerOfficeServiceDiscount);
            cmd.Parameters.AddWithValue("@MktOfficeType", NormalizeType(marketerOfficeServiceDiscountType, "FIXED"));

            cmd.Parameters.AddWithValue("@MktOtherDisc", marketerOtherDiscount);
            cmd.Parameters.AddWithValue("@MktOtherType", NormalizeType(marketerOtherDiscountType, "FIXED"));

            cmd.Parameters.AddWithValue("@MktBuyerComm", marketerBuyerCommission);
            cmd.Parameters.AddWithValue("@MktBuyerType", NormalizeType(marketerBuyerCommissionType, "FIXED"));

            cmd.Parameters.AddWithValue("@MktExtra1", marketerExtraDiscount1);
            cmd.Parameters.AddWithValue("@MktExtra1Type", NormalizeType(marketerExtraDiscount1Type, "FIXED"));

            cmd.Parameters.AddWithValue("@MktExtra2", marketerExtraDiscount2);
            cmd.Parameters.AddWithValue("@MktExtra2Type", NormalizeType(marketerExtraDiscount2Type, "FIXED"));

            cmd.Parameters.AddWithValue("@MktTradingAcc", ToDbString(marketerTradingAccId));
            cmd.Parameters.AddWithValue("@MktAgencyAcc", ToDbString(marketerAgencyDiscountAccId));
            cmd.Parameters.AddWithValue("@MktOfficeAcc", ToDbString(marketerOfficeDiscountAccId));
            cmd.Parameters.AddWithValue("@MktOtherAcc", ToDbString(marketerOtherDiscountAccId));
            cmd.Parameters.AddWithValue("@MktBuyerAcc", ToDbString(marketerBuyerCommissionAccId));
            cmd.Parameters.AddWithValue("@MktExtra1Acc", ToDbString(marketerExtraDiscount1AccId));
            cmd.Parameters.AddWithValue("@MktExtra2Acc", ToDbString(marketerExtraDiscount2AccId));

            cmd.Parameters.AddWithValue("@ZakatPercent", zakatPercent);
            cmd.Parameters.AddWithValue("@ZakatType", NormalizeType(zakatType, "PERCENT"));
            cmd.Parameters.AddWithValue("@ZakatAcc", ToDbString(zakatAccId));

            cmd.Parameters.AddWithValue("@UserId", userId);

            if (isNew)
            {
                object res = await cmd.ExecuteScalarAsync();
                return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 0;
            }

            await cmd.ExecuteNonQueryAsync();
            return agencyId;
        }

        public async Task<int> GetNextAgencyIdAsync()
        {
            string query = $"SELECT ISNULL(MAX({SystemConstants.Columns.Agency_ID}), 0) + 1 FROM {SystemConstants.Tables.Agency_Settings}";
            try
            {
                object result = await DatabaseHelper.ExecuteScalarAsync(query, null);
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 1;
            }
            catch
            {
                return 1;
            }
        }
    }
}