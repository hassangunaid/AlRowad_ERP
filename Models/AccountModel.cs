using System.Collections.Generic;

namespace AlRowad_ERP.Models
{
    public class AccountCurrencyItem
    {
        public int CurId { get; set; }
        public string CurName { get; set; }
        public bool IsActive { get; set; }
        public bool IsDefault { get; set; }
        public bool IsFrozen { get; set; }
    }

    public class AccountSaveModel
    {
        public string AccId { get; set; }
        public string AccName { get; set; }
        public string AccNameEn { get; set; }
        public string ParentId { get; set; }
        public int AccountLevel { get; set; }
        public int AccType { get; set; }
        public int AccNature { get; set; }
        public int ReportType { get; set; }
        public bool IsStopped { get; set; }
        public int UserId { get; set; }
        public byte[] RowVersion { get; set; }
        public List<AccountCurrencyItem> Currencies { get; set; } = new List<AccountCurrencyItem>();
    }
}