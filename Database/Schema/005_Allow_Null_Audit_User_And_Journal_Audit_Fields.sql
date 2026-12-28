-- ============================================================================
-- 005_Allow_Null_Audit_User_And_Journal_Audit_Fields.sql
-- ترحيل آمن وقابل لإعادة التشغيل (Idempotent) دون أي حذف للبيانات:
-- 1) السماح بـ NULL لعمود dbo.System_Audit_Log.User_ID حتى تُسجَّل عمليات
--    وحدة الصيانة الفنية السيادية (التي تعمل خارج جلسات المستخدمين) داخل SQL أيضاً.
-- 2) استكمال أعمدة التدقيق والتزامن (Created_By / Created_At / Updated_By / Updated_At / RowVersion)
--    على جدول dbo.Journal_Entries لتوحيده مع باقي جداول النظام.
-- ملاحظة: لا يمس UQ_Acc_ID (المرتبط بـ 8 علاقات مرجعية فعالة) ولا كلمة سر المستخدمين.
-- ============================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- 1) السماح بـ NULL في System_Audit_Log.User_ID (يبقى قيد FK_AuditLog_Users فعّالاً للقيم غير الفارغة)
IF EXISTS (
    SELECT 1
    FROM sys.columns c
    INNER JOIN sys.tables t ON t.object_id = c.object_id
    WHERE t.schema_id = SCHEMA_ID(N'dbo')
      AND t.name = N'System_Audit_Log'
      AND c.name = N'User_ID'
      AND c.is_nullable = 0
)
BEGIN
    ALTER TABLE [dbo].[System_Audit_Log] ALTER COLUMN [User_ID] INT NULL;
    PRINT N'OK: تم تحديث dbo.System_Audit_Log.User_ID ليقبل NULL لعمليات الصيانة السيادية.';
END
ELSE
BEGIN
    PRINT N'SKIP: dbo.System_Audit_Log.User_ID يقبل NULL بالفعل.';
END

-- 2) إضافة أعمدة التدقيق والتزامن إلى dbo.Journal_Entries إن لم تكن موجودة
IF OBJECT_ID(N'dbo.Journal_Entries', N'U') IS NOT NULL
BEGIN
    IF COL_LENGTH(N'dbo.Journal_Entries', N'Created_By') IS NULL
    BEGIN
        ALTER TABLE [dbo].[Journal_Entries] ADD [Created_By] INT NULL;
        PRINT N'OK: تم إضافة Created_By إلى dbo.Journal_Entries.';
    END

    IF COL_LENGTH(N'dbo.Journal_Entries', N'Created_At') IS NULL
    BEGIN
        ALTER TABLE [dbo].[Journal_Entries]
            ADD [Created_At] DATETIME NULL
            CONSTRAINT [DF_Journal_Entries_Created_At] DEFAULT (GETDATE());
        PRINT N'OK: تم إضافة Created_At إلى dbo.Journal_Entries.';
    END

    IF COL_LENGTH(N'dbo.Journal_Entries', N'Updated_By') IS NULL
    BEGIN
        ALTER TABLE [dbo].[Journal_Entries] ADD [Updated_By] INT NULL;
        PRINT N'OK: تم إضافة Updated_By إلى dbo.Journal_Entries.';
    END

    IF COL_LENGTH(N'dbo.Journal_Entries', N'Updated_At') IS NULL
    BEGIN
        ALTER TABLE [dbo].[Journal_Entries] ADD [Updated_At] DATETIME NULL;
        PRINT N'OK: تم إضافة Updated_At إلى dbo.Journal_Entries.';
    END

    IF COL_LENGTH(N'dbo.Journal_Entries', N'RowVersion') IS NULL
    BEGIN
        ALTER TABLE [dbo].[Journal_Entries] ADD [RowVersion] ROWVERSION NOT NULL;
        PRINT N'OK: تم إضافة RowVersion إلى dbo.Journal_Entries.';
    END
END

COMMIT TRANSACTION;
GO
