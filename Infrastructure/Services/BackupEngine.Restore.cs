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
    public static partial class BackupEngine
    {
        #region فحص واختبار الاستعادة الآمن إلى قاعدة تجريبية مستقلة

        private static readonly HashSet<string> ProtectedDatabaseNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "master",
            "model",
            "msdb",
            "tempdb",
            "AlRowad_ERP_Prod",
            "AlRowad_ERP_Dev"
        };

        public static string GetDefaultTestDatabaseName(string activeDatabaseName)
        {
            string baseName = string.IsNullOrWhiteSpace(activeDatabaseName) ? "AlRowad_ERP" : activeDatabaseName.Trim();
            string cleanBase = string.Concat(baseName.Where(c => char.IsLetterOrDigit(c) || c == '_'));
            if (string.IsNullOrWhiteSpace(cleanBase))
                cleanBase = "AlRowad_ERP";

            if (cleanBase.EndsWith("_RestoreTest", StringComparison.OrdinalIgnoreCase))
                return cleanBase;

            return cleanBase + "_RestoreTest";
        }

        public static bool IsSafeTestDatabaseName(string candidateName, string activeDatabaseName)
        {
            if (string.IsNullOrWhiteSpace(candidateName))
                return false;

            string trimmed = candidateName.Trim();
            if (!trimmed.EndsWith("_RestoreTest", StringComparison.OrdinalIgnoreCase))
                return false;

            if (!trimmed.All(c => char.IsLetterOrDigit(c) || c == '_'))
                return false;

            if (ProtectedDatabaseNames.Contains(trimmed))
                return false;

            if (!string.IsNullOrWhiteSpace(activeDatabaseName) &&
                string.Equals(trimmed, activeDatabaseName.Trim(), StringComparison.OrdinalIgnoreCase))
                return false;

            return true;
        }

        public static List<BackupFileInfoDto> ListBackupFiles(string localFolder, string cloudFolder)
        {
            var results = new List<BackupFileInfoDto>();
            var seenPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            AddBackupFilesFromFolder(localFolder, "محلي", results, seenPaths);
            if (!string.IsNullOrWhiteSpace(cloudFolder))
                AddBackupFilesFromFolder(cloudFolder, "سحابي", results, seenPaths);

            return results
                .OrderByDescending(f => f.LastWriteTime)
                .ToList();
        }

        private static void AddBackupFilesFromFolder(
            string folder,
            string sourceLabel,
            List<BackupFileInfoDto> target,
            HashSet<string> seenPaths)
        {
            if (string.IsNullOrWhiteSpace(folder))
                return;

            try
            {
                if (!Directory.Exists(folder))
                    return;

                var dir = new DirectoryInfo(folder);
                foreach (var file in dir.GetFiles("*.bak"))
                {
                    string full = Path.GetFullPath(file.FullName);
                    if (!seenPaths.Add(full))
                        continue;

                    target.Add(new BackupFileInfoDto
                    {
                        FileName = file.Name,
                        SourceLabel = sourceLabel,
                        SizeMB = Math.Round((decimal)file.Length / (1024m * 1024m), 2),
                        LastWriteTime = file.LastWriteTime,
                        FullPath = full
                    });
                }
            }
            catch (Exception ex)
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "Backup_ListFiles");
            }
        }

        private static string BuildMasterConnectionString(string connectionString)
        {
            var builder = new SqlConnectionStringBuilder(connectionString)
            {
                InitialCatalog = "master"
            };
            return builder.ConnectionString;
        }

        public static async Task<BackupVerificationResult> VerifyBackupFileAsync(string connectionString, string backupFilePath)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("سلسلة الاتصال بقاعدة البيانات غير صالحة.", nameof(connectionString));

            if (string.IsNullOrWhiteSpace(backupFilePath) || !File.Exists(backupFilePath))
            {
                return new BackupVerificationResult
                {
                    IsValid = false,
                    BackupFilePath = backupFilePath ?? string.Empty,
                    Message = $"ملف النسخة الاحتياطية غير موجود:\n{backupFilePath}"
                };
            }

            string fullPath = Path.GetFullPath(backupFilePath);
            string masterConnStr = BuildMasterConnectionString(connectionString);

            using (var conn = new SqlConnection(masterConnStr))
            {
                await conn.OpenAsync().ConfigureAwait(false);

                // 1. فحص السلامة الفيزيائية والـ CHECKSUM
                using (var verifyCmd = new SqlCommand("RESTORE VERIFYONLY FROM DISK = @Path WITH CHECKSUM;", conn))
                {
                    verifyCmd.Parameters.Add("@Path", SqlDbType.NVarChar, 4000).Value = fullPath;
                    verifyCmd.CommandTimeout = 300;
                    await verifyCmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                }

                // 2. قراءة معلومات الترويسة لعرض اسم القاعدة والتاريخ
                string dbName = string.Empty;
                DateTime? finishDate = null;
                decimal sizeMb = 0m;

                using (var headerCmd = new SqlCommand("RESTORE HEADERONLY FROM DISK = @Path;", conn))
                {
                    headerCmd.Parameters.Add("@Path", SqlDbType.NVarChar, 4000).Value = fullPath;
                    headerCmd.CommandTimeout = 120;
                    using (var reader = await headerCmd.ExecuteReaderAsync().ConfigureAwait(false))
                    {
                        if (await reader.ReadAsync().ConfigureAwait(false))
                        {
                            int dbIdx = reader.GetOrdinal("DatabaseName");
                            if (!reader.IsDBNull(dbIdx))
                                dbName = reader.GetString(dbIdx);

                            int dtIdx = reader.GetOrdinal("BackupFinishDate");
                            if (!reader.IsDBNull(dtIdx))
                                finishDate = Convert.ToDateTime(reader.GetValue(dtIdx));

                            int szIdx = reader.GetOrdinal("BackupSize");
                            if (!reader.IsDBNull(szIdx))
                                sizeMb = Math.Round(Convert.ToDecimal(reader.GetValue(szIdx)) / (1024m * 1024m), 2);
                        }
                    }
                }

                return new BackupVerificationResult
                {
                    IsValid = true,
                    BackupFilePath = fullPath,
                    DatabaseName = dbName,
                    BackupFinishDate = finishDate,
                    BackupSizeMB = sizeMb,
                    Message =
                        $"✅ ملف النسخة الاحتياطية سليم واجتاز فحص CHECKSUM بنجاح.\n" +
                        $"• قاعدة البيانات الأصلية: {dbName}\n" +
                        $"• تاريخ اكتمال النسخة: {(finishDate.HasValue ? finishDate.Value.ToString("yyyy-MM-dd HH:mm:ss") : "غير متوفر")}\n" +
                        $"• حجم البيانات داخل الملف: {sizeMb:N2} MB\n" +
                        $"• المسار: {fullPath}"
                };
            }
        }

        public static async Task<RestoreExecutionResult> TestRestoreToTempDatabaseAsync(
            string connectionString,
            string backupFilePath,
            string targetTestDbName = null)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("سلسلة الاتصال بقاعدة البيانات غير صالحة.", nameof(connectionString));

            if (string.IsNullOrWhiteSpace(backupFilePath) || !File.Exists(backupFilePath))
            {
                return new RestoreExecutionResult
                {
                    Succeeded = false,
                    Message = $"ملف النسخة الاحتياطية غير موجود:\n{backupFilePath}"
                };
            }

            string activeDb = new SqlConnectionStringBuilder(connectionString).InitialCatalog;
            string safeTestDb = string.IsNullOrWhiteSpace(targetTestDbName)
                ? GetDefaultTestDatabaseName(activeDb)
                : targetTestDbName.Trim();

            if (!IsSafeTestDatabaseName(safeTestDb, activeDb))
            {
                throw new InvalidOperationException(
                    $"تم إيقاف العملية لحماية البيانات: اسم قاعدة الاختبار ({safeTestDb}) غير مسموح به. " +
                    "يجب أن ينتهي بـ _RestoreTest وألا يطابق أي قاعدة نظام أو قاعدة نشطة.");
            }

            string fullPath = Path.GetFullPath(backupFilePath);
            string masterConnStr = BuildMasterConnectionString(connectionString);
            string quotedTestDb = DatabaseHelper.QuoteIdentifier(safeTestDb);

            // فحص أولي قبل إنشاء أو استبدال قاعدة الاختبار
            await VerifyBackupFileAsync(connectionString, fullPath).ConfigureAwait(false);

            using (var conn = new SqlConnection(masterConnStr))
            {
                await conn.OpenAsync().ConfigureAwait(false);

                // 1. استخراج أسماء الملفات المنطقية داخل ملف .bak
                var logicalFiles = new List<(string LogicalName, string FileType)>();
                using (var listCmd = new SqlCommand("RESTORE FILELISTONLY FROM DISK = @Path;", conn))
                {
                    listCmd.Parameters.Add("@Path", SqlDbType.NVarChar, 4000).Value = fullPath;
                    listCmd.CommandTimeout = 120;
                    using (var reader = await listCmd.ExecuteReaderAsync().ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync().ConfigureAwait(false))
                        {
                            string logicalName = reader["LogicalName"]?.ToString() ?? string.Empty;
                            string fileType = reader["Type"]?.ToString() ?? string.Empty;
                            if (!string.IsNullOrWhiteSpace(logicalName))
                                logicalFiles.Add((logicalName, fileType));
                        }
                    }
                }

                if (logicalFiles.Count == 0)
                    throw new InvalidOperationException("تعذر قراءة الملفات المنطقية من ملف النسخة الاحتياطية.");

                // 2. تحديد مجلدات البيانات والسجل الافتراضية لخادم SQL Server
                string fallbackDir = Path.GetDirectoryName(fullPath);
                string defaultDataDir = await GetServerPropertyStringAsync(conn, "InstanceDefaultDataPath").ConfigureAwait(false);
                string defaultLogDir = await GetServerPropertyStringAsync(conn, "InstanceDefaultLogPath").ConfigureAwait(false);

                if (string.IsNullOrWhiteSpace(defaultDataDir)) defaultDataDir = fallbackDir;
                if (string.IsNullOrWhiteSpace(defaultLogDir)) defaultLogDir = defaultDataDir;

                // 3. حذف أي نسخة اختبار سابقة بنفس الاسم (_RestoreTest) فقط
                string dropOldSql = $@"
                    IF DB_ID(@DbName) IS NOT NULL
                    BEGIN
                        ALTER DATABASE {quotedTestDb} SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                        DROP DATABASE {quotedTestDb};
                    END;";
                using (var dropCmd = new SqlCommand(dropOldSql, conn))
                {
                    dropCmd.Parameters.Add("@DbName", SqlDbType.NVarChar, 128).Value = safeTestDb;
                    dropCmd.CommandTimeout = 120;
                    await dropCmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                }

                // 4. بناء أمر RESTORE DATABASE ... WITH MOVE بأسماء مسارات معامَلة بالكامل
                var moveClauses = new List<string>();
                string primaryDataPath = string.Empty;
                string primaryLogPath = string.Empty;
                int dataIdx = 0;
                int logIdx = 0;

                using (var restoreCmd = new SqlCommand())
                {
                    restoreCmd.Connection = conn;
                    restoreCmd.CommandTimeout = 600;
                    restoreCmd.Parameters.Add("@Path", SqlDbType.NVarChar, 4000).Value = fullPath;

                    for (int i = 0; i < logicalFiles.Count; i++)
                    {
                        var lf = logicalFiles[i];
                        bool isLog = string.Equals(lf.FileType, "L", StringComparison.OrdinalIgnoreCase);
                        string physPath;
                        if (isLog)
                        {
                            logIdx++;
                            string suffix = logIdx == 1 ? "_log.ldf" : $"_log_{logIdx}.ldf";
                            physPath = Path.Combine(defaultLogDir, safeTestDb + suffix);
                            if (string.IsNullOrEmpty(primaryLogPath)) primaryLogPath = physPath;
                        }
                        else
                        {
                            dataIdx++;
                            string suffix = dataIdx == 1 ? ".mdf" : $"_{dataIdx}.ndf";
                            physPath = Path.Combine(defaultDataDir, safeTestDb + suffix);
                            if (string.IsNullOrEmpty(primaryDataPath)) primaryDataPath = physPath;
                        }

                        string escapedLogical = lf.LogicalName.Replace("'", "''");
                        string escapedPhys = physPath.Replace("'", "''");
                        moveClauses.Add($"MOVE N'{escapedLogical}' TO N'{escapedPhys}'");
                    }

                    restoreCmd.CommandText =
                        $"RESTORE DATABASE {quotedTestDb} FROM DISK = @Path WITH {string.Join(", ", moveClauses)}, RECOVERY, REPLACE, CHECKSUM;";
                    await restoreCmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                }

                // 5. التحقق الفعلي من قابلية القراءة داخل قاعدة الاختبار المستعادة
                int tableCount = 0;
                int? userCount = null;
                using (var checkTablesCmd = new SqlCommand($"SELECT COUNT(1) FROM {quotedTestDb}.sys.tables;", conn))
                {
                    checkTablesCmd.CommandTimeout = 60;
                    tableCount = Convert.ToInt32(await checkTablesCmd.ExecuteScalarAsync().ConfigureAwait(false));
                }

                string quotedTestDbLiteral = quotedTestDb.Replace("'", "''");
                using (var hasUsersCmd = new SqlCommand($"SELECT CASE WHEN OBJECT_ID(N'{quotedTestDbLiteral}.dbo.Users', N'U') IS NULL THEN 0 ELSE 1 END;", conn))
                {
                    int hasUsers = Convert.ToInt32(await hasUsersCmd.ExecuteScalarAsync().ConfigureAwait(false));
                    if (hasUsers == 1)
                    {
                        using (var countUsersCmd = new SqlCommand($"SELECT COUNT(1) FROM {quotedTestDb}.dbo.Users;", conn))
                        {
                            userCount = Convert.ToInt32(await countUsersCmd.ExecuteScalarAsync().ConfigureAwait(false));
                        }
                    }
                }

                return new RestoreExecutionResult
                {
                    Succeeded = true,
                    TargetDatabaseName = safeTestDb,
                    TableCount = tableCount,
                    UserCount = userCount,
                    DataFilePath = primaryDataPath,
                    LogFilePath = primaryLogPath,
                    Message =
                        $"✅ نجح اختبار الاستعادة الكامل إلى قاعدة تجريبية مستقلة!\n" +
                        $"• قاعدة الاختبار: {safeTestDb}\n" +
                        $"• القاعدة النشطة ({activeDb}): لم تُمس مطلقاً.\n" +
                        $"• عدد الجداول المستعادة والمقروءة: {tableCount}\n" +
                        (userCount.HasValue ? $"• عدد المستخدمين في جدول Users: {userCount.Value}\n" : string.Empty) +
                        $"• ملف البيانات: {primaryDataPath}\n" +
                        $"• يمكنك حذف قاعدة الاختبار لاحقاً عبر زر «حذف قاعدة الاختبار» لتوفير المساحة."
                };
            }
        }

        public static async Task<string> DropTestDatabaseAsync(string connectionString, string testDbName)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("سلسلة الاتصال بقاعدة البيانات غير صالحة.", nameof(connectionString));

            string activeDb = new SqlConnectionStringBuilder(connectionString).InitialCatalog;
            if (!IsSafeTestDatabaseName(testDbName, activeDb))
            {
                throw new InvalidOperationException(
                    $"تم رفض الحذف لحماية البيانات: لا يُسمح بحذف ({testDbName}). " +
                    "يمكن حذف قواعد الاختبار المنتهية بـ _RestoreTest فقط.");
            }

            string masterConnStr = BuildMasterConnectionString(connectionString);
            string quotedTestDb = DatabaseHelper.QuoteIdentifier(testDbName.Trim());

            using (var conn = new SqlConnection(masterConnStr))
            {
                await conn.OpenAsync().ConfigureAwait(false);
                using (var existsCmd = new SqlCommand("SELECT CASE WHEN DB_ID(@DbName) IS NULL THEN 0 ELSE 1 END;", conn))
                {
                    existsCmd.Parameters.Add("@DbName", SqlDbType.NVarChar, 128).Value = testDbName.Trim();
                    int exists = Convert.ToInt32(await existsCmd.ExecuteScalarAsync().ConfigureAwait(false));
                    if (exists == 0)
                        return $"قاعدة الاختبار ({testDbName}) غير موجودة حالياً — لا يوجد شيء لحذفه.";
                }

                string dropSql = $@"
                    ALTER DATABASE {quotedTestDb} SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    DROP DATABASE {quotedTestDb};";
                using (var dropCmd = new SqlCommand(dropSql, conn))
                {
                    dropCmd.CommandTimeout = 120;
                    await dropCmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                }

                return $"✅ تم حذف قاعدة الاختبار المؤقتة ({testDbName}) بنجاح وتحرير المساحة.";
            }
        }

        private static readonly HashSet<string> SystemDatabaseNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "master",
            "model",
            "msdb",
            "tempdb"
        };

        /// <summary>
        /// استعادة طارئة محمية فوق قاعدة البيانات النشطة:
        /// 1) يتحقق من تطابق اسم القاعدة المستهدفة ورفض قواعد النظام.
        /// 2) يفحص ملف النسخة الاحتياطية أولاً (VERIFYONLY WITH CHECKSUM).
        /// 3) ينشئ نسخة أمان إلزامية قبل الاستبدال ويتحقق من سلامتها، ويلغي العملية إذا فشلت.
        /// 4) ينقل ملفات البيانات والسجل إلى مسارات القاعدة الحالية الفعلية.
        /// 5) ينفذ الاستعادة مع إجبار إعادة القاعدة إلى وضع MULTI_USER داخل finally.
        /// </summary>
        public static async Task<RestoreExecutionResult> RestoreDatabaseWithReplaceAsync(
            string connectionString,
            string backupFilePath,
            string expectedActiveDbName,
            string safetyBackupDirectory = null)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("سلسلة الاتصال بقاعدة البيانات غير صالحة.", nameof(connectionString));

            if (string.IsNullOrWhiteSpace(backupFilePath) || !File.Exists(backupFilePath))
            {
                return new RestoreExecutionResult
                {
                    Succeeded = false,
                    Message = $"ملف النسخة الاحتياطية غير موجود:\n{backupFilePath}"
                };
            }

            string activeDb = (new SqlConnectionStringBuilder(connectionString).InitialCatalog ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(activeDb) || SystemDatabaseNames.Contains(activeDb))
            {
                throw new InvalidOperationException(
                    $"تم إيقاف العملية لحماية الخادم: اسم قاعدة البيانات المستهدفة ({activeDb}) غير مسموح به.");
            }

            if (string.IsNullOrWhiteSpace(expectedActiveDbName) ||
                !string.Equals(activeDb, expectedActiveDbName.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"تم إيقاف العملية: اسم قاعدة البيانات النشطة ({activeDb}) لا يطابق الاسم المؤكد ({expectedActiveDbName}).");
            }

            string fullPath = Path.GetFullPath(backupFilePath);
            string quotedActiveDb = DatabaseHelper.QuoteIdentifier(activeDb);

            // 1. فحص سلامة ملف .bak المختار قبل أي تعديل
            await VerifyBackupFileAsync(connectionString, fullPath).ConfigureAwait(false);

            var masterBuilder = new SqlConnectionStringBuilder(connectionString)
            {
                InitialCatalog = "master",
                Pooling = false
            };
            string masterConnStr = masterBuilder.ConnectionString;

            string safetyBackupPath = string.Empty;
            string primaryDataPath = string.Empty;
            string primaryLogPath = string.Empty;
            int tableCount = 0;
            int? userCount = null;
            string multiUserWarning = string.Empty;

            using (var conn = new SqlConnection(masterConnStr))
            {
                await conn.OpenAsync().ConfigureAwait(false);

                // 2. أخذ نسخة أمان إلزامية قبل الاستبدال + التحقق من سلامتها
                string safetyDir = ResolveSafetyBackupDirectory(safetyBackupDirectory, fullPath,
                    await GetServerPropertyStringAsync(conn, "InstanceDefaultBackupPath").ConfigureAwait(false));

                string safeFileBase = string.Concat(activeDb.Where(c => char.IsLetterOrDigit(c) || c == '_'));
                if (string.IsNullOrWhiteSpace(safeFileBase))
                    safeFileBase = "AlRowad_ERP";

                safetyBackupPath = Path.Combine(
                    safetyDir,
                    $"{safeFileBase}_BeforeRestore_{DateTime.Now:yyyyMMdd_HHmmss_fff}.bak");

                try
                {
                    string safetySql =
                        $"BACKUP DATABASE {quotedActiveDb} TO DISK = @SafetyPath WITH COPY_ONLY, INIT, CHECKSUM;";
                    using (var safetyCmd = new SqlCommand(safetySql, conn))
                    {
                        safetyCmd.Parameters.Add("@SafetyPath", SqlDbType.NVarChar, 4000).Value = safetyBackupPath;
                        safetyCmd.CommandTimeout = 600;
                        await safetyCmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                    }

                    using (var verifySafetyCmd = new SqlCommand("RESTORE VERIFYONLY FROM DISK = @SafetyPath WITH CHECKSUM;", conn))
                    {
                        verifySafetyCmd.Parameters.Add("@SafetyPath", SqlDbType.NVarChar, 4000).Value = safetyBackupPath;
                        verifySafetyCmd.CommandTimeout = 300;
                        await verifySafetyCmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                    }
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(
                        "تم إلغاء الاستعادة الفعلية فوراً لحماية بياناتك لأنه تعذر إنشاء أو التحقق من نسخة الأمان الإلزامية قبل الاستبدال:\n" +
                        $"المسار: {safetyBackupPath}\nالتفاصيل: {ex.Message}", ex);
                }

                // 3. قراءة الملفات المنطقية من ملف .bak
                var logicalFiles = new List<(string LogicalName, string FileType)>();
                using (var listCmd = new SqlCommand("RESTORE FILELISTONLY FROM DISK = @Path;", conn))
                {
                    listCmd.Parameters.Add("@Path", SqlDbType.NVarChar, 4000).Value = fullPath;
                    listCmd.CommandTimeout = 120;
                    using (var reader = await listCmd.ExecuteReaderAsync().ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync().ConfigureAwait(false))
                        {
                            string logicalName = reader["LogicalName"]?.ToString() ?? string.Empty;
                            string fileType = reader["Type"]?.ToString() ?? string.Empty;
                            if (!string.IsNullOrWhiteSpace(logicalName))
                                logicalFiles.Add((logicalName, fileType));
                        }
                    }
                }

                if (logicalFiles.Count == 0)
                    throw new InvalidOperationException("تعذر قراءة الملفات المنطقية من ملف النسخة الاحتياطية.");

                // 4. قراءة مسارات الملفات الفيزيائية الحالية للقاعدة النشطة لتحديثها في مكانها دون ترك ملفات يتيمة
                var existingDataPaths = new List<string>();
                var existingLogPaths = new List<string>();
                using (var mfCmd = new SqlCommand(
                    "SELECT type, physical_name FROM sys.master_files WHERE database_id = DB_ID(@DbName) ORDER BY type, file_id;", conn))
                {
                    mfCmd.Parameters.Add("@DbName", SqlDbType.NVarChar, 128).Value = activeDb;
                    using (var reader = await mfCmd.ExecuteReaderAsync().ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync().ConfigureAwait(false))
                        {
                            int fileType = Convert.ToInt32(reader["type"]);
                            string phys = reader["physical_name"]?.ToString() ?? string.Empty;
                            if (string.IsNullOrWhiteSpace(phys))
                                continue;

                            if (fileType == 1)
                                existingLogPaths.Add(phys);
                            else if (fileType == 0)
                                existingDataPaths.Add(phys);
                        }
                    }
                }

                string fallbackDir = Path.GetDirectoryName(fullPath);
                string defaultDataDir = existingDataPaths.Count > 0
                    ? Path.GetDirectoryName(existingDataPaths[0])
                    : await GetServerPropertyStringAsync(conn, "InstanceDefaultDataPath").ConfigureAwait(false);
                string defaultLogDir = existingLogPaths.Count > 0
                    ? Path.GetDirectoryName(existingLogPaths[0])
                    : await GetServerPropertyStringAsync(conn, "InstanceDefaultLogPath").ConfigureAwait(false);

                if (string.IsNullOrWhiteSpace(defaultDataDir)) defaultDataDir = fallbackDir;
                if (string.IsNullOrWhiteSpace(defaultLogDir)) defaultLogDir = defaultDataDir;

                var moveClauses = new List<string>();
                int dataIdx = 0;
                int logIdx = 0;
                foreach (var lf in logicalFiles)
                {
                    bool isLog = string.Equals(lf.FileType, "L", StringComparison.OrdinalIgnoreCase);
                    string physPath;
                    if (isLog)
                    {
                        physPath = logIdx < existingLogPaths.Count
                            ? existingLogPaths[logIdx]
                            : Path.Combine(defaultLogDir, $"{safeFileBase}_log_{logIdx + 1}.ldf");
                        logIdx++;
                        if (string.IsNullOrEmpty(primaryLogPath)) primaryLogPath = physPath;
                    }
                    else
                    {
                        physPath = dataIdx < existingDataPaths.Count
                            ? existingDataPaths[dataIdx]
                            : Path.Combine(defaultDataDir, dataIdx == 0 ? $"{safeFileBase}.mdf" : $"{safeFileBase}_{dataIdx + 1}.ndf");
                        dataIdx++;
                        if (string.IsNullOrEmpty(primaryDataPath)) primaryDataPath = physPath;
                    }

                    string escapedLogical = lf.LogicalName.Replace("'", "''");
                    string escapedPhys = physPath.Replace("'", "''");
                    moveClauses.Add($"MOVE N'{escapedLogical}' TO N'{escapedPhys}'");
                }

                // 5. تفريغ جميع اتصالات التطبيق الحالية ثم تنفيذ الاستعادة مع ضمان العودة لـ MULTI_USER
                SqlConnection.ClearAllPools();

                bool switchedToSingleUser = false;
                try
                {
                    using (var singleUserCmd = new SqlCommand(
                        $"ALTER DATABASE {quotedActiveDb} SET SINGLE_USER WITH ROLLBACK IMMEDIATE;", conn))
                    {
                        singleUserCmd.CommandTimeout = 120;
                        await singleUserCmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        switchedToSingleUser = true;
                    }

                    using (var restoreCmd = new SqlCommand())
                    {
                        restoreCmd.Connection = conn;
                        restoreCmd.CommandTimeout = 900;
                        restoreCmd.Parameters.Add("@Path", SqlDbType.NVarChar, 4000).Value = fullPath;
                        restoreCmd.CommandText =
                            $"RESTORE DATABASE {quotedActiveDb} FROM DISK = @Path WITH {string.Join(", ", moveClauses)}, REPLACE, RECOVERY, CHECKSUM;";
                        await restoreCmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                    }
                }
                finally
                {
                    if (switchedToSingleUser)
                    {
                        try
                        {
                            using (var multiUserCmd = new SqlCommand(
                                $"ALTER DATABASE {quotedActiveDb} SET MULTI_USER;", conn))
                            {
                                multiUserCmd.CommandTimeout = 120;
                                await multiUserCmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                            }
                        }
                        catch (Exception multiEx)
                        {
                            Debug.WriteLine($"[BackupEngine] Failed to restore MULTI_USER on {activeDb}: {multiEx.Message}");
                            multiUserWarning = $"\n⚠️ تنبيه: تعذر إعادة القاعدة تلقائياً إلى وضع MULTI_USER ({multiEx.Message}).";
                        }
                    }

                    SqlConnection.ClearAllPools();
                }

                // 6. فحص سريع للجداول والمستخدمين بعد الاستعادة الفعلية
                using (var checkTablesCmd = new SqlCommand($"SELECT COUNT(1) FROM {quotedActiveDb}.sys.tables;", conn))
                {
                    checkTablesCmd.CommandTimeout = 60;
                    tableCount = Convert.ToInt32(await checkTablesCmd.ExecuteScalarAsync().ConfigureAwait(false));
                }

                string quotedActiveDbLiteral = quotedActiveDb.Replace("'", "''");
                using (var hasUsersCmd = new SqlCommand($"SELECT CASE WHEN OBJECT_ID(N'{quotedActiveDbLiteral}.dbo.Users', N'U') IS NULL THEN 0 ELSE 1 END;", conn))
                {
                    int hasUsers = Convert.ToInt32(await hasUsersCmd.ExecuteScalarAsync().ConfigureAwait(false));
                    if (hasUsers == 1)
                    {
                        using (var countUsersCmd = new SqlCommand($"SELECT COUNT(1) FROM {quotedActiveDb}.dbo.Users;", conn))
                        {
                            userCount = Convert.ToInt32(await countUsersCmd.ExecuteScalarAsync().ConfigureAwait(false));
                        }
                    }
                }
            }

            return new RestoreExecutionResult
            {
                Succeeded = true,
                TargetDatabaseName = activeDb,
                TableCount = tableCount,
                UserCount = userCount,
                DataFilePath = primaryDataPath,
                LogFilePath = primaryLogPath,
                SafetyBackupPath = safetyBackupPath,
                Message =
                    $"✅ اكتملت الاستعادة الفعلية فوق قاعدة البيانات ({activeDb}) بنجاح.\n" +
                    $"• الملف المستعاد: {fullPath}\n" +
                    $"• نسخة الأمان الإلزامية قبل الاستبدال:\n  {safetyBackupPath}\n" +
                    $"• عدد الجداول المقروءة: {tableCount}\n" +
                    (userCount.HasValue ? $"• عدد المستخدمين في جدول Users: {userCount.Value}\n" : string.Empty) +
                    $"• ملف البيانات: {primaryDataPath}" +
                    multiUserWarning
            };
        }

        private static string ResolveSafetyBackupDirectory(string preferredDir, string backupFilePath, string serverDefaultDir)
        {
            if (!string.IsNullOrWhiteSpace(preferredDir))
            {
                var prefValidation = ValidateDirectoryPath(preferredDir, createIfMissing: true);
                if (prefValidation.IsValid)
                    return prefValidation.NormalizedPath;
            }

            string sourceDir = Path.GetDirectoryName(backupFilePath);
            if (!string.IsNullOrWhiteSpace(sourceDir))
            {
                var srcValidation = ValidateDirectoryPath(sourceDir, createIfMissing: false);
                if (srcValidation.IsValid)
                    return srcValidation.NormalizedPath;
            }

            if (!string.IsNullOrWhiteSpace(serverDefaultDir))
            {
                var srvValidation = ValidateDirectoryPath(serverDefaultDir, createIfMissing: true);
                if (srvValidation.IsValid)
                    return srvValidation.NormalizedPath;
            }

            throw new DirectoryNotFoundException("تعذر تحديد مجلد صالح وقابل للكتابة لحفظ نسخة الأمان الإلزامية قبل الاستعادة.");
        }

        private static async Task<string> GetServerPropertyStringAsync(SqlConnection conn, string propertyName)
        {
            using (var cmd = new SqlCommand("SELECT CAST(SERVERPROPERTY(@Prop) AS NVARCHAR(4000));", conn))
            {
                cmd.Parameters.Add("@Prop", SqlDbType.NVarChar, 128).Value = propertyName;
                object val = await cmd.ExecuteScalarAsync().ConfigureAwait(false);
                return val == null || val == DBNull.Value ? string.Empty : val.ToString();
            }
        }

        #endregion
    }
}
