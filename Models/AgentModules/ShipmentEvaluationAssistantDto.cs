using System;

namespace AlRowad_ERP.Models
{
    public class ShipmentEvaluationAssistantRowDto
    {
        public int ShipmentId { get; set; }
        public string ShipmentCode { get; set; } = string.Empty;
        public DateTime ReceiptDate { get; set; }
        public string DriverName { get; set; } = string.Empty;
        public string VehicleNumber { get; set; } = string.Empty;
        public string StatusCode { get; set; } = string.Empty;
        public string StatusNameAr { get; set; } = string.Empty;
        public int DetailId { get; set; }
        public string FarmerId { get; set; } = string.Empty;
        public string FarmerName { get; set; } = string.Empty;
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int UnitId { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal EstimatedPrice { get; set; }
        public decimal EstimatedTotal { get; set; }
        public decimal ActualPrice { get; set; }
        public decimal ActualTotal { get; set; }
        public decimal DiscountNumeric { get; set; }
        public decimal AgencyDiscountAmount { get; set; }
        public decimal ZakatAmount { get; set; }
        public decimal NetAmount { get; set; }
        public bool IsInvoicedToFarmer { get; set; }
    }
}
