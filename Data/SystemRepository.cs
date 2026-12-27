using AlRowad_ERP.Core;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public class SystemRepository
    {
        /// <summary>
        /// جلب الرقم التسلسلي التالي بشكل لامتزامن وآمن
        /// </summary>
        public async Task<string> GetNextDocumentNumberAsync(string tableName, string columnName)
        {
            string safeTable = DatabaseHelper.QuoteIdentifier(tableName);
            string safeColumn = DatabaseHelper.QuoteIdentifier(columnName);
            string query = $"SELECT ISNULL(MAX(CAST({safeColumn} AS INT)), 0) + 1 FROM {safeTable} WHERE ISNUMERIC({safeColumn}) = 1";

            object result = await DatabaseHelper.ExecuteScalarAsync(query);

            return result != null && result != DBNull.Value ? Convert.ToInt32(result).ToString("D4") : "0001";
        }

        public static async Task<DataTable> LoadRecordByIdAsync(string tableName, string idColumnName, string recordId)
        {
            string safeTable = DatabaseHelper.QuoteIdentifier(tableName);
            string safeColumn = DatabaseHelper.QuoteIdentifier(idColumnName);
            string query = $"SELECT * FROM {safeTable} WHERE {safeColumn} = @ID";
            return await DatabaseHelper.GetTableAsync(query, new[] { new SqlParameter("@ID", recordId) });
        }

        public static async Task<Dictionary<string, object>> LoadRecordDictionaryByIdAsync(string tableName, string idColumnName, string recordId)
        {
            DataTable dt = await LoadRecordByIdAsync(tableName, idColumnName, recordId);
            if (dt == null || dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            var dict = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            foreach (DataColumn col in dt.Columns)
            {
                dict[col.ColumnName] = row[col] == DBNull.Value ? null : row[col];
            }
            return dict;
        }

        public static async Task<bool> IsRecordUsedInTableAsync(string tableName, string columnName, object idValue)
        {
            string safeTable = DatabaseHelper.QuoteIdentifier(tableName);
            string safeColumn = DatabaseHelper.QuoteIdentifier(columnName);
            string query = $"SELECT COUNT(1) FROM {safeTable} WHERE {safeColumn} = @ID";
            object result = await DatabaseHelper.ExecuteScalarAsync(query, new[] { new SqlParameter("@ID", idValue) });
            return (result != null ? Convert.ToInt32(result) : 0) > 0;
        }

        public static bool IsPeriodClosed(DateTime transactionDate)
        {
            string query = @"SELECT COUNT(1) FROM Financial_Periods WHERE Is_Closed = 1 AND @TxDate >= Start_Date AND @TxDate <= End_Date";
            SqlParameter[] p = { new SqlParameter("@TxDate", SqlDbType.DateTime) { Value = transactionDate.Date } };
            object result = DatabaseHelper.ExecuteScalar(query, p);
            return result != null && Convert.ToInt32(result) > 0;
        }
    }
}