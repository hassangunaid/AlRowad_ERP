using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AlRowad_ERP.Core;

namespace AlRowad_ERP.Infrastructure.Database
{
    internal static class SchemaMigrationRunner
    {
        private const string MigrationLockName = "AlRowad_ERP.SchemaMigration";

        private static readonly IList<SchemaMigration> Migrations =
            new List<SchemaMigration>
            {
                new SchemaMigration(
                    InitializeBackupSettingsMigration.Id,
                    InitializeBackupSettingsMigration.Sql)
            };

        public static async Task ApplyPendingMigrationsAsync()
        {
            using (SqlConnection connection = await DatabaseHelper.GetConnectionAsync())
            {
                await AcquireMigrationLockAsync(connection);

                List<AppliedMigration> applied =
                    await ReadAppliedMigrationsAsync(connection, null);

                List<SchemaMigration> pending = GetPendingMigrations(applied);
                if (pending.Count == 0)
                {
                    return;
                }

                // النسخة الإلزامية تسبق إنشاء سجل الإصدارات أو تعديل أي جدول.
                string backupPath = await CreateAndVerifyBackupAsync(connection);

                using (SqlTransaction transaction =
                    connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        await EnsureMigrationHistoryTableAsync(connection, transaction);

                        // نعيد القراءة داخل المعاملة لضمان أن الحالة لم تتغير.
                        applied = await ReadAppliedMigrationsAsync(connection, transaction);
                        pending = GetPendingMigrations(applied);

                        foreach (SchemaMigration migration in pending)
                        {
                            using (SqlCommand command =
                                new SqlCommand(migration.Sql, connection, transaction))
                            {
                                command.CommandTimeout = 0;
                                await command.ExecuteNonQueryAsync();
                            }

                            const string insertSql = @"
                                INSERT INTO dbo.__SchemaVersions
                                    (Patch_Name, Checksum, Applied_At)
                                VALUES
                                    (@PatchName, @Checksum, SYSUTCDATETIME());";

                            using (SqlCommand command =
                                new SqlCommand(insertSql, connection, transaction))
                            {
                                command.Parameters.Add("@PatchName", SqlDbType.NVarChar, 150)
                                    .Value = migration.Id;
                                command.Parameters.Add("@Checksum", SqlDbType.Char, 64)
                                    .Value = migration.Checksum;

                                await command.ExecuteNonQueryAsync();
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception migrationError)
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch (Exception rollbackError)
                        {
                            throw new AggregateException(
                                "فشل تحديث المخطط، وتعذر تأكيد التراجع عن المعاملة. " +
                                "أوقف النظام واحتفظ بنسخة ما قبل التحديث للاستعادة اليدوية. " +
                                "مسار النسخة: " + backupPath,
                                migrationError,
                                rollbackError);
                        }

                        throw new InvalidOperationException(
                            "فشل تحديث مخطط قاعدة البيانات. تم التراجع عن معاملة التحديث. " +
                            "احتفظ بنسخة ما قبل التحديث للاستعادة اليدوية عند الحاجة. " +
                            "مسار النسخة: " + backupPath,
                            migrationError);
                    }
                }
            }
        }

        private static async Task AcquireMigrationLockAsync(SqlConnection connection)
        {
            const string sql = @"
                DECLARE @Result INT;
                EXEC @Result = sys.sp_getapplock
                    @Resource = @Resource,
                    @LockMode = 'Exclusive',
                    @LockOwner = 'Session',
                    @LockTimeout = 0;
                SELECT @Result;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Resource", SqlDbType.NVarChar, 255)
                    .Value = MigrationLockName + "." + connection.Database;

                int result = Convert.ToInt32(await command.ExecuteScalarAsync());
                if (result < 0)
                {
                    throw new InvalidOperationException(
                        "يوجد تحديث آخر لمخطط قاعدة البيانات قيد التنفيذ. لم يبدأ هذا التحديث.");
                }
            }
        }

        private static async Task<List<AppliedMigration>> ReadAppliedMigrationsAsync(
            SqlConnection connection,
            SqlTransaction transaction)
        {
            using (SqlCommand existsCommand =
                new SqlCommand(
                    "SELECT CASE WHEN OBJECT_ID(N'dbo.__SchemaVersions', N'U') IS NULL " +
                    "THEN 0 ELSE 1 END;",
                    connection,
                    transaction))
            {
                if (Convert.ToInt32(await existsCommand.ExecuteScalarAsync()) == 0)
                {
                    return new List<AppliedMigration>();
                }
            }

            bool hasChecksum;
            using (SqlCommand checksumCommand =
                new SqlCommand(
                    "SELECT CASE WHEN COL_LENGTH(N'dbo.__SchemaVersions', N'Checksum') " +
                    "IS NULL THEN 0 ELSE 1 END;",
                    connection,
                    transaction))
            {
                hasChecksum = Convert.ToInt32(await checksumCommand.ExecuteScalarAsync()) == 1;
            }

            string sql = hasChecksum
                ? @"SELECT Patch_Name, Checksum
                    FROM dbo.__SchemaVersions
                    ORDER BY Version_Id;"
                : @"SELECT Patch_Name, CAST(NULL AS CHAR(64)) AS Checksum
                    FROM dbo.__SchemaVersions
                    ORDER BY Version_Id;";

            var migrations = new List<AppliedMigration>();

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            using (SqlDataReader reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    migrations.Add(new AppliedMigration
                    {
                        Id = reader["Patch_Name"].ToString(),
                        Checksum = reader["Checksum"] == DBNull.Value
                            ? null
                            : reader["Checksum"].ToString().Trim()
                    });
                }
            }

