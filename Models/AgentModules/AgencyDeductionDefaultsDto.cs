namespace AlRowad_ERP.Models
{
    public class AgencyDeductionDefaultsDto
    {
        public decimal AgencyDiscountValue { get; set; }
        public string AgencyDiscountType { get; set; } = "PERCENT";

        public decimal ZakatValue { get; set; }
        public string ZakatType { get; set; } = "PERCENT";

        public decimal OfficeDiscountValue { get; set; }
        public string OfficeDiscountType { get; set; } = "FIXED";

        public decimal OtherDiscountValue { get; set; }
        public string OtherDiscountType { get; set; } = "FIXED";

        public bool AllowOverrideInInvoice { get; set; } = true;
    }
}