using AlRowad_ERP.Core;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace AlRowad_ERP.Services
{
    /// <summary>
    /// كائن نقل بيانات يمثل القيم المستخلصة من الصف المختار في شاشة البحث العام
    /// </summary>
    public sealed class UniversalSearchSelection
    {
        public string SelectedId { get; set; } = string.Empty;
        public string SelectedName { get; set; } = string.Empty;
        public string SelectedCurrency { get; set; } = string.Empty;
    }

    /// <summary>
    /// محرك المنطق وجلب البيانات والفلترة الديناميكية لشاشة البحث العام (معزول تماماً عن WinForms)
    /// </summary>
    public class UniversalSearchService
    {
        public async Task<DataTable> LoadSearchDataAsync(string sqlQuery)
        {
            if (string.IsNullOrWhiteSpace(sqlQuery))
                return null;

            return await DatabaseHelper.GetTableAsync(sqlQuery);
        }

        public void ApplyInstantFilter(DataTable dataTable, string searchText)
        {
            if (dataTable == null || dataTable.Columns.Count == 0)
                return;

            dataTable.DefaultView.RowFilter = BuildRowFilterExpression(dataTable, searchText);
        }

        public string BuildRowFilterExpression(DataTable dataTable, string searchText)
        {
            if (dataTable == null || dataTable.Columns.Count == 0)
                return string.Empty;

            string rawText = searchText?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(rawText))
                return string.Empty;

            string safeLikeText = EscapeRowFilterLikeValue(rawText);
            var filters = new List<string>(dataTable.Columns.Count);

            foreach (DataColumn col in dataTable.Columns)
            {
                // استثناء الأعمدة الثنائية (مثل الصور وRowVersion) لمنع أخطاء التحويل
                if (col.DataType == typeof(byte[]))
                    continue;

                string safeColName = col.ColumnName.Replace("]", "]]");
                filters.Add($"CONVERT([{safeColName}], 'System.String') LIKE '%{safeLikeText}%'");
            }

            return filters.Count > 0 ? string.Join(" OR ", filters) : string.Empty;
        }

        public UniversalSearchSelection ExtractSelection(DataRowView rowView)
        {
            if (rowView == null || rowView.Row == null)
                return null;

            object[] items = rowView.Row.ItemArray;
            return ExtractSelection(items);
        }

        public UniversalSearchSelection ExtractSelection(object[] values)
        {
            if (values == null || values.Length == 0)
                return null;

            return new UniversalSearchSelection
            {
                SelectedId = GetValueTextSafe(values, 0),
                SelectedName = GetValueTextSafe(values, 1),
                SelectedCurrency = GetValueTextSafe(values, 2)
            };
        }

        private static string EscapeRowFilterLikeValue(string value)
        {
            var sb = new StringBuilder(value.Length);
            foreach (char c in value)
            {
                switch (c)
                {
                    case '[':
                    case ']':
                    case '*':
                    case '%':
                        sb.Append('[').Append(c).Append(']');
                        break;
                    case '\'':
                        sb.Append("''");
                        break;
                    default:
                        sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }

        private static string GetValueTextSafe(object[] values, int index)
        {
            if (values == null || index < 0 || index >= values.Length)
                return string.Empty;

            object val = values[index];
            if (val == null || val == DBNull.Value)
                return string.Empty;

            return val.ToString().Trim();
        }
    }
}