            return migrations;
        }

        private static List<SchemaMigration> GetPendingMigrations(
            IList<AppliedMigration> applied)
        {
            if (applied.Count > Migrations.Count)
            {
                throw new InvalidOperationException(
                    "سجل قاعدة البيانات يحتوي على migrations غير معروفة لهذا الإصدار. " +
                    "أوقف التشغيل ولا تحذف أو تعدل سجل الإصدارات يدوياً.");
            }

            for (int i = 0; i < applied.Count; i++)
            {
                SchemaMigration expected = Migrations[i];
                AppliedMigration actual = applied[i];

                if (!string.Equals(actual.Id, expected.Id, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        "ترتيب أو اسم migration المسجل لا يطابق هذا الإصدار. " +
                        "لم يُجرَ أي تعديل على قاعدة البيانات.");
                }

                if (string.IsNullOrWhiteSpace(actual.Checksum) ||
                    !string.Equals(
                        actual.Checksum,
                        expected.Checksum,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "تعذر التحقق من سلامة migration المسجل: " + actual.Id +
                        ". لم يُجرَ أي تعديل على قاعدة البيانات.");
                }
            }

            return Migrations.Skip(applied.Count).ToList();
        }

        private static async Task EnsureMigrationHistoryTableAsync(
            SqlConnection connection,
            SqlTransaction transaction)
        {
            const string sql = @"
                IF OBJECT_ID(N'dbo.__SchemaVersions', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.__SchemaVersions
                    (
                        Version_Id INT IDENTITY(1,1) NOT NULL
                            CONSTRAINT PK___SchemaVersions PRIMARY KEY,
                        Patch_Name NVARCHAR(150) NOT NULL
                            CONSTRAINT UQ___SchemaVersions_PatchName UNIQUE,
                        Checksum CHAR(64) NULL,
                        Applied_At DATETIME2 NOT NULL
                            CONSTRAINT DF___SchemaVersions_AppliedAt
                            DEFAULT SYSUTCDATETIME()
                    );
                END
                ELSE IF COL_LENGTH(N'dbo.__SchemaVersions', N'Checksum') IS NULL
                BEGIN
                    ALTER TABLE dbo.__SchemaVersions
                    ADD Checksum CHAR(64) NULL;
                END;";

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.CommandTimeout = 0;
                await command.ExecuteNonQueryAsync();
            }
        }

        private static async Task<string> CreateAndVerifyBackupAsync(
            SqlConnection connection)
        {
            string backupDirectory = ConfigurationManager.AppSettings[
                "PreMigrationBackupPath"];

            if (string.IsNullOrWhiteSpace(backupDirectory))
            {
                using (SqlCommand command = new SqlCommand(
                    "SELECT CONVERT(NVARCHAR(4000), " +
                    "SERVERPROPERTY('InstanceDefaultBackupPath'));",
                    connection))
                {
                    object value = await command.ExecuteScalarAsync();
                    backupDirectory = value == null || value == DBNull.Value
                        ? null
                        : value.ToString();
                }
            }

            if (string.IsNullOrWhiteSpace(backupDirectory))
            {
                throw new InvalidOperationException(
                    "لم يُحدد مسار النسخة في App.config، ولم يتمكن SQL Server من " +
                    "إرجاع مجلد النسخ الافتراضي. لم يبدأ تحديث قاعدة البيانات.");
            }

            string databaseName = connection.Database;
            string safeDatabaseName = string.Concat(
                databaseName.Select(c =>
                    Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));

            string fileName = safeDatabaseName +
                "_PreMigration_" +
                DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff") +
                "_" + Guid.NewGuid().ToString("N") + ".bak";

            string backupPath = Path.Combine(backupDirectory, fileName);
            string quotedDatabaseName = "[" + databaseName.Replace("]", "]]") + "]";

            try
            {
                string backupSql =
                    "BACKUP DATABASE " + quotedDatabaseName +
                    " TO DISK = @Path WITH COPY_ONLY, CHECKSUM, STATS = 5;";

                using (SqlCommand command =
                    new SqlCommand(backupSql, connection))
                {
                    command.CommandTimeout = 0;
                    command.Parameters.Add("@Path", SqlDbType.NVarChar, 4000)
                        .Value = backupPath;
                    await command.ExecuteNonQueryAsync();
                }

                using (SqlCommand verifyCommand = new SqlCommand(
                    "RESTORE VERIFYONLY FROM DISK = @Path WITH CHECKSUM;",
                    connection))
                {
                    verifyCommand.CommandTimeout = 0;
                    verifyCommand.Parameters.Add("@Path", SqlDbType.NVarChar, 4000)
                        .Value = backupPath;
                    await verifyCommand.ExecuteNonQueryAsync();
                }

                return backupPath;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "فشل إنشاء النسخة الاحتياطية الإلزامية أو التحقق منها. " +
                    "لم يبدأ تحديث المخطط. تحقق من وجود المجلد ومن صلاحيات " +
                    "حساب خدمة SQL Server على المسار: " + backupPath,
                    ex);
            }
        }

        private sealed class SchemaMigration
        {
            public string Id { get; private set; }
            public string Sql { get; private set; }
            public string Checksum { get; private set; }

            public SchemaMigration(string id, string sql)
            {
                Id = id;
                Sql = sql;
                Checksum = CalculateChecksum(sql);
            }

            private static string CalculateChecksum(string value)
            {
                using (SHA256 sha = SHA256.Create())
                {
                    byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(value));
                    return BitConverter.ToString(hash).Replace("-", "");
                }
            }
        }

        private sealed class AppliedMigration
        {
            public string Id { get; set; }
            public string Checksum { get; set; }
        }
    }
}