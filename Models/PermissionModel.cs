namespace AlRowad_ERP.Models
{
    /// <summary>
    /// نموذج صف صلاحيات شاشة واحدة لمستخدم محدد داخل شاشة إدارة الصلاحيات.
    /// </summary>
    public sealed class UserPermissionDto
    {
        public string PermissionCode { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public bool CanView { get; set; }
        public bool CanAdd { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanPrint { get; set; }
        public bool IsOperationPermission { get; set; }
    }
}
