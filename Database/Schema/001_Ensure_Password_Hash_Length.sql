-- =====================================================================
-- 001_Ensure_Password_Hash_Length.sql
-- الغرض: التأكد من أن عمود dbo.Users.Password_Hash يتسع لبصمات
--        PBKDF2-HMAC-SHA256 (طولها الحالي ~83 حرفاً) دون أي بتر للبيانات.
-- ملاحظة: السكربت آمن وقابل لإعادة التشغيل (Idempotent) ولا يصغّر العمود أبداً.
-- شغّله على AlRowad_ERP_Dev أولاً، ثم AlRowad_ERP_Prod بعد التحقق.
-- =====================================================================

IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Users', N'Password_Hash') IS NOT NULL
BEGIN
    DECLARE @MaxLength INT;
    DECLARE @DataType NVARCHAR(128);

    SELECT
        @MaxLength = c.max_length,
        @DataType = t.name
    FROM sys.columns c
    INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
    WHERE c.object_id = OBJECT_ID(N'dbo.Users')
      AND c.name = N'Password_Hash';

    -- ملاحظة: max_length للأنواع Unicode (nvarchar/nchar) يُقاس بالبايت (حرفان = 2 بايت لكل حرف)
    -- لذا فإن NVARCHAR(255) يساوي 510 بايت، و -1 يعني MAX.
    IF @MaxLength <> -1 AND (
        (@DataType IN (N'nvarchar', N'nchar') AND @MaxLength < 510)
        OR (@DataType IN (N'varchar', N'char') AND @MaxLength < 255)
    )
    BEGIN
        PRINT N'توسعة عمود dbo.Users.Password_Hash إلى NVARCHAR(255)...';
        ALTER TABLE dbo.Users
        ALTER COLUMN [Password_Hash] NVARCHAR(255) NULL;
    END
    ELSE
    BEGIN
        PRINT N'عمود dbo.Users.Password_Hash متسع بالفعل — لا حاجة لتعديل.';
    END
END
ELSE
BEGIN
    PRINT N'تنبيه: تعذر العثور على الجدول dbo.Users أو العمود Password_Hash.';
END
GO
