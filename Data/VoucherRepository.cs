using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public static class VoucherRepository
    {
        // 🌟 توليد رقم السند للعرض الأولي بشكل لا متزامن
        public static async Task<string> GetNewVoucherNoAsync(int docTypeId)
        {
            string query = "SELECT ISNULL(MAX(CAST(Voucher_No AS INT)), 0) + 1 FROM Cash_Vouchers WHERE ISNUMERIC(Voucher_No) = 1 AND Doc_Type_ID = @DocTypeID";
            object res = await DatabaseHelper.ExecuteScalarAsync(query, new[] { new SqlParameter("@DocTypeID", docTypeId) });
            return res != null ? res.ToString().PadLeft(4, '0') : "0001";
        }

        // 🌟 توليد ذري لرقم السند داخل SqlTransaction لمنع التكرار عند الإضافة المتزامنة
        private static async Task<string> GetNextVoucherNoInTransactionAsync(int docTypeId, SqlTransaction trans)
        {
            string query = "SELECT ISNULL(MAX(CAST(Voucher_No AS INT)), 0) + 1 FROM Cash_Vouchers WITH (UPDLOCK, HOLDLOCK) WHERE ISNUMERIC(Voucher_No) = 1 AND Doc_Type_ID = @DocTypeID";
            object res = await DatabaseHelper.ExecuteScalarAsync(query, new[] { new SqlParameter("@DocTypeID", docTypeId) }, trans);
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

        // 🌟 فحص حي للوجود وحالة الترحيل وتاريخ السند ونسخة RowVersion في قاعدة البيانات
        public static async Task<(bool Exists, bool IsPosted, DateTime VoucherDate, byte[] RowVersion)> GetVoucherConcurrencyStateAsync(int voucherId)
        {
            string sql = "SELECT Is_Posted, Voucher_Date, RowVersion FROM Cash_Vouchers WHERE Voucher_ID = @Vid";
            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[] { new SqlParameter("@Vid", voucherId) });

            if (dt == null || dt.Rows.Count == 0)
                return (false, false, DateTime.MinValue, null);

            DataRow r = dt.Rows[0];
            bool isPosted = r["Is_Posted"] != DBNull.Value && Convert.ToBoolean(r["Is_Posted"]);
            DateTime voucherDate = r["Voucher_Date"] != DBNull.Value ? Convert.ToDateTime(r["Voucher_Date"]) : DateTime.MinValue;
            byte[] rowVersion = r["RowVersion"] != DBNull.Value ? (byte[])r["RowVersion"] : null;

            return (true, isPosted, voucherDate, rowVersion);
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

        // 🌟 الحفظ اللامتزامن المدعوم بالـ Transactions وتأمين تفرد رقم السند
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
                    object existsObj = await DatabaseHelper.ExecuteScalarAsync(
                        "SELECT COUNT(1) FROM Cash_Vouchers WHERE Voucher_ID = @VoucherID",
                        new[] { new SqlParameter("@VoucherID", voucher.VoucherID) },
                        trans);

                    bool stillExists = existsObj != null && Convert.ToInt32(existsObj) > 0;
                    if (!stillExists)
                    {
                        throw new InvalidOperationException("تضارب مالي خطير: تم حذف هذا السند من شاشة أخرى أو من قِبل مستخدم آخر. يرجى النقر على «تراجع» لإعادة الشاشة لوضع العرض.");
                    }

                    throw new InvalidOperationException("تضارب مالي خطير: تم تعديل هذا السند من قبل محاسب آخر أثناء استعراضك له. تم إيقاف عملية الحفظ لحماية القيود المحاسبية. يرجى التراجع وتحديث الشاشة.");
                }

                await DatabaseHelper.ExecuteNonQueryAsync("DELETE FROM Cash_Voucher_Details WHERE Voucher_ID = @VoucherID", new[] { new SqlParameter("@VoucherID", voucher.VoucherID) }, trans);
                await DatabaseHelper.ExecuteNonQueryAsync("DELETE FROM Journal_Details WHERE Journal_ID IN (SELECT Journal_ID FROM Journal_Entries WHERE Reference_No = @No AND Entry_Type = @Type)", new[] { new SqlParameter("@No", voucher.VoucherNo), new SqlParameter("@Type", voucher.DocTypeID) }, trans);
                await DatabaseHelper.ExecuteNonQueryAsync("DELETE FROM Journal_Entries WHERE Reference_No = @No AND Entry_Type = @Type", new[] { new SqlParameter("@No", voucher.VoucherNo), new SqlParameter("@Type", voucher.DocTypeID) }, trans);
            }
            else if (mode == FormMode.New)
            {
                // 🌟 حماية ذرية ضد تكرار رقم السند عند فتح شاشتي «جديد» بالتوازي
                bool needsNewNumber = string.IsNullOrWhiteSpace(voucher.VoucherNo);
                if (!needsNewNumber)
                {
                    object dupObj = await DatabaseHelper.ExecuteScalarAsync(
                        "SELECT COUNT(1) FROM Cash_Vouchers WITH (UPDLOCK, HOLDLOCK) WHERE Voucher_No = @No AND Doc_Type_ID = @DocType",
                        new[] { new SqlParameter("@No", voucher.VoucherNo.Trim()), new SqlParameter("@DocType", voucher.DocTypeID) },
                        trans);

                    needsNewNumber = dupObj != null && Convert.ToInt32(dupObj) > 0;
                }

                if (needsNewNumber)
                {
                    voucher.VoucherNo = await GetNextVoucherNoInTransactionAsync(voucher.DocTypeID, trans);
                }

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
            if (dtHeader == null || dtHeader.Rows.Count == 0) return null;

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
                CreatedByName = r["CreatedByName"] != DBNull.Value ? r["CreatedByName"].ToString() : string.Empty,
                CreatedAt = r[SystemConstants.AuditFields.CreatedAt] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r[SystemConstants.AuditFields.CreatedAt]) : null,
                UpdatedBy = r[SystemConstants.AuditFields.UpdatedBy] != DBNull.Value ? Convert.ToInt32(r[SystemConstants.AuditFields.UpdatedBy]) : 0,
                UpdatedByName = r["UpdatedByName"] != DBNull.Value ? r["UpdatedByName"].ToString() : string.Empty,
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
        // 🌟 جلب بيانات تقرير سند الصرف مهيأة لمحرك RDLC (رأس + سطور + أسماء الحسابات والعملات والمستخدمين)
        public static async Task<List<PaymentVoucherReportDto>> GetPaymentVoucherReportDataAsync(int voucherId)
        {
            string query = $@"
                SELECT 
                    V.Voucher_ID,
                    ISNULL(V.Voucher_No, N'') AS Voucher_No,
                    V.Voucher_Date,
                    V.Doc_Type_ID,
                    ISNULL(DT.Doc_Name, N'سند صرف') AS Doc_Type_Name,
                    CASE 
                        WHEN V.Box_Acc_ID LIKE N'110102%' THEN N'بنكي'
                        ELSE N'نقدي'
                    END AS Payment_Method_Label,
                    ISNULL(V.Box_Acc_ID, N'') AS Box_Acc_ID,
                    ISNULL(BA.Acc_Name, V.Box_Acc_ID) AS Box_Acc_Name,
                    V.Cur_ID AS Header_Cur_ID,
                    ISNULL(HC.Cur_Name, N'') AS Header_Cur_Name,
                    ISNULL(V.Exchange_Rate, 1) AS Header_Exchange_Rate,
                    ISNULL(V.Amount, 0) AS Header_Amount,
                    ISNULL(V.Amount_Foreign, 0) AS Header_Amount_Foreign,
                    ISNULL(V.Notes, N'') AS Header_Notes,
                    CASE 
                        WHEN ISNULL(V.Is_Posted, 0) = 1 THEN N'مرحّل'
                        ELSE N'غير مرحّل'
                    END AS Post_Status_Label,
                    ISNULL(NULLIF(LTRIM(RTRIM(UC.Full_Name)), N''), ISNULL(UC.Username, N'')) AS Created_By_Name,
                    V.{SystemConstants.AuditFields.CreatedAt} AS Created_At,
                    ISNULL(NULLIF(LTRIM(RTRIM(UU.Full_Name)), N''), ISNULL(UU.Username, N'')) AS Updated_By_Name,
                    V.{SystemConstants.AuditFields.UpdatedAt} AS Updated_At,

                    D.Acc_ID,
                    ISNULL(DA.Acc_Name, D.Acc_ID) AS Acc_Name,
                    ISNULL(D.Notes, N'') AS Line_Notes,
                    D.Currency_ID,
                    ISNULL(DC.Cur_Name, N'') AS Currency_Name,
                    ISNULL(D.Exchange_Rate, 1) AS Exchange_Rate,
                    ISNULL(D.Amount_Foreign, 0) AS Amount_Foreign,
                    ISNULL(D.Amount_Debit, 0) AS Amount_Debit
                FROM Cash_Vouchers V
                INNER JOIN Cash_Voucher_Details D ON V.Voucher_ID = D.Voucher_ID
                LEFT JOIN Doc_Types DT ON V.Doc_Type_ID = DT.Doc_Type_ID
                LEFT JOIN Accounts BA ON V.Box_Acc_ID = BA.Acc_ID
                LEFT JOIN Currencies HC ON V.Cur_ID = HC.Cur_ID
                LEFT JOIN Accounts DA ON D.Acc_ID = DA.Acc_ID
                LEFT JOIN Currencies DC ON D.Currency_ID = DC.Cur_ID
                LEFT JOIN Users UC ON V.{SystemConstants.AuditFields.CreatedBy} = UC.User_ID
                LEFT JOIN Users UU ON V.{SystemConstants.AuditFields.UpdatedBy} = UU.User_ID
                WHERE V.Voucher_ID = @VoucherID
                ORDER BY D.Acc_ID ASC";

            DataTable dt = await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@VoucherID", SqlDbType.Int) { Value = voucherId }
            });

            var list = new List<PaymentVoucherReportDto>();
            if (dt == null || dt.Rows.Count == 0) return list;

            foreach (DataRow r in dt.Rows)
            {
                list.Add(new PaymentVoucherReportDto
                {
                    Voucher_ID = Convert.ToInt32(r["Voucher_ID"]),
                    Voucher_No = r["Voucher_No"]?.ToString() ?? string.Empty,
                    Voucher_Date = r["Voucher_Date"] != DBNull.Value ? Convert.ToDateTime(r["Voucher_Date"]) : DateTime.Today,
                    Doc_Type_ID = r["Doc_Type_ID"] != DBNull.Value ? Convert.ToInt32(r["Doc_Type_ID"]) : 2,
                    Doc_Type_Name = r["Doc_Type_Name"]?.ToString() ?? "سند صرف",
                    Payment_Method_Label = r["Payment_Method_Label"]?.ToString() ?? "نقدي",
                    Box_Acc_ID = r["Box_Acc_ID"]?.ToString() ?? string.Empty,
                    Box_Acc_Name = r["Box_Acc_Name"]?.ToString() ?? string.Empty,
                    Header_Cur_ID = r["Header_Cur_ID"] != DBNull.Value ? Convert.ToInt32(r["Header_Cur_ID"]) : 0,
                    Header_Cur_Name = r["Header_Cur_Name"]?.ToString() ?? string.Empty,
                    Header_Exchange_Rate = r["Header_Exchange_Rate"] != DBNull.Value ? Convert.ToDecimal(r["Header_Exchange_Rate"]) : 1m,
                    Header_Amount = r["Header_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Header_Amount"]) : 0m,
                    Header_Amount_Foreign = r["Header_Amount_Foreign"] != DBNull.Value ? Convert.ToDecimal(r["Header_Amount_Foreign"]) : 0m,
                    Header_Notes = r["Header_Notes"]?.ToString() ?? string.Empty,
                    Post_Status_Label = r["Post_Status_Label"]?.ToString() ?? "غير مرحّل",
                    Created_By_Name = r["Created_By_Name"]?.ToString() ?? string.Empty,
                    Created_At = r["Created_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r["Created_At"]) : null,
                    Updated_By_Name = r["Updated_By_Name"]?.ToString() ?? string.Empty,
                    Updated_At = r["Updated_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r["Updated_At"]) : null,

                    Acc_ID = r["Acc_ID"]?.ToString() ?? string.Empty,
                    Acc_Name = r["Acc_Name"]?.ToString() ?? string.Empty,
                    Line_Notes = r["Line_Notes"]?.ToString() ?? string.Empty,
                    Currency_ID = r["Currency_ID"] != DBNull.Value ? Convert.ToInt32(r["Currency_ID"]) : 0,
                    Currency_Name = r["Currency_Name"]?.ToString() ?? string.Empty,
                    Exchange_Rate = r["Exchange_Rate"] != DBNull.Value ? Convert.ToDecimal(r["Exchange_Rate"]) : 1m,
                    Amount_Foreign = r["Amount_Foreign"] != DBNull.Value ? Convert.ToDecimal(r["Amount_Foreign"]) : 0m,
                    Amount_Debit = r["Amount_Debit"] != DBNull.Value ? Convert.ToDecimal(r["Amount_Debit"]) : 0m
                });
            }

            return list;
        }
        // 🌟 جلب بيانات تقرير سند القبض مهيأة لمحرك RDLC (رأس + سطور + أسماء الحسابات والعملات والمستخدمين)
        public static async Task<List<ReceiptVoucherReportDto>> GetReceiptVoucherReportDataAsync(int voucherId)
        {
            string query = $@"
                SELECT 
                    V.Voucher_ID,
                    ISNULL(V.Voucher_No, N'') AS Voucher_No,
                    V.Voucher_Date,
                    V.Doc_Type_ID,
                    ISNULL(DT.Doc_Name, N'سند قبض') AS Doc_Type_Name,
                    CASE 
                        WHEN V.Box_Acc_ID LIKE N'110102%' THEN N'بنكي'
                        ELSE N'نقدي'
                    END AS Receipt_Method_Label,
                    ISNULL(V.Box_Acc_ID, N'') AS Box_Acc_ID,
                    ISNULL(BA.Acc_Name, V.Box_Acc_ID) AS Box_Acc_Name,
                    V.Cur_ID AS Header_Cur_ID,
                    ISNULL(HC.Cur_Name, N'') AS Header_Cur_Name,
                    ISNULL(V.Exchange_Rate, 1) AS Header_Exchange_Rate,
                    ISNULL(V.Amount, 0) AS Header_Amount,
                    ISNULL(V.Amount_Foreign, 0) AS Header_Amount_Foreign,
                    ISNULL(V.Notes, N'') AS Header_Notes,
                    CASE 
                        WHEN ISNULL(V.Is_Posted, 0) = 1 THEN N'مرحّل'
                        ELSE N'غير مرحّل'
                    END AS Post_Status_Label,
                    ISNULL(NULLIF(LTRIM(RTRIM(UC.Full_Name)), N''), ISNULL(UC.Username, N'')) AS Created_By_Name,
                    V.{SystemConstants.AuditFields.CreatedAt} AS Created_At,
                    ISNULL(NULLIF(LTRIM(RTRIM(UU.Full_Name)), N''), ISNULL(UU.Username, N'')) AS Updated_By_Name,
                    V.{SystemConstants.AuditFields.UpdatedAt} AS Updated_At,

                    D.Acc_ID,
                    ISNULL(DA.Acc_Name, D.Acc_ID) AS Acc_Name,
                    ISNULL(D.Notes, N'') AS Line_Notes,
                    D.Currency_ID,
                    ISNULL(DC.Cur_Name, N'') AS Currency_Name,
                    ISNULL(D.Exchange_Rate, 1) AS Exchange_Rate,
                    ISNULL(D.Amount_Foreign, 0) AS Amount_Foreign,
                    ISNULL(D.Amount_Credit, 0) AS Amount_Credit
                FROM Cash_Vouchers V
                INNER JOIN Cash_Voucher_Details D ON V.Voucher_ID = D.Voucher_ID
                LEFT JOIN Doc_Types DT ON V.Doc_Type_ID = DT.Doc_Type_ID
                LEFT JOIN Accounts BA ON V.Box_Acc_ID = BA.Acc_ID
                LEFT JOIN Currencies HC ON V.Cur_ID = HC.Cur_ID
                LEFT JOIN Accounts DA ON D.Acc_ID = DA.Acc_ID
                LEFT JOIN Currencies DC ON D.Currency_ID = DC.Cur_ID
                LEFT JOIN Users UC ON V.{SystemConstants.AuditFields.CreatedBy} = UC.User_ID
                LEFT JOIN Users UU ON V.{SystemConstants.AuditFields.UpdatedBy} = UU.User_ID
                WHERE V.Voucher_ID = @VoucherID
                ORDER BY D.Acc_ID ASC";

            DataTable dt = await DatabaseHelper.GetTableAsync(query, new[]
            {
                new SqlParameter("@VoucherID", SqlDbType.Int) { Value = voucherId }
            });

            var list = new List<ReceiptVoucherReportDto>();
            if (dt == null || dt.Rows.Count == 0) return list;

            foreach (DataRow r in dt.Rows)
            {
                list.Add(new ReceiptVoucherReportDto
                {
                    Voucher_ID = Convert.ToInt32(r["Voucher_ID"]),
                    Voucher_No = r["Voucher_No"]?.ToString() ?? string.Empty,
                    Voucher_Date = r["Voucher_Date"] != DBNull.Value ? Convert.ToDateTime(r["Voucher_Date"]) : DateTime.Today,
                    Doc_Type_ID = r["Doc_Type_ID"] != DBNull.Value ? Convert.ToInt32(r["Doc_Type_ID"]) : 1,
                    Doc_Type_Name = r["Doc_Type_Name"]?.ToString() ?? "سند قبض",
                    Receipt_Method_Label = r["Receipt_Method_Label"]?.ToString() ?? "نقدي",
                    Box_Acc_ID = r["Box_Acc_ID"]?.ToString() ?? string.Empty,
                    Box_Acc_Name = r["Box_Acc_Name"]?.ToString() ?? string.Empty,
                    Header_Cur_ID = r["Header_Cur_ID"] != DBNull.Value ? Convert.ToInt32(r["Header_Cur_ID"]) : 0,
                    Header_Cur_Name = r["Header_Cur_Name"]?.ToString() ?? string.Empty,
                    Header_Exchange_Rate = r["Header_Exchange_Rate"] != DBNull.Value ? Convert.ToDecimal(r["Header_Exchange_Rate"]) : 1m,
                    Header_Amount = r["Header_Amount"] != DBNull.Value ? Convert.ToDecimal(r["Header_Amount"]) : 0m,
                    Header_Amount_Foreign = r["Header_Amount_Foreign"] != DBNull.Value ? Convert.ToDecimal(r["Header_Amount_Foreign"]) : 0m,
                    Header_Notes = r["Header_Notes"]?.ToString() ?? string.Empty,
                    Post_Status_Label = r["Post_Status_Label"]?.ToString() ?? "غير مرحّل",
                    Created_By_Name = r["Created_By_Name"]?.ToString() ?? string.Empty,
                    Created_At = r["Created_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r["Created_At"]) : null,
                    Updated_By_Name = r["Updated_By_Name"]?.ToString() ?? string.Empty,
                    Updated_At = r["Updated_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r["Updated_At"]) : null,

                    Acc_ID = r["Acc_ID"]?.ToString() ?? string.Empty,
                    Acc_Name = r["Acc_Name"]?.ToString() ?? string.Empty,
                    Line_Notes = r["Line_Notes"]?.ToString() ?? string.Empty,
                    Currency_ID = r["Currency_ID"] != DBNull.Value ? Convert.ToInt32(r["Currency_ID"]) : 0,
                    Currency_Name = r["Currency_Name"]?.ToString() ?? string.Empty,
                    Exchange_Rate = r["Exchange_Rate"] != DBNull.Value ? Convert.ToDecimal(r["Exchange_Rate"]) : 1m,
                    Amount_Foreign = r["Amount_Foreign"] != DBNull.Value ? Convert.ToDecimal(r["Amount_Foreign"]) : 0m,
                    Amount_Credit = r["Amount_Credit"] != DBNull.Value ? Convert.ToDecimal(r["Amount_Credit"]) : 0m
                });
            }

            return list;
        }

        #region استعلامات مساعدة مشتركة لسندات القبض والصرف
        public static Task<DataTable> GetDocTypeLookupAsync(int docTypeId)
        {
            return DatabaseHelper.GetTableAsync(
                "SELECT Doc_Type_ID, Doc_Name FROM Doc_Types WHERE Doc_Type_ID = @DocTypeID",
                new[] { new SqlParameter("@DocTypeID", docTypeId) });
        }

        public static Task<DataTable> GetAllCurrenciesLookupAsync()
        {
            return DatabaseHelper.GetTableAsync("SELECT Cur_ID, Cur_Name FROM Currencies");
        }

        public static Task<DataTable> GetCashOrBankAccountsAsync(bool isBank)
        {
            string filterPrefix = isBank ? "110102%" : "110101%";
            return DatabaseHelper.GetTableAsync(
                "SELECT Acc_ID, Acc_Name FROM Accounts WHERE Acc_ID LIKE @Prefix",
                new[] { new SqlParameter("@Prefix", filterPrefix) });
        }

        public static Task<DataTable> GetAccountAllowedCurrenciesAsync(string accId, int? historicalCurId = null)
        {
            string curQuery = @"
                SELECT C.Cur_ID, C.Cur_Name, CAST(ISNULL(AAC.Is_Default, 0) AS BIT) AS Is_Default
                FROM Currencies C
                INNER JOIN Account_Allowed_Currencies AAC ON C.Cur_ID = AAC.Cur_ID
                WHERE AAC.Acc_ID = @AccID
                  AND (@HistoricalCurID IS NOT NULL OR C.Is_Active = 1)
                UNION
                SELECT C.Cur_ID, C.Cur_Name, CAST(0 AS BIT) AS Is_Default
                FROM Currencies C
                WHERE @HistoricalCurID IS NOT NULL
                  AND C.Cur_ID = @HistoricalCurID
                  AND NOT EXISTS (
                      SELECT 1 FROM Account_Allowed_Currencies AAC
                      WHERE AAC.Acc_ID = @AccID AND AAC.Cur_ID = C.Cur_ID
                  )";

            SqlParameter[] pars = {
                new SqlParameter("@AccID", accId),
                new SqlParameter("@HistoricalCurID", SqlDbType.Int)
                {
                    Value = historicalCurId.HasValue ? (object)historicalCurId.Value : DBNull.Value
                }
            };

            return DatabaseHelper.GetTableAsync(curQuery, pars);
        }

        public static Task<DataTable> GetAccountLookupByIdAsync(string accId)
        {
            return DatabaseHelper.GetTableAsync(
                "SELECT Acc_ID, Acc_Name FROM Accounts WHERE Acc_ID = @AccID",
                new[] { new SqlParameter("@AccID", accId) });
        }

        public static Task<DataTable> GetAccountCurrenciesDetailAsync(string accId)
        {
            string curQuery = @"SELECT C.Cur_ID, C.Cur_Name, AAC.Is_Default, AAC.Is_Active AS Account_Cur_Active
                                FROM Currencies C
                                INNER JOIN Account_Allowed_Currencies AAC ON C.Cur_ID = AAC.Cur_ID
                                WHERE AAC.Acc_ID = @AccID AND C.Is_Active = 1";
            return DatabaseHelper.GetTableAsync(curQuery, new[] { new SqlParameter("@AccID", accId) });
        }

        public static string GetVoucherAccountSearchQuery(bool isCustomersOnly)
        {
            return isCustomersOnly
                ? "SELECT Acc_ID, Acc_Name FROM Accounts WHERE Acc_Type = 2"
                : "SELECT Acc_ID, Acc_Name FROM Accounts WHERE Acc_Type = 1";
        }

        public static async Task<List<CurrencyOptionDto>> GetAllCurrencyOptionsAsync()
        {
            DataTable dt = await GetAllCurrenciesLookupAsync();
            var list = new List<CurrencyOptionDto>();
            if (dt == null || dt.Rows.Count == 0) return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new CurrencyOptionDto
                {
                    Cur_ID = row["Cur_ID"] != DBNull.Value ? Convert.ToInt32(row["Cur_ID"]) : 0,
                    Cur_Name = row["Cur_Name"] != DBNull.Value ? row["Cur_Name"].ToString() : string.Empty
                });
            }
            return list;
        }

        public static async Task<List<CurrencyOptionDto>> GetAccountAllowedCurrencyOptionsAsync(string accId, int? historicalCurId = null)
        {
            DataTable dt = await GetAccountAllowedCurrenciesAsync(accId, historicalCurId);
            var list = new List<CurrencyOptionDto>();
            if (dt == null || dt.Rows.Count == 0) return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new CurrencyOptionDto
                {
                    Cur_ID = row["Cur_ID"] != DBNull.Value ? Convert.ToInt32(row["Cur_ID"]) : 0,
                    Cur_Name = row["Cur_Name"] != DBNull.Value ? row["Cur_Name"].ToString() : string.Empty,
                    Is_Default = dt.Columns.Contains("Is_Default") && row["Is_Default"] != DBNull.Value && Convert.ToBoolean(row["Is_Default"])
                });
            }
            return list;
        }

        public static async Task<List<CurrencyOptionDto>> GetAccountCurrenciesDetailOptionsAsync(string accId)
        {
            DataTable dt = await GetAccountCurrenciesDetailAsync(accId);
            var list = new List<CurrencyOptionDto>();
            if (dt == null || dt.Rows.Count == 0) return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new CurrencyOptionDto
                {
                    Cur_ID = row["Cur_ID"] != DBNull.Value ? Convert.ToInt32(row["Cur_ID"]) : 0,
                    Cur_Name = row["Cur_Name"] != DBNull.Value ? row["Cur_Name"].ToString() : string.Empty,
                    Is_Default = dt.Columns.Contains("Is_Default") && row["Is_Default"] != DBNull.Value && Convert.ToBoolean(row["Is_Default"])
                });
            }
            return list;
        }

        public static async Task<AccountLookupDto> GetAccountLookupDtoByIdAsync(string accId)
        {
            DataTable dt = await GetAccountLookupByIdAsync(accId);
            if (dt == null || dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];
            return new AccountLookupDto
            {
                Acc_ID = row["Acc_ID"] != DBNull.Value ? row["Acc_ID"].ToString().Trim() : string.Empty,
                Acc_Full_Name = row["Acc_Name"] != DBNull.Value ? row["Acc_Name"].ToString() : string.Empty
            };
        }

        public static async Task<List<AccountTreeNodeDto>> GetCashOrBankAccountDtosAsync(bool isBank)
        {
            DataTable dt = await GetCashOrBankAccountsAsync(isBank);
            var list = new List<AccountTreeNodeDto>();
            if (dt == null || dt.Rows.Count == 0) return list;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new AccountTreeNodeDto
                {
                    AccId = row["Acc_ID"] != DBNull.Value ? row["Acc_ID"].ToString().Trim() : string.Empty,
                    AccName = row["Acc_Name"] != DBNull.Value ? row["Acc_Name"].ToString() : string.Empty
                });
            }
            return list;
        }

        public static DataTable BuildVoucherJournalDataTable(CashVoucherHeader voucher, bool isPayment)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Acc_ID", typeof(string));
            dt.Columns.Add("Debit", typeof(decimal));
            dt.Columns.Add("Credit", typeof(decimal));
            dt.Columns.Add("Cur_ID", typeof(int));
            dt.Columns.Add("Exchange_Rate", typeof(decimal));
            dt.Columns.Add("Foreign_Debit", typeof(decimal));
            dt.Columns.Add("Foreign_Credit", typeof(decimal));

            if (isPayment)
            {
                dt.Rows.Add(voucher.BoxAccID, 0m, voucher.Amount, voucher.CurID, voucher.ExchangeRate, 0m, voucher.AmountForeign);
                foreach (var det in voucher.Details)
                    dt.Rows.Add(det.AccID, det.AmountDebit, 0m, det.CurrencyID, det.ExchangeRate, det.AmountForeign, 0m);
            }
            else
            {
                dt.Rows.Add(voucher.BoxAccID, voucher.Amount, 0m, voucher.CurID, voucher.ExchangeRate, voucher.AmountForeign, 0m);
                foreach (var det in voucher.Details)
                    dt.Rows.Add(det.AccID, 0m, det.AmountCredit, det.CurrencyID, det.ExchangeRate, 0m, det.AmountForeign);
            }

            return dt;
        }
        #endregion
    }
}