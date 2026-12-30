using System;

namespace AlRowad_ERP.Models
{
    public class FarmerInvoiceHeaderDto
    {
        public int Invoice_ID { get; set; }
        public string Invoice_Code { get; set; }
        public DateTime Invoice_Date { get; set; }
        public string Farmer_ID { get; set; }

        public decimal Total_Gross_Amount { get; set; }
        public decimal Total_Discounts { get; set; }        // إجمالي الوكالة
        public decimal Total_Extra_Expenses { get; set; }   // إجمالي الزكاة
        public decimal Agency_Discount_Amount { get; set; } // إجمالي الوكالة
        public decimal Zakat_Amount { get; set; }           // إجمالي الزكاة
        public decimal Office_Discount_Amount { get; set; } // خدمات المكتب
        public decimal Other_Discount_Amount { get; set; }  // خصم آخر
        public decimal Net_Payable_Amount { get; set; }     // الصافي المستحق للمزارع

        public int? Ledger_Journal_ID { get; set; }
        public string Notes { get; set; }

        public int Created_By { get; set; }
        public int Updated_By { get; set; }
    }

    public class FarmerInvoiceDetailDto
    {
        public int Detail_ID { get; set; }
        public int Invoice_ID { get; set; }
        public decimal Line_Gross_Amount { get; set; }

        // يقبل NULL عند الإدخال المباشر، ويحمل Detail_ID لسطر الحمولة عند الإنزال
        public int? Source_Shipment_Detail_ID { get; set; }

        public int Item_ID { get; set; }
        public string Item_Name { get; set; }
        public int Unit_ID { get; set; }
        public string Unit_Name { get; set; }

        public decimal Quantity { get; set; }
        public decimal Count_Discount { get; set; }         // خصم العدد من الكمية (خصم[فعلي])
        public decimal Actual_Price { get; set; }
        public decimal Agency_Discount_Amount { get; set; } // خصم الوكالة للسطر
        public decimal Zakat_Amount { get; set; }           // الزكاة للسطر

        // للتوافق مع الحقول القديمة في الجدول عند الحاجة
        public decimal Discount_Numeric { get; set; }
        public decimal Extra_Expense { get; set; }

        public decimal Net_Amount { get; set; }

        public string Driver_Name { get; set; }
        public string Vehicle_Number { get; set; }
        public string Notes { get; set; }
    }

    public class AvailableEvaluatedLineDto
    {
        public int Source_Shipment_Detail_ID { get; set; }
        public string Shipment_Code { get; set; } = string.Empty;
        public DateTime Receipt_Date { get; set; }
        public string Status_Code { get; set; } = string.Empty;
        public string Driver_Name { get; set; } = string.Empty;
        public string Vehicle_Number { get; set; } = string.Empty;
        public int Item_ID { get; set; }
        public string Item_Name { get; set; } = string.Empty;
        public int Unit_ID { get; set; }
        public string Unit_Name { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal Count_Discount { get; set; }
        public decimal Actual_Price { get; set; }
        public decimal Line_Gross_Amount { get; set; }
        public decimal Agency_Discount_Amount { get; set; }
        public decimal Zakat_Amount { get; set; }
        public decimal Net_Amount { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}