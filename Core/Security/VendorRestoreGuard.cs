using System;
#if !NO_SYS_CONFIG
using System.Configuration;
#endif

namespace AlRowad_ERP.Core.Security
{
    /// <summary>
    /// حارس أمني مستقل للتحقق من كلمة سر الشركة المصنّعة قبل تنفيذ أي استعادة فعلية
    /// فوق قاعدة البيانات الحية. لا يخزن أي كلمة سر نصية داخل الكود إطلاقاً، بل يقرأ فقط
    /// بصمة PBKDF2-HMAC-SHA256 من App.config (مفتاح VendorRestorePasswordHash) ويعمل بنظام Fail-Closed.
    /// </summary>
    public static class VendorRestoreGuard
    {
        public const string ConfigKey = "VendorRestorePasswordHash";
        public const int MaxFailedAttempts = 3;
        public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(2);

        public static string GetConfiguredHash()
        {
#if !NO_SYS_CONFIG
            return ConfigurationManager.AppSettings[ConfigKey]?.Trim() ?? string.Empty;
#else
            return string.Empty;
#endif
        }

        public static bool IsValidPbkdf2Hash(string storedHash)
        {
            if (string.IsNullOrWhiteSpace(storedHash))
                return false;

            string trimmed = storedHash.Trim();
            if (!trimmed.StartsWith("PBKDF2$", StringComparison.Ordinal))
                return false;

            string[] parts = trimmed.Split('$');
            if (parts.Length != 4)
                return false;

            if (!int.TryParse(parts[1], out int iterations) || iterations < 10000)
                return false;

            try
            {
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] hash = Convert.FromBase64String(parts[3]);
                return salt.Length >= 8 && hash.Length >= 16;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public static bool IsConfigured()
        {
            return IsValidPbkdf2Hash(GetConfiguredHash());
        }

        public static bool ValidateConfirmation(
            string typedDatabaseName,
            string expectedDatabaseName,
            string vendorPassword,
            string configuredHash,
            int failedAttempts,
            DateTime? lockoutUntilUtc,
            DateTime nowUtc,
            out bool passwordFailed,
            out string errorMessage)
        {
            passwordFailed = false;
            errorMessage = string.Empty;

            if (!IsValidPbkdf2Hash(configuredHash))
            {
                errorMessage =
                    "ميزة الاستعادة الفعلية مقفلة أمنياً: لم يتم ضبط بصمة كلمة سر الشركة المصنّعة (VendorRestorePasswordHash) في ملف الإعدادات App.config.";
                return false;
            }

            if (lockoutUntilUtc.HasValue && nowUtc < lockoutUntilUtc.Value)
            {
                int remainingSeconds = (int)Math.Ceiling((lockoutUntilUtc.Value - nowUtc).TotalSeconds);
                errorMessage = $"تم إيقاف المحاولات مؤقتاً بسبب تكرار إدخال كلمة سر خاطئة. يرجى الانتظار {remainingSeconds} ثانية.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(expectedDatabaseName) ||
                !string.Equals(typedDatabaseName?.Trim(), expectedDatabaseName.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = $"يجب كتابة اسم قاعدة البيانات المستهدفة بدقة ({expectedDatabaseName}) لتأكيد الاستبدال.";
                return false;
            }

            if (string.IsNullOrEmpty(vendorPassword))
            {
                errorMessage = "يرجى إدخال كلمة سر الشركة المصنّعة.";
                return false;
            }

            bool matched = PasswordHasher.VerifyPassword(vendorPassword, configuredHash, out _);
            if (!matched)
            {
                passwordFailed = true;
                int totalFailed = failedAttempts + 1;
                int remaining = Math.Max(0, MaxFailedAttempts - totalFailed);
                errorMessage = remaining > 0
                    ? $"كلمة سر الشركة المصنّعة غير صحيحة. المحاولات المتبقية: {remaining}."
                    : $"كلمة سر الشركة المصنّعة غير صحيحة. تم قفل الإجراء مؤقتاً لمدة {(int)LockoutDuration.TotalMinutes} دقيقة.";
                return false;
            }

            return true;
        }
    }
}
