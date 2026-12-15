using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Services
{
    public class QuickVoucherService
    {
        public async Task<List<QuickCurrencyDto>> GetActiveCurrenciesAsync()
        {
            string query = @"
                SELECT Cur_ID, Cur_Name, ISNULL(Is_Base_Currency, ISNULL(Is_Local_Currency, 0)) AS IsDefault
                FROM Currencies
                WHERE ISNULL(Is_Active, 1) = 1 AND ISNULL(Is_Deleted, 0) = 0
                ORDER BY IsDefault DESC, Cur_ID ASC";

            DataTable dt = await DatabaseHelper.GetTableAsync(query);
            var list = new List<QuickCurrencyDto>();

            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new QuickCurrencyDto
                    {
                        CurId = Convert.ToInt32(row["Cur_ID"]),
                        CurName = row["Cur_Name"].ToString(),
                        IsDefault = Convert.ToBoolean(row["IsDefault"])
                    });
                }
            }
            return list;
        }

        public async Task<string> ExecuteQuickCashVoucherAsync(QuickCashActionRequest req)
        {
            if (req == null) throw new ArgumentNullException(nameof(req));
            if (string.IsNullOrWhiteSpace(req.TargetAccId)) throw new InvalidOperationException("يرجى اختيار الحساب أولاً.");
            if (string.IsNullOrWhiteSpace(req.CounterAccId)) throw new InvalidOperationException("يرجى اختيار حساب طرف القيد الآخر.");
            if (string.Equals(req.TargetAccId.Trim(), req.CounterAccId.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("لا يمكن أن يكون الحساب وطرف القيد الآخر نفس الحساب.");
            if (req.EnteredAmount <= 0) throw new InvalidOperationException("يجب أن يكون المبلغ أكبر من صفر.");

            bool isReceipt = (req.DocTypeId == 1);
            string docTitle = isReceipt ? "سند قبض" : "سند صرف";
            string formattedDesc = VoucherRepository.BuildJournalDescription(docTitle, req.Notes);

            decimal rate = req.ExchangeRate > 0 ? req.ExchangeRate : CurrencyHelper.GetExchangeRate(req.CurrencyId);
            decimal localAmount = (rate == 1.0000m) ? req.EnteredAmount : Math.Round(req.EnteredAmount * rate, 2);
            decimal foreignAmount = (rate == 1.0000m) ? 0m : req.EnteredAmount;

            string voucherNo = await VoucherRepository.GetNewVoucherNoAsync(req.DocTypeId);

            await DatabaseHelper.ExecuteTransactionAsync(async (SqlTransaction trans) =>
            {
                // 1. بناء كائن السند وفق بنية CashVoucherHeader المعتمدة
                var voucher = new CashVoucherHeader
                {
                    VoucherNo = voucherNo,
                    VoucherDate = req.TransDate,
                    DocTypeID = req.DocTypeId,
                    BoxAccID = req.CounterAccId.Trim(),
                    CurID = req.CurrencyId,
                    ExchangeRate = rate,
                    Amount = localAmount,
                    AmountForeign = foreignAmount,
                    Notes = formattedDesc,
                    IsPosted = 0,
                    CreatedBy = req.UserId,
                    Details = new List<CashVoucherDetail>
                    {
                        new CashVoucherDetail
                        {
                            AccID = req.TargetAccId.Trim(),
                            AccName = req.TargetAccName?.Trim() ?? string.Empty,
                            CurrencyID = req.CurrencyId,
                            ExchangeRate = rate,
                            AmountDebit = isReceipt ? 0m : localAmount,
                            AmountCredit = isReceipt ? localAmount : 0m,
                            AmountForeign = foreignAmount,
                            Notes = formattedDesc
                        }
                    }
                };

                // 2. حفظ السند داخل المعاملة
                int voucherId = await VoucherRepository.SaveVoucherAsync(voucher, FormMode.New, trans);

                // 3. ترحيل القيد المتوازن عبر JournalEngine (بحالة Is_Posted = 0)
                DataTable dtJournal = BuildBalancedJournalTable(isReceipt, req, localAmount, foreignAmount, rate);
                var (isSuccess, errorMessage) = await JournalEngine.PostEntryAsync(
                    req.TransDate,
                    formattedDesc,
                    voucherNo,
                    req.DocTypeId,
                    dtJournal,
                    trans);

                if (!isSuccess)
                    throw new InvalidOperationException(errorMessage);

                // 4. توثيق العملية في سجل الرقابة System_Audit_Log
                string auditSummary = VoucherRepository.BuildAuditSummary(voucher);
                DatabaseHelper.LogAuditTransaction(
                    trans,
                    "Cash_Vouchers",
                    voucherId.ToString(),
                    "QUICK_INSERT",
                    string.Empty,
                    auditSummary,
                    $"{docTitle} سريع من شاشة المراجعة");

            });

            return voucherNo;
        }

        private DataTable BuildBalancedJournalTable(
            bool isReceipt,
            QuickCashActionRequest req,
            decimal localAmount,
            decimal foreignAmount,
            decimal rate)
        {
            var dt = new DataTable();
            dt.Columns.Add("Acc_ID", typeof(string));
            dt.Columns.Add("Debit", typeof(decimal));
            dt.Columns.Add("Credit", typeof(decimal));
            dt.Columns.Add("Cur_ID", typeof(int));
            dt.Columns.Add("Exchange_Rate", typeof(decimal));
            dt.Columns.Add("Foreign_Debit", typeof(decimal));
            dt.Columns.Add("Foreign_Credit", typeof(decimal));

            if (isReceipt)
            {
                // قبض: طرف القيد الآخر مدين، والحساب المختار دائن
                dt.Rows.Add(req.CounterAccId.Trim(), localAmount, 0m, req.CurrencyId, rate, foreignAmount, 0m);
                dt.Rows.Add(req.TargetAccId.Trim(), 0m, localAmount, req.CurrencyId, rate, 0m, foreignAmount);
            }
            else
            {
                // صرف: الحساب المختار مدين، وطرف القيد الآخر دائن
                dt.Rows.Add(req.TargetAccId.Trim(), localAmount, 0m, req.CurrencyId, rate, foreignAmount, 0m);
                dt.Rows.Add(req.CounterAccId.Trim(), 0m, localAmount, req.CurrencyId, rate, 0m, foreignAmount);
            }

            return dt;
        }
    }
}