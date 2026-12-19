using System;
using System.Collections.Generic;

namespace AlRowad_ERP.Models
{
    public class FarmerInvoiceLoadSnapshot
    {
        public int Invoice_ID { get; set; }
        public string Invoice_Code { get; set; }
        public DateTime Invoice_Date { get; set; }
        public string Farmer_ID { get; set; }
        public string Farmer_Name { get; set; }
        public int? Ledger_Journal_ID { get; set; }
        public bool Is_Posted { get; set; }
        public string Notes { get; set; }

        public decimal Total_Gross_Amount { get; set; }
        public decimal Agency_Discount_Amount { get; set; }
        public decimal Zakat_Amount { get; set; }
        public decimal Office_Discount_Amount { get; set; }
        public decimal Other_Discount_Amount { get; set; }
        public decimal Net_Payable_Amount { get; set; }

        public byte[] RowVersion { get; set; }
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public string UpdatedByName { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public List<FarmerInvoiceDetailDto> Details { get; set; } = new List<FarmerInvoiceDetailDto>();
    }

    public class FarmerInvoiceSaveModel
    {
        public int Invoice_ID { get; set; }
        public string Invoice_Code { get; set; }
        public DateTime Invoice_Date { get; set; }
        public string Farmer_ID { get; set; }
        public string Notes { get; set; }

        public decimal Office_Discount_Amount { get; set; }
        public decimal Other_Discount_Amount { get; set; }

        public int UserId { get; set; }
        public byte[] RowVersion { get; set; }

        // الإجماليات المحسوبة والمثبتة من السيرفر/الواجهة
        public decimal Total_Gross_Amount { get; set; }
        public decimal Agency_Discount_Amount { get; set; }
        public decimal Zakat_Amount { get; set; }
        public decimal Net_Payable_Amount { get; set; }
        public int Ledger_Journal_ID { get; set; }

        public List<FarmerInvoiceDetailDto> Details { get; set; } = new List<FarmerInvoiceDetailDto>();
    }
}