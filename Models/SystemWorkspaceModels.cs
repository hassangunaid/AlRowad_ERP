using System;

namespace AlRowad_ERP.Models
{
    public sealed class SystemInfoDto
    {
        public string SystemNameAr { get; set; } = "نظام الرواد المتكامل لإدارة الوكالات والمحاسبة";
        public string SystemNameEn { get; set; } = "AlRowad ERP System";
        public string VersionNumber { get; set; } = "2026.12.1";
        public DateTime ReleaseDate { get; set; } = new DateTime(2026, 12, 31);
        public string VendorName { get; set; } = "تقنية الشرق للأنظمة المحاسبية";
        public string SupportPhone { get; set; } = string.Empty;
        public string SupportEmail { get; set; } = string.Empty;
        public string LicenseInfo { get; set; } = string.Empty;
        public string ReleaseNotes { get; set; } = string.Empty;
    }

    public sealed class FavoriteScreenDto
    {
        public string PermissionCode { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public bool IsFavorite { get; set; }
    }

    public sealed class SystemAlertDto
    {
        public string Severity { get; set; } = "تنبيه";
        public string Category { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public string TargetScreenCode { get; set; } = string.Empty;
        public string TargetScreenName { get; set; } = string.Empty;
    }
}
