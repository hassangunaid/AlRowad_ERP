using AlRowad_ERP.Core;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AlRowad_ERP.Infrastructure.Services
{
    public static class BackupEngine
    {
        public static async Task<bool> ExecuteBackupAsync(
            string connectionString,
            string destinationFolder,
            int maxFilesToKeep,
            bool enableCloud = false,
            string cloudFolder = "")
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("سلسلة الاتصال بقاعدة البيانات غير صالحة.", nameof(connectionString));

            if (string.IsNullOrWhiteSpace(destinationFolder))
                throw new ArgumentException("مسار حفظ النسخ الاحتياطية غير محدد.", nameof(destinationFolder));

            if (maxFilesToKeep < 1)
                maxFilesToKeep = 1;

            if (!Directory.Exists(destinationFolder))
            {
                Directory.CreateDirectory(destinationFolder);
            }

            var builder = new SqlConnectionStringBuilder(connectionString);
            string databaseName = builder.InitialCatalog;
            if (string.IsNullOrWhiteSpace(databaseName))
                throw new InvalidOperationException("تعذر تحديد اسم قاعدة البيانات من سلسلة الاتصال.");

            string safeDbFilePrefix = string.Concat(
                databaseName.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
            string fileName = $"{safeDbFilePrefix}_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            string localFullPath = Path.Combine(destinationFolder, fileName);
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
            CleanOldBackups(destinationFolder, $"{safeDbFilePrefix}_Backup_*.bak", maxFilesToKeep);

            // 4. المزامنة مع المجلد السحابي / الشبكي (إن تم تفعيله)
            if (enableCloud && !string.IsNullOrWhiteSpace(cloudFolder) && Directory.Exists(cloudFolder))
            {
                try
                {
                    string cloudFullPath = Path.Combine(cloudFolder, fileName);
                    await Task.Run(() => File.Copy(localFullPath, cloudFullPath, true)).ConfigureAwait(false);
                    CleanOldBackups(cloudFolder, $"{safeDbFilePrefix}_Backup_*.bak", maxFilesToKeep);
                }
                catch (Exception ex)
                {
                    // تسجيل الخطأ دون كسر النسخة المحلية الناجحة
                    DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "CloudBackup_Sync");
                }
            }

            return true;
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