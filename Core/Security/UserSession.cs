using System;
using System.Collections.Generic;
using AlRowad_ERP.Core.Entities;

namespace AlRowad_ERP.Core
{
    public enum PermissionAction
    {
        View,
        Add,
        Edit,
        Delete,
        Print
    }

    public sealed class UserPermissionGrant
    {
        public string PermissionCode { get; set; } = string.Empty;
        public bool CanView { get; set; }
        public bool CanAdd { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanPrint { get; set; }
    }

    public static class UserSession
    {
        private static readonly object _sync = new object();
        private static Dictionary<string, UserPermissionGrant> _permissions =
            new Dictionary<string, UserPermissionGrant>(StringComparer.OrdinalIgnoreCase);

        public static int UserId { get; private set; }
        public static string Username { get; private set; } = string.Empty;
        public static string FullName { get; private set; } = string.Empty;
        public static bool IsSuperAdmin { get; private set; }
        public static DateTime? LoginTime { get; private set; }

        public static void SetSession(UserEntity user)
        {
            if (user == null || user.UserID <= 0 || !user.IsActive)
                throw new ArgumentException("لا يمكن إنشاء جلسة لمستخدم غير صالح أو غير نشط.", nameof(user));

            lock (_sync)
            {
                bool isDifferentUser = UserId != user.UserID;
                UserId = user.UserID;
                Username = user.Username ?? string.Empty;
                FullName = user.FullName ?? string.Empty;
                IsSuperAdmin = user.IsSuperAdmin;
                LoginTime = DateTime.Now;

                if (isDifferentUser)
                {
                    _permissions = new Dictionary<string, UserPermissionGrant>(StringComparer.OrdinalIgnoreCase);
                }
            }
        }

        public static void SetPermissions(IEnumerable<UserPermissionGrant> grants)
        {
            var next = new Dictionary<string, UserPermissionGrant>(StringComparer.OrdinalIgnoreCase);
            if (grants != null)
            {
                foreach (var grant in grants)
                {
                    if (grant == null || string.IsNullOrWhiteSpace(grant.PermissionCode))
                        continue;

                    next[grant.PermissionCode.Trim()] = new UserPermissionGrant
                    {
                        PermissionCode = grant.PermissionCode.Trim(),
                        CanView = grant.CanView,
                        CanAdd = grant.CanAdd,
                        CanEdit = grant.CanEdit,
                        CanDelete = grant.CanDelete,
                        CanPrint = grant.CanPrint
                    };
                }
            }

            lock (_sync)
            {
                _permissions = next;
            }
        }

        public static bool HasPermission(string permissionCode)
        {
            return HasPermission(permissionCode, PermissionAction.View);
        }

        public static bool HasPermission(string permissionCode, PermissionAction action)
        {
            lock (_sync)
            {
                if (UserId <= 0)
                    return false;

                if (IsSuperAdmin)
                    return true;

                if (string.IsNullOrWhiteSpace(permissionCode))
                    return false;

                if (!_permissions.TryGetValue(permissionCode.Trim(), out UserPermissionGrant grant))
                    return false;

                switch (action)
                {
                    case PermissionAction.View:
                        return grant.CanView;
                    case PermissionAction.Add:
                        return grant.CanAdd;
                    case PermissionAction.Edit:
                        return grant.CanEdit;
                    case PermissionAction.Delete:
                        return grant.CanDelete;
                    case PermissionAction.Print:
                        return grant.CanPrint;
                    default:
                        return false;
                }
            }
        }

        // تفريغ الجلسة والصلاحيات عند تسجيل الخروج
        public static void ClearSession()
        {
            lock (_sync)
            {
                UserId = 0;
                Username = string.Empty;
                FullName = string.Empty;
                IsSuperAdmin = false;
                LoginTime = null;
                _permissions = new Dictionary<string, UserPermissionGrant>(StringComparer.OrdinalIgnoreCase);
            }
        }
    }
}