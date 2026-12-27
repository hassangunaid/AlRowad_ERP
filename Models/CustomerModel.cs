using System;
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

    public class CustomerDetailsDto
    {
        public string CustId { get; set; } = string.Empty;
        public string CustName { get; set; } = string.Empty;
        public string CustPhone { get; set; } = string.Empty;
        public string CustAddress { get; set; } = string.Empty;
        public string AccId { get; set; } = string.Empty;
        public string AccountParentId { get; set; } = string.Empty;
        public bool IsAuctionBuyer { get; set; }
        public byte[] RowVersion { get; set; }
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public string UpdatedByName { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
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