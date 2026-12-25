using System;

namespace AlRowad_ERP.Models.Reports
{
    public enum MarketerReportMode
    {
        DetailedOperations = 1,          // 1. تفصيلي الحمولات والتقييم والعمليات (عمودي)
        EstimatedVsActualComparison = 2, // 2. مقارنة التقديري بالفعلي والانحرافات (أفقي)
        InvoicesAndDiscounts = 3,        // 3. تحليل الفواتير والخصومات - وكالة/زكاة/مكتب (أفقي)
        MultiDimensionalSummary = 4,     // 4. تجميعي ومقارنة متعددة الأبعاد (أفقي)
        PendingPipeline = 5,             // 5. متابعة المعلّق وسير الإنجاز (عمودي)
ShipmentLoadingDetailed = 6,         // 6. كشف تحميل البوابير التفصيلي (بابور -> أصناف -> مزارعون + ملخص)
        ShipmentLoadingCompactSummary = 7,   // 7. ملخص البوابير اليومي المضغوط (ملخص أصناف كل بابور)
        ItemsCostSummaryAcrossShipments = 8  // 8. خلاصة الأصناف ومتوسط تكلفة السلة عبر البوابير
    }

    public enum MarketerGroupByMode
    {
        None = 0,          // بدون تجميع
        Farmer = 1,        // حسب المزارع
        ItemUnit = 2,      // حسب الصنف والوحدة
        DriverVehicle = 3, // حسب السائق والمركبة
        Shipment = 4,      // حسب رقم الحمولة
        Day = 5,           // حسب اليوم
        Month = 6          // حسب الشهر
    }

    public enum MarketerSortByMode
    {
        DateAsc = 1,        // التاريخ (الأقدم أولاً)
        DateDesc = 2,       // التاريخ (الأحدث أولاً)
        HighestQty = 3,     // الأعلى كمية
        HighestNetValue = 4,// الأعلى صافي قيمة
        HighestVariance = 5 // الأعلى انحرافاً بين التقديري والفعلي
    }

    public enum MarketerDateReference
    {
        OperationDate = 1, // تاريخ الحمولة / العملية
        InvoiceDate = 2    // تاريخ فاتورة المزارع
    }

    public enum MarketerInvoiceStatusFilter
    {
        All = 0,
        InvoicedOnly = 1,
        NotInvoicedOnly = 2
    }

    public enum MarketerSourceTypeFilter
    {
        All = 0,
        FromShipmentOnly = 1,
        DirectInvoiceOnly = 2
    }

    public enum MarketerVarianceFilter
    {
        All = 0,
        HasVarianceOnly = 1,
        ActualLessThanEstimated = 2,
        ActualGreaterThanEstimated = 3
    }
    public enum MarketerPriceBasis
    {
        Auto = 0,          // تلقائي (الفعلي ثم التقديري)
        EstimatedOnly = 1, // التسعير التقديري فقط
        ActualOnly = 2     // التقييم الفعلي فقط
    }

    public class MarketerReportOptionsDto
    {
        // 1. النطاق الزمني
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public MarketerDateReference DateReference { get; set; } = MarketerDateReference.OperationDate;

        // 2. نمط المقارنة والتجميع والترتيب
        public MarketerReportMode ReportMode { get; set; } = MarketerReportMode.DetailedOperations;
        public MarketerGroupByMode GroupByMode { get; set; } = MarketerGroupByMode.None;
        public MarketerSortByMode SortByMode { get; set; } = MarketerSortByMode.DateAsc;

        // 3. نطاق الأطراف والعناصر
        public string FarmerFrom { get; set; }
        public string FarmerTo { get; set; }
        public int? ItemId { get; set; }
        public int? UnitId { get; set; }
        public string DriverFilter { get; set; }

        // 4. دورة العمليات والمصدر
        public string StatusCode { get; set; } // null/empty = كافة الحالات
        public MarketerInvoiceStatusFilter InvoiceStatus { get; set; } = MarketerInvoiceStatusFilter.All;
        public MarketerSourceTypeFilter SourceType { get; set; } = MarketerSourceTypeFilter.All;

        // 5. فلاتر متقدمة (التبويب الثاني)
        public string ShipmentCodeFrom { get; set; }
        public string ShipmentCodeTo { get; set; }
        public string InvoiceCodeFrom { get; set; }
        public string InvoiceCodeTo { get; set; }
        public decimal? QtyFrom { get; set; }
        public decimal? QtyTo { get; set; }
        public decimal? PriceFrom { get; set; }
        public decimal? PriceTo { get; set; }
        public MarketerVarianceFilter VarianceFilter { get; set; } = MarketerVarianceFilter.All;
        public string SearchText { get; set; }
        public MarketerPriceBasis PriceBasis { get; set; } = MarketerPriceBasis.Auto;
        public bool ShowLaffaLabelForFractionalPrice { get; set; } = true; // true = «لفة» | false = سعر كسري
        // 6. خيارات الإظهار والرقابة
        public bool ShowNotesRow { get; set; } = false;
        public bool ShowAuditInfo { get; set; } = false;
        public bool PageBreakPerGroup { get; set; } = false;
        public bool ShowGrandTotal { get; set; } = false; // إظهار الإجمالي الكلي العام للأصناف (معطّل افتراضياً)
    }
}