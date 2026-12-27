using System;
using System.Collections.Generic;

namespace AlRowad_ERP.Models
{
    public class SupplierCurrencyItem
    {
        public int CurId { get; set; }
        public string CurName { get; set; }
        public bool IsActive { get; set; }
        public bool IsDefault { get; set; }
        public bool IsFrozen { get; set; }
    }

    public class SupplierDetailsDto
    {
        public string SuppId { get; set; } = string.Empty;
        public string SuppName { get; set; } = string.Empty;
        public string SuppPhone { get; set; } = string.Empty;
        public string SuppAddress { get; set; } = string.Empty;
        public string AccId { get; set; } = string.Empty;
        public string AccountParentId { get; set; } = string.Empty;
        public bool IsFarmer { get; set; }
        public byte[] RowVersion { get; set; }
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public string UpdatedByName { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
    }

    public class SupplierSaveModel
    {
        public string SuppId { get; set; }
        public string SuppName { get; set; }
        public string SuppPhone { get; set; }
        public string SuppAddress { get; set; }
        public string AccId { get; set; }
        public string ParentAccId { get; set; }
        public bool IsFarmer { get; set; }
        public int UserId { get; set; }
        public byte[] RowVersion { get; set; }
        public List<SupplierCurrencyItem> Currencies { get; set; } = new List<SupplierCurrencyItem>();
    }
}