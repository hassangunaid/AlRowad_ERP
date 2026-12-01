using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models.Reports;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data.Reports
{
    public class ReportAccountRepository
    {
        /// <summary>
        /// جلب كشف الحساب بدعم تعدد العملات (عملة محددة أو كافة العملات) مع تفقيط كل عملة باسمها
        /// باستخدام دوال DatabaseHelper المركزية الآمنة تماماً
        /// </summary>
        public async Task<List<AccountStatementDto>> GetStatementAsync(
            string accountId,
            DateTime fromDate,
            DateTime toDate,
            bool includeUnposted,
            int? currencyId = null)
        {
            var statementList = new List<AccountStatementDto>();

            // 1. جلب بيانات ترويسة الحساب باستخدام DatabaseHelper المركزية (بدون فتح اتصال يدوي)
            string accountInfoQuery = "SELECT Acc_ID, Acc_Name FROM Accounts WHERE Acc_ID = @AccID";
            SqlParameter[] headerParams = { new SqlParameter("@AccID", accountId) };
            DataTable dtAccount = await DatabaseHelper.GetTableAsync(accountInfoQuery, headerParams);

            string accIdVal = accountId;
            string accNameVal = string.Empty;

            if (dtAccount != null && dtAccount.Rows.Count > 0)
            {
                accIdVal = dtAccount.Rows[0]["Acc_ID"]?.ToString() ?? accountId;
                accNameVal = dtAccount.Rows[0]["Acc_Name"]?.ToString() ?? string.Empty;
            }

            // 2. بناء استعلام التنفيذ (EXEC) لأن DatabaseHelper يتعامل مع النصوص (CommandType.Text)
            string baseSpName = includeUnposted
                ? SystemConstants.StoredProcedures.GetUnpostedAccountStatement
                : SystemConstants.StoredProcedures.GetAccountStatement;

            // ربط أسماء المعلمات بالنص ليقوم ADO.NET بإرسال قيمها فعلياً إلى SQL Server
            string spName = $"EXEC {baseSpName} @AccID, @FromDate, @ToDate, @CurrencyID";


            // في ملف ReportAccountRepository.cs، استبدل هذا الجزء:
            SqlParameter[] spParams = {
    // 🌟 تعريف صريح لنوع البيانات (NVarChar) والحجم (100) ليطابق قاعدة البيانات تماماً
    new SqlParameter("@AccID", SqlDbType.NVarChar, 100) {
        Value = string.IsNullOrWhiteSpace(accountId) ? (object)DBNull.Value : accountId
    },
    new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = fromDate },
    new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = toDate },
    new SqlParameter("@CurrencyID", SqlDbType.Int) {
        Value = (currencyId.HasValue && currencyId.Value > 0) ? (object)currencyId.Value : DBNull.Value
    }
};
            // 3. تنفيذ الاستعلام عبر الإجراء المخزن وجلب النتائج بجدول آمن
            DataTable dtStatement = await DatabaseHelper.GetTableAsync(spName, spParams);

            if (dtStatement != null)
            {
                foreach (DataRow r in dtStatement.Rows)
                {
                    statementList.Add(new AccountStatementDto
                    {
                        // 1. الحقول المخفية (للتجميع والتقارير)
                        Currency_ID = r["Currency_ID"] != DBNull.Value ? Convert.ToInt32(r["Currency_ID"]) : 0,
                        Sub_Currency_Name = r.Table.Columns.Contains("Sub_Currency_Name") && r["Sub_Currency_Name"] != DBNull.Value ? r["Sub_Currency_Name"].ToString() : string.Empty,

                        // 2. الحقول الظاهرة في الشبكة
                        Currency_Name = r["Currency_Name"]?.ToString() ?? string.Empty,
                        Debit = r["Debit"] != DBNull.Value ? Convert.ToDecimal(r["Debit"]) : 0,
                        Credit = r["Credit"] != DBNull.Value ? Convert.ToDecimal(r["Credit"]) : 0,

                        // 3. الحقول التي كانت مفقودة (تم ربطها الآن بالأسماء الدقيقة)
                        Trans_Date = r["Trans_Date"] != DBNull.Value ? Convert.ToDateTime(r["Trans_Date"]) : DateTime.MinValue,
                        Description = r["Description"]?.ToString() ?? string.Empty,
                        Source_ID = r["Source_ID"] != DBNull.Value ? Convert.ToInt32(r["Source_ID"]) : 0, // تم التعديل إلى ToInt32
                        Post_Status = r.Table.Columns.Contains("Post_Status") && r["Post_Status"] != DBNull.Value ? r["Post_Status"].ToString() : string.Empty
                    });
                }
            }
            if (statementList.Count > 0)
            {
                // 4. التجميع المحاسبي حسب العملة (يمنع خلط عملات مختلفة في إجمالي واحد)
                var currencyGroups = statementList.GroupBy(x => new { x.Currency_ID, x.Currency_Name });

                foreach (var group in currencyGroups)
                {
                    string mainCurrName = !string.IsNullOrWhiteSpace(group.Key.Currency_Name)
                        ? group.Key.Currency_Name
                        : "ريال";

                    string subCurrName = group.FirstOrDefault()?.Sub_Currency_Name;
                    if (string.IsNullOrWhiteSpace(subCurrName))
                        subCurrName = GetDefaultSubCurrency(mainCurrName);

                    decimal grpDebit = group.Sum(x => x.Debit);
                    decimal grpCredit = group.Sum(x => x.Credit);
                    decimal netBalance = grpDebit - grpCredit;
                    decimal absBalance = Math.Abs(netBalance);

                    string balanceTypeText = netBalance > 0
                        ? "مدين - عليكم"
                        : (netBalance < 0 ? "دائن - لكم" : "متزن");

                    // 🌟 تفقيط المبلغ مدمجاً باسم العملة الخاصة بهذه المجموعة
                    string amountInWords = CurrencyTafqeetHelper.ConvertToWords(absBalance, mainCurrName, subCurrName);

                    // إعادة ضبط الرصيد التراكمي وحقن الخلاصة لكل عملة بشكل مستقل
                    decimal runningBal = 0;
                    foreach (var item in group)
                    {
                        runningBal += (item.Debit - item.Credit);
                        item.Running_Balance = runningBal;

                        item.AccountId = accIdVal;
                        item.AccountName = accNameVal;
                        item.Currency_Name = mainCurrName;
                        item.Total_Debit = grpDebit;
                        item.Total_Credit = grpCredit;
                        item.Final_Balance = absBalance;
                        item.Balance_Type_Text = balanceTypeText;
                        item.Amount_In_Words = amountInWords;
                    }
                }
            }

            return statementList;
        }

        /// <summary>
        /// جلب قائمة العملات من جدول Currencies بشكل غير متزامن وآمن
        /// </summary>
        public async Task<DataTable> GetCurrenciesLookupAsync()
        {
            string query = @"
                SELECT 0 AS Currency_ID, N'--- كافة العملات ---' AS Currency_Name
                UNION ALL
                SELECT Cur_ID AS Currency_ID, Cur_Name AS Currency_Name 
                FROM dbo.Currencies 
                WHERE Is_Active = 1 AND ISNULL(Is_Deleted, 0) = 0";

            return await DatabaseHelper.GetTableAsync(query);
        }

        private string GetDefaultSubCurrency(string mainCurrency)
        {
            if (mainCurrency.Contains("دولار")) return "سنت";
            if (mainCurrency.Contains("سعودي")) return "هللة";
            return "فلس";
        }

        public string GetAccountsLookupQuery()
        {
            return "SELECT Acc_ID AS [رقم الحساب], Acc_Name AS [اسم الحساب] FROM Accounts";
        }

        public DateTime GetCurrentPeriodStartDate()
        {
            string query = "SELECT TOP 1 Start_Date FROM Financial_Periods WHERE Is_Closed = 0 AND @CurrentDate BETWEEN Start_Date AND End_Date";
            SqlParameter[] parameters = {
                new SqlParameter("@CurrentDate", SqlDbType.DateTime) { Value = DateTime.Now.Date }
            };

            var startDateObj = DatabaseHelper.ExecuteScalar(query, parameters);
            if (startDateObj != null && startDateObj != DBNull.Value)
                return Convert.ToDateTime(startDateObj);

            return new DateTime(DateTime.Now.Year, 1, 1);
        }
    }
}