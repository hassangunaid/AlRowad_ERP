namespace AlRowad_ERP.Infrastructure.Database
{
    internal static class InitializeBackupSettingsMigration
    {
        public const string Id = "001_InitializeBackupSettings";

        public const string Sql = @"
            IF OBJECT_ID(N'dbo.System_Backup_Settings', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.System_Backup_Settings
                (
                    Setting_Id INT IDENTITY(1,1) NOT NULL
                        CONSTRAINT PK_System_Backup_Settings PRIMARY KEY,
                    Backup_Path NVARCHAR(500) NOT NULL,
                    Auto_Backup_Enabled BIT NOT NULL
                        CONSTRAINT DF_System_Backup_Settings_AutoBackup DEFAULT (1),
                    Backup_Interval_Hours INT NOT NULL
                        CONSTRAINT DF_System_Backup_Settings_Interval DEFAULT (24),
                    Last_Backup_Date DATETIME NULL,
                    Max_Backup_Files INT NOT NULL
                        CONSTRAINT DF_System_Backup_Settings_MaxFiles DEFAULT (7),
                    Created_By INT NOT NULL
                        CONSTRAINT DF_System_Backup_Settings_CreatedBy DEFAULT (1),
                    CreatedAt DATETIME2 NOT NULL
                        CONSTRAINT DF_System_Backup_Settings_CreatedAt DEFAULT (GETDATE())
                );
            END
            ELSE
            BEGIN
                IF COL_LENGTH(N'dbo.System_Backup_Settings', N'Setting_Id') IS NULL
                    THROW 51001, N'جدول إعدادات النسخ موجود لكنه يفتقد مفتاح Setting_Id. أوقف التحديث وافحص المخطط يدوياً.', 1;

                IF COL_LENGTH(N'dbo.System_Backup_Settings', N'Backup_Path') IS NULL
                    THROW 51002, N'جدول إعدادات النسخ يفتقد Backup_Path. أوقف التحديث وافحص المخطط يدوياً.', 1;

                IF COL_LENGTH(N'dbo.System_Backup_Settings', N'Auto_Backup_Enabled') IS NULL
                    ALTER TABLE dbo.System_Backup_Settings
                    ADD Auto_Backup_Enabled BIT NOT NULL
                        CONSTRAINT DF_System_Backup_Settings_AutoBackup DEFAULT (1) WITH VALUES;

                IF COL_LENGTH(N'dbo.System_Backup_Settings', N'Backup_Interval_Hours') IS NULL
                    ALTER TABLE dbo.System_Backup_Settings
                    ADD Backup_Interval_Hours INT NOT NULL
                        CONSTRAINT DF_System_Backup_Settings_Interval DEFAULT (24) WITH VALUES;

                IF COL_LENGTH(N'dbo.System_Backup_Settings', N'Last_Backup_Date') IS NULL
                    ALTER TABLE dbo.System_Backup_Settings
                    ADD Last_Backup_Date DATETIME NULL;

                IF COL_LENGTH(N'dbo.System_Backup_Settings', N'Max_Backup_Files') IS NULL
                    ALTER TABLE dbo.System_Backup_Settings
                    ADD Max_Backup_Files INT NOT NULL
                        CONSTRAINT DF_System_Backup_Settings_MaxFiles DEFAULT (7) WITH VALUES;

                IF COL_LENGTH(N'dbo.System_Backup_Settings', N'Created_By') IS NULL
                    ALTER TABLE dbo.System_Backup_Settings
                    ADD Created_By INT NOT NULL
                        CONSTRAINT DF_System_Backup_Settings_CreatedBy DEFAULT (1) WITH VALUES;

                IF COL_LENGTH(N'dbo.System_Backup_Settings', N'CreatedAt') IS NULL
                    ALTER TABLE dbo.System_Backup_Settings
                    ADD CreatedAt DATETIME2 NOT NULL
                        CONSTRAINT DF_System_Backup_Settings_CreatedAt DEFAULT (GETDATE()) WITH VALUES;
            END;

            IF COL_LENGTH(N'dbo.System_Backup_Settings', N'Is_Deleted') IS NULL
                ALTER TABLE dbo.System_Backup_Settings
                ADD Is_Deleted BIT NOT NULL
                    CONSTRAINT DF_System_Backup_Settings_IsDeleted DEFAULT (0) WITH VALUES;

            IF COL_LENGTH(N'dbo.System_Backup_Settings', N'Modified_At') IS NULL
                ALTER TABLE dbo.System_Backup_Settings
                ADD Modified_At DATETIME2 NULL;

            IF COL_LENGTH(N'dbo.System_Backup_Settings', N'Modified_By') IS NULL
                ALTER TABLE dbo.System_Backup_Settings
                ADD Modified_By INT NULL;

            IF COL_LENGTH(N'dbo.System_Backup_Settings', N'Cloud_Backup_Enabled') IS NULL
                ALTER TABLE dbo.System_Backup_Settings
                ADD Cloud_Backup_Enabled BIT NOT NULL
                    CONSTRAINT DF_System_Backup_Settings_CloudEnabled DEFAULT (0) WITH VALUES;

            IF COL_LENGTH(N'dbo.System_Backup_Settings', N'Cloud_Backup_Path') IS NULL
                ALTER TABLE dbo.System_Backup_Settings
                ADD Cloud_Backup_Path NVARCHAR(500) NULL;
        ";
    }
}