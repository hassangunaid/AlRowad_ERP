using System;

namespace AlRowad_ERP.Models.Reports
{
    public class MarketerOperationsReportRowDto
    {
        // التجميع والتصنيف
        public int Row_Kind { get; set; } // 1=تفصيلي، 2=تجميعي
        public string Group_Key { get; set; } = string.Empty;
        public string Group_Title { get; set; } = string.Empty;

        // التواريخ والمستندات
        public DateTime Operation_Date { get; set; }
        public DateTime? Invoice_Date { get; set; }
        public int Shipment_ID { get; set; }
        public string Shipment_Code { get; set; } = string.Empty;
        public int Invoice_ID { get; set; }
        public string Invoice_Code { get; set; } = string.Empty;

        // المصدر والحالة وسير الإنجاز
        public int Source_Type { get; set; }
        public string Source_Type_Label { get; set; } = string.Empty;
        public string Status_Code { get; set; } = string.Empty;
        public string Status_Name_Ar { get; set; } = string.Empty;
        public bool Is_Invoiced { get; set; }
        public string Pipeline_Stage { get; set; } = string.Empty;
        public int Pending_Days { get; set; }

        // الأطراف والعناصر
        public string Farmer_ID { get; set; } = string.Empty;
        public string Farmer_Name { get; set; } = string.Empty;
        public int Item_ID { get; set; }
        public string Item_Name { get; set; } = string.Empty;
        public int Unit_ID { get; set; }
        public string Unit_Name { get; set; } = string.Empty;
        public string Driver_Name { get; set; } = string.Empty;
        public string Vehicle_Number { get; set; } = string.Empty;

        // الكميات والأسعار والمقارنة
        public decimal Quantity { get; set; }
        public decimal Estimated_Discount { get; set; }
        public decimal Count_Discount { get; set; }
        public decimal Net_Quantity { get; set; }
        public decimal Estimated_Price { get; set; }
        public decimal Actual_Price { get; set; }
        public decimal Min_Actual_Price { get; set; }
        public decimal Max_Actual_Price { get; set; }
        public decimal Avg_Actual_Price { get; set; }
        public decimal Price_Variance { get; set; }
        public decimal Estimated_Total { get; set; }
        public decimal Actual_Gross_Total { get; set; }
        public decimal Value_Variance { get; set; }
        public decimal Variance_Percent { get; set; }

        // الخصومات والصافي
        public decimal Agency_Discount_Amount { get; set; }
        public decimal Zakat_Amount { get; set; }
        public decimal Office_Discount_Amount { get; set; }
        public decimal Other_Discount_Amount { get; set; }
        public decimal Extra_Expense { get; set; }
        public decimal Total_All_Discounts { get; set; }
        public decimal Net_Amount { get; set; }

        // الإحصاءات والملاحظات والرقابة
        public int Shipments_Count { get; set; }
        public int Invoices_Count { get; set; }
        public int Lines_Count { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string Created_By_Name { get; set; } = string.Empty;
        public DateTime? Created_At { get; set; }
        public DateTime? Updated_At { get; set; }

        // أعلام التهيئة المدمجة للتحكم داخل RDLC بدون Parameters فرعية
        public int Report_Mode { get; set; }
        public int Group_By_Mode { get; set; }
        public string Filter_Summary_Text { get; set; } = string.Empty;
        public bool Show_Notes_Row { get; set; }
        public bool Show_Audit_Info { get; set; }
        public bool Page_Break_Per_Group { get; set; }
        // حقول كشف تحميل البوابير وخلاصة الأصناف (تحويل الأنصاف إلى سلات ومعالجة السعر الكسري/لفة)
        public decimal Half_Quantity { get; set; }
        public decimal Basket_Quantity { get; set; }
        public decimal Basket_Discount { get; set; }
        public decimal Basket_Net_Quantity { get; set; }
        public decimal Basket_Unit_Price { get; set; }
        public decimal Manifest_Total { get; set; }
        public bool Is_Laffa { get; set; }
        public bool Show_Laffa_Label { get; set; }
        public string Price_Display_Text { get; set; } = string.Empty;
        public string Price_Basis_Label { get; set; } = string.Empty;
        public bool Show_Grand_Total { get; set; }
    }
}