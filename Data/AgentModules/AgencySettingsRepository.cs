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
    public class AgencySettingsRepository
    {
        #region الاستعلامات الأساسية والبحث والتزامن

        public string GetAgenciesSearchQuery()
        {
            return $@"
                SELECT {SystemConstants.Columns.Agency_ID} AS [رقم الوكالة],
                       {SystemConstants.Columns.Agency_Name} AS [اسم الوكالة],
                       ISNULL({SystemConstants.Columns.Eng_Agency_Name}, N'') AS [الاسم الأجنبي]
                FROM {SystemConstants.Tables.Agency_Settings}
                ORDER BY {SystemConstants.Columns.Agency_ID} ASC";
        }

        public string GetAccountsLookupQuery()
        {
            return $@"
                SELECT {SystemConstants.Columns.Acc_ID} AS [رقم الحساب],
                       {SystemConstants.Columns.Acc_Name} AS [اسم الحساب]
                FROM {SystemConstants.Tables.Accounts}
                WHERE ISNULL(Is_Stopped, 0) = 0
                ORDER BY {SystemConstants.Columns.Acc_ID}";
        }

        public async Task<DataTable> GetAllAgenciesAsync()
        {
            string query = $@"
                SELECT {SystemConstants.Columns.Agency_ID},
                       {SystemConstants.Columns.Agency_Name},
                       {SystemConstants.Columns.Eng_Agency_Name}
                FROM {SystemConstants.Tables.Agency_Settings}
                ORDER BY {SystemConstants.Columns.Agency_ID} ASC";

            return await DatabaseHelper.GetTableAsync(query);
        }

        public async Task<int> GetFirstAgencyIdAsync()
        {
            DataTable dt = await GetAllAgenciesAsync();
            if (dt == null || dt.Rows.Count == 0)
                return 0;

            return dt.Rows[0][SystemConstants.Columns.Agency_ID] != DBNull.Value
                ? Convert.ToInt32(dt.Rows[0][SystemConstants.Columns.Agency_ID])
                : 0;
        }

        public async Task<AgencySettingsDetailsDto> GetAgencyDetailsDtoAsync(int agencyId, SqlTransaction trans = null)
        {
            DataTable dt = await GetAgencyByIdAsync(agencyId, trans);
            if (dt == null || dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            string GetStr(params string[] cols)
            {
                foreach (string c in cols)
                {
                    if (!string.IsNullOrWhiteSpace(c) && dt.Columns.Contains(c) && row[c] != DBNull.Value)
                        return row[c].ToString().Trim();
                }
                return string.Empty;
            }
            decimal GetDec(string col) => dt.Columns.Contains(col) && row[col] != DBNull.Value ? Convert.ToDecimal(row[col]) : 0m;
            int? GetIntN(string col) => dt.Columns.Contains(col) && row[col] != DBNull.Value ? (int?)Convert.ToInt32(row[col]) : null;
            DateTime? GetDateN(string col) => dt.Columns.Contains(col) && row[col] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row[col]) : null;
            string allowStr = GetStr(SystemConstants.Columns.Allow_Override_In_Invoice, "Allow_Override_In_Invoice");

            return new AgencySettingsDetailsDto
            {
                AgencyId = GetIntN(SystemConstants.Columns.Agency_ID) ?? 0,
                RowVersion = dt.Columns.Contains("RowVersion") && row["RowVersion"] != DBNull.Value ? (byte[])row["RowVersion"] : null,
                AgencyName = GetStr(SystemConstants.Columns.Agency_Name, "Agency_Name"),
                EngAgencyName = GetStr(SystemConstants.Columns.Eng_Agency_Name, "Eng_Agency_Name"),
                Phone1 = GetStr(SystemConstants.Columns.Agency_Phone1, "Agency_Phone1"),
                Phone2 = GetStr(SystemConstants.Columns.Agency_Phone2, "Agency_Phone2"),
                Address = GetStr(SystemConstants.Columns.Agency_Address, "Agency_Address"),
                EngAddress = GetStr(SystemConstants.Columns.Eng_Agency_Address, "Eng_Agency_Address"),
                Notes = GetStr(SystemConstants.Columns.Agency_Notes, "Agency_Notes"),
                EngNotes = GetStr(SystemConstants.Columns.Eng_Agency_Notes, "Eng_Agency_Notes"),

                FarmerCommission = GetDec(SystemConstants.Columns.Farmer_Commission_Percent),
                FarmerCommissionType = NormalizeType(GetStr("Farmer_Commission_Type"), "PERCENT"),
                AccFarmerId = GetStr(SystemConstants.Columns.Acc_Farmer_Commission),
                FarmerAccName = GetStr("FarmerAccName"),

                BuyerFee = GetDec(SystemConstants.Columns.Buyer_Fee_Per_Package),
                BuyerFeeType = NormalizeType(GetStr("Buyer_Fee_Type"), "FIXED"),
                AccBuyerId = GetStr(SystemConstants.Columns.Acc_Buyer_Fee),
                BuyerAccName = GetStr("BuyerAccName"),

                OfficeFee = GetDec(SystemConstants.Columns.Office_Service_Fee),
                OfficeFeeType = NormalizeType(GetStr("Office_Service_Fee_Type"), "FIXED"),
                AccOfficeId = GetStr(SystemConstants.Columns.Acc_Additional_Discount),
                OfficeAccName = GetStr("OfficeAccName"),
                AuctionClearingAccId = GetStr(SystemConstants.Columns.Auction_Clearing_Acc_ID),
                AuctionClearingAccName = GetStr("AuctionClearingAccName"),

                AllowOverrideInInvoice = bool.TryParse(allowStr, out bool bVal) ? bVal : (allowStr == "1"),

                MarketerAgencyDiscount = GetDec("Marketer_Agency_Discount"),
                MarketerAgencyDiscountType = NormalizeType(GetStr("Marketer_Agency_Discount_Type"), "PERCENT"),
                MarketerAgencyDiscountAccId = GetStr("Marketer_Agency_Discount_Acc_ID"),
                MarketerAgencyDiscAccName = GetStr("MarketerAgencyDiscAccName"),

                MarketerOfficeServiceDiscount = GetDec("Marketer_Office_Service_Discount"),
                MarketerOfficeServiceDiscountType = NormalizeType(GetStr("Marketer_Office_Service_Discount_Type"), "FIXED"),
                MarketerOfficeDiscountAccId = GetStr("Marketer_Office_Discount_Acc_ID"),
                MarketerOfficeDiscAccName = GetStr("MarketerOfficeDiscAccName"),

                MarketerOtherDiscount = GetDec("Marketer_Other_Discount"),
                MarketerOtherDiscountType = NormalizeType(GetStr("Marketer_Other_Discount_Type"), "FIXED"),
                MarketerOtherDiscountAccId = GetStr("Marketer_Other_Discount_Acc_ID"),
                MarketerOtherDiscAccName = GetStr("MarketerOtherDiscAccName"),

                MarketerBuyerCommission = GetDec("Marketer_Buyer_Commission"),
                MarketerBuyerCommissionType = NormalizeType(GetStr("Marketer_Buyer_Commission_Type"), "FIXED"),
                MarketerBuyerCommissionAccId = GetStr("Marketer_Buyer_Commission_Acc_ID"),
                MarketerBuyerCommAccName = GetStr("MarketerBuyerCommAccName"),

                MarketerTradingAccId = GetStr("Marketer_Trading_Acc_ID"),
                MarketerTradingAccName = GetStr("MarketerTradingAccName"),

                MarketerExtraDiscount1 = GetDec("Marketer_Extra_Discount_1"),
                MarketerExtraDiscount1Type = NormalizeType(GetStr("Marketer_Extra_Discount_1_Type"), "FIXED"),
                MarketerExtraDiscount1AccId = GetStr("Marketer_Extra_Discount_1_Acc_ID"),
                MarketerExtraDisc1AccName = GetStr("MarketerExtraDisc1AccName"),

                MarketerExtraDiscount2 = GetDec("Marketer_Extra_Discount_2"),
                MarketerExtraDiscount2Type = NormalizeType(GetStr("Marketer_Extra_Discount_2_Type"), "FIXED"),
                MarketerExtraDiscount2AccId = GetStr("Marketer_Extra_Discount_2_Acc_ID"),
                MarketerExtraDisc2AccName = GetStr("MarketerExtraDisc2AccName"),

                ZakatPercent = GetDec("Zakat_Percent"),
                ZakatType = NormalizeType(GetStr("Zakat_Type"), "PERCENT"),
                ZakatAccId = GetStr("Zakat_Acc_ID"),
                ZakatAccName = GetStr("ZakatAccName"),

                CreatedBy = GetIntN(SystemConstants.Columns.Created_By),
                CreatedByName = GetStr("CreatedByName"),
                CreatedAt = GetDateN(SystemConstants.Columns.Created_At),
                UpdatedBy = GetIntN(SystemConstants.Columns.Updated_By),
                UpdatedByName = GetStr("UpdatedByName"),
                UpdatedAt = GetDateN(SystemConstants.Columns.Updated_At)
            };
        }

        public async Task<int> GetNextAgencyIdAsync()
        {
            string query = $"SELECT ISNULL(MAX({SystemConstants.Columns.Agency_ID}), 0) + 1 FROM {SystemConstants.Tables.Agency_Settings}";
            object result = await DatabaseHelper.ExecuteScalarAsync(query);
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 1;
        }

        public async Task<DataTable> GetAgencyByIdAsync(int agencyId, SqlTransaction trans = null)
        {
            string lockHint = trans != null ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;

            string query = $@"
                SELECT
                    S.*,
                    A_Farmer.{SystemConstants.Columns.Acc_Name} AS FarmerAccName,
                    A_Buyer.{SystemConstants.Columns.Acc_Name} AS BuyerAccName,
                    A_Office.{SystemConstants.Columns.Acc_Name} AS OfficeAccName,
                    A_AucClear.{SystemConstants.Columns.Acc_Name} AS AuctionClearingAccName,
                    A_MktTrade.{SystemConstants.Columns.Acc_Name} AS MarketerTradingAccName,
                    A_MktAgency.{SystemConstants.Columns.Acc_Name} AS MarketerAgencyDiscAccName,
                    A_MktOffice.{SystemConstants.Columns.Acc_Name} AS MarketerOfficeDiscAccName,
                    A_MktOther.{SystemConstants.Columns.Acc_Name} AS MarketerOtherDiscAccName,
                    A_MktBuyer.{SystemConstants.Columns.Acc_Name} AS MarketerBuyerCommAccName,
                    A_MktEx1.{SystemConstants.Columns.Acc_Name} AS MarketerExtraDisc1AccName,
                    A_MktEx2.{SystemConstants.Columns.Acc_Name} AS MarketerExtraDisc2AccName,
                    A_Zakat.{SystemConstants.Columns.Acc_Name} AS ZakatAccName,
                    ISNULL(UC.Full_Name, UC.Username) AS CreatedByName,
                    ISNULL(UU.Full_Name, UU.Username) AS UpdatedByName
                FROM {SystemConstants.Tables.Agency_Settings} S{lockHint}
                LEFT JOIN {SystemConstants.Tables.Accounts} A_Farmer    ON RTRIM(S.{SystemConstants.Columns.Acc_Farmer_Commission}) = RTRIM(A_Farmer.{SystemConstants.Columns.Acc_ID})
                LEFT JOIN {SystemConstants.Tables.Accounts} A_Buyer     ON RTRIM(S.{SystemConstants.Columns.Acc_Buyer_Fee}) = RTRIM(A_Buyer.{SystemConstants.Columns.Acc_ID})
                LEFT JOIN {SystemConstants.Tables.Accounts} A_Office    ON RTRIM(S.{SystemConstants.Columns.Acc_Additional_Discount}) = RTRIM(A_Office.{SystemConstants.Columns.Acc_ID})
                LEFT JOIN {SystemConstants.Tables.Accounts} A_AucClear  ON RTRIM(S.{SystemConstants.Columns.Auction_Clearing_Acc_ID}) = RTRIM(A_AucClear.{SystemConstants.Columns.Acc_ID})
                LEFT JOIN {SystemConstants.Tables.Accounts} A_MktTrade  ON RTRIM(S.Marketer_Trading_Acc_ID) = RTRIM(A_MktTrade.{SystemConstants.Columns.Acc_ID})
                LEFT JOIN {SystemConstants.Tables.Accounts} A_MktAgency ON RTRIM(S.Marketer_Agency_Discount_Acc_ID) = RTRIM(A_MktAgency.{SystemConstants.Columns.Acc_ID})
                LEFT JOIN {SystemConstants.Tables.Accounts} A_MktOffice ON RTRIM(S.Marketer_Office_Discount_Acc_ID) = RTRIM(A_MktOffice.{SystemConstants.Columns.Acc_ID})
                LEFT JOIN {SystemConstants.Tables.Accounts} A_MktOther  ON RTRIM(S.Marketer_Other_Discount_Acc_ID) = RTRIM(A_MktOther.{SystemConstants.Columns.Acc_ID})
                LEFT JOIN {SystemConstants.Tables.Accounts} A_MktBuyer  ON RTRIM(S.Marketer_Buyer_Commission_Acc_ID) = RTRIM(A_MktBuyer.{SystemConstants.Columns.Acc_ID})
                LEFT JOIN {SystemConstants.Tables.Accounts} A_MktEx1    ON RTRIM(S.Marketer_Extra_Discount_1_Acc_ID) = RTRIM(A_MktEx1.{SystemConstants.Columns.Acc_ID})
                LEFT JOIN {SystemConstants.Tables.Accounts} A_MktEx2    ON RTRIM(S.Marketer_Extra_Discount_2_Acc_ID) = RTRIM(A_MktEx2.{SystemConstants.Columns.Acc_ID})
                LEFT JOIN {SystemConstants.Tables.Accounts} A_Zakat     ON RTRIM(S.Zakat_Acc_ID) = RTRIM(A_Zakat.{SystemConstants.Columns.Acc_ID})
                LEFT JOIN Users UC ON S.{SystemConstants.Columns.Created_By} = UC.User_ID
                LEFT JOIN Users UU ON S.{SystemConstants.Columns.Updated_By} = UU.User_ID
                WHERE S.{SystemConstants.Columns.Agency_ID} = @AgencyID";

            return await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@AgencyID", SqlDbType.Int) { Value = agencyId }
            }, trans);
        }

        public async Task<(bool Exists, byte[] RowVersion)> GetAgencyConcurrencyStateAsync(int agencyId)
        {
            if (agencyId <= 0) return (false, null);

            string sql = $@"
                SELECT RowVersion
                FROM {SystemConstants.Tables.Agency_Settings}
                WHERE {SystemConstants.Columns.Agency_ID} = @AgencyID";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[]
            {
                new SqlParameter("@AgencyID", SqlDbType.Int) { Value = agencyId }
            });

            if (dt == null || dt.Rows.Count == 0)
                return (false, null);

            byte[] rv = dt.Rows[0]["RowVersion"] != DBNull.Value ? (byte[])dt.Rows[0]["RowVersion"] : null;
            return (true, rv);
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

        public async Task<(bool Exists, string AccId, string AccName, bool IsStopped)> GetAccountInfoAsync(string accountId, SqlTransaction trans = null)
        {
            string cleanAccId = accountId?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(cleanAccId))
                return (false, string.Empty, string.Empty, false);

            string sql = $@"
                SELECT TOP 1
                       {SystemConstants.Columns.Acc_ID},
                       {SystemConstants.Columns.Acc_Name},
                       ISNULL(Is_Stopped, 0) AS Is_Stopped
                FROM {SystemConstants.Tables.Accounts}
                WHERE RTRIM({SystemConstants.Columns.Acc_ID}) = @AccID";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[]
            {
                new SqlParameter("@AccID", SqlDbType.NVarChar, 200) { Value = cleanAccId }
            }, trans);

            if (dt == null || dt.Rows.Count == 0)
                return (false, cleanAccId, string.Empty, false);

            DataRow r = dt.Rows[0];
            return (
                true,
                r[SystemConstants.Columns.Acc_ID]?.ToString()?.Trim() ?? cleanAccId,
                r[SystemConstants.Columns.Acc_Name]?.ToString()?.Trim() ?? string.Empty,
                r["Is_Stopped"] != DBNull.Value && Convert.ToBoolean(r["Is_Stopped"])
            );
        }

        #endregion

        #region فحص حركات الوكالة والحسابات (استعلام مجمّع بدون N+1)

        public async Task<bool> CheckIfAgencyHasMovementsAsync(int agencyId, SqlTransaction trans = null)
        {
            if (agencyId <= 0) return false;

            string query = @"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM Farmer_Invoices_Header WHERE ISNULL(Is_Deleted, 0) = 0
                ) OR EXISTS (
                    SELECT 1 FROM Auction_Buyer_Invoices_Header WHERE ISNULL(Is_Deleted, 0) = 0
                ) OR EXISTS (
                    SELECT 1 FROM Shipment_Receipt_Headers WHERE ISNULL(Is_Deleted, 0) = 0
                ) THEN 1 ELSE 0 END";

            object result = await DatabaseHelper.ExecuteScalarAsync(query, null, trans);
            return result != null && result != DBNull.Value && Convert.ToInt32(result) == 1;
        }

        /// <summary>
        /// فحص مجموعة حسابات دفعة واحدة في استعلام واحد لتحديد الحسابات التي تملك حركات مالية سابقة
        /// </summary>
        public async Task<HashSet<string>> GetAccountsWithMovementsAsync(IEnumerable<string> accountIds, SqlTransaction trans = null)
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (accountIds == null) return result;

            var distinctIds = accountIds
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Select(id => id.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (distinctIds.Count == 0) return result;

            var paramNames = new List<string>(distinctIds.Count);
            var sqlParams = new List<SqlParameter>(distinctIds.Count);

            for (int i = 0; i < distinctIds.Count; i++)
            {
                string pName = $"@A{i}";
                paramNames.Add(pName);
                sqlParams.Add(new SqlParameter(pName, SqlDbType.NVarChar, 200) { Value = distinctIds[i] });
            }

            string inClause = string.Join(", ", paramNames);
            string sql = $@"
                SELECT DISTINCT RTRIM({SystemConstants.Columns.Acc_ID}) AS Acc_ID
                FROM {SystemConstants.Tables.Journal_Details}
                WHERE RTRIM({SystemConstants.Columns.Acc_ID}) IN ({inClause})
                UNION
                SELECT DISTINCT RTRIM({SystemConstants.Columns.Acc_ID}) AS Acc_ID
                FROM {SystemConstants.Tables.System_Ledger}
                WHERE RTRIM({SystemConstants.Columns.Acc_ID}) IN ({inClause})
                UNION
                SELECT DISTINCT RTRIM({SystemConstants.Columns.Acc_ID}) AS Acc_ID
                FROM Cash_Voucher_Details
                WHERE RTRIM({SystemConstants.Columns.Acc_ID}) IN ({inClause})
                UNION
                SELECT DISTINCT RTRIM({SystemConstants.Columns.Acc_ID}) AS Acc_ID
                FROM Manual_Journal_Voucher_Details
                WHERE RTRIM({SystemConstants.Columns.Acc_ID}) IN ({inClause})";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, sqlParams.ToArray(), trans);
            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    string acc = row["Acc_ID"]?.ToString()?.Trim();
                    if (!string.IsNullOrWhiteSpace(acc))
                        result.Add(acc);
                }
            }

            return result;
        }

        #endregion

        #region التطبيع وملخص التدقيق والحفظ الذري (ACID + RowVersion + UPDLOCK)

        public static string NormalizeType(string typeCode, string defaultType)
        {
            if (string.Equals(typeCode?.Trim(), "PERCENT", StringComparison.OrdinalIgnoreCase))
                return "PERCENT";
            if (string.Equals(typeCode?.Trim(), "FIXED", StringComparison.OrdinalIgnoreCase))
                return "FIXED";
            return defaultType;
        }

        public static string BuildAgencyAuditSummary(AgencySettingsSaveModel m)
        {
            if (m == null) return string.Empty;

            var sb = new StringBuilder();
            sb.Append($"الوكالة: {m.AgencyName} ({m.AgencyId})");
            sb.Append($" | حراجات[رعوي:{m.FarmerCommission:F2}({m.FarmerCommissionType})/{m.AccFarmerId}");
            sb.Append($", مشتري:{m.BuyerFee:F2}({m.BuyerFeeType})/{m.AccBuyerId}");
            sb.Append($", إضافي:{m.OfficeFee:F2}({m.OfficeFeeType})/{m.AccOfficeId}");
            sb.Append($", وسيط_حراجات:{m.AuctionClearingAccId}");
            sb.Append($", سماح تعديل:{(m.AllowOverrideInInvoice ? "نعم" : "لا")}]");
            sb.Append($" | مسوّق[متاجرة:{m.MarketerTradingAccId}");
            sb.Append($", وكالة:{m.MarketerAgencyDiscount:F2}({m.MarketerAgencyDiscountType})/{m.MarketerAgencyDiscountAccId}");
            sb.Append($", مكتب:{m.MarketerOfficeServiceDiscount:F2}({m.MarketerOfficeServiceDiscountType})/{m.MarketerOfficeDiscountAccId}");
            sb.Append($", آخر:{m.MarketerOtherDiscount:F2}({m.MarketerOtherDiscountType})/{m.MarketerOtherDiscountAccId}");
            sb.Append($", مشتري:{m.MarketerBuyerCommission:F2}({m.MarketerBuyerCommissionType})/{m.MarketerBuyerCommissionAccId}]");
            sb.Append($" | عام[زكاة:{m.ZakatPercent:F2}({m.ZakatType})/{m.ZakatAccId}");
            sb.Append($", إضافي1:{m.MarketerExtraDiscount1:F2}({m.MarketerExtraDiscount1Type})/{m.MarketerExtraDiscount1AccId}");
            sb.Append($", إضافي2:{m.MarketerExtraDiscount2:F2}({m.MarketerExtraDiscount2Type})/{m.MarketerExtraDiscount2AccId}]");
            return sb.ToString();
        }

        public async Task<int> SaveAgencySettingsAsync(
            AgencySettingsSaveModel model,
            bool isNew,
            SqlTransaction transaction)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            if (transaction == null || transaction.Connection == null)
                throw new ArgumentNullException(nameof(transaction));

            // 1. فحص الأطوال والقيم المحاسبية
            string cleanName = model.AgencyName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(cleanName))
                throw new InvalidOperationException("يجب إدخال اسم الوكالة (عربي).");
            if (cleanName.Length > 150)
                throw new InvalidOperationException("اسم الوكالة (عربي) يتجاوز الحد الأقصى المسموح (150 حرفاً).");

            if (string.IsNullOrWhiteSpace(model.AccFarmerId) || string.IsNullOrWhiteSpace(model.AccBuyerId))
                throw new InvalidOperationException("يجب ربط حسابَي وكالة الرعوي ووكالة المشتري في تبويب تهيئة الحراجات.");

            ValidatePolicyValue("وكالة الرعوي (الحراجات)", model.FarmerCommission, model.FarmerCommissionType = NormalizeType(model.FarmerCommissionType, "PERCENT"));
            ValidatePolicyValue("وكالة المشتري (الحراجات)", model.BuyerFee, model.BuyerFeeType = NormalizeType(model.BuyerFeeType, "FIXED"));
            ValidatePolicyValue("خصم إضافي (الحراجات)", model.OfficeFee, model.OfficeFeeType = NormalizeType(model.OfficeFeeType, "FIXED"));
            ValidatePolicyValue("خصم الوكالة (المسوّق)", model.MarketerAgencyDiscount, model.MarketerAgencyDiscountType = NormalizeType(model.MarketerAgencyDiscountType, "PERCENT"));
            ValidatePolicyValue("خدمة مكتب (المسوّق)", model.MarketerOfficeServiceDiscount, model.MarketerOfficeServiceDiscountType = NormalizeType(model.MarketerOfficeServiceDiscountType, "FIXED"));
            ValidatePolicyValue("خصم آخر (المسوّق)", model.MarketerOtherDiscount, model.MarketerOtherDiscountType = NormalizeType(model.MarketerOtherDiscountType, "FIXED"));
            ValidatePolicyValue("وكالة المشتري (المسوّق)", model.MarketerBuyerCommission, model.MarketerBuyerCommissionType = NormalizeType(model.MarketerBuyerCommissionType, "FIXED"));
            ValidatePolicyValue("خصم إضافي 1 (عام)", model.MarketerExtraDiscount1, model.MarketerExtraDiscount1Type = NormalizeType(model.MarketerExtraDiscount1Type, "FIXED"));
            ValidatePolicyValue("خصم إضافي 2 (عام)", model.MarketerExtraDiscount2, model.MarketerExtraDiscount2Type = NormalizeType(model.MarketerExtraDiscount2Type, "FIXED"));
            ValidatePolicyValue("الزكاة (عام)", model.ZakatPercent, model.ZakatType = NormalizeType(model.ZakatType, "PERCENT"));

            if (model.ZakatPercent > 99999.9999m)
                throw new InvalidOperationException("قيمة الزكاة تتجاوز السعة التخزينية المسموحة (99999.9999).");

            // 2. تجهيز قائمة الحسابات الممرّرة والتحقق من صحتها وحماية الحسابات المجمّدة
            var newAccountsMap = new Dictionary<string, (string Label, string NewAccId)>
            {
                [SystemConstants.Columns.Acc_Farmer_Commission] = ("حساب وكالة الرعوي (الحراجات)", model.AccFarmerId?.Trim() ?? string.Empty),
                [SystemConstants.Columns.Acc_Buyer_Fee] = ("حساب وكالة المشتري (الحراجات)", model.AccBuyerId?.Trim() ?? string.Empty),
                [SystemConstants.Columns.Acc_Additional_Discount] = ("حساب الخصم الإضافي (الحراجات)", model.AccOfficeId?.Trim() ?? string.Empty),
                [SystemConstants.Columns.Auction_Clearing_Acc_ID] = ("حساب وسيط الحراجات", model.AuctionClearingAccId?.Trim() ?? string.Empty),
                ["Marketer_Trading_Acc_ID"] = ("حساب المتاجرة (المسوّق)", model.MarketerTradingAccId?.Trim() ?? string.Empty),
                ["Marketer_Agency_Discount_Acc_ID"] = ("حساب خصم الوكالة (المسوّق)", model.MarketerAgencyDiscountAccId?.Trim() ?? string.Empty),
                ["Marketer_Office_Discount_Acc_ID"] = ("حساب خدمة المكتب (المسوّق)", model.MarketerOfficeDiscountAccId?.Trim() ?? string.Empty),
                ["Marketer_Other_Discount_Acc_ID"] = ("حساب الخصم الآخر (المسوّق)", model.MarketerOtherDiscountAccId?.Trim() ?? string.Empty),
                ["Marketer_Buyer_Commission_Acc_ID"] = ("حساب وكالة المشتري (المسوّق)", model.MarketerBuyerCommissionAccId?.Trim() ?? string.Empty),
                ["Marketer_Extra_Discount_1_Acc_ID"] = ("حساب خصم إضافي 1", model.MarketerExtraDiscount1AccId?.Trim() ?? string.Empty),
                ["Marketer_Extra_Discount_2_Acc_ID"] = ("حساب خصم إضافي 2", model.MarketerExtraDiscount2AccId?.Trim() ?? string.Empty),
                ["Zakat_Acc_ID"] = ("حساب الزكاة", model.ZakatAccId?.Trim() ?? string.Empty)
            };

            var previousAccountsMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (isNew)
            {
                // حماية ذرية لسياسة السجل الوحيد
                object existingCount = await DatabaseHelper.ExecuteScalarAsync(
                    $"SELECT COUNT(1) FROM {SystemConstants.Tables.Agency_Settings} WITH (UPDLOCK, HOLDLOCK)",
                    null, transaction);

                if (existingCount != null && existingCount != DBNull.Value && Convert.ToInt32(existingCount) > 0)
                    throw new InvalidOperationException("تضارب سجل وحيد: تم إنشاء سجل إعدادات الوكالة مسبقاً من شاشة أخرى. يرجى التراجع وتحديث الشاشة.");
            }
            else
            {
                // قراءة السجل الحالي بقفل UPDLOCK وفحص الحسابات المجمدة قبل التحديث
                DataTable dtExisting = await GetAgencyByIdAsync(model.AgencyId, transaction);
                if (dtExisting == null || dtExisting.Rows.Count == 0)
                    throw new InvalidOperationException("لم يتم العثور على سجل إعدادات الوكالة المطلوب تعديله.");

                DataRow oldRow = dtExisting.Rows[0];
                foreach (var key in newAccountsMap.Keys)
                {
                    string oldAcc = (dtExisting.Columns.Contains(key) && oldRow[key] != DBNull.Value)
                        ? oldRow[key].ToString().Trim()
                        : string.Empty;
                    previousAccountsMap[key] = oldAcc;
                }

                bool hasAgencyMovements = await CheckIfAgencyHasMovementsAsync(model.AgencyId, transaction);
                if (hasAgencyMovements)
                {
                    var movedAccounts = await GetAccountsWithMovementsAsync(previousAccountsMap.Values, transaction);
                    foreach (var kvp in newAccountsMap)
                    {
                        string oldAcc = previousAccountsMap[kvp.Key];
                        string newAcc = kvp.Value.NewAccId;
                        if (!string.IsNullOrWhiteSpace(oldAcc) &&
                            movedAccounts.Contains(oldAcc) &&
                            !string.Equals(oldAcc, newAcc, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new InvalidOperationException(
                                $"حظر رقابي: لا يمكن تغيير [{kvp.Value.Label}] ({oldAcc}) لوجود حركات مالية سابقة مرتبطة به.");
                        }
                    }
                }
            }

            // التحقق من وجود كافة الحسابات المدخلة في دليل الحسابات وعدم توقف أي حساب جديد/معدّل
            foreach (var kvp in newAccountsMap)
            {
                string accId = kvp.Value.NewAccId;
                if (string.IsNullOrWhiteSpace(accId)) continue;

                var accInfo = await GetAccountInfoAsync(accId, transaction);
                if (!accInfo.Exists)
                    throw new InvalidOperationException($"رقم الحساب [{accId}] المحدد في «{kvp.Value.Label}» غير موجود في دليل الحسابات.");

                bool isChanged = isNew ||
                                 !previousAccountsMap.TryGetValue(kvp.Key, out string prevAcc) ||
                                 !string.Equals(prevAcc, accId, StringComparison.OrdinalIgnoreCase);

                if (isChanged && accInfo.IsStopped)
                    throw new InvalidOperationException($"الحساب [{accId} - {accInfo.AccName}] المحدد في «{kvp.Value.Label}» موقوف ولا يمكن ربطه.");
            }

            // 3. تنفيذ الإدراج أو التحديث مع RowVersion
            if (isNew)
            {
                string insertSql = $@"
                    INSERT INTO {SystemConstants.Tables.Agency_Settings}
                    (
                        {SystemConstants.Columns.Agency_Name},
                        {SystemConstants.Columns.Eng_Agency_Name},
                        {SystemConstants.Columns.Agency_Phone1},
                        {SystemConstants.Columns.Agency_Phone2},
                        {SystemConstants.Columns.Agency_Address},
                        {SystemConstants.Columns.Eng_Agency_Address},
                        {SystemConstants.Columns.Agency_Notes},
                        {SystemConstants.Columns.Eng_Agency_Notes},
                        {SystemConstants.Columns.Farmer_Commission_Percent},
                        Farmer_Commission_Type,
                        {SystemConstants.Columns.Buyer_Fee_Per_Package},
                        Buyer_Fee_Type,
                        {SystemConstants.Columns.Office_Service_Fee},
                        Office_Service_Fee_Type,
                        {SystemConstants.Columns.Allow_Override_In_Invoice},
                        {SystemConstants.Columns.Acc_Farmer_Commission},
                        {SystemConstants.Columns.Acc_Buyer_Fee},
                        {SystemConstants.Columns.Acc_Additional_Discount},
                        {SystemConstants.Columns.Auction_Clearing_Acc_ID},
                        Marketer_Agency_Discount,
                        Marketer_Agency_Discount_Type,
                        Marketer_Office_Service_Discount,
                        Marketer_Office_Service_Discount_Type,
                        Marketer_Other_Discount,
                        Marketer_Other_Discount_Type,
                        Marketer_Buyer_Commission,
                        Marketer_Buyer_Commission_Type,
                        Marketer_Extra_Discount_1,
                        Marketer_Extra_Discount_1_Type,
                        Marketer_Extra_Discount_2,
                        Marketer_Extra_Discount_2_Type,
                        Marketer_Trading_Acc_ID,
                        Marketer_Agency_Discount_Acc_ID,
                        Marketer_Office_Discount_Acc_ID,
                        Marketer_Other_Discount_Acc_ID,
                        Marketer_Buyer_Commission_Acc_ID,
                        Marketer_Extra_Discount_1_Acc_ID,
                        Marketer_Extra_Discount_2_Acc_ID,
                        Zakat_Percent,
                        Zakat_Type,
                        Zakat_Acc_ID,
                        {SystemConstants.Columns.Created_By},
                        {SystemConstants.Columns.Created_At}
                    )
                    VALUES
                    (
                        @AgencyName, @EngAgencyName, @Phone1, @Phone2, @Address, @EngAddress,
                        @Notes, @EngNotes,
                        @FarmerComm, @FarmerCommType, @BuyerFee, @BuyerFeeType, @OfficeFee, @OfficeFeeType,
                        @AllowOverride, @AccFarmerId, @AccBuyerId, @AccOfficeId, @AucClearingAcc,
                        @MktAgencyDisc, @MktAgencyDiscType,
                        @MktOfficeDisc, @MktOfficeDiscType,
                        @MktOtherDisc, @MktOtherDiscType,
                        @MktBuyerComm, @MktBuyerCommType,
                        @MktExtra1, @MktExtra1Type,
                        @MktExtra2, @MktExtra2Type,
                        @MktTradingAcc, @MktAgencyAcc, @MktOfficeAcc, @MktOtherAcc, @MktBuyerAcc,
                        @MktExtra1Acc, @MktExtra2Acc,
                        @ZakatPercent, @ZakatType, @ZakatAcc,
                        @UserId, GETDATE()
                    );
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                object scalarObj = await DatabaseHelper.ExecuteScalarAsync(
                    insertSql, BuildSaveParameters(model, includeUpdateKeys: false), transaction);

                int newId = (scalarObj != null && scalarObj != DBNull.Value) ? Convert.ToInt32(scalarObj) : 0;
                model.AgencyId = newId;
                return newId;
            }
            else
            {
                string updateSql = $@"
                    UPDATE {SystemConstants.Tables.Agency_Settings}
                    SET
                        {SystemConstants.Columns.Agency_Name} = @AgencyName,
                        {SystemConstants.Columns.Eng_Agency_Name} = @EngAgencyName,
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
                        {SystemConstants.Columns.Acc_Farmer_Commission} = @AccFarmerId,
                        {SystemConstants.Columns.Acc_Buyer_Fee} = @AccBuyerId,
                        {SystemConstants.Columns.Acc_Additional_Discount} = @AccOfficeId,
                        {SystemConstants.Columns.Auction_Clearing_Acc_ID} = @AucClearingAcc,
                        Marketer_Agency_Discount = @MktAgencyDisc,
                        Marketer_Agency_Discount_Type = @MktAgencyDiscType,
                        Marketer_Office_Service_Discount = @MktOfficeDisc,
                        Marketer_Office_Service_Discount_Type = @MktOfficeDiscType,
                        Marketer_Other_Discount = @MktOtherDisc,
                        Marketer_Other_Discount_Type = @MktOtherDiscType,
                        Marketer_Buyer_Commission = @MktBuyerComm,
                        Marketer_Buyer_Commission_Type = @MktBuyerCommType,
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
                    WHERE {SystemConstants.Columns.Agency_ID} = @AgencyID
                      AND RowVersion = @OldRowVersion";

                int rows = await DatabaseHelper.ExecuteNonQueryAsync(
                    updateSql, BuildSaveParameters(model, includeUpdateKeys: true), transaction);

                if (rows == 0)
                    throw new InvalidOperationException("تضارب بيانات: تم تعديل إعدادات الوكالة من قِبل مستخدم آخر أثناء استعراضك لها. يرجى التراجع وتحديث الشاشة.");

                return model.AgencyId;
            }
        }

        private static void ValidatePolicyValue(string label, decimal value, string typeCode)
        {
            if (value < 0m)
                throw new InvalidOperationException($"قيمة «{label}» لا يمكن أن تكون سالبة.");

            if (string.Equals(typeCode, "PERCENT", StringComparison.OrdinalIgnoreCase) && value > 100m)
                throw new InvalidOperationException($"النسبة المئوية في «{label}» ({value:F2}%) لا يمكن أن تتجاوز 100%.");
        }

        private static SqlParameter CreateDecimalParam(string name, decimal value, byte precision = 18, byte scale = 4)
        {
            return new SqlParameter(name, SqlDbType.Decimal)
            {
                Precision = precision,
                Scale = scale,
                Value = value
            };
        }

        private static object ToDbString(string val) =>
            string.IsNullOrWhiteSpace(val) ? (object)DBNull.Value : val.Trim();

        private static SqlParameter[] BuildSaveParameters(AgencySettingsSaveModel m, bool includeUpdateKeys)
        {
            var list = new List<SqlParameter>
            {
                new SqlParameter("@AgencyName", SqlDbType.NVarChar, 150) { Value = m.AgencyName.Trim() },
                new SqlParameter("@EngAgencyName", SqlDbType.NVarChar, 255) { Value = ToDbString(m.EngAgencyName) },
                new SqlParameter("@Phone1", SqlDbType.NVarChar, 50) { Value = ToDbString(m.Phone1) },
                new SqlParameter("@Phone2", SqlDbType.NVarChar, 50) { Value = ToDbString(m.Phone2) },
                new SqlParameter("@Address", SqlDbType.NVarChar, 255) { Value = ToDbString(m.Address) },
                new SqlParameter("@EngAddress", SqlDbType.NVarChar, 255) { Value = ToDbString(m.EngAddress) },
                new SqlParameter("@Notes", SqlDbType.NVarChar, -1) { Value = ToDbString(m.Notes) },
                new SqlParameter("@EngNotes", SqlDbType.NVarChar, -1) { Value = ToDbString(m.EngNotes) },

                CreateDecimalParam("@FarmerComm", m.FarmerCommission, 18, 4),
                new SqlParameter("@FarmerCommType", SqlDbType.NVarChar, 20) { Value = m.FarmerCommissionType },
                CreateDecimalParam("@BuyerFee", m.BuyerFee, 18, 4),
                new SqlParameter("@BuyerFeeType", SqlDbType.NVarChar, 20) { Value = m.BuyerFeeType },
                CreateDecimalParam("@OfficeFee", m.OfficeFee, 18, 4),
                new SqlParameter("@OfficeFeeType", SqlDbType.NVarChar, 20) { Value = m.OfficeFeeType },
                new SqlParameter("@AllowOverride", SqlDbType.Bit) { Value = m.AllowOverrideInInvoice },

                new SqlParameter("@AccFarmerId", SqlDbType.NVarChar, 50) { Value = ToDbString(m.AccFarmerId) },
                new SqlParameter("@AccBuyerId", SqlDbType.NVarChar, 50) { Value = ToDbString(m.AccBuyerId) },
                new SqlParameter("@AccOfficeId", SqlDbType.NVarChar, 50) { Value = ToDbString(m.AccOfficeId) },
                new SqlParameter("@AucClearingAcc", SqlDbType.NVarChar, 100) { Value = ToDbString(m.AuctionClearingAccId) },

                CreateDecimalParam("@MktAgencyDisc", m.MarketerAgencyDiscount, 18, 4),
                new SqlParameter("@MktAgencyDiscType", SqlDbType.NVarChar, 20) { Value = m.MarketerAgencyDiscountType },
                CreateDecimalParam("@MktOfficeDisc", m.MarketerOfficeServiceDiscount, 18, 4),
                new SqlParameter("@MktOfficeDiscType", SqlDbType.NVarChar, 20) { Value = m.MarketerOfficeServiceDiscountType },
                CreateDecimalParam("@MktOtherDisc", m.MarketerOtherDiscount, 18, 4),
                new SqlParameter("@MktOtherDiscType", SqlDbType.NVarChar, 20) { Value = m.MarketerOtherDiscountType },
                CreateDecimalParam("@MktBuyerComm", m.MarketerBuyerCommission, 18, 4),
                new SqlParameter("@MktBuyerCommType", SqlDbType.NVarChar, 20) { Value = m.MarketerBuyerCommissionType },
                CreateDecimalParam("@MktExtra1", m.MarketerExtraDiscount1, 18, 4),
                new SqlParameter("@MktExtra1Type", SqlDbType.NVarChar, 20) { Value = m.MarketerExtraDiscount1Type },
                CreateDecimalParam("@MktExtra2", m.MarketerExtraDiscount2, 18, 4),
                new SqlParameter("@MktExtra2Type", SqlDbType.NVarChar, 20) { Value = m.MarketerExtraDiscount2Type },

                new SqlParameter("@MktTradingAcc", SqlDbType.NVarChar, 200) { Value = ToDbString(m.MarketerTradingAccId) },
                new SqlParameter("@MktAgencyAcc", SqlDbType.NVarChar, 200) { Value = ToDbString(m.MarketerAgencyDiscountAccId) },
                new SqlParameter("@MktOfficeAcc", SqlDbType.NVarChar, 200) { Value = ToDbString(m.MarketerOfficeDiscountAccId) },
                new SqlParameter("@MktOtherAcc", SqlDbType.NVarChar, 200) { Value = ToDbString(m.MarketerOtherDiscountAccId) },
                new SqlParameter("@MktBuyerAcc", SqlDbType.NVarChar, 200) { Value = ToDbString(m.MarketerBuyerCommissionAccId) },
                new SqlParameter("@MktExtra1Acc", SqlDbType.NVarChar, 200) { Value = ToDbString(m.MarketerExtraDiscount1AccId) },
                new SqlParameter("@MktExtra2Acc", SqlDbType.NVarChar, 200) { Value = ToDbString(m.MarketerExtraDiscount2AccId) },

                CreateDecimalParam("@ZakatPercent", m.ZakatPercent, 9, 4),
                new SqlParameter("@ZakatType", SqlDbType.NVarChar, 20) { Value = m.ZakatType },
                new SqlParameter("@ZakatAcc", SqlDbType.NVarChar, 200) { Value = ToDbString(m.ZakatAccId) },

                new SqlParameter("@UserId", SqlDbType.Int) { Value = m.UserId > 0 ? (object)m.UserId : DBNull.Value }
            };

            if (includeUpdateKeys)
            {
                list.Add(new SqlParameter("@AgencyID", SqlDbType.Int) { Value = m.AgencyId });
                list.Add(new SqlParameter("@OldRowVersion", SqlDbType.Timestamp) { Value = m.RowVersion ?? (object)DBNull.Value });
            }

            return list.ToArray();
        }

        #endregion
    }
}