using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data.Reports;
using AlRowad_ERP.Forms;
using AlRowad_ERP.Models.Reports;
using AlRowad_ERP.Reports.Form;
using AlRowad_ERP.UI.Reports;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Services.Reports
{
    public static class AccountStatementReportCoordinator
    {
        private const string ExtendedDataSetName = "Rpt_ExtendedAccountStatement";

        /// <summary>
        /// فتح شاشة خيارات كشف الحساب الموسّع لحساب محدد عبر تراسل مباشر من أي زر في شاشات النظام
        /// </summary>
        public static void OpenForAccount(string accountId, bool isParentAccount = false)
        {
            var frm = new Frm_AccountStatementOptionsDialog();
            frm.SetAccountScope(accountId, isParentAccount);
            FormMonitor.راقب_الشاشة(frm);
            frm.Show();
            frm.BringToFront();
            frm.Activate();
        }

        /// <summary>
        /// تنفيذ الاستعلام وفتح التقرير في نافذة مستقلة مع اختيار القالب الأب (عمودي أو أفقي) تلقائياً
        /// </summary>
        public static async Task ExecuteAndShowReportAsync(System.Windows.Forms.Form callerForm, AccountStatementOptionsDto options)
        {
            if (options == null) return;

            if (callerForm != null && !callerForm.IsDisposed) callerForm.UseWaitCursor = true;

            try
            {
                var repo = new ReportAccountRepository();
                List<ExtendedAccountStatementRowDto> rows = await repo.GetExtendedAccountStatementAsync(options);

                if (rows == null || rows.Count == 0)
                {
                    MessageBox.Show(
                        "لا توجد حركات أو أرصدة مطابقة لخيارات التقرير المحددة.",
                        "كشف الحساب الموسّع",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                bool isLandscape = options.CurrencyMode == StatementCurrencyMode.LocalEquivalent;
                ReportPageOrientation orientation = isLandscape
                    ? ReportPageOrientation.Landscape
                    : ReportPageOrientation.Portrait;

                string childReportFile = ResolveChildTemplateFile(orientation);
                string officialTitle = BuildReportTitle(options, isLandscape);
                string accountLabel = ResolveHeaderAccountLabel(options, rows);

                string numberFormat = options.DecimalPlaces.HasValue
                    ? SystemSettingsHelper.GetFormatString(options.DecimalPlaces.Value)
                    : SystemSettingsHelper.GetFormatString(NumericCategory.AccountingAmount);

                var extraParams = new Dictionary<string, string>
                {
                    ["FromDate"] = options.FromDate.ToString("yyyy/MM/dd"),
                    ["ToDate"] = options.ToDate.ToString("yyyy/MM/dd"),
                    ["AccountName"] = accountLabel,
                    ["NumberFormat"] = numberFormat
                };

                await Frm_ReportViewer.OpenDynamicMasterReportWindowAsync(
                    childReportFile,
                    ExtendedDataSetName,
                    rows,
                    officialTitle,
                    extraParams,
                    orientation: orientation,
                    windowTitle: $"{officialTitle} - {accountLabel}");
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AccountStatementReportCoordinator.ExecuteAndShowReportAsync");
                MessageBox.Show(
                    $"حدث خطأ أثناء إعداد أو عرض تقرير كشف الحساب:\n{ex.Message}",
                    "خطأ محرك التقارير",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (callerForm != null && !callerForm.IsDisposed) callerForm.UseWaitCursor = false;
            }
        }

        private static string ResolveChildTemplateFile(ReportPageOrientation orientation)
        {
            return orientation == ReportPageOrientation.Landscape
                ? "RPT04_ExtendedAccountStatement_Landscape.rdlc"
                : "RPT03_ExtendedAccountStatement_Portrait.rdlc";
        }

        private static string BuildReportTitle(AccountStatementOptionsDto options, bool isLandscape)
        {
            string modeTitle;
            switch (options.ViewMode)
            {
                case StatementViewMode.Summary: modeTitle = "كشف حساب تجميعي"; break;
                case StatementViewMode.Analytical: modeTitle = "كشف حساب تحليلي (أب + ابن)"; break;
                default: modeTitle = "كشف حساب تفصيلي"; break;
            }

            return isLandscape ? $"{modeTitle} - بالمقابل المحلي" : modeTitle;
        }

        private static string ResolveHeaderAccountLabel(
            AccountStatementOptionsDto options,
            List<ExtendedAccountStatementRowDto> rows)
        {
            if (rows.Count > 0 &&
                !string.IsNullOrWhiteSpace(options.AnalyticAccountFrom) &&
                string.Equals(options.AnalyticAccountFrom, options.AnalyticAccountTo, StringComparison.OrdinalIgnoreCase))
            {
                return $"{rows[0].Acc_ID} - {rows[0].Acc_Name}";
            }

            if (!string.IsNullOrWhiteSpace(options.ParentAccountFrom))
                return $"الحساب الرئيسي: {options.ParentAccountFrom}" +
                       (!string.IsNullOrWhiteSpace(options.ParentAccountTo) && options.ParentAccountTo != options.ParentAccountFrom
                           ? $" إلى {options.ParentAccountTo}"
                           : string.Empty);

            return "نطاق متعدد الحسابات";
        }
    }
}