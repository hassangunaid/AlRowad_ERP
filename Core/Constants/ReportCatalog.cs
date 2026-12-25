using System;
using System.Collections.Generic;
using System.IO;

namespace AlRowad_ERP.Core.Constants
{
    /// <summary>
    /// السجل المركزي لرموز قوالب التقارير (يربط الرمز المختصر بملف RDLC الفعلي)
    /// </summary>
    public static class ReportCatalog
    {
        private static readonly Dictionary<string, string> _codesByFileName =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                // تقارير الحسابات
                ["Rpt_AccountStatement"] = "RPT-01",
                ["Rpt_AccountStatementContent"] = "RPT-02",
                ["Rpt_ExtendedAccountStatement_Portrait"] = "RPT-03",
                ["Rpt_ExtendedAccountStatement_Landscape"] = "RPT-04",

                // السندات المالية
                ["Rpt_ReceiptVoucherContent"] = "RPT-05",
                ["Rpt_PaymentVoucherContent"] = "RPT-06",

                // الحمولات والتقييم وفواتير المزارعين
                ["Rpt_ShipmentContent"] = "RPT-07",
                ["Rpt_ShipmentEvaluationContent"] = "RPT-08",
                ["Rpt_FarmerInvoiceContent"] = "RPT-09",
                ["Rpt_ShipmentReceipt11"] = "RPT-10",

                // محرك تقارير الوكيل المسوّق
                ["Rpt_MarketerOperations_Portrait"] = "RPT-11",
                ["Rpt_MarketerOperations_Landscape"] = "RPT-12",
                ["Rpt_MarketerManifest_Portrait"] = "RPT-13",
                ["Rpt_MarketerItemSummary_Portrait"] = "RPT-14"
            };

        public static string GetReportCode(string reportFileOrPath)
        {
            string key = Path.GetFileNameWithoutExtension(reportFileOrPath ?? string.Empty);
            if (string.IsNullOrWhiteSpace(key))
                return "RPT-00";

            return _codesByFileName.TryGetValue(key, out string code) ? code : "RPT-NEW";
        }

        public static string GetFileNameByCode(string reportCode)
        {
            if (string.IsNullOrWhiteSpace(reportCode))
                return string.Empty;

            foreach (var kvp in _codesByFileName)
            {
                if (string.Equals(kvp.Value, reportCode.Trim(), StringComparison.OrdinalIgnoreCase))
                    return kvp.Key + ".rdlc";
            }

            return string.Empty;
        }
    }
}