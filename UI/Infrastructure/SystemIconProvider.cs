using System;
using System.Drawing;
using System.IO;

namespace AlRowad_ERP.UI.Infrastructure
{
    /// <summary>
    /// المزوّد المركزي الموحّد لأيقونات نظام الرواد ERP
    /// يضمن تحميل الأيقونة مرة واحدة وتخزينها في الذاكرة لتوحيد العرض عبر جميع الشاشات وشريط المهام
    /// </summary>
    public static class SystemIconProvider
    {
        private static readonly object _syncLock = new object();
        private static Icon _cachedAppIcon;
        private static Icon _cachedReportIcon;

        /// <summary>
        /// إرجاع أيقونة التطبيق الرئيسية (AlRowad_ERP.ico)
        /// </summary>
        public static Icon GetAppIcon()
        {
            if (_cachedAppIcon != null)
                return _cachedAppIcon;

            lock (_syncLock)
            {
                if (_cachedAppIcon != null)
                    return _cachedAppIcon;

                _cachedAppIcon = LoadIconSafely("AlRowad_ERP.ico");
                return _cachedAppIcon;
            }
        }

        /// <summary>
        /// إرجاع أيقونة عارض التقارير (AlRowad_Report.ico) مع الرجوع لأيقونة التطبيق عند عدم وجودها
        /// </summary>
        public static Icon GetReportIcon()
        {
            if (_cachedReportIcon != null)
                return _cachedReportIcon;

            lock (_syncLock)
            {
                if (_cachedReportIcon != null)
                    return _cachedReportIcon;

                _cachedReportIcon = LoadIconSafely("AlRowad_Report.ico") ?? GetAppIcon();
                return _cachedReportIcon;
            }
        }

        private static Icon LoadIconSafely(string fileName)
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string[] candidatePaths =
                {
                    Path.Combine(baseDir, "Assets", "Icons", fileName),
                    Path.Combine(baseDir, fileName),
                    Path.GetFullPath(Path.Combine(baseDir, @"..\..\Assets\Icons\", fileName))
                };

                foreach (string path in candidatePaths)
                {
                    if (File.Exists(path))
                    {
                        using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                        {
                            return new Icon(fs);
                        }
                    }
                }
            }
            catch
            {
                // تجنّب كسر واجهة المستخدم عند تعذّر قراءة ملف الأيقونة
            }

            return null;
        }
    }
}