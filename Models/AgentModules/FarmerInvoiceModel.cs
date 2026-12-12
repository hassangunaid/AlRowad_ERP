using System;
using System.Collections.Generic;

namespace AlRowad_ERP.Models
{
    public class FarmerInvoiceHeaderDto
    {
        public int Invoice_ID { get; set; }
        public string Invoice_Code { get; set; }
        public DateTime Invoice_Date { get; set; }
        public string Farmer_ID { get; set; }

        // الحقول المالية الإجمالية
        public decimal Total_Gross_Amount { get; set; }
        public decimal Total_Discounts { get; set; }
        public decimal Total_Extra_Expenses { get; set; }
        public decimal Net_Payable_Amount { get; set; }

        // بيانات الربط والرقابة
        public int? Ledger_Journal_ID { get; set; }
        public string Notes { get; set; }
        public int Created_By { get; set; }
        public int Updated_By { get; set; }
        public bool Is_Deleted { get; set; }
    }

    public class FarmerInvoiceDetailDto
    {
        public int Detail_ID { get; set; }
        public int Invoice_ID { get; set; }

        // 🌟 حقل الربط الحساس بالحمولة
        public int Source_Shipment_Detail_ID { get; set; }

        public int Item_ID { get; set; }
        public int Unit_ID { get; set; }
        public decimal Quantity { get; set; }
        public decimal Actual_Price { get; set; }
        public decimal Discount_Numeric { get; set; }
        public decimal Discount_Rate_1 { get; set; }
        public decimal Discount_Rate_2 { get; set; }
        public decimal Extra_Expense { get; set; }
        public decimal Net_Amount { get; set; }
        public decimal Agency_Discount_Amount { get; set; }
        public decimal Zakat_Amount { get; set; }
        public decimal Office_Discount_Amount { get; set; }
        public decimal Other_Discount_Amount { get; set; }
        public string Driver_Name { get; set; }
        public string Vehicle_Number { get; set; }
    }
}