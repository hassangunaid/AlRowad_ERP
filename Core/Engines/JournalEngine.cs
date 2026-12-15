using AlRowad_ERP.Core;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Core
{
    public static class JournalEngine
    {
        /// <summary>
        /// المحرك الماسي لترحيل القيود المحاسبية بتغليف ACID متكامل وآمن
        /// </summary>
        public static async Task<(bool isSuccess, string errorMessage)> PostEntryAsync(DateTime date, string desc, string refNo, int entryType, DataTable dtItems, SqlTransaction trans = null)
        {
            // 1. الفحص المحاسبي الصارم
            decimal totalDebit = 0;
            decimal totalCredit = 0;

            foreach (DataRow row in dtItems.Rows)
            {
                totalDebit += Convert.ToDecimal(row["Debit"] == DBNull.Value ? 0 : row["Debit"]);
                totalCredit += Convert.ToDecimal(row["Credit"] == DBNull.Value ? 0 : row["Credit"]);
            }

            if (totalDebit == 0 && totalCredit == 0)
                return (false, "رفض أمني: لا يمكن ترحيل قيد محاسبي صفري.");

            if (Math.Round(totalDebit, 4) != Math.Round(totalCredit, 4))
                return (false, $"رفض محاسبي: القيد غير متزن. إجمالي المدين ({totalDebit}) لا يساوي إجمالي الدائن ({totalCredit}).");

            try
            {
                // إذا تم تمرير معاملة خارجية (Master-Details مشتركة)، ننفذ عليها مباشرة
                if (trans != null)
                {
                    return await ExecutePostOperationsAsync(date, desc, refNo, entryType, dtItems, trans);
                }
                else
                {
                    // وإلا، نقوم بتغليف العملية بالكامل عبر المحرك المركزي الآمن للـ Transactions
                    string capturedError = string.Empty;

                    await DatabaseHelper.ExecuteTransactionAsync(async (activeTrans) =>
                    {
                        var result = await ExecutePostOperationsAsync(date, desc, refNo, entryType, dtItems, activeTrans);
                        if (!result.isSuccess)
                        {
                            capturedError = result.errorMessage;
                            throw new InvalidOperationException(capturedError);
                        }
                    });

                    return (true, string.Empty);
                }
            }
            catch (Exception ex)
            {
                return (false, "خطأ في محرك القيود: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        /// <summary>
        /// العمليات السيادية لإدخال رأس وتفاصيل القيد داخل سياق المعاملة النشطة
        /// </summary>
        private static async Task<(bool isSuccess, string errorMessage)> ExecutePostOperationsAsync(DateTime date, string desc, string refNo, int entryType, DataTable dtItems, SqlTransaction currentTrans)
        {
            // 2. إدخال رأس القيد بحالة غير مرحّل (Is_Posted = 0) صراحةً وفق دستور النظام
            string entryQuery = @"INSERT INTO Journal_Entries (Entry_Date, Description, Reference_No, Entry_Type, Is_Posted) 
                                  OUTPUT INSERTED.Journal_ID 
                                  VALUES (@Date, @Desc, @Ref, @Type, 0)";

            SqlParameter[] pEntry = {
                new SqlParameter("@Date", date),
                new SqlParameter("@Desc", desc),
                new SqlParameter("@Ref", refNo),
                new SqlParameter("@Type", entryType)
            };

            object result = await DatabaseHelper.ExecuteScalarAsync(entryQuery, pEntry, currentTrans);
            int journalId = Convert.ToInt32(result);

            // 3. إدخال تفاصيل القيد
            string detailQuery = @"INSERT INTO Journal_Details 
                                   (Journal_ID, Acc_ID, Debit, Credit, Cur_ID, Exchange_Rate, Foreign_Debit, Foreign_Credit) 
                                   VALUES 
                                   (@JournalID, @AccID, @Debit, @Credit, @CurID, @ExRate, @FDebit, @FCredit)";

            foreach (DataRow row in dtItems.Rows)
            {
                SqlParameter[] pDetail = {
                    new SqlParameter("@JournalID", journalId),
                    new SqlParameter("@AccID", row["Acc_ID"].ToString().Trim()),
                    new SqlParameter("@Debit", row["Debit"]),
                    new SqlParameter("@Credit", row["Credit"]),
                    new SqlParameter("@CurID", row["Cur_ID"].ToString().Trim()),
                    new SqlParameter("@ExRate", row["Exchange_Rate"]),
                    new SqlParameter("@FDebit", row["Foreign_Debit"] == DBNull.Value ? 0 : row["Foreign_Debit"]),
                    new SqlParameter("@FCredit", row["Foreign_Credit"] == DBNull.Value ? 0 : row["Foreign_Credit"])
                };
                await DatabaseHelper.ExecuteNonQueryAsync(detailQuery, pDetail, currentTrans);
            }

            return (true, string.Empty);
        }
    }
}