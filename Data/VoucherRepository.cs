using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks; // 🌟 دعم التزامن
using AlRowad_ERP.Core;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using AlRowad_ERP.Core.Constants;

namespace AlRowad_ERP.Data
{
    public static class VoucherRepository
    {
        // 🌟 توليد رقم السند بشكل لا متزامن وآمن بالبارامترات
        public static async Task<string> GetNewVoucherNoAsync(int docTypeId)
        {
            string query = "SELECT ISNULL(MAX(CAST(Voucher_No AS INT)), 0) + 1 FROM Cash_Vouchers WHERE ISNUMERIC(Voucher_No) = 1 AND Doc_Type_ID = @DocTypeID";
            object res = await DatabaseHelper.ExecuteScalarAsync(query, new[] { new SqlParameter("@DocTypeID", docTypeId) });
            return res != null ? res.ToString().PadLeft(4, '0') : "0001";
        }

        public static string GetVouchersSearchQuery(int docTypeId)
        {
            return $"SELECT Voucher_ID, Voucher_No AS [رقم السند], Voucher_Date AS [التاريخ], Amount AS [المبلغ] FROM Cash_Vouchers WHERE Doc_Type_ID = {docTypeId}";
        }

        // 🌟 صياغة البيان الموحدة لقيود السندات (نوع المستند | البيان إن توفر)
        public static string BuildJournalDescription(string docTypeTitle, string rawNotes)
        {
            string title = docTypeTitle?.Trim() ?? string.Empty;
            string cleanNotes = rawNotes?.Trim() ?? string.Empty;

            return string.IsNullOrWhiteSpace(cleanNotes)
                ? title
                : $"{title} | {cleanNotes}";
        }
        // 🌟 فحص حي للوجود وحالة الترحيل ونسخة RowVersion في قاعدة البيانات
        public static async Task<(bool Exists, bool IsPosted, byte[] RowVersion)> GetVoucherConcurrencyStateAsync(int voucherId)
        {
            string sql = "SELECT Is_Posted, RowVersion FROM Cash_Vouchers WHERE Voucher_ID = @Vid";
            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[] { new SqlParameter("@Vid", voucherId) });

            if (dt == null || dt.Rows.Count == 0)
                return (false, false, null);

            DataRow r = dt.Rows[0];
            bool isPosted = r["Is_Posted"] != DBNull.Value && Convert.ToBoolean(r["Is_Posted"]);
            byte[] rowVersion = r["RowVersion"] != DBNull.Value ? (byte[])r["RowVersion"] : null;

            return (true, isPosted, rowVersion);
        }

        // 🌟 مقارنة بايت ببايت لنسخة RowVersion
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

        // 🌟 بناء لقطة تدقيق تفصيلية (للرأس والسطور) تُستخدم في Old_Values و New_Values لسجل الرقابة
        public static string BuildAuditSummary(CashVoucherHeader voucher)
        {
            if (voucher == null) return string.Empty;

            var sb = new StringBuilder();
            sb.Append($"رقم السند: {voucher.VoucherNo} | التاريخ: {voucher.VoucherDate:yyyy/MM/dd} | الصندوق/البنك: {voucher.BoxAccID}");
            sb.Append($" | المبلغ: {voucher.Amount:N2} | العملة: {voucher.CurID} | الصرف: {voucher.ExchangeRate:F4}");

            if (voucher.AmountForeign > 0)
                sb.Append($" | الأجنبي: {voucher.AmountForeign:N2}");

            sb.Append($" | البيان: {(string.IsNullOrWhiteSpace(voucher.Notes) ? "-" : voucher.Notes.Trim())}");

            if (voucher.Details != null && voucher.Details.Count > 0)
            {
                sb.Append(" || التفاصيل: ");
                for (int i = 0; i < voucher.Details.Count; i++)
                {
                    var d = voucher.Details[i];
                    if (i > 0) sb.Append(" ; ");
                    sb.Append($"[حساب: {d.AccID} ({d.AccName}) | مدين: {d.AmountDebit:N2} | دائن: {d.AmountCredit:N2} | عملة: {d.CurrencyID} | صرف: {d.ExchangeRate:F4}");
                    if (d.AmountForeign > 0)
                        sb.Append($" | أجنبي: {d.AmountForeign:N2}");
                    if (!string.IsNullOrWhiteSpace(d.Notes))
                        sb.Append($" | بيان: {d.Notes.Trim()}");
                    sb.Append("]");
                }
            }

            return sb.ToString();
        }

