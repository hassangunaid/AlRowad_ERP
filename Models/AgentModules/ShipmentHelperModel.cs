using System;
using System.ComponentModel;

namespace AlRowad_ERP.Models
{
    public class ShipmentHelperSummaryDto
    {
        public int Shipment_ID { get; set; }
        public string Shipment_Code { get; set; }
        public DateTime Receipt_Date { get; set; }
        public string Driver_Name { get; set; }
        public string Vehicle_Number { get; set; }
        public string Status_Name_Ar { get; set; }
        public decimal Total_Estimated_Value { get; set; }
        public decimal Total_Actual_Value { get; set; }
        public int Total_Lines { get; set; }
        public int Evaluated_Lines { get; set; }
        public int Invoiced_Lines { get; set; }
        public string Updated_By_Name { get; set; }
        public DateTime? Updated_At { get; set; }
        public string Last_Audit_Note { get; set; }

        [Browsable(false)]
        public string Status_Code { get; set; }

        [Browsable(false)]
        public bool Is_Deleted { get; set; }

        [Browsable(false)]
        public byte[] RowVersion { get; set; }

        [Browsable(false)]
        public bool CanCancel =>
            !Is_Deleted &&
            string.Equals(Status_Code, "ESTIMATED", StringComparison.OrdinalIgnoreCase) &&
            Invoiced_Lines == 0 &&
            Evaluated_Lines == 0 &&
            Total_Actual_Value <= 0m;

        [Browsable(false)]
        public bool CanResetEvaluation =>
            !Is_Deleted &&
            Invoiced_Lines == 0 &&
            (Evaluated_Lines > 0 ||
             Total_Actual_Value > 0m ||
             string.Equals(Status_Code, "EVALUATED", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(Status_Code, "UNDER_EVALUATION", StringComparison.OrdinalIgnoreCase));

        [Browsable(false)]
        public bool CanRestore => Is_Deleted;
    }

    public class ShipmentHelperLineDto
    {
        public int Detail_ID { get; set; }
        public string Farmer_Name { get; set; }
        public string Item_Name { get; set; }
        public string Unit_Name { get; set; }
        public decimal Quantity { get; set; }
        public decimal Estimated_Discount { get; set; }
        public decimal Estimated_Price { get; set; }
        public decimal Estimated_Total { get; set; }
        public decimal Actual_Price { get; set; }
        public decimal Discount_Numeric { get; set; }
        public decimal Agency_Discount_Amount { get; set; }
        public decimal Zakat_Amount { get; set; }
        public decimal Net_Amount { get; set; }
        public string Invoice_Status_Text { get; set; }
        public string Notes { get; set; }

        [Browsable(false)]
        public bool Is_Invoiced_To_Farmer { get; set; }
    }

    public class ShipmentHelperActionRequest
    {
        public int ShipmentId { get; set; }
        public string Reason { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string FormInstanceId { get; set; }
        public byte[] ExpectedRowVersion { get; set; }
    }

    public class ShipmentHelperActionResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public static ShipmentHelperActionResult Ok(string message) =>
            new ShipmentHelperActionResult { Success = true, Message = message };

        public static ShipmentHelperActionResult Fail(string message) =>
            new ShipmentHelperActionResult { Success = false, Message = message };
    }
}
