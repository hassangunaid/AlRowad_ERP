using System;
using AlRowad_ERP.Core.Entities;

namespace AlRowad_ERP.Core
{
    public static class UserSession
    {
        public static int UserId { get; private set; }
        public static string Username { get; private set; } = string.Empty;
        public static string FullName { get; private set; } = string.Empty;
        public static bool IsSuperAdmin { get; private set; }
        public static DateTime? LoginTime { get; private set; }

        public static void SetSession(UserEntity user)
        {
            if (user == null || user.UserID <= 0 || !user.IsActive)
                throw new ArgumentException("لا يمكن إنشاء جلسة لمستخدم غير صالح أو غير نشط.", nameof(user));

            UserId = user.UserID;
            Username = user.Username ?? string.Empty;
            FullName = user.FullName ?? string.Empty;
            IsSuperAdmin = user.IsSuperAdmin;
            LoginTime = DateTime.Now;
        }

        // دالة مركزية للتحقق من الصلاحيات لاحقاً
        public static bool HasPermission(string permissionCode)
        {
            // لا تمنح صلاحيات إدارية إلا لجلسة مستخدم موثقة بصلاحية SuperAdmin.
            if (UserId > 0 && IsSuperAdmin)
                return true;

            // هنا سيتم استدعاء منطق الصلاحيات العادية لباقي المستخدمين لاحقاً
            return false;
        }

        // تفريغ الجلسة عند تسجيل الخروج
        public static void ClearSession()
        {
            UserId = 0;
            Username = string.Empty;
            FullName = string.Empty;
            IsSuperAdmin = false;
            LoginTime = null;
        }
    }
}