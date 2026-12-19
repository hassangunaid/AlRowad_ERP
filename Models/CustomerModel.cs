using System.Collections.Generic;

namespace AlRowad_ERP.Models
{
    public class CustomerCurrencyItem
    {
        public int CurId { get; set; }
        public string CurName { get; set; }
        public bool IsActive { get; set; }
        public bool IsDefault { get; set; }
        public bool IsFrozen { get; set; }
    }

    public class CustomerSaveModel
    {
        public string CustId { get; set; }
        public string CustName { get; set; }
        public string CustPhone { get; set; }
        public string CustAddress { get; set; }
        public string AccId { get; set; }
        public string ParentAccId { get; set; }
        public bool IsAuctionBuyer { get; set; }
        public int UserId { get; set; }
        public byte[] RowVersion { get; set; }
        public List<CustomerCurrencyItem> Currencies { get; set; } = new List<CustomerCurrencyItem>();
    }
}