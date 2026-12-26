using System;
using System.Security.Cryptography;
using System.Text;

namespace AlRowad_ERP.Core.Security
{
    /// <summary>
    /// محرك تجزئة والتحقق من كلمات المرور باستخدام PBKDF2-HMAC-SHA256 مع Salt عشوائي فريد
    /// ومقارنة بزمن ثابت (Constant-Time) لمنع هجمات التوقيت.
    /// متوافق مع .NET Framework 4.8.1 دون أي اعتماديات خارجية.
    /// </summary>
    public static class PasswordHasher
    {
        private const string FormatPrefix = "PBKDF2";
        private const char Separator = '$';
        private const int SaltByteLength = 16;
        private const int HashByteLength = 32;
        public const int DefaultIterations = 100000;

        /// <summary>
        /// يولّد بصمة مشفرة بصيغة: PBKDF2$&lt;iterations&gt;$&lt;saltBase64&gt;$&lt;hashBase64&gt; (الطول ~83 حرفاً).
        /// </summary>
        public static string HashPassword(string password, int iterations = DefaultIterations)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("كلمة المرور لا يمكن أن تكون فارغة.", nameof(password));

            if (iterations < 10000)
                throw new ArgumentOutOfRangeException(nameof(iterations), "عدد التكرارات منخفض جداً.");

            byte[] salt = new byte[SaltByteLength];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            byte[] hash = DeriveKey(password, salt, iterations, HashByteLength);

            return string.Concat(
                FormatPrefix,
                Separator,
                iterations.ToString(),
                Separator,
                Convert.ToBase64String(salt),
                Separator,
                Convert.ToBase64String(hash));
        }

        /// <summary>
        /// يتحقق من مطابقة كلمة المرور مع القيمة المخزنة في قاعدة البيانات.
        /// يدعم الترقية التدريجية من كلمات المرور النصية القديمة عبر تعيين needsRehash = true.
        /// </summary>
        public static bool VerifyPassword(string password, string storedHash, out bool needsRehash)
        {
            needsRehash = false;

            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
                return false;

            string trimmedStored = storedHash.TrimEnd();

            if (trimmedStored.StartsWith(FormatPrefix + Separator, StringComparison.Ordinal))
            {
                string[] parts = trimmedStored.Split(Separator);
                if (parts.Length != 4)
                    return false;

                if (!int.TryParse(parts[1], out int iterations) || iterations < 10000)
                    return false;

                byte[] salt;
                byte[] expectedHash;
                try
                {
                    salt = Convert.FromBase64String(parts[2]);
                    expectedHash = Convert.FromBase64String(parts[3]);
                }
                catch (FormatException)
                {
                    return false;
                }

                if (salt.Length < 8 || expectedHash.Length < 16)
                    return false;

                byte[] actualHash = DeriveKey(password, salt, iterations, expectedHash.Length);
                bool matches = FixedTimeEquals(actualHash, expectedHash);
                if (matches && iterations < DefaultIterations)
                {
                    needsRehash = true;
                }
                return matches;
            }

            // توافق رجعي مؤقت مع كلمات المرور النصية القديمة: عند نجاح الدخول يتم ترقيتها فوراً إلى PBKDF2
            bool legacyMatches = FixedTimeEquals(
                Encoding.UTF8.GetBytes(password),
                Encoding.UTF8.GetBytes(storedHash));

            if (legacyMatches)
            {
                needsRehash = true;
            }

            return legacyMatches;
        }

        private static byte[] DeriveKey(string password, byte[] salt, int iterations, int byteLength)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(byteLength);
            }
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }
    }
}
