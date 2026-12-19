namespace AlRowad_ERP.Models
{
    public class CurrencySaveModel
    {
        public int CurId { get; set; }
        public string CurName { get; set; }
        public string CurSymbol { get; set; }
        public decimal ExchangeRate { get; set; } = 1.0000m;
        public decimal MinExchangeRate { get; set; } = 1.0000m;
        public decimal MaxExchangeRate { get; set; } = 1.0000m;
        public bool IsActive { get; set; } = true; // true = نشطة، false = موقوفة
        public bool IsBaseCurrency { get; set; }
        public bool IsLocalCurrency { get; set; }
        public int UserId { get; set; }
        public byte[] RowVersion { get; set; }
    }
}