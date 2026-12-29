namespace AlRowad_ERP.Models
{
    /// <summary>
    /// عناصر القوائم المنسدلة الموحّدة (Lookup DTOs) بدلاً من تمرير DataTable إلى واجهات العرض.
    /// تحافظ أسماء الخصائص على نفس DisplayMember / ValueMember المستخدمة في الشاشات الحالية لضمان التوافق الكامل.
    /// </summary>
    public class ShipmentStatusLookupDto
    {
        public string Status_Code { get; set; } = string.Empty;
        public string Status_Name_Ar { get; set; } = string.Empty;
    }

    public class CurrencyLookupDto
    {
        public int Currency_ID { get; set; }
        public string Currency_Name { get; set; } = string.Empty;
    }

    public class UnitLookupDto
    {
        public int Unit_ID { get; set; }
        public string Unit_Name { get; set; } = string.Empty;
    }

    public class CodeNameLookupDto
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }

    public class IntNameLookupDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class AccountLookupDto
    {
        public string Acc_ID { get; set; } = string.Empty;
        public string Acc_Full_Name { get; set; } = string.Empty;
    }

    public class CurrencyOptionDto
    {
        public int Cur_ID { get; set; }
        public string Cur_Name { get; set; } = string.Empty;
        public bool Is_Default { get; set; }
        public bool Is_Local_Currency { get; set; }
        public decimal Exchange_Rate { get; set; } = 1.0000m;
    }

    public enum LookupMatchStatus
    {
        NotFound = 0,
        ExactMatch = 1,
        Ambiguous = 2
    }

    public sealed class DirectLookupMatchDto
    {
        public LookupMatchStatus Status { get; set; } = LookupMatchStatus.NotFound;
        public string Code { get; set; } = string.Empty;
        public int NumericId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string WarningMessage { get; set; } = string.Empty;
    }
}
