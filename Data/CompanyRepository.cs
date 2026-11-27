using AlRowad_ERP.Core;
using AlRowad_ERP.Models;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Repositories
{
    public class CompanyRepository
    {
        /// <summary>
        /// جلب بيانات الشركة الأساسية (غالباً سجل واحد فقط) باستخدام المحرك المركزي الآمن
        /// </summary>
        public async Task<CompanyInfoDto> GetCompanyInfoAsync()
        {
            string query = "SELECT TOP 1 * FROM Company_Info";
            DataTable dt = await DatabaseHelper.GetTableAsync(query);

            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                return new CompanyInfoDto
                {
                    Company_Name_Ar = r["Company_Name_Ar"] != DBNull.Value ? r["Company_Name_Ar"].ToString() : string.Empty,
                    Company_Name_En = r["Company_Name_En"] != DBNull.Value ? r["Company_Name_En"].ToString() : string.Empty,
                    Tax_Number = r["Tax_Number"] != DBNull.Value ? r["Tax_Number"].ToString() : string.Empty,
                    Commercial_Record = r["Commercial_Record"] != DBNull.Value ? r["Commercial_Record"].ToString() : string.Empty,
                    Address = r["Address"] != DBNull.Value ? r["Address"].ToString() : string.Empty,
                    Phone = r["Phone"] != DBNull.Value ? r["Phone"].ToString() : string.Empty,
                    Email = r["Email"] != DBNull.Value ? r["Email"].ToString() : string.Empty,
                    Logo = r["Logo"] != DBNull.Value ? (byte[])r["Logo"] : null
                };
            }

            return null;
        }

        /// <summary>
        /// حفظ أو تحديث بيانات الشركة (إدراج أو تعديل) مع معاملات آمنة ومغلفة عبر DatabaseHelper.ExecuteTransactionAsync
        /// </summary>
        public async Task<bool> SaveCompanyInfoAsync(CompanyInfoDto company)
        {
            return await DatabaseHelper.ExecuteTransactionAsync(async (transaction) =>
            {
                // 1. التحقق مما إذا كانت السجلات موجودة مسبقاً
                string checkQuery = "SELECT COUNT(1) FROM Company_Info";
                object scalarResult = await DatabaseHelper.ExecuteScalarAsync(checkQuery, null, transaction);
                int count = scalarResult != null ? Convert.ToInt32(scalarResult) : 0;

                string query = "";
                if (count > 0)
                {
                    // تحديث السجل الموجود
                    query = @"UPDATE Company_Info SET 
                                Company_Name_Ar = @Company_Name_Ar, 
                                Company_Name_En = @Company_Name_En, 
                                Tax_Number = @Tax_Number, 
                                Commercial_Record = @Commercial_Record, 
                                Address = @Address, 
                                Phone = @Phone, 
                                Email = @Email, 
                                Logo = @Logo";
                }
                else
                {
                    // إدراج سجل جديد
                    query = @"INSERT INTO Company_Info 
                                (Company_Name_Ar, Company_Name_En, Tax_Number, Commercial_Record, Address, Phone, Email, Logo) 
                              VALUES 
                                (@Company_Name_Ar, @Company_Name_En, @Tax_Number, @Commercial_Record, @Address, @Phone, @Email, @Logo)";
                }

                SqlParameter[] parameters = {
                    new SqlParameter("@Company_Name_Ar", (object)company.Company_Name_Ar ?? DBNull.Value),
                    new SqlParameter("@Company_Name_En", (object)company.Company_Name_En ?? DBNull.Value),
                    new SqlParameter("@Tax_Number", (object)company.Tax_Number ?? DBNull.Value),
                    new SqlParameter("@Commercial_Record", (object)company.Commercial_Record ?? DBNull.Value),
                    new SqlParameter("@Address", (object)company.Address ?? DBNull.Value),
                    new SqlParameter("@Phone", (object)company.Phone ?? DBNull.Value),
                    new SqlParameter("@Email", (object)company.Email ?? DBNull.Value),
                    new SqlParameter("@Logo", (object)company.Logo ?? DBNull.Value)
                };

                await DatabaseHelper.ExecuteNonQueryAsync(query, parameters, transaction);
            });
        }
    }
}