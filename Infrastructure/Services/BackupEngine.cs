using AlRowad_ERP.Core;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AlRowad_ERP.Infrastructure.Services
{
    public sealed class BackupPathValidationResult
    {
        public bool IsValid { get; set; }
        public string NormalizedPath { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
        public bool WasCreated { get; set; }
    }

    public sealed class BackupExecutionResult
    {
        public bool LocalBackupSucceeded { get; set; }
        public string LocalBackupPath { get; set; } = string.Empty;
        public bool CloudSyncRequested { get; set; }
        public bool CloudSyncSucceeded { get; set; }
        public string CloudBackupPath { get; set; } = string.Empty;
        public string CloudSyncMessage { get; set; } = string.Empty;
    }

    public sealed class BackupFileInfoDto
    {
        public string FileName { get; set; } = string.Empty;
        public string SourceLabel { get; set; } = string.Empty;
        public decimal SizeMB { get; set; }
        public DateTime LastWriteTime { get; set; }
        public string FullPath { get; set; } = string.Empty;
    }

    public sealed class BackupVerificationResult
    {
        public bool IsValid { get; set; }
        public string BackupFilePath { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public DateTime? BackupFinishDate { get; set; }
        public decimal BackupSizeMB { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public sealed class RestoreExecutionResult
    {
        public bool Succeeded { get; set; }
        public string TargetDatabaseName { get; set; } = string.Empty;
        public int TableCount { get; set; }
        public int? UserCount { get; set; }
        public string DataFilePath { get; set; } = string.Empty;
        public string LogFilePath { get; set; } = string.Empty;
        public string SafetyBackupPath { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public static partial class BackupEngine
    {
        /// <summary>
        /// فحص فعلي لمسار النسخ الاحتياطي: يتحقق من صحة الصياغة، جاهزية القرص (مثل G:\ أو قرص خارجي)،
        /// إمكانية الوصول للشبكة، وجود المجلد (مع خيار إنشائه)، وصلاحية الكتابة الفعلية بملف اختباري مؤقت.
        /// </summary>
        public static BackupPathValidationResult ValidateDirectoryPath(string path, bool createIfMissing = false)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return new BackupPathValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "المسار فارغ. يرجى تحديد مجلد صالح."
                };
            }

            string trimmed = path.Trim();

            if (trimmed.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
            {
                return new BackupPathValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"المسار يحتوي على محارف غير صالحة:\n{trimmed}"
                };
            }

            string fullPath;
            string root;
            try
            {
                if (!Path.IsPathRooted(trimmed))
                {
                    return new BackupPathValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = $"يجب أن يكون المسار كاملاً (مثل D:\\AlRowad_Backups):\n{trimmed}"
                    };
                }

                fullPath = Path.GetFullPath(trimmed);
                root = Path.GetPathRoot(fullPath);
            }
            catch (Exception ex)
            {
                return new BackupPathValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"تعذر تحليل المسار ({trimmed}):\n{ex.Message}"
                };
            }

            if (string.IsNullOrWhiteSpace(root))
            {
                return new BackupPathValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"تعذر تحديد القرص أو المجلد الجذري للمسار:\n{fullPath}"
                };
            }

            // فحص المسارات المحلية مقابل مسارات الشبكة (UNC)
            bool isUnc = fullPath.StartsWith(@"\\", StringComparison.Ordinal);
            if (!isUnc)
            {
                try
                {
                    var drive = new DriveInfo(root);
                    if (!drive.IsReady)
                    {
                        return new BackupPathValidationResult
                        {
                            IsValid = false,
                            NormalizedPath = fullPath,
                            ErrorMessage = $"القرص ({root}) غير متوفر أو غير متصل حالياً.\nتأكد من توصيل القرص أو تشغيل خدمة Google Drive / OneDrive ثم أعد المحاولة."
                        };
                    }
                }
                catch (Exception)
                {
                    return new BackupPathValidationResult
                    {
                        IsValid = false,
                        NormalizedPath = fullPath,
                        ErrorMessage = $"القرص ({root}) غير موجود على هذا الجهاز.\nالمسار المطلوب: {fullPath}"
                    };
                }
            }
            else if (!Directory.Exists(root))
            {
                return new BackupPathValidationResult
                {
                    IsValid = false,
                    NormalizedPath = fullPath,
                    ErrorMessage = $"المسار الشبكي ({root}) غير متاح حالياً.\nتأكد من الاتصال بالشبكة وصحة المشاركة."
                };
            }

            bool wasCreated = false;
            if (!Directory.Exists(fullPath))
            {
                if (!createIfMissing)
                {
                    return new BackupPathValidationResult
                    {
                        IsValid = false,
                        NormalizedPath = fullPath,
                        ErrorMessage = $"المجلد غير موجود:\n{fullPath}"
                    };
                }

                try
                {
                    Directory.CreateDirectory(fullPath);
                    wasCreated = true;
                }
                catch (Exception ex)
                {
                    return new BackupPathValidationResult
                    {
                        IsValid = false,
                        NormalizedPath = fullPath,
                        ErrorMessage = $"تعذر إنشاء المجلد ({fullPath}):\n{ex.Message}"
                    };
                }
            }

            // فحص فعلي لصلاحية الكتابة عبر ملف اختبار مؤقت يُحذف فوراً
            string probeFile = Path.Combine(fullPath, $".alrowad_write_probe_{Guid.NewGuid():N}.tmp");
            try
            {
                using (var fs = new FileStream(probeFile, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    fs.WriteByte(0);
                }
                File.Delete(probeFile);
            }
            catch (Exception ex)
            {
                try
                {
                    if (File.Exists(probeFile))
                        File.Delete(probeFile);
                }
                catch
                {
                    // تجاهل فشل تنظيف ملف الاختبار المؤقت
                }

                return new BackupPathValidationResult
                {
                    IsValid = false,
                    NormalizedPath = fullPath,
                    WasCreated = wasCreated,
                    ErrorMessage = $"المجلد موجود لكن تعذرت الكتابة فيه:\n{fullPath}\nالتفاصيل: {ex.Message}"
                };
            }

            return new BackupPathValidationResult
            {
                IsValid = true,
                NormalizedPath = fullPath,
                WasCreated = wasCreated
            };
        }

        public static async Task<BackupExecutionResult> ExecuteBackupAsync(
            string connectionString,
            string destinationFolder,
            int maxFilesToKeep,
            bool enableCloud = false,
            string cloudFolder = "")
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("سلسلة الاتصال بقاعدة البيانات غير صالحة.", nameof(connectionString));

            if (maxFilesToKeep < 1)
                maxFilesToKeep = 1;

            // فحص المسار المحلي فعلياً قبل بدء النسخ الاحتياطي
            var localValidation = ValidateDirectoryPath(destinationFolder, createIfMissing: true);
            if (!localValidation.IsValid)
            {
                throw new DirectoryNotFoundException("المسار المحلي للنسخ الاحتياطي غير صالح أو غير متاح:\n" + localValidation.ErrorMessage);
            }

            string normalizedLocalFolder = localValidation.NormalizedPath;

            var builder = new SqlConnectionStringBuilder(connectionString);
            string databaseName = builder.InitialCatalog;
            if (string.IsNullOrWhiteSpace(databaseName))
                throw new InvalidOperationException("تعذر تحديد اسم قاعدة البيانات من سلسلة الاتصال.");

            string safeDbFilePrefix = string.Concat(
                databaseName.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
            string fileName = $"{safeDbFilePrefix}_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            string localFullPath = Path.Combine(normalizedLocalFolder, fileName);
            string quotedDatabaseName = "[" + databaseName.Replace("]", "]]") + "]";

            using (var conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync().ConfigureAwait(false);

                // فحص نسخة SQL Server لتفعيل الضغط فقط في النسخ الداعمة له (2=Standard, 3=Enterprise/Developer)
                // وتفادي فشل النسخ على SQL Server Express (4).
                bool supportsCompression = await SupportsBackupCompressionAsync(conn).ConfigureAwait(false);
                string compressionClause = supportsCompression ? ", COMPRESSION" : string.Empty;

                // 1. إجراء النسخ الاحتياطي مع CHECKSUM لضمان سلامة الملف
                string backupSql = $"BACKUP DATABASE {quotedDatabaseName} TO DISK = @Path WITH FORMAT, INIT, CHECKSUM{compressionClause};";
                using (var cmd = new SqlCommand(backupSql, conn))
                {
                    cmd.Parameters.Add("@Path", SqlDbType.NVarChar, 4000).Value = localFullPath;
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                }

                // 2. التحقق الفعلي من سلامة النسخة الاحتياطية قبل اعتبارها ناجحة
                using (var verifyCmd = new SqlCommand("RESTORE VERIFYONLY FROM DISK = @Path WITH CHECKSUM;", conn))
                {
                    verifyCmd.Parameters.Add("@Path", SqlDbType.NVarChar, 4000).Value = localFullPath;
                    verifyCmd.CommandTimeout = 300;
                    await verifyCmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                }
            }

            // 3. تنظيف النسخ القديمة في المسار المحلي
            CleanOldBackups(normalizedLocalFolder, $"{safeDbFilePrefix}_Backup_*.bak", maxFilesToKeep);

            var result = new BackupExecutionResult
            {
                LocalBackupSucceeded = true,
                LocalBackupPath = localFullPath,
                CloudSyncRequested = enableCloud
            };

            // 4. المزامنة مع المجلد السحابي / الشبكي (إن تم تفعيله) مع نتيجة صادقة
            if (enableCloud)
            {
                var cloudValidation = ValidateDirectoryPath(cloudFolder, createIfMissing: true);
                if (!cloudValidation.IsValid)
                {
                    result.CloudSyncSucceeded = false;
                    result.CloudSyncMessage = cloudValidation.ErrorMessage;
                    DatabaseHelper.LogSystemError(
                        $"تعذرت المزامنة السحابية - المسار غير متاح: {cloudFolder} | {cloudValidation.ErrorMessage}",
                        string.Empty,
                        "CloudBackup_PathInvalid");
                }
                else
                {
                    try
                    {
                        string cloudFullPath = Path.Combine(cloudValidation.NormalizedPath, fileName);
                        await Task.Run(() => File.Copy(localFullPath, cloudFullPath, true)).ConfigureAwait(false);
                        CleanOldBackups(cloudValidation.NormalizedPath, $"{safeDbFilePrefix}_Backup_*.bak", maxFilesToKeep);

                        result.CloudSyncSucceeded = true;
                        result.CloudBackupPath = cloudFullPath;
                        result.CloudSyncMessage = $"تمت المزامنة بنجاح إلى: {cloudFullPath}";
                    }
                    catch (Exception ex)
                    {
                        result.CloudSyncSucceeded = false;
                        result.CloudSyncMessage = $"تعذر نسخ الملف إلى المسار السحابي ({cloudValidation.NormalizedPath}):\n{ex.Message}";
                        DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "CloudBackup_Sync");
                    }
                }
            }

            return result;
        }

        private static async Task<bool> SupportsBackupCompressionAsync(SqlConnection conn)
        {
            using (var cmd = new SqlCommand("SELECT CAST(SERVERPROPERTY('EngineEdition') AS INT);", conn))
            {
                object value = await cmd.ExecuteScalarAsync().ConfigureAwait(false);
                if (value == null || value == DBNull.Value)
                    return false;

                int engineEdition = Convert.ToInt32(value);
                // 2 = Standard, 3 = Enterprise / Developer / Evaluation
                return engineEdition == 2 || engineEdition == 3;
            }
        }

        private static void CleanOldBackups(string folder, string searchPattern, int maxFilesToKeep)
        {
            try
            {
                var dir = new DirectoryInfo(folder);
                var files = dir.GetFiles(searchPattern).OrderByDescending(f => f.CreationTime).ToList();

                if (files.Count > maxFilesToKeep)
                {
                    foreach (var file in files.Skip(maxFilesToKeep))
                    {
                        file.Delete();
                    }
                }
            }
            catch (Exception ex)
            {
                // تسجيل أخطاء الصلاحيات أو القفل دون إفشال النسخة الاحتياطية الجديدة
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "Backup_Cleanup");
            }
        }
    }
}
