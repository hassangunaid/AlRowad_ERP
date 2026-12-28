using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AlRowad_ERP.Services
{
    /// <summary>
    /// خدمة نقية لاكتشاف الشاشات التشغيلية المسموح بها للمستخدم الحالي وتصفيتها للانتقال السريع.
    /// تمنع فتح أي شاشة غير موسومة بـ [ScreenPermission] أو لا يملك المستخدم صلاحية View عليها.
    /// </summary>
    public static class QuickScreenNavigationService
    {
        public const string AllModulesOption = "جميع الإدارات";

        private static readonly HashSet<string> BlockedFormNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "BaseForm",
            "BaseEntryForm",
            "BaseMasterDetailForm",
            "MainForm",
            "LongUesr",
            "DevelopmentLauncherForm",
            "Frm_QuickScreenNavigator",
            "Frm_ReportViewer",
            "UniversalSearchForm",
            "Frm_ChangePassword",
            "Frm_AccountStatementOptionsDialog",
            "Frm_FarmerInvoiceSourceDialog",
            "Frm_ShipmentHelperEngine",
            "Frm_VendorMaintenanceLogin",
            "Frm_VendorMaintenanceConsole",
            "Frm_VendorRestoreConfirm"
        };

        /// <summary>
        /// اكتشاف الشاشات التشغيلية الموسومة بـ [ScreenPermission] فقط والمصرح بها للمستخدم الحالي.
        /// لا يُرجع أي شاشة إذا لم يكن هناك مستخدم مسجّل دخول.
        /// </summary>
        public static List<QuickScreenItemDto> DiscoverAllowedOperationalScreens(Assembly targetAssembly = null)
        {
            if (UserSession.UserId <= 0)
                return new List<QuickScreenItemDto>();

            Assembly assembly = targetAssembly ?? Assembly.GetExecutingAssembly();
            Type[] types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types.Where(t => t != null).ToArray();
            }

            var candidates = new List<QuickScreenItemDto>();
            foreach (Type type in types)
            {
                if (!type.IsClass || type.IsAbstract || type.IsNested)
                    continue;

                if (BlockedFormNames.Contains(type.Name))
                    continue;

                var attr = type.GetCustomAttribute<ScreenPermissionAttribute>(false);
                if (attr == null)
                    continue;

                // يجب أن يملك المُنشئ الافتراضي بدون معاملات لتفادي أعطال النوافذ الحوارية
                if (type.GetConstructor(Type.EmptyTypes) == null)
                    continue;

                string code = string.IsNullOrWhiteSpace(attr.CustomCode) ? type.Name : attr.CustomCode.Trim();
                candidates.Add(new QuickScreenItemDto
                {
                    PermissionCode = code,
                    ModuleName = string.IsNullOrWhiteSpace(attr.ModuleName) ? "شاشات النظام" : attr.ModuleName.Trim(),
                    DisplayName = string.IsNullOrWhiteSpace(attr.DisplayName) ? type.Name : attr.DisplayName.Trim(),
                    SortOrder = attr.SortOrder,
                    FormType = type
                });
            }

            return FilterByPermission(
                candidates,
                code => UserSession.HasPermission(code, PermissionAction.View));
        }

        /// <summary>
        /// تصفية قائمة الشاشات حسب دالة فحص الصلاحية وإزالة التكرار والترتيب الموحّد.
        /// </summary>
        public static List<QuickScreenItemDto> FilterByPermission(
            IEnumerable<QuickScreenItemDto> candidates,
            Func<string, bool> canView)
        {
            if (candidates == null || canView == null)
                return new List<QuickScreenItemDto>();

            return candidates
                .Where(item => item != null
                    && !string.IsNullOrWhiteSpace(item.PermissionCode)
                    && !BlockedFormNames.Contains(item.PermissionCode)
                    && canView(item.PermissionCode))
                .GroupBy(item => item.PermissionCode, StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First())
                .OrderBy(item => item.SortOrder)
                .ThenBy(item => item.ModuleName)
                .ThenBy(item => item.DisplayName)
                .ToList();
        }

        /// <summary>
        /// استخراج قائمة الإدارات المتاحة للمستخدم الحالي مع خيار "جميع الإدارات".
        /// </summary>
        public static List<string> GetModuleOptions(IEnumerable<QuickScreenItemDto> allowedScreens)
        {
            var options = new List<string> { AllModulesOption };
            if (allowedScreens == null)
                return options;

            options.AddRange(
                allowedScreens
                    .Select(s => s.ModuleName)
                    .Where(m => !string.IsNullOrWhiteSpace(m))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(m => m));

            return options;
        }

        /// <summary>
        /// تصفية فورية حسب الإدارة المختارة ونص البحث العربي/الإنجليزي.
        /// </summary>
        public static List<QuickScreenItemDto> FilterScreens(
            IEnumerable<QuickScreenItemDto> allowedScreens,
            string selectedModule,
            string searchText)
        {
            if (allowedScreens == null)
                return new List<QuickScreenItemDto>();

            IEnumerable<QuickScreenItemDto> query = allowedScreens;

            if (!string.IsNullOrWhiteSpace(selectedModule) &&
                !string.Equals(selectedModule, AllModulesOption, StringComparison.Ordinal))
            {
                query = query.Where(s => string.Equals(s.ModuleName, selectedModule, StringComparison.OrdinalIgnoreCase));
            }

            string needle = searchText?.Trim() ?? string.Empty;
            if (!string.IsNullOrEmpty(needle))
            {
                query = query.Where(s =>
                    (s.DisplayName ?? string.Empty).IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (s.ModuleName ?? string.Empty).IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (s.PermissionCode ?? string.Empty).IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            return query.ToList();
        }
    }
}
