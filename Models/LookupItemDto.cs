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
}