        // 🌟 الحفظ اللامتزامن المدعوم بالـ Transactions والثوابت
        public static async Task<int> SaveVoucherAsync(CashVoucherHeader voucher, FormMode mode, SqlTransaction trans)
        {
            int savedVoucherId = voucher.VoucherID;

            if (mode == FormMode.Edit)
            {
                string sqlUpdate = $@"UPDATE Cash_Vouchers 
                                     SET Voucher_Date = @Date, Box_Acc_ID = @BoxAcc, Amount = @Amount, 
                                         Amount_Foreign = @AmountForeign, Cur_ID = @CurID, 
                                         Exchange_Rate = @ExchRate, Notes = @Notes, Is_Posted = @IsPosted,
                                         {SystemConstants.AuditFields.UpdatedBy} = @UpdatedBy, {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                                     WHERE Voucher_ID = @VoucherID AND RowVersion = @OldRowVersion";

                SqlParameter[] pUpd = {
                    new SqlParameter("@VoucherID", voucher.VoucherID),
                    new SqlParameter("@Date", voucher.VoucherDate),
                    new SqlParameter("@BoxAcc", voucher.BoxAccID),
                    new SqlParameter("@Amount", voucher.Amount),
                    new SqlParameter("@AmountForeign", voucher.AmountForeign > 0 ? (object)voucher.AmountForeign : DBNull.Value),
                    new SqlParameter("@CurID", voucher.CurID),
                    new SqlParameter("@ExchRate", voucher.ExchangeRate),
                    new SqlParameter("@Notes", string.IsNullOrWhiteSpace(voucher.Notes) ? (object)DBNull.Value : voucher.Notes),
                    new SqlParameter("@IsPosted", voucher.IsPosted),
                    new SqlParameter("@UpdatedBy", voucher.UpdatedBy > 0 ? (object)voucher.UpdatedBy : DBNull.Value),
                    new SqlParameter("@OldRowVersion", SqlDbType.Timestamp) { Value = voucher.RowVersion ?? (object)DBNull.Value }
                };

                int rowsAffected = await DatabaseHelper.ExecuteNonQueryAsync(sqlUpdate, pUpd, trans);

                if (rowsAffected == 0)
                {
                    throw new InvalidOperationException("تضارب مالي خطير: تم تعديل هذا السند من قبل محاسب آخر أثناء استعراضك له. تم إيقاف عملية الحفظ لحماية القيود المحاسبية. يرجى التراجع وتحديث الشاشة.");
                }

                await DatabaseHelper.ExecuteNonQueryAsync("DELETE FROM Cash_Voucher_Details WHERE Voucher_ID = @VoucherID", new[] { new SqlParameter("@VoucherID", voucher.VoucherID) }, trans);
                await DatabaseHelper.ExecuteNonQueryAsync("DELETE FROM Journal_Details WHERE Journal_ID IN (SELECT Journal_ID FROM Journal_Entries WHERE Reference_No = @No AND Entry_Type = @Type)", new[] { new SqlParameter("@No", voucher.VoucherNo), new SqlParameter("@Type", voucher.DocTypeID) }, trans);
                await DatabaseHelper.ExecuteNonQueryAsync("DELETE FROM Journal_Entries WHERE Reference_No = @No AND Entry_Type = @Type", new[] { new SqlParameter("@No", voucher.VoucherNo), new SqlParameter("@Type", voucher.DocTypeID) }, trans);
            }
            else if (mode == FormMode.New)
            {
                string sqlInsert = $@"INSERT INTO Cash_Vouchers 
                                     (Voucher_No, Voucher_Date, Doc_Type_ID, Box_Acc_ID, Amount, Amount_Foreign, Cur_ID, Exchange_Rate, Notes, Is_Posted, {SystemConstants.AuditFields.CreatedBy}, {SystemConstants.AuditFields.CreatedAt}) 
                                     VALUES 
                                     (@No, @Date, @DocType, @BoxAcc, @Amount, @AmountForeign, @CurID, @ExchRate, @Notes, @IsPosted, @CreatedBy, GETDATE()); 
                                     SELECT SCOPE_IDENTITY();";

                SqlParameter[] pIns = {
                    new SqlParameter("@No", voucher.VoucherNo),
                    new SqlParameter("@Date", voucher.VoucherDate),
                    new SqlParameter("@DocType", voucher.DocTypeID),
                    new SqlParameter("@BoxAcc", voucher.BoxAccID),
                    new SqlParameter("@Amount", voucher.Amount),
                    new SqlParameter("@AmountForeign", voucher.AmountForeign > 0 ? (object)voucher.AmountForeign : DBNull.Value),
                    new SqlParameter("@CurID", voucher.CurID),
                    new SqlParameter("@ExchRate", voucher.ExchangeRate),
                    new SqlParameter("@Notes", string.IsNullOrWhiteSpace(voucher.Notes) ? (object)DBNull.Value : voucher.Notes),
                    new SqlParameter("@IsPosted", voucher.IsPosted),
                    new SqlParameter("@CreatedBy", voucher.CreatedBy > 0 ? (object)voucher.CreatedBy : DBNull.Value)
                };

                object res = await DatabaseHelper.ExecuteScalarAsync(sqlInsert, pIns, trans);
                savedVoucherId = Convert.ToInt32(res);
            }

            string sqlDetail = @"INSERT INTO Cash_Voucher_Details 
                                 (Voucher_ID, Acc_ID, Amount_Credit, Amount_Debit, Currency_ID, Exchange_Rate, Amount_Foreign, Notes) 
                                 VALUES 
                                 (@VoucherID, @AccID, @Credit, @Debit, @CurrencyID, @ExchangeRate, @AmountForeign, @Notes)";

            foreach (var det in voucher.Details)
            {
                if (det.AmountCredit <= 0 && det.AmountDebit <= 0)
                {
                    throw new Exception($"خطأ محاسبي: لا يمكن تمرير الحساب [{det.AccID}] بقيمة صفرية إلى قاعدة البيانات.");
                }

                SqlParameter[] pDet = {
                    new SqlParameter("@VoucherID", savedVoucherId),
                    new SqlParameter("@AccID", det.AccID),
                    new SqlParameter("@Credit", det.AmountCredit),
                    new SqlParameter("@Debit", det.AmountDebit),
                    new SqlParameter("@CurrencyID", det.CurrencyID),
                    new SqlParameter("@ExchangeRate", det.ExchangeRate),
                    new SqlParameter("@AmountForeign", det.AmountForeign > 0 ? (object)det.AmountForeign : DBNull.Value),
                    new SqlParameter("@Notes", string.IsNullOrWhiteSpace(det.Notes) ? (object)DBNull.Value : det.Notes)
                };

                await DatabaseHelper.ExecuteNonQueryAsync(sqlDetail, pDet, trans);
            }

            return savedVoucherId;
        }

        // 🌟 الحذف اللامتزامن
        public static async Task DeleteVoucherAsync(int voucherId, string voucherNo, int docTypeId, SqlTransaction trans)
        {
            await DatabaseHelper.ExecuteNonQueryAsync("DELETE FROM Journal_Details WHERE Journal_ID IN (SELECT Journal_ID FROM Journal_Entries WHERE Reference_No = @No AND Entry_Type = @Type)", new[] { new SqlParameter("@No", voucherNo), new SqlParameter("@Type", docTypeId) }, trans);
            await DatabaseHelper.ExecuteNonQueryAsync("DELETE FROM Journal_Entries WHERE Reference_No = @No AND Entry_Type = @Type", new[] { new SqlParameter("@No", voucherNo), new SqlParameter("@Type", docTypeId) }, trans);
            await DatabaseHelper.ExecuteNonQueryAsync("DELETE FROM Cash_Voucher_Details WHERE Voucher_ID = @VoucherID", new[] { new SqlParameter("@VoucherID", voucherId) }, trans);
            await DatabaseHelper.ExecuteNonQueryAsync("DELETE FROM Cash_Vouchers WHERE Voucher_ID = @VoucherID", new[] { new SqlParameter("@VoucherID", voucherId) }, trans);
        }

        // 🌟 جلب كائن السند بشكل لا متزامن
        public static async Task<CashVoucherHeader> GetVoucherAsync(int voucherId)
        {
            string queryHeader = $@"
                SELECT v.*, 
                       ISNULL(uc.Full_Name, uc.Username) AS CreatedByName,
                       ISNULL(uu.Full_Name, uu.Username) AS UpdatedByName
                FROM Cash_Vouchers v
                LEFT JOIN Users uc ON v.{SystemConstants.AuditFields.CreatedBy} = uc.User_ID
                LEFT JOIN Users uu ON v.{SystemConstants.AuditFields.UpdatedBy} = uu.User_ID
                WHERE v.Voucher_ID = @Vid";

            DataTable dtHeader = await DatabaseHelper.GetTableAsync(queryHeader, new[] { new SqlParameter("@Vid", voucherId) });
            if (dtHeader.Rows.Count == 0) return null;

            DataRow r = dtHeader.Rows[0];
            CashVoucherHeader voucher = new CashVoucherHeader
            {
                VoucherID = voucherId,
                VoucherNo = r["Voucher_No"].ToString(),
                VoucherDate = Convert.ToDateTime(r["Voucher_Date"]),
                DocTypeID = Convert.ToInt32(r["Doc_Type_ID"]),
                BoxAccID = r["Box_Acc_ID"].ToString(),
                Amount = Convert.ToDecimal(r["Amount"]),
                AmountForeign = r["Amount_Foreign"] != DBNull.Value ? Convert.ToDecimal(r["Amount_Foreign"]) : 0,
                CurID = Convert.ToInt32(r["Cur_ID"]),
                ExchangeRate = Convert.ToDecimal(r["Exchange_Rate"]),
                Notes = r["Notes"] != DBNull.Value ? r["Notes"].ToString() : string.Empty,
                IsPosted = (dtHeader.Columns.Contains("Is_Posted") && r["Is_Posted"] != DBNull.Value) ? Convert.ToInt32(Convert.ToBoolean(r["Is_Posted"])) : 0,

                RowVersion = (dtHeader.Columns.Contains("RowVersion") && r["RowVersion"] != DBNull.Value) ? (byte[])r["RowVersion"] : null,

                CreatedBy = r[SystemConstants.AuditFields.CreatedBy] != DBNull.Value ? Convert.ToInt32(r[SystemConstants.AuditFields.CreatedBy]) : 0,
                CreatedByName = r["CreatedByName"] != DBNull.Value ? r["CreatedByName"].ToString() : "",
                CreatedAt = r[SystemConstants.AuditFields.CreatedAt] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r[SystemConstants.AuditFields.CreatedAt]) : null,

                UpdatedBy = r[SystemConstants.AuditFields.UpdatedBy] != DBNull.Value ? Convert.ToInt32(r[SystemConstants.AuditFields.UpdatedBy]) : 0,
                UpdatedByName = r["UpdatedByName"] != DBNull.Value ? r["UpdatedByName"].ToString() : "",
                UpdatedAt = r[SystemConstants.AuditFields.UpdatedAt] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r[SystemConstants.AuditFields.UpdatedAt]) : null
            };

