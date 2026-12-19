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
}
