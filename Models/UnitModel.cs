using System;

namespace AlRowad_ERP.Models
{
    public class UnitSaveModel
    {
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public decimal ConversionFactor { get; set; } = 1.0000m;
        public int UserId { get; set; }
        public string ExpectedStateSignature { get; set; }
    }

    public class UnitListItemDto
    {
        public int Unit_ID { get; set; }
        public string Unit_Name { get; set; } = string.Empty;
        public decimal Conversion_Factor { get; set; } = 1.0000m;
        public string CreatedInfo { get; set; } = string.Empty;
        public string UpdatedInfo { get; set; } = string.Empty;
    }

    public class UnitDetailsDto
    {
        public int UnitId { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public decimal ConversionFactor { get; set; } = 1.0000m;
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public string UpdatedByName { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
        public string StateSignature { get; set; } = string.Empty;
    }
}
