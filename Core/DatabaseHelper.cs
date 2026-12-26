using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AlRowad_ERP.Core
{
    public static class DatabaseHelper
    {
        private static readonly object _logFileLock = new object();
        private static readonly Regex SqlIdentifierSegmentPattern =
            new Regex("^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);

        #region إعدادات الاتصال الذكية (Environment-Aware)
        private static string GetConnectionString()
        {
#if DEBUG
            // في وضع التطوير: توجيه حصري لقاعدة بيانات التطوير الاستنساخية
            string connectionStringName = "AlRowad_ERP_Dev";
            var setting = ConfigurationManager.ConnectionStrings[connectionStringName];

            if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                return setting.ConnectionString;
            }

            throw new System.InvalidOperationException("خطأ سيادي: تعذر العثور على سلسلة اتصال بيئة التطوير (AlRowad_ERP_Dev)!");
#else
            // في وضع الإنتاج النهائي (Release): توجيه حصري وقاطع للبيئة الحية للعميل
            string connectionStringName = "AlRowad_ERP_Prod";
            var setting = ConfigurationManager.ConnectionStrings[connectionStringName];

            if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                return setting.ConnectionString;
            }

            throw new System.InvalidOperationException("خطأ سيادي حرج: تعذر العثور على سلسلة اتصال بيئة الإنتاج (AlRowad_ERP_Prod)!");
#endif
        }

        /// <summary>
        /// إرجاع سلسلة الاتصال النشطة كاملة (دون فقدان بيانات المصادقة بعد فتح SqlConnection).
        /// </summary>
        public static string GetCurrentConnectionString()
        {
            return GetConnectionString();
        }

        /// <summary>
        /// يتحقق من سلامة اسم جدول أو عمود SQL ويغلّفه بأقواس مربعة لمنع حقن SQL في الاستعلامات الديناميكية.
        /// يدعم الأسماء البسيطة (Accounts) والمؤهلة بمخطط (dbo.Accounts).
        /// </summary>
        internal static string QuoteIdentifier(string identifier)
        {
            if (string.IsNullOrWhiteSpace(identifier))
                throw new ArgumentException("معرّف SQL لا يمكن أن يكون فارغاً.", nameof(identifier));

            string trimmed = identifier.Trim();
            string[] parts = trimmed.Split('.');
            if (parts.Length == 0 || parts.Length > 3)
                throw new ArgumentException($"معرّف SQL غير صالح: {identifier}", nameof(identifier));

            for (int i = 0; i < parts.Length; i++)
            {
                string part = parts[i];
                if (!SqlIdentifierSegmentPattern.IsMatch(part))
                    throw new ArgumentException($"معرّف SQL يحتوي على محارف غير مسموحة: {identifier}", nameof(identifier));

                parts[i] = "[" + part + "]";
            }

            return string.Join(".", parts);
        }

        public static string GetCurrentEnvironmentName()
        {
#if DEBUG
            return "DEV";
#else
            return "PROD";
#endif
        }
        #endregion

        #region العمليات اللامتزامنة (Async Operations) - الدستور المتقدم

        public static async Task<int> ExecuteNonQueryAsync(string query, SqlParameter[] parameters = null, SqlTransaction transaction = null)
        {
            using (SqlCommand cmd = new SqlCommand(query))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                cmd.CommandTimeout = 60;

                if (transaction != null)
                {
                    cmd.Connection = transaction.Connection;
                    cmd.Transaction = transaction;
                    return await cmd.ExecuteNonQueryAsync();
                }
                else
                {
                    using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                    {
                        cmd.Connection = conn;
                        await conn.OpenAsync();
                        return await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
        }

        public static async Task<object> ExecuteScalarAsync(string query, SqlParameter[] parameters = null, SqlTransaction transaction = null)
        {
            using (SqlCommand cmd = new SqlCommand(query))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                cmd.CommandTimeout = 60;

                if (transaction != null)
                {
                    cmd.Connection = transaction.Connection;
                    cmd.Transaction = transaction;
                    return await cmd.ExecuteScalarAsync();
                }
                else
                {
                    using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                    {
                        cmd.Connection = conn;
                        await conn.OpenAsync();
                        return await cmd.ExecuteScalarAsync();
                    }
                }
            }
        }

        public static async Task<DataTable> GetTableAsync(string query, SqlParameter[] parameters = null, SqlTransaction transaction = null)
        {
            DataTable dt = new DataTable();
            SqlConnection conn = transaction != null ? transaction.Connection : new SqlConnection(GetConnectionString());

            try
            {
                if (conn.State != ConnectionState.Open) await conn.OpenAsync();

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (transaction != null) cmd.Transaction = transaction;
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    cmd.CommandTimeout = 60;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        dt.Load(reader);
                    }
                }
            }
            finally
            {
                if (transaction == null && conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                    conn.Dispose();
                }
            }
            return dt;
        }

        #endregion

        #region العمليات المتزامنة (للتوافقية) والتدقيق

        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null, SqlTransaction transaction = null)
        {
            using (SqlCommand cmd = new SqlCommand(query))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                cmd.CommandTimeout = 60;

                if (transaction != null)
                {
                    cmd.Connection = transaction.Connection;
                    cmd.Transaction = transaction;
                    return cmd.ExecuteNonQuery();
                }
                else
                {
                    using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                    {
                        cmd.Connection = conn;
                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public static object ExecuteScalar(string query, SqlParameter[] parameters = null, SqlTransaction transaction = null)
        {
            using (SqlCommand cmd = new SqlCommand(query))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                cmd.CommandTimeout = 60;

                if (transaction != null)
                {
                    cmd.Connection = transaction.Connection;
                    cmd.Transaction = transaction;
                    return cmd.ExecuteScalar();
                }
                else
                {
                    using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                    {
                        cmd.Connection = conn;
                        conn.Open();
                        return cmd.ExecuteScalar();
                    }
                }
            }
        }

        public static DataTable GetTable(string query, SqlParameter[] parameters = null, SqlTransaction transaction = null)
        {
            DataTable dt = new DataTable();
            SqlConnection conn = transaction != null ? transaction.Connection : new SqlConnection(GetConnectionString());
            try
            {
                if (conn.State != ConnectionState.Open) conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (transaction != null) cmd.Transaction = transaction;
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    cmd.CommandTimeout = 60;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            finally
            {
                if (transaction == null && conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close(); conn.Dispose();
                }
            }
            return dt;
        }

        internal static DataTable ExecuteQuery(string query) => GetTable(query);
        internal static DataTable ExecuteQuery(string query, SqlParameter[] parameters) => GetTable(query, parameters);

        public static void LogAuditTransaction(SqlTransaction transaction, string tableName, string recordId, string actionType, string oldValues, string newValues, string notes = "", int? userId = null)
        {
            string query = @"INSERT INTO System_Audit_Log 
                            (Table_Name, Record_ID, Action_Type, User_ID, Action_Timestamp, Old_Values, New_Values, Notes) 
                             VALUES 
                            (@Table_Name, @Record_ID, @Action_Type, @User_ID, GETDATE(), @Old_Values, @New_Values, @Notes)";

            using (SqlCommand cmd = new SqlCommand(query, transaction.Connection, transaction))
            {
                cmd.Parameters.AddWithValue("@Table_Name", tableName);
                cmd.Parameters.AddWithValue("@Record_ID", recordId);
                cmd.Parameters.AddWithValue("@Action_Type", actionType);
                cmd.Parameters.Add("@User_ID", SqlDbType.Int).Value = userId.HasValue
                    ? (object)userId.Value
                    : UserSession.UserId > 0
                        ? (object)UserSession.UserId
                        : DBNull.Value;
                cmd.Parameters.AddWithValue("@Old_Values", string.IsNullOrEmpty(oldValues) ? (object)DBNull.Value : oldValues);
                cmd.Parameters.AddWithValue("@New_Values", string.IsNullOrEmpty(newValues) ? (object)DBNull.Value : newValues);
                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes);
                cmd.ExecuteNonQuery();
            }
        }

        #endregion

        /// <summary>
        /// دالة مركزية لإنشاء وفتح الاتصال بقاعدة البيانات بشكل غير متزامن
        /// </summary>
        public static async Task<SqlConnection> GetConnectionAsync()
        {
            var connection = new SqlConnection(GetConnectionString());

            try
            {
                await connection.OpenAsync();
            }
            catch (SqlException ex)
            {
                connection.Dispose();
                throw new System.Exception("تعذر إنشاء اتصال بقاعدة البيانات. يرجى التحقق من تشغيل خدمة SQL Server وعدم وجود حظر في الشبكة.", ex);
            }

            return connection;
        }

        public static async Task<DataTable> ExecuteQueryAsync(string query, SqlParameter[] parameters = null)
        {
            using (var connection = new SqlConnection(GetConnectionString()))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    await connection.OpenAsync();
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        var dt = new DataTable();
                        dt.Load(reader);
                        return dt;
                    }
                }
            }
        }

        public static async Task<bool> ExecuteTransactionAsync(Func<SqlTransaction, Task> action)
        {
            using (var connection = await GetConnectionAsync())
            {
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        await action(transaction); // تنفيذ العمليات (Master-Details)
                        transaction.Commit();      // الحفظ ككتلة واحدة
                        return true;
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();    // التراجع الكامل عند الخطأ (ACID)
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// الدالة المركزية لتسجيل الأخطاء العميقة بصمت في قاعدة البيانات
        /// تُستدعى من GlobalExceptionHandler
        /// </summary>
        public static void LogSystemError(string errorMessage, string stackTrace, string threadType)
        {
            try
            {
                string query = @"INSERT INTO System_Error_Logs 
                                (ErrorMessage, StackTrace, ThreadType, User_ID, Created_Date) 
                                 VALUES 
                                (@ErrorMessage, @StackTrace, @ThreadType, @UserId, GETDATE())";

                SqlParameter[] parameters = {
                    new SqlParameter("@ErrorMessage", string.IsNullOrEmpty(errorMessage) ? (object)DBNull.Value : errorMessage),
                    new SqlParameter("@StackTrace", string.IsNullOrEmpty(stackTrace) ? (object)DBNull.Value : stackTrace),
                    new SqlParameter("@ThreadType", string.IsNullOrEmpty(threadType) ? (object)DBNull.Value : threadType),
                    new SqlParameter("@UserId", UserSession.UserId > 0 ? UserSession.UserId : (object)DBNull.Value)
                };

                ExecuteNonQuery(query, parameters);
            }
            catch (Exception fallbackEx)
            {
                try
                {
                    string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SystemLogs");
                    if (!Directory.Exists(logDirectory))
                    {
                        Directory.CreateDirectory(logDirectory);
                    }

                    string logFilePath = Path.Combine(logDirectory, "FatalErrors_Log.txt");
                    string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Thread: {threadType}\n" +
                                        $"Error: {errorMessage}\n" +
                                        $"StackTrace: {stackTrace}\n" +
                                        $"Fallback Error (DB Fail): {fallbackEx.Message}\n" +
                                        new string('-', 50) + "\n";

                    lock (_logFileLock)
                    {
                        File.AppendAllText(logFilePath, logMessage);
                    }
                }
                catch
                {
                    // تجاهل الأخطاء لمنع حلقات الانهيار
                }
            }
        }
    }
}