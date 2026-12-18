using System;

namespace AlRowad_ERP.Models
{
    public class QuickCashActionRequest
    {
        public int VoucherId { get; set; } // 0 للإضافة، > 0 للتعديل
        public string ExistingVoucherNo { get; set; }
        public byte[] RowVersion { get; set; }
        public CashVoucherHeader OriginalSnapshot { get; set; }

        public int DocTypeId { get; set; } // 1 = قبض (له)، 2 = صرف (عليه)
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
        public string UserName { get; set; }
        public string FormInstanceId { get; set; }
    }

    public class QuickCurrencyDto
    {
        public int CurId { get; set; }
        public string CurName { get; set; }
        public bool IsDefault { get; set; }
    }

    public class QuickVoucherLoadResult
    {
        public bool CanEdit { get; set; }
        public bool LockAcquired { get; set; }
        public string Message { get; set; }
        public CashVoucherHeader Voucher { get; set; }
        public string CounterAccName { get; set; }
    }

    /// <summary>
    /// استثناء مميّز يدل على تغيّر حالة السند خارج الشاشة (حذف / تعديل / ترحيل / إقفال فترة)
    /// ليُعيد الشاشة تلقائياً لوضع العرض وتحديث الجريد دون تعليق.
    /// </summary>
    public sealed class VoucherConcurrencyException : InvalidOperationException
    {
        public VoucherConcurrencyException(string message) : base(message) { }
    }
}