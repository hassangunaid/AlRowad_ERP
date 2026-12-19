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
}
