using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace AlRowad_ERP.Core.Security
{
    public sealed class DiscoveredScreenDto
    {
        public string PermissionCode { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public int SortOrder { get; set; } = 1000;
        public bool IsOperationPermission { get; set; }
    }

    /// <summary>
    /// محرك الاكتشاف التلقائي للشاشات (Auto-Discovery) عبر Reflection:
    /// يلتقط كل شاشة جديدة في المشروع تلقائياً لتسجيلها في جدول dbo.Permissions
    /// دون الحاجة لتعديل أي سكربت SQL يدوياً عند إضافة شاشة جديدة.
    /// </summary>
    public static class ScreenPermissionDiscovery
    {
        private static readonly HashSet<string> OperationPermissionCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            Core.Constants.SystemConstants.Permissions.AuctionEditAfterPartialBilling
        };

        public static bool IsOperationPermissionCode(string permissionCode) =>
            !string.IsNullOrWhiteSpace(permissionCode) && OperationPermissionCodes.Contains(permissionCode.Trim());

        // الشاشات الداخلية/الأب/الحوارات المستثناة تلقائياً من جدول الصلاحيات
        private static readonly HashSet<string> ExcludedFormNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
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
            "Frm_ShipmentHelperEngine"
        };

        public static List<DiscoveredScreenDto> DiscoverScreens(Assembly targetAssembly = null)
        {
            Assembly assembly = targetAssembly ?? Assembly.GetExecutingAssembly();
            var discovered = new List<DiscoveredScreenDto>();

            Type[] types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types.Where(t => t != null).ToArray();
            }

            foreach (Type type in types)
            {
                if (!type.IsClass || type.IsAbstract || !typeof(Form).IsAssignableFrom(type))
                    continue;

                if (ExcludedFormNames.Contains(type.Name))
                    continue;

                // استثناء النوافذ الفرعية المدمجة (Nested Classes)
                if (type.IsNested)
                    continue;

                var attr = type.GetCustomAttribute<ScreenPermissionAttribute>(false);
                if (attr != null)
                {
                    string code = string.IsNullOrWhiteSpace(attr.CustomCode) ? type.Name : attr.CustomCode.Trim();
                    discovered.Add(new DiscoveredScreenDto
                    {
                        PermissionCode = code,
                        ModuleName = string.IsNullOrWhiteSpace(attr.ModuleName) ? InferModuleName(type) : attr.ModuleName.Trim(),
                        DisplayName = string.IsNullOrWhiteSpace(attr.DisplayName) ? type.Name : attr.DisplayName.Trim(),
                        SortOrder = attr.SortOrder,
                        IsOperationPermission = IsOperationPermissionCode(code)
                    });
                }
                else
                {
                    discovered.Add(new DiscoveredScreenDto
                    {
                        PermissionCode = type.Name,
                        ModuleName = InferModuleName(type),
                        DisplayName = type.Name,
                        SortOrder = 1000,
                        IsOperationPermission = false
                    });
                }
            }

            discovered.Add(new DiscoveredScreenDto
            {
                PermissionCode = Core.Constants.SystemConstants.Permissions.AuctionEditAfterPartialBilling,
                ModuleName = "إدارة الوكيل الوسيط",
                DisplayName = "السماح بتعديل فاتورة الحراج بعد الإنزال منها (الأسطر غير المنزّلة فقط)",
                SortOrder = 31,
                IsOperationPermission = true
            });

            return discovered
                .GroupBy(s => s.PermissionCode, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .OrderBy(s => s.SortOrder)
                .ThenBy(s => s.ModuleName)
                .ThenBy(s => s.DisplayName)
                .ToList();
        }

        private static string InferModuleName(Type type)
        {
            string ns = type.Namespace ?? string.Empty;
            if (ns.Contains(".Settings") || ns.Contains(".SystemSettings"))
                return "إدارة النظام";
            if (ns.Contains(".Reports"))
                return "التقارير";
            if (ns.Contains(".Accounts"))
                return "إدارة الحسابات";
            if (ns.Contains(".AgentModules"))
                return "نظام إدارة الوكلاء";
            return "شاشات النظام";
        }
    }
}
