using System;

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

    public class CurrencyDetailsDto
    {
        public int CurId { get; set; }
        public string CurName { get; set; } = string.Empty;
        public string CurSymbol { get; set; } = string.Empty;
        public decimal ExchangeRate { get; set; } = 1.0000m;
        public decimal MinExchangeRate { get; set; } = 1.0000m;
        public decimal MaxExchangeRate { get; set; } = 1.0000m;
        public bool IsActive { get; set; } = true;
        public bool IsBaseCurrency { get; set; }
        public bool IsLocalCurrency { get; set; }
        public byte[] RowVersion { get; set; }
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public string UpdatedByName { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
    }

    public class CurrencyHistoryDto
    {
        public int Cur_ID { get; set; }
        public string Cur_Name { get; set; } = string.Empty;
        public decimal Exchange_Rate { get; set; }
        public decimal Min_Exchange_Rate { get; set; }
        public decimal Max_Exchange_Rate { get; set; }
        public DateTime? Change_Date { get; set; }
        public string ModifiedBy { get; set; } = string.Empty;
    }
}