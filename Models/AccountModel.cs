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

    public class OpeningBalanceHeaderDto
    {
        public long Journal_ID { get; set; }
        public DateTime? Journal_Date { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class OpeningBalanceLineDto
    {
        public string Account_ID { get; set; } = string.Empty;
        public string Acc_Name { get; set; } = string.Empty;
        public int Currency_ID { get; set; } = 1;
        public decimal Exchange_Rate { get; set; } = 1.0000m;
        public decimal Foreign_Debit { get; set; }
        public decimal Foreign_Credit { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class OpeningBalanceAccountOptionDto
    {
        public string Acc_ID { get; set; } = string.Empty;
        public string Acc_Name { get; set; } = string.Empty;
        public int Default_Currency_Id { get; set; } = 1;
        public string Memo { get; set; } = "رصيد افتتاحى مرحل";
    }
}