using System;

namespace AlRowad_ERP.Models
{
    public class DriverSaveModel
    {
        public int DriverId { get; set; }
        public string DriverName { get; set; }
        public string PhoneNumber { get; set; }
        public string LicenseNumber { get; set; }
        public string VehicleType { get; set; }
        public string Notes { get; set; }
        public int UserId { get; set; }
        public string ExpectedStateSignature { get; set; }
    }

    public class DriverDetailsDto
    {
        public int DriverId { get; set; }
        public string DriverName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string VehicleType { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public string UpdatedByName { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
        public string StateSignature { get; set; } = string.Empty;
    }
}
