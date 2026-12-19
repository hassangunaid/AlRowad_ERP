namespace AlRowad_ERP.Models
{
    public class AgencySettingsSaveModel
    {
        public int AgencyId { get; set; }
        public byte[] RowVersion { get; set; }
        public int UserId { get; set; }

        // 1. البيانات الأساسية
        public string AgencyName { get; set; }
        public string EngAgencyName { get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public string Address { get; set; }
        public string EngAddress { get; set; }
        public string Notes { get; set; }
        public string EngNotes { get; set; }

        // 2. سياسات وحسابات الحراجات (الوكيل الوسيط)
        public decimal FarmerCommission { get; set; }
        public string FarmerCommissionType { get; set; } = "PERCENT";
        public string AccFarmerId { get; set; }

        public decimal BuyerFee { get; set; }
        public string BuyerFeeType { get; set; } = "FIXED";
        public string AccBuyerId { get; set; }

        public decimal OfficeFee { get; set; }
        public string OfficeFeeType { get; set; } = "FIXED";
        public string AccOfficeId { get; set; }

        public bool AllowOverrideInInvoice { get; set; }

        // 3. سياسات وحسابات الوكيل المسوّق
        public string MarketerTradingAccId { get; set; }

        public decimal MarketerAgencyDiscount { get; set; }
        public string MarketerAgencyDiscountType { get; set; } = "PERCENT";
        public string MarketerAgencyDiscountAccId { get; set; }

        public decimal MarketerOfficeServiceDiscount { get; set; }
        public string MarketerOfficeServiceDiscountType { get; set; } = "FIXED";
        public string MarketerOfficeDiscountAccId { get; set; }

        public decimal MarketerOtherDiscount { get; set; }
        public string MarketerOtherDiscountType { get; set; } = "FIXED";
        public string MarketerOtherDiscountAccId { get; set; }

        public decimal MarketerBuyerCommission { get; set; }
        public string MarketerBuyerCommissionType { get; set; } = "FIXED";
        public string MarketerBuyerCommissionAccId { get; set; }

        // 4. الإعدادات العامة (الزكاة والخصومات التوسعية)
        public decimal ZakatPercent { get; set; }
        public string ZakatType { get; set; } = "PERCENT";
        public string ZakatAccId { get; set; }

        public decimal MarketerExtraDiscount1 { get; set; }
        public string MarketerExtraDiscount1Type { get; set; } = "FIXED";
        public string MarketerExtraDiscount1AccId { get; set; }

        public decimal MarketerExtraDiscount2 { get; set; }
        public string MarketerExtraDiscount2Type { get; set; } = "FIXED";
        public string MarketerExtraDiscount2AccId { get; set; }
    }
}