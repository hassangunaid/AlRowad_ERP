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