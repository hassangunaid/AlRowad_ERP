using System;
using System.Collections.Generic;

namespace AlRowad_ERP.Models
{
    public class ShipmentReceiptLineItem
    {
        public int Detail_ID { get; set; }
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
        public decimal Actual_Price { get; set; }
        public bool Is_Invoiced_To_Farmer { get; set; }
        public string Notes { get; set; }
    }

    public class ShipmentReceiptLoadSnapshot
    {
        public ShipmentReceiptHeaderDto Header { get; set; }
        public byte[] RowVersion { get; set; }
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public string UpdatedByName { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<ShipmentReceiptLineItem> Details { get; set; } = new List<ShipmentReceiptLineItem>();
    }

    public class ShipmentReceiptSaveModel
    {
        public int Shipment_ID { get; set; }
        public string Shipment_Code { get; set; }
        public DateTime Receipt_Date { get; set; }
        public string Driver_Name { get; set; }
        public string Vehicle_Number { get; set; }
        public string Driver_Phone { get; set; }
        public string Notes { get; set; }
        public string Status_Code { get; set; } = "ESTIMATED";
        public decimal Total_Estimated_Value { get; set; }
        public int UserId { get; set; }
        public byte[] RowVersion { get; set; }
        public List<ShipmentReceiptLineItem> Details { get; set; } = new List<ShipmentReceiptLineItem>();
    }
}