using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Models;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AlRowad_ERP.Repositories
{
    public class CompanyRepository
    {
        public const int MaxLogoSizeBytes = 2 * 1024 * 1024; // 2 MB

        #region القراءة وبصمة التزامن والتدقيق

        /// <summary>
        /// جلب بيانات المؤسسة الأساسية كاملة (شاملة Company_ID و Company_Activity_Desc)
        /// </summary>
        public async Task<CompanyInfoDto> GetCompanyInfoAsync(SqlTransaction trans = null)
        {
            string lockHint = trans != null ? " WITH (UPDLOCK, HOLDLOCK)" : string.Empty;
            string query = $@"
                SELECT TOP 1
                       Company_ID,
                       Company_Name_Ar,
                       Company_Name_En,
                       Tax_Number,
                       Commercial_Record,
                       Address,
                       Phone,
                       Email,
                       Logo,
                       Company_Activity_Desc
                FROM {SystemConstants.Tables.Company_Info}{lockHint}
                ORDER BY Company_ID ASC";

            DataTable dt = await DatabaseHelper.GetTableAsync(query, null, trans);

            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                return new CompanyInfoDto
                {
                    Company_ID = r["Company_ID"] != DBNull.Value ? Convert.ToInt32(r["Company_ID"]) : 0,
                    Company_Name_Ar = r["Company_Name_Ar"] != DBNull.Value ? r["Company_Name_Ar"].ToString() : string.Empty,
                    Company_Name_En = r["Company_Name_En"] != DBNull.Value ? r["Company_Name_En"].ToString() : string.Empty,
                    Tax_Number = r["Tax_Number"] != DBNull.Value ? r["Tax_Number"].ToString() : string.Empty,
                    Commercial_Record = r["Commercial_Record"] != DBNull.Value ? r["Commercial_Record"].ToString() : string.Empty,
                    Address = r["Address"] != DBNull.Value ? r["Address"].ToString() : string.Empty,
                    Phone = r["Phone"] != DBNull.Value ? r["Phone"].ToString() : string.Empty,
                    Email = r["Email"] != DBNull.Value ? r["Email"].ToString() : string.Empty,
                    Logo = r["Logo"] != DBNull.Value ? (byte[])r["Logo"] : null,
                    Company_Activity_Desc = r["Company_Activity_Desc"] != DBNull.Value ? r["Company_Activity_Desc"].ToString() : string.Empty
                };
            }

            return null;
        }

        public async Task<(bool Exists, int CompanyId, string StateSignature, CompanyInfoDto Data)> GetConcurrencyStateAsync(SqlTransaction trans = null)
        {
            CompanyInfoDto info = await GetCompanyInfoAsync(trans);
            if (info == null)
                return (false, 0, "EMPTY", null);

            return (true, info.Company_ID, BuildStateSignature(info), info);
        }

        /// <summary>
        /// بناء بصمة حالة دقيقة لبيانات المؤسسة والشعار (بديل RowVersion لعدم وجوده في جدول Company_Info)
        /// </summary>
        public static string BuildStateSignature(CompanyInfoDto c)
        {
            if (c == null) return "EMPTY";

            string logoHash = "NO_LOGO";
            if (c.Logo != null && c.Logo.Length > 0)
            {
                using (var sha = SHA256.Create())
                {
                    logoHash = $"{c.Logo.Length}:{Convert.ToBase64String(sha.ComputeHash(c.Logo))}";
                }
            }

            return string.Join("|", new[]
            {
                c.Company_ID.ToString(),
                c.Company_Name_Ar?.Trim() ?? string.Empty,
                c.Company_Name_En?.Trim() ?? string.Empty,
                c.Tax_Number?.Trim() ?? string.Empty,
                c.Commercial_Record?.Trim() ?? string.Empty,
                c.Address?.Trim() ?? string.Empty,
                c.Phone?.Trim() ?? string.Empty,
                c.Email?.Trim() ?? string.Empty,
                c.Company_Activity_Desc?.Trim() ?? string.Empty,
                logoHash
            });
        }

        public static string BuildCompanyAuditSummary(CompanyInfoDto c)
        {
            if (c == null) return "لا توجد بيانات مسبقة";

            string logoDesc = (c.Logo != null && c.Logo.Length > 0)
                ? $"مرفق ({c.Logo.Length / 1024.0:F1} KB)"
                : "بدون شعار";

            var sb = new StringBuilder();
            sb.Append($"الاسم العربي: {c.Company_Name_Ar?.Trim()}");
            sb.Append($" | الاسم الإنجليزي: {(string.IsNullOrWhiteSpace(c.Company_Name_En) ? "-" : c.Company_Name_En.Trim())}");
            sb.Append($" | الرقم الضريبي: {(string.IsNullOrWhiteSpace(c.Tax_Number) ? "-" : c.Tax_Number.Trim())}");
            sb.Append($" | السجل التجاري: {(string.IsNullOrWhiteSpace(c.Commercial_Record) ? "-" : c.Commercial_Record.Trim())}");
            sb.Append($" | الهاتف: {(string.IsNullOrWhiteSpace(c.Phone) ? "-" : c.Phone.Trim())}");
            sb.Append($" | العنوان: {(string.IsNullOrWhiteSpace(c.Address) ? "-" : c.Address.Trim())}");
            sb.Append($" | البريد: {(string.IsNullOrWhiteSpace(c.Email) ? "-" : c.Email.Trim())}");
            sb.Append($" | وصف النشاط: {(string.IsNullOrWhiteSpace(c.Company_Activity_Desc) ? "-" : c.Company_Activity_Desc.Trim())}");
            sb.Append($" | الشعار: {logoDesc}");

            return sb.ToString();
        }

        #endregion

        #region الحفظ الذري الموحد (ACID + UPDLOCK + التحقق من الأطوال والشعار)

        public async Task<int> SaveCompanyInfoAsync(
            CompanyInfoDto company,
            string expectedStateSignature,
            SqlTransaction trans)
        {
            if (company == null) throw new ArgumentNullException(nameof(company));
            if (trans == null || trans.Connection == null) throw new ArgumentNullException(nameof(trans));

            string nameAr = company.Company_Name_Ar?.Trim() ?? string.Empty;
            string nameEn = company.Company_Name_En?.Trim() ?? string.Empty;
            string taxNo = company.Tax_Number?.Trim() ?? string.Empty;
            string commRec = company.Commercial_Record?.Trim() ?? string.Empty;
            string address = company.Address?.Trim() ?? string.Empty;
            string phone = company.Phone?.Trim() ?? string.Empty;
            string email = company.Email?.Trim() ?? string.Empty;
            string activity = company.Company_Activity_Desc?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nameAr))
                throw new InvalidOperationException("اسم المؤسسة بالعربي حقل إجباري.");
            if (nameAr.Length > 250)
                throw new InvalidOperationException("اسم المؤسسة بالعربي يتجاوز الحد الأقصى المسموح (250 حرفاً).");
            if (nameEn.Length > 250)
                throw new InvalidOperationException("اسم المؤسسة بالإنجليزي يتجاوز الحد الأقصى المسموح (250 حرفاً).");
            if (taxNo.Length > 50)
                throw new InvalidOperationException("الرقم الضريبي يتجاوز الحد الأقصى المسموح (50 حرفاً).");
            if (commRec.Length > 50)
                throw new InvalidOperationException("السجل التجاري يتجاوز الحد الأقصى المسموح (50 حرفاً).");
            if (address.Length > 500)
                throw new InvalidOperationException("العنوان يتجاوز الحد الأقصى المسموح (500 حرف).");
            if (phone.Length > 50)
                throw new InvalidOperationException("رقم الهاتف يتجاوز الحد الأقصى المسموح (50 حرفاً).");
            if (email.Length > 100)
                throw new InvalidOperationException("البريد الإلكتروني يتجاوز الحد الأقصى المسموح (100 حرف).");
            if (activity.Length > 500)
                throw new InvalidOperationException("وصف النشاط يتجاوز الحد الأقصى المسموح (500 حرف).");
            if (company.Logo != null && company.Logo.Length > MaxLogoSizeBytes)
                throw new InvalidOperationException("حجم صورة الشعار يتجاوز الحد الأقصى المسموح (2 ميجابايت). يرجى اختيار صورة أصغر.");

            // فحص ذري للحالة الحية وبصمة التزامن داخل نفس المعاملة
            var liveState = await GetConcurrencyStateAsync(trans);
            if (!string.IsNullOrWhiteSpace(expectedStateSignature) &&
                !string.Equals(liveState.StateSignature, expectedStateSignature, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("تضارب بيانات: تم تعديل بيانات المؤسسة من قِبل مستخدم آخر أثناء استعراضك لها. يرجى التراجع وتحديث الشاشة.");
            }

            SqlParameter[] parameters =
            {
                new SqlParameter("@Company_Name_Ar", SqlDbType.NVarChar, 250) { Value = nameAr },
                new SqlParameter("@Company_Name_En", SqlDbType.NVarChar, 250) { Value = string.IsNullOrWhiteSpace(nameEn) ? (object)DBNull.Value : nameEn },
                new SqlParameter("@Tax_Number", SqlDbType.NVarChar, 50) { Value = string.IsNullOrWhiteSpace(taxNo) ? (object)DBNull.Value : taxNo },
                new SqlParameter("@Commercial_Record", SqlDbType.NVarChar, 50) { Value = string.IsNullOrWhiteSpace(commRec) ? (object)DBNull.Value : commRec },
                new SqlParameter("@Address", SqlDbType.NVarChar, 500) { Value = string.IsNullOrWhiteSpace(address) ? (object)DBNull.Value : address },
                new SqlParameter("@Phone", SqlDbType.NVarChar, 50) { Value = string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone },
                new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email },
                new SqlParameter("@Logo", SqlDbType.VarBinary, -1) { Value = (company.Logo != null && company.Logo.Length > 0) ? (object)company.Logo : DBNull.Value },
                new SqlParameter("@Company_Activity_Desc", SqlDbType.NVarChar, 500) { Value = string.IsNullOrWhiteSpace(activity) ? (object)DBNull.Value : activity }
            };

            if (liveState.Exists)
            {
                var updateParams = new SqlParameter[parameters.Length + 1];
                Array.Copy(parameters, updateParams, parameters.Length);
                updateParams[parameters.Length] = new SqlParameter("@Company_ID", SqlDbType.Int) { Value = liveState.CompanyId };

                string updateSql = $@"
                    UPDATE {SystemConstants.Tables.Company_Info}
                    SET Company_Name_Ar = @Company_Name_Ar,
                        Company_Name_En = @Company_Name_En,
                        Tax_Number = @Tax_Number,
                        Commercial_Record = @Commercial_Record,
                        Address = @Address,
                        Phone = @Phone,
                        Email = @Email,
                        Logo = @Logo,
                        Company_Activity_Desc = @Company_Activity_Desc
                    WHERE Company_ID = @Company_ID";

                await DatabaseHelper.ExecuteNonQueryAsync(updateSql, updateParams, trans);
                company.Company_ID = liveState.CompanyId;
                return liveState.CompanyId;
            }
            else
            {
                string insertSql = $@"
                    INSERT INTO {SystemConstants.Tables.Company_Info}
                    (Company_Name_Ar, Company_Name_En, Tax_Number, Commercial_Record,
                     Address, Phone, Email, Logo, Company_Activity_Desc)
                    VALUES
                    (@Company_Name_Ar, @Company_Name_En, @Tax_Number, @Commercial_Record,
                     @Address, @Phone, @Email, @Logo, @Company_Activity_Desc);
                    SELECT SCOPE_IDENTITY();";

                object newIdObj = await DatabaseHelper.ExecuteScalarAsync(insertSql, parameters, trans);
                int newId = (newIdObj != null && newIdObj != DBNull.Value) ? Convert.ToInt32(newIdObj) : 1;
                company.Company_ID = newId;
                return newId;
            }
        }

        // توافق رجعي لأي استدعاء خارجي بدون معاملة جاهزة
        public async Task<bool> SaveCompanyInfoAsync(CompanyInfoDto company)
        {
            return await DatabaseHelper.ExecuteTransactionAsync(async (transaction) =>
            {
                await SaveCompanyInfoAsync(company, null, transaction);
            });
        }

        #endregion
    }
}