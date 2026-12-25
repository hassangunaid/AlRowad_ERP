using System;

namespace AlRowad_ERP.Models
{
    public class ShipmentReceiptHeaderDto
    {
        public int Shipment_ID { get; set; }
        public string Shipment_Code { get; set; }
        public DateTime Shipment_Date { get; set; }
        public string Driver_Name { get; set; }
        public string Vehicle_Number { get; set; }
        public string Driver_Phone { get; set; }
        public string Notes { get; set; }
        public decimal Total_Estimated { get; set; }
        public int Created_By { get; set; }
        public int Updated_By { get; set; }
        public string Status_Code { get; set; }
        public decimal Total_Actual_Value { get; set; }
    }
    public class ShipmentEvaluationReportDto
    {
        public int Shipment_ID { get; set; }
        public string Shipment_Code { get; set; }
        public DateTime Receipt_Date { get; set; }
        public string Status_Code { get; set; }
        public string Driver_Name { get; set; }
        public string Vehicle_Number { get; set; }
        public string Driver_Phone { get; set; }
        public string Header_Notes { get; set; }
        public decimal Total_Actual_Value { get; set; } // الإجمالي الفعلي للحمولة

        public string Farmer_ID { get; set; }
        public string Farmer_Name { get; set; }
        public int Item_ID { get; set; }
        public string Item_Name { get; set; }
        public int Unit_ID { get; set; }
        public string Unit_Name { get; set; }

        // تفاصيل التقييم الفعلي
        public decimal Quantity { get; set; }
        public decimal Actual_Price { get; set; }
        public decimal Discount_Numeric { get; set; }
        public decimal Extra_Expense { get; set; }
        public decimal Net_Amount { get; set; }
        public string Line_Notes { get; set; }
    }




    public class ShipmentReceiptReportDto
    {
        public int Shipment_ID { get; set; }
        public string Shipment_Code { get; set; }
        public DateTime Receipt_Date { get; set; }
        public string Status_Code { get; set; }
        public string Driver_Name { get; set; }
        public string Vehicle_Number { get; set; }
        public string Driver_Phone { get; set; }
        public string Header_Notes { get; set; }
        public decimal Total_Estimated_Value { get; set; }

        public string Farmer_ID { get; set; }
        public string Farmer_Name { get; set; }
        public int Item_ID { get; set; }
        public string Item_Name { get; set; }
        public int Unit_ID { get; set; }
        public string Unit_Name { get; set; }
        public decimal Quantity { get; set; }
        public decimal Estimated_Discount { get; set; }
        public decimal Net_Quantity { get; set; }
        public decimal Estimated_Price { get; set; }
        public decimal Estimated_Total { get; set; }
        public string Line_Notes { get; set; }
        public decimal Actual_Total { get; set; }
    }
    public class ShipmentEvaluationDetailDto
    {
        public int Shipment_ID { get; set; }
        public string Farmer_ID { get; set; }
        public string Farmer_Name { get; set; }
        public decimal Actual_Total { get; set; }
        public int Item_ID { get; set; }
        public string Item_Name { get; set; }
        public int Unit_ID { get; set; }
        public string Unit_Name { get; set; }
        public decimal Quantity { get; set; }

        // للعرض والمراجعة
        public decimal Estimated_Price { get; set; }

        // للإدخال والتقييم
        public decimal Actual_Price { get; set; }
        public decimal Discount_Numeric { get; set; }
        public decimal Extra_Expense { get; set; }
        public decimal Net_Amount { get; set; }
        public string Notes { get; set; }
        public int Detail_ID { get; set; }
        public decimal Agency_Discount_Amount { get; set; }
        public decimal Zakat_Amount { get; set; }


        // مؤشر الفوترة لتلوين السطر المنزّل في فاتورة المزارع
        public bool Is_Invoiced_To_Farmer { get; set; }
    }

    public class ShipmentReceiptDetailDto
    {
        public int Shipment_ID { get; set; }
        public string Farmer_ID { get; set; }
        public string Farmer_Name { get; set; }
        public int Item_ID { get; set; }
        public string Item_Name { get; set; }
        public int Unit_ID { get; set; }
        public string Unit_Name { get; set; }
        public decimal Quantity { get; set; }
        public decimal Estimated_Discount { get; set; }
        public decimal Estimated_Price { get; set; }
        public decimal Estimated_Total { get; set; }
        public string Notes { get; set; }

        // حقول التتبع البصري من مرحلة التقييم الفعلي وفاتورة المزارع
        public decimal Actual_Price { get; set; }
        public bool Is_Invoiced_To_Farmer { get; set; }
    }

}