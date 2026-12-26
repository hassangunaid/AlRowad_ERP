using System;

namespace AlRowad_ERP.Models.Reports
{
    public enum StatementViewMode
    {
        Detailed = 1,   // تفصيلي
        Summary = 2,    // تجميعي
        Analytical = 3  // تحليلي (أب + ابن)
    }

    public enum StatementCurrencyMode
    {
        TabsPerCurrency = 0, // الافتراضي: صفحات منفصلة لكل عملة (عمودي)
        LocalEquivalent = 1  // العملات الأجنبية مقابل بالمحلي (أفقي)
    }

    public enum StatementPostingMode
    {
        BeforePosting = 1,
        AfterPosting = 2,
        BeforePostingWithEvaluatedShipments = 3,
        AfterPostingWithEvaluatedShipments = 4,
        BeforePostingWithShipments = 5,
        AfterPostingWithShipments = 6
    }

    public enum StatementDocumentType
    {
        All = 0,
        ReceiptVoucher = 1,
        PaymentVoucher = 2,
        JournalEntry = 3,
        FarmerInvoice = 4,
        AuctionBuyerInvoice = 5
    }

    public class AccountStatementOptionsDto
    {
        // 1. النطاق الزمني
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        // 2. نطاق الحسابات والتسلسل
        public string ParentAccountFrom { get; set; }
        public string ParentAccountTo { get; set; }
        public string AnalyticAccountFrom { get; set; }
        public string AnalyticAccountTo { get; set; }
        public bool IncludeSubAccounts { get; set; } = true;
        public bool HideZeroBalanceAccounts { get; set; } = true;
        public bool ShowOpeningBalanceRow { get; set; } = true;

        // 3. نمط العرض والترحيل
        public StatementViewMode ViewMode { get; set; } = StatementViewMode.Detailed;
        public StatementPostingMode PostingMode { get; set; } = StatementPostingMode.BeforePosting;
        public bool ShowDocumentDetailsBelowRow { get; set; } = false;

        // 4. العملات
        public int? CurrencyId { get; set; } // null = كافة العملات
        public StatementCurrencyMode CurrencyMode { get; set; } = StatementCurrencyMode.TabsPerCurrency;
        public bool ShowRunningBalance { get; set; } = true;

        // 5. فلاتر المستندات والبحث والمبالغ
        public StatementDocumentType DocumentType { get; set; } = StatementDocumentType.All;
        public string SearchText { get; set; }
        public decimal? AmountFrom { get; set; }
        public decimal? AmountTo { get; set; }

        // 6. الرقابة وخيارات العرض السريع
        public bool ShowAuditInfo { get; set; } = false;
        public int? DecimalPlaces { get; set; } = null; // null = استخدام إعدادات النظام العامة
    }
}