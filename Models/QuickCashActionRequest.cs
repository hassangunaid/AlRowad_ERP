using System;

namespace AlRowad_ERP.Models
{
    public class QuickCashActionRequest
    {
        public int DocTypeId { get; set; } // 1 = قبض، 2 = صرف
        public string TargetAccId { get; set; }
        public string TargetAccName { get; set; }
        public string CounterAccId { get; set; }
        public string CounterAccName { get; set; }
        public int CurrencyId { get; set; }
        public decimal EnteredAmount { get; set; }
        public decimal ExchangeRate { get; set; }
        public string Notes { get; set; }
        public DateTime TransDate { get; set; }
        public int UserId { get; set; }
    }

    public class QuickCurrencyDto
    {
        public int CurId { get; set; }
        public string CurName { get; set; }
        public bool IsDefault { get; set; }
    }
}