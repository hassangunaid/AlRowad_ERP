using System;

namespace AlRowad_ERP.Models
{
    public class ShipmentEvaluationHeaderSnapshot
    {
        public ShipmentReceiptHeaderDto Header { get; set; }
        public byte[] RowVersion { get; set; }
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public string UpdatedByName { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}