using System;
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

    public class AccountCurrencyOptionDto : AccountCurrencyItem
    {
        public bool GlobalActive { get; set; }
    }

    public class AccountTreeNodeDto
    {
        public string AccId { get; set; } = string.Empty;
        public string AccName { get; set; } = string.Empty;
        public string ParentId { get; set; } = string.Empty;
    }

    public class AccountDetailsDto
    {
        public string AccId { get; set; } = string.Empty;
        public string AccName { get; set; } = string.Empty;
        public string AccNameEn { get; set; } = string.Empty;
        public string ParentId { get; set; } = string.Empty;
        public int AccountLevel { get; set; } = 1;
        public int? AccType { get; set; }
        public int? AccNature { get; set; }
        public int? ReportType { get; set; }
        public bool IsStopped { get; set; }
        public byte[] RowVersion { get; set; }
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public string UpdatedByName { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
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