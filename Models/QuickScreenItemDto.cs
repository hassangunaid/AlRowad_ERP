using System;

namespace AlRowad_ERP.Models
{
    /// <summary>
    /// نموذج عرض آمن وخفيف لعنصر شاشة داخل نافذة الانتقال السريع (Frm_QuickScreenNavigator).
    /// لا يحتوي على أي اعتماد على SQL أو DataTable.
    /// </summary>
    public sealed class QuickScreenItemDto
    {
        public string PermissionCode { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public int SortOrder { get; set; } = 1000;
        public Type FormType { get; set; }
    }
}
