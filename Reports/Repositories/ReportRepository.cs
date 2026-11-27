using AlRowad_ERP.Core;
using AlRowad_ERP.Models.Reports;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Repositories
{
    public class ReportRepository
    {
        /// <summary>
        /// جلب بيانات كشف الحساب بشكل غير متزامن (Asynchronous) لضمان عدم تجميد واجهة المستخدم
        /// باستخدام محرك DatabaseHelper المركزي الآمن
        /// </summary>
        public async Task<IEnumerable<AccountStatementDto>> GetAccountStatementAsync(int accountId)
        {
            var statementList = new List<AccountStatementDto>();

            string query = @"
                SELECT 
                    Source_ID, 
                    Trans_Date, 
                    Description, 
                    Debit, 
                    Credit, 
                    Post_Status, 
                    Running_Balance 
                FROM System_Ledger 
                WHERE Account_ID = @AccountId 
                ORDER BY Trans_Date, ID";

            SqlParameter[] parameters = {
                new SqlParameter("@AccountId", accountId)
            };

            // استخدام دالة الجلب المركزية الآمنة وغير المتزامنة
            DataTable dt = await DatabaseHelper.GetTableAsync(query, parameters);

            if (dt != null)
            {
                foreach (DataRow r in dt.Rows)
                {
                    statementList.Add(new AccountStatementDto
                    {
                        Source_ID = r["Source_ID"] != DBNull.Value ? Convert.ToInt32(r["Source_ID"]) : 0,
                        Trans_Date = r["Trans_Date"] != DBNull.Value ? Convert.ToDateTime(r["Trans_Date"]) : DateTime.MinValue,
                        Description = r["Description"]?.ToString() ?? string.Empty,
                        Debit = r["Debit"] != DBNull.Value ? Convert.ToDecimal(r["Debit"]) : 0,
                        Credit = r["Credit"] != DBNull.Value ? Convert.ToDecimal(r["Credit"]) : 0,

                        // 🌟 التعديل السليم: مطابقة نوع الـ string في الـ DTO
                        Post_Status = r["Post_Status"] != DBNull.Value ? r["Post_Status"].ToString() : string.Empty,

                        Running_Balance = r["Running_Balance"] != DBNull.Value ? Convert.ToDecimal(r["Running_Balance"]) : 0
                    });
                }
            }
            return statementList;
        }
    }
}