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
    public static class MarketerReportCoordinator
    {
        private const string MarketerDataSetName = "Rpt_MarketerOperations";

        public static void OpenForFarmer(string farmerId)
        {
            var frm = new Frm_MarketerOperationsReport();
            frm.SetFarmerScope(farmerId);
            FormMonitor.راقب_الشاشة(frm);
            frm.Show();
            frm.BringToFront();
            frm.Activate();
        }

        public static void OpenForShipment(string shipmentCode)
        {
            var frm = new Frm_MarketerOperationsReport();
            frm.SetShipmentScope(shipmentCode);
            FormMonitor.راقب_الشاشة(frm);
            frm.Show();
            frm.BringToFront();
            frm.Activate();
        }

        public static void OpenForItem(int itemId)
        {
            var frm = new Frm_MarketerOperationsReport();
            frm.SetItemScope(itemId);
            FormMonitor.راقب_الشاشة(frm);
            frm.Show();
            frm.BringToFront();
            frm.Activate();
        }

        public static async Task ExecuteAndShowReportAsync(System.Windows.Forms.Form callerForm, MarketerReportOptionsDto options)
        {
            if (options == null) return;

            if (callerForm != null && !callerForm.IsDisposed) callerForm.UseWaitCursor = true;

            try
            {
                var repo = new ReportMarketerRepository();
                List<MarketerOperationsReportRowDto> rows = await repo.GetOperationsReportAsync(options);

                if (rows == null || rows.Count == 0)
                {
                    MessageBox.Show(
                        "لا توجد عمليات حمولات أو فواتير مطابقة لمعايير التقرير المحددة.",
                        "محرك تقارير الوكيل المسوّق",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                bool isLandscape = RequiresLandscapeLayout(options.ReportMode);
                ReportPageOrientation orientation = isLandscape
                    ? ReportPageOrientation.Landscape
                    : ReportPageOrientation.Portrait;

                string childReportFile;
                switch (options.ReportMode)
                {
                    case MarketerReportMode.ShipmentLoadingDetailed:
                    case MarketerReportMode.ShipmentLoadingCompactSummary:
                        childReportFile = "RPT13_MarketerManifest_Portrait.rdlc";
                        break;
                    case MarketerReportMode.ItemsCostSummaryAcrossShipments:
                        childReportFile = "RPT14_MarketerItemSummary_Portrait.rdlc";
                        break;
                    default:
                        childReportFile = isLandscape
                            ? "RPT12_MarketerOperations_Landscape.rdlc"
                            : "RPT11_MarketerOperations_Portrait.rdlc";
                        break;
                }

                string officialTitle = BuildReportTitle(options);

                var extraParams = new Dictionary<string, string>
                {
                    ["FromDate"] = options.FromDate.ToString("yyyy/MM/dd"),
                    ["ToDate"] = options.ToDate.ToString("yyyy/MM/dd")
                };

                await Frm_ReportViewer.OpenDynamicMasterReportWindowAsync(
                    childReportFile,
                    MarketerDataSetName,
                    rows,
                    officialTitle,
                    extraParams,
                    orientation: orientation,
                    windowTitle: officialTitle);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "MarketerReportCoordinator.ExecuteAndShowReportAsync");
                MessageBox.Show(
                    $"حدث خطأ أثناء إعداد أو عرض تقرير عمليات الوكيل المسوّق:\n{ex.Message}",
                    "خطأ محرك التقارير",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (callerForm != null && !callerForm.IsDisposed) callerForm.UseWaitCursor = false;
            }
        }

        private static bool RequiresLandscapeLayout(MarketerReportMode mode)
        {
            return mode == MarketerReportMode.EstimatedVsActualComparison
                || mode == MarketerReportMode.InvoicesAndDiscounts
                || mode == MarketerReportMode.MultiDimensionalSummary;
        }

        private static string BuildReportTitle(MarketerReportOptionsDto options)
        {
            switch (options.ReportMode)
            {
                case MarketerReportMode.EstimatedVsActualComparison:
                    return "تقرير مقارنة التقديري بالفعلي وانحرافات الأسعار - الوكيل المسوّق";
                case MarketerReportMode.InvoicesAndDiscounts:
                    return "تقرير تحليل فواتير المزارعين والخصومات (الوكالة والزكاة) - الوكيل المسوّق";
                case MarketerReportMode.MultiDimensionalSummary:
                    return $"تقرير المقارنة التجميعي للعمليات ({GetGroupLabel(options.GroupByMode)}) - الوكيل المسوّق";
                case MarketerReportMode.PendingPipeline:
                    return "تقرير متابعة العمليات المعلّقة وسير الإنجاز - الوكيل المسوّق";
                case MarketerReportMode.ShipmentLoadingDetailed:
                    return "كشف تحميل البوابير التفصيلي";
                case MarketerReportMode.ShipmentLoadingCompactSummary:
                    return "ملخص تحميل البوابير المضغوط";
                case MarketerReportMode.ItemsCostSummaryAcrossShipments:
                    return "خلاصة الأصناف ومتوسط تكلفة السلة عبر البوابير";
                default:
                    return "تقرير العمليات التفصيلي (الحمولات والتقييم) - الوكيل المسوّق";
            }
        }

        private static string GetGroupLabel(MarketerGroupByMode groupBy)
        {
            switch (groupBy)
            {
                case MarketerGroupByMode.ItemUnit: return "حسب الصنف والوحدة";
                case MarketerGroupByMode.DriverVehicle: return "حسب السائق والمركبة";
                case MarketerGroupByMode.Shipment: return "حسب الحمولة";
                case MarketerGroupByMode.Day: return "حسب اليوم";
                case MarketerGroupByMode.Month: return "حسب الشهر";
                default: return "حسب المزارع";
            }
        }
    }
}