using System;

namespace AlRowad_ERP.Models
{
    public class FarmerInvoiceReportDto
    {
        // الرأس والرقابة
        public int Invoice_ID { get; set; }
        public string Invoice_Code { get; set; } = string.Empty;
        public DateTime Invoice_Date { get; set; }
        public string Farmer_ID { get; set; } = string.Empty;
        public string Farmer_Name { get; set; } = string.Empty;
        public int? Ledger_Journal_ID { get; set; }
        public string Header_Notes { get; set; } = string.Empty;
        public string Created_By { get; set; } = string.Empty;
        public DateTime? Created_At { get; set; }
        public string Updated_By { get; set; } = string.Empty;
        public DateTime? Updated_At { get; set; }

        // السطور (dgv_InvoiceDetails)
        public int? Source_Shipment_Detail_ID { get; set; }
        public string Source_Type_Label { get; set; } = string.Empty;
        public int Item_ID { get; set; }
        public string Item_Name { get; set; } = string.Empty;
        public int Unit_ID { get; set; }
        public string Unit_Name { get; set; } = string.Empty;
        public string Driver_Name { get; set; } = string.Empty;
        public string Vehicle_Number { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal Count_Discount { get; set; }
        public decimal Discount_Numeric { get; set; }
        public decimal Net_Quantity { get; set; }
        public decimal Actual_Price { get; set; }
        public decimal Line_Gross_Amount { get; set; }
        public decimal Agency_Discount_Amount { get; set; }
        public decimal Zakat_Amount { get; set; }
        public decimal Net_Amount { get; set; }
        public string Line_Notes { get; set; } = string.Empty;

        // الملخص والإجماليات (مكررة على مستوى السطور لسهولة التجميع في RDLC دون ازدواجية)
        public decimal Total_Gross_Amount { get; set; }
        public decimal Total_Discounts { get; set; }
        public decimal Total_Extra_Expenses { get; set; }
        public decimal Header_Agency_Discount_Amount { get; set; }
        public decimal Header_Zakat_Amount { get; set; }
        public decimal Office_Discount_Amount { get; set; }
        public decimal Other_Discount_Amount { get; set; }
        public decimal Net_Payable_Amount { get; set; }
    }
}