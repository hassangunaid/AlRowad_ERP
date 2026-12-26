using System;
using System.ComponentModel;

namespace AlRowad_ERP.Models
{
    /// <summary>
    /// نموذج عرض بيانات المستخدم للواجهة دون كشف حقل Password_Hash أو كلمة المرور إطلاقاً.
    /// </summary>
    public sealed class UserListItemDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsSuperAdmin { get; set; }
        public bool IsPasswordHashed { get; set; }
        public string PasswordStatusText => IsPasswordHashed ? "مشفر (PBKDF2)" : "غير مشفر (قديم)";
        public string StatusText => IsActive ? "نشط" : "معطّل";
        public string RoleText => IsSuperAdmin ? "مدير نظام" : "مستخدم";
        public string CreatedByName { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public string UpdatedByName { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
        [Browsable(false)]
        public byte[] RowVersion { get; set; }
    }

    /// <summary>
    /// نموذج حفظ بيانات المستخدم (إنشاء/تعديل) من الواجهة إلى المستودع.
    /// </summary>
    public sealed class UserSaveModel
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public bool IsSuperAdmin { get; set; }
        public int ActorUserId { get; set; }
        public byte[] RowVersion { get; set; }
    }
}
