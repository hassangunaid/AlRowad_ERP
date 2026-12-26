using System;
using System.Collections.Generic;

namespace AlRowad_ERP.Core
{
    /// <summary>
    /// فئات الحقول الرقمية في النظام للتحكم الموحّد في عدد الخانات بعد الفاصلة العشرية.
    /// </summary>
    public enum NumericCategory
    {
        AccountingAmount,   // المبالغ المحاسبية (محلي، أجنبي)
        ExchangeRate,       // أسعار الصرف
        InventoryPrice,     // أسعار الأصناف والتكلفة
        InventoryQuantity,  // الكميات المخزنية
        SalesPrice,         // أسعار البيع
        SalesQuantity,      // كميات المبيعات
        DiscountPercent     // الخصومات والنسب
    }

    /// <summary>
    /// مفاتيح متغيرات الإدارات المخزنة في dbo.System_Settings.
    /// </summary>
    public static class SystemSettingKeys
    {
        public const string AccountingDecimals = "Accounting.Decimals";
        public const string ExchangeRateDecimals = "Accounting.ExchangeRateDecimals";
        public const string SalesPriceDecimals = "Sales.PriceDecimals";
        public const string SalesQuantityDecimals = "Sales.QuantityDecimals";
        public const string SalesDiscountDecimals = "Sales.DiscountDecimals";
        public const string InventoryPriceDecimals = "Inventory.PriceDecimals";
        public const string InventoryQuantityDecimals = "Inventory.QuantityDecimals";
    }

    /// <summary>
    /// ذاكرة الإعدادات المركزية لعدد الخانات العشرية وتنسيق الأرقام وتقريبها في جميع الإدارات.
    /// فئة صافية (بدون اعتماد على SQL) ليسهل اختبارها مباشرة وإعادة استخدامها في الواجهات والتقارير.
    /// </summary>
    public static class SystemSettingsHelper
    {
        public const int MinDecimals = 0;
        public const int MaxDecimals = 6;

        // القيم الافتراضية قبل التحميل من قاعدة البيانات
        public static int AccountingDecimals { get; set; } = 2;
        public static int ExchangeRateDecimals { get; set; } = 4;
        public static int PriceDecimals { get; set; } = 2;
        public static int QuantityDecimals { get; set; } = 2;
        public static int SalesPriceDecimals { get; set; } = 2;
        public static int SalesQuantityDecimals { get; set; } = 2;
        public static int DiscountDecimals { get; set; } = 2;

        public static int ClampDecimals(int value)
        {
            if (value < MinDecimals) return MinDecimals;
            if (value > MaxDecimals) return MaxDecimals;
            return value;
        }

        public static int GetDecimals(NumericCategory category)
        {
            switch (category)
            {
                case NumericCategory.AccountingAmount:
                    return ClampDecimals(AccountingDecimals);
                case NumericCategory.ExchangeRate:
                    return ClampDecimals(ExchangeRateDecimals);
                case NumericCategory.InventoryPrice:
                    return ClampDecimals(PriceDecimals);
                case NumericCategory.InventoryQuantity:
                    return ClampDecimals(QuantityDecimals);
                case NumericCategory.SalesPrice:
                    return ClampDecimals(SalesPriceDecimals);
                case NumericCategory.SalesQuantity:
                    return ClampDecimals(SalesQuantityDecimals);
                case NumericCategory.DiscountPercent:
                    return ClampDecimals(DiscountDecimals);
                default:
                    return ClampDecimals(AccountingDecimals);
            }
        }

        /// <summary>
        /// صيغة عرض رقمية قياسية (مثل "#,##0" أو "#,##0.00" أو "#,##0.0000") مناسبة للتقارير وRDLC.
        /// </summary>
        public static string GetFormatString(NumericCategory category)
        {
            return GetFormatString(GetDecimals(category));
        }

        public static string GetFormatString(int decimals)
        {
            int d = ClampDecimals(decimals);
            return d == 0 ? "#,##0" : "#,##0." + new string('0', d);
        }

        /// <summary>
        /// صيغة عرض لأعمدة DataGridView (مثل "N0" أو "N2" أو "N4").
        /// </summary>
        public static string GetGridFormat(NumericCategory category)
        {
            return "N" + GetDecimals(category);
        }

        public static decimal Round(decimal value, NumericCategory category)
        {
            return Math.Round(value, GetDecimals(category), MidpointRounding.AwayFromZero);
        }

        public static string Format(decimal value, NumericCategory category)
        {
            return Round(value, category).ToString(GetFormatString(category));
        }

        /// <summary>
        /// تطبيق قيم الإعدادات المحمّلة من قاعدة البيانات مع حصر الخانات العشرية في النطاق الآمن (0..6).
        /// </summary>
        public static void ApplySettings(IDictionary<string, string> values)
        {
            if (values == null) return;

            AccountingDecimals = ParseDecimals(values, SystemSettingKeys.AccountingDecimals, AccountingDecimals);
            ExchangeRateDecimals = ParseDecimals(values, SystemSettingKeys.ExchangeRateDecimals, ExchangeRateDecimals);
            SalesPriceDecimals = ParseDecimals(values, SystemSettingKeys.SalesPriceDecimals, SalesPriceDecimals);
            SalesQuantityDecimals = ParseDecimals(values, SystemSettingKeys.SalesQuantityDecimals, SalesQuantityDecimals);
            DiscountDecimals = ParseDecimals(values, SystemSettingKeys.SalesDiscountDecimals, DiscountDecimals);
            PriceDecimals = ParseDecimals(values, SystemSettingKeys.InventoryPriceDecimals, PriceDecimals);
            QuantityDecimals = ParseDecimals(values, SystemSettingKeys.InventoryQuantityDecimals, QuantityDecimals);
        }

        /// <summary>
        /// إرجاع القيم الافتراضية القياسية (مفيد للاختبارات وإعادة الضبط).
        /// </summary>
        public static void ResetDefaults()
        {
            AccountingDecimals = 2;
            ExchangeRateDecimals = 4;
            PriceDecimals = 2;
            QuantityDecimals = 2;
            SalesPriceDecimals = 2;
            SalesQuantityDecimals = 2;
            DiscountDecimals = 2;
        }

        // للإبقاء على التوافق مع أي استدعاءات قديمة
        public static void LoadSettings()
        {
            // يتم التحميل الفعلي من قاعدة البيانات عبر SystemSettingsRepository.LoadIntoHelperAsync() عند الدخول
        }

        private static int ParseDecimals(IDictionary<string, string> values, string key, int fallback)
        {
            if (values.TryGetValue(key, out string raw) && int.TryParse(raw?.Trim(), out int parsed))
            {
                return ClampDecimals(parsed);
            }
            return ClampDecimals(fallback);
        }
    }
}