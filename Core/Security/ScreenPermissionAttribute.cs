using System;

namespace AlRowad_ERP.Core.Security
{
    /// <summary>
    /// سمة تعريفية اختيارية تُوضع على أي شاشة جديدة لالتقاطها تلقائياً في نظام الصلاحيات
    /// باسم الوحدة والاسم العربي الظاهر دون أي إدراج يدوي في قاعدة البيانات.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public sealed class ScreenPermissionAttribute : Attribute
    {
        public string ModuleName { get; }
        public string DisplayName { get; }
        public int SortOrder { get; set; } = 1000;
        public string CustomCode { get; set; } = string.Empty;

        public ScreenPermissionAttribute(string moduleName, string displayName)
        {
            ModuleName = moduleName ?? "شاشات النظام";
            DisplayName = displayName ?? string.Empty;
        }
    }
}
