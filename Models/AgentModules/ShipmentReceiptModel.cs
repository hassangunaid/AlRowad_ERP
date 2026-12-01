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
    }
}