            DataTable dtDetails = await DatabaseHelper.GetTableAsync("SELECT D.*, A.Acc_Name FROM Cash_Voucher_Details D INNER JOIN Accounts A ON D.Acc_ID = A.Acc_ID WHERE D.Voucher_ID = @Vid", new[] { new SqlParameter("@Vid", voucherId) });
            foreach (DataRow rowDet in dtDetails.Rows)
            {
                voucher.Details.Add(new CashVoucherDetail
                {
                    AccID = rowDet["Acc_ID"].ToString(),
                    AccName = rowDet["Acc_Name"].ToString(),
                    AmountCredit = Convert.ToDecimal(rowDet["Amount_Credit"]),
                    AmountDebit = Convert.ToDecimal(rowDet["Amount_Debit"]),
                    CurrencyID = Convert.ToInt32(rowDet["Currency_ID"]),
                    ExchangeRate = Convert.ToDecimal(rowDet["Exchange_Rate"]),
                    AmountForeign = rowDet["Amount_Foreign"] != DBNull.Value ? Convert.ToDecimal(rowDet["Amount_Foreign"]) : 0,
                    Notes = rowDet["Notes"] != DBNull.Value ? rowDet["Notes"].ToString() : string.Empty
                });
            }
            return voucher;
        }
                                                                                                                                    
    }
}