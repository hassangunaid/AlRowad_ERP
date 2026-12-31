-- ============================================================================
-- 000_Verify_Schema_Migrations.sql
-- سكربت فحص للقراءة فقط (لا يُعدّل أي بيانات أو جداول!)
-- الغرض: التحقق من تطبيق السكربتات 001..005 على قاعدة البيانات الحالية
--        وعرض ملخص واضح بالحالة لكل بند دون كشف أي كلمات مرور أو بصمات.
-- طريقة الاستخدام: افتح هذا الملف في SSMS واختر AlRowad_ERP_Dev (أو Prod) ثم Execute.
-- ============================================================================
SET NOCOUNT ON;

DECLARE @Results TABLE (
    Seq       INT,
    ScriptNo  NVARCHAR(10),
    CheckItem NVARCHAR(200),
    Status    NVARCHAR(20),
    Details   NVARCHAR(400)
);

-- ----------------------------------------------------------------------------
-- فحص 001: طول عمود Password_Hash في dbo.Users + إحصائية التشفير الآمنة
-- ----------------------------------------------------------------------------
DECLARE @PwdMaxLen INT = NULL;
SELECT @PwdMaxLen = c.max_length
FROM sys.columns c
INNER JOIN sys.tables t ON t.object_id = c.object_id
WHERE t.schema_id = SCHEMA_ID(N'dbo')
  AND t.name = N'Users'
  AND c.name = N'Password_Hash';

IF @PwdMaxLen IS NULL
    INSERT INTO @Results VALUES (1, N'001', N'عمود dbo.Users.Password_Hash', N'FAIL', N'الجدول dbo.Users أو العمود Password_Hash غير موجود.');
ELSE IF @PwdMaxLen = -1 OR @PwdMaxLen >= 510 -- NVARCHAR(255) = 510 bytes
    INSERT INTO @Results VALUES (1, N'001', N'طول عمود Password_Hash (NVARCHAR >= 255)', N'OK',
        CASE WHEN @PwdMaxLen = -1 THEN N'NVARCHAR(MAX)' ELSE N'NVARCHAR(' + CAST(@PwdMaxLen / 2 AS NVARCHAR(10)) + N')' END);
ELSE
    INSERT INTO @Results VALUES (1, N'001', N'طول عمود Password_Hash (NVARCHAR >= 255)', N'FAIL',
        N'الحجم الحالي غير كافٍ: ' + CAST(@PwdMaxLen / 2 AS NVARCHAR(10)) + N' حرف — يرجى تشغيل 001_Ensure_Password_Hash_Length.sql');

IF @PwdMaxLen IS NOT NULL
BEGIN
    DECLARE @TotalUsers INT = 0, @HashedUsers INT = 0, @LegacyUsers INT = 0, @ActiveAdmins INT = 0;
    SELECT
        @TotalUsers = COUNT(1),
        @HashedUsers = SUM(CASE WHEN Password_Hash LIKE N'PBKDF2$%' THEN 1 ELSE 0 END),
        @LegacyUsers = SUM(CASE WHEN Password_Hash IS NULL OR Password_Hash NOT LIKE N'PBKDF2$%' THEN 1 ELSE 0 END),
        @ActiveAdmins = SUM(CASE WHEN ISNULL(Is_Active, 0) = 1 AND ISNULL(Is_SuperAdmin, 0) = 1 THEN 1 ELSE 0 END)
    FROM dbo.Users;

    INSERT INTO @Results VALUES (2, N'001', N'حالة تشفير كلمات مرور المستخدمين',
        CASE WHEN @LegacyUsers = 0 THEN N'OK' ELSE N'WARN' END,
        N'الإجمالي=' + CAST(@TotalUsers AS NVARCHAR(10))
        + N' | مشفّر PBKDF2=' + CAST(ISNULL(@HashedUsers, 0) AS NVARCHAR(10))
        + N' | قديم/غير مشفّر=' + CAST(ISNULL(@LegacyUsers, 0) AS NVARCHAR(10))
        + N' (تُرقّى تلقائياً عند تسجيل الدخول)');

    INSERT INTO @Results VALUES (3, N'001', N'مديرو النظام النشطون (SuperAdmin)',
        CASE WHEN @ActiveAdmins >= 1 THEN N'OK' ELSE N'FAIL' END,
        N'العدد=' + CAST(ISNULL(@ActiveAdmins, 0) AS NVARCHAR(10)));
END

-- ----------------------------------------------------------------------------
-- فحص 002: جداول الصلاحيات (dbo.Permissions / dbo.User_Permissions)
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.Permissions', N'U') IS NOT NULL
BEGIN
    DECLARE @PermCount INT = 0, @ArabicPermCount INT = 0;
    SELECT
        @PermCount = COUNT(1),
        @ArabicPermCount = SUM(CASE WHEN Display_Name <> Permission_Code THEN 1 ELSE 0 END)
    FROM dbo.Permissions;

    INSERT INTO @Results VALUES (4, N'002', N'جدول dbo.Permissions', N'OK',
        N'عدد الشاشات=' + CAST(@PermCount AS NVARCHAR(10))
        + N' | بأسماء عربية=' + CAST(ISNULL(@ArabicPermCount, 0) AS NVARCHAR(10))
        + CASE WHEN ISNULL(@ArabicPermCount, 0) < 24 THEN N' (اضغط "مزامنة الشاشات تلقائياً" في شاشة الصلاحيات)' ELSE N'' END);
END
ELSE
    INSERT INTO @Results VALUES (4, N'002', N'جدول dbo.Permissions', N'FAIL', N'غير موجود — يرجى تشغيل 002_Create_User_Permissions.sql');

IF OBJECT_ID(N'dbo.User_Permissions', N'U') IS NOT NULL
BEGIN
    DECLARE @GrantsCount INT = 0;
    SELECT @GrantsCount = COUNT(1) FROM dbo.User_Permissions;
    INSERT INTO @Results VALUES (5, N'002', N'جدول dbo.User_Permissions', N'OK',
        N'عدد سجلات الصلاحيات المخصّصة=' + CAST(@GrantsCount AS NVARCHAR(10)));
END
ELSE
    INSERT INTO @Results VALUES (5, N'002', N'جدول dbo.User_Permissions', N'FAIL', N'غير موجود — يرجى تشغيل 002_Create_User_Permissions.sql');

-- ----------------------------------------------------------------------------
-- فحص 003: جدول متغيرات الإدارات (dbo.System_Settings)
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.System_Settings', N'U') IS NOT NULL
BEGIN
    DECLARE @SettingsCount INT = 0;
    SELECT @SettingsCount = COUNT(1)
    FROM dbo.System_Settings
    WHERE Setting_Key LIKE N'%.%Decimals' OR Setting_Key LIKE N'%.Decimals';

    INSERT INTO @Results VALUES (6, N'003', N'جدول dbo.System_Settings (متغيرات الأرقام)',
        CASE WHEN @SettingsCount >= 7 THEN N'OK' ELSE N'WARN' END,
        N'عدد مفاتيح الخانات العشرية=' + CAST(@SettingsCount AS NVARCHAR(10)) + N' / 7 متوقّع');
END
ELSE
    INSERT INTO @Results VALUES (6, N'003', N'جدول dbo.System_Settings', N'FAIL', N'غير موجود — يرجى تشغيل 003_Create_System_Settings.sql');

-- ----------------------------------------------------------------------------
-- فحص 004: جدول كتالوج الأخطاء المرجعي (dbo.System_Error_Catalog)
-- ----------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.System_Error_Catalog', N'U') IS NOT NULL
BEGIN
    DECLARE @ErrCount INT = 0;
    SELECT @ErrCount = COUNT(1) FROM dbo.System_Error_Catalog;
    INSERT INTO @Results VALUES (7, N'004', N'جدول dbo.System_Error_Catalog', N'OK',
        N'عدد تعريفات الأخطاء=' + CAST(@ErrCount AS NVARCHAR(10)));
END
ELSE
    INSERT INTO @Results VALUES (7, N'004', N'جدول dbo.System_Error_Catalog', N'FAIL', N'غير موجود — يرجى تشغيل 004_Create_Error_Catalog.sql');

-- ----------------------------------------------------------------------------
-- فحص 005: صلاحية NULL في System_Audit_Log.User_ID وأعمدة التدقيق في Journal_Entries
-- ----------------------------------------------------------------------------
DECLARE @AuditUserNullable BIT = NULL;
SELECT @AuditUserNullable = c.is_nullable
FROM sys.columns c
INNER JOIN sys.tables t ON t.object_id = c.object_id
WHERE t.schema_id = SCHEMA_ID(N'dbo')
  AND t.name = N'System_Audit_Log'
  AND c.name = N'User_ID';

IF @AuditUserNullable = 1
    INSERT INTO @Results VALUES (8, N'005', N'dbo.System_Audit_Log.User_ID يقبل NULL', N'OK', N'جاهز لتسجيل عمليات الصيانة الفنية السيادية.');
ELSE
    INSERT INTO @Results VALUES (8, N'005', N'dbo.System_Audit_Log.User_ID يقبل NULL', N'WARN', N'ما زال NOT NULL — شغّل 005_Allow_Null_Audit_User_And_Journal_Audit_Fields.sql');

DECLARE @JournalAuditCols INT = 0;
SELECT @JournalAuditCols = COUNT(1)
FROM sys.columns c
INNER JOIN sys.tables t ON t.object_id = c.object_id
WHERE t.schema_id = SCHEMA_ID(N'dbo')
  AND t.name = N'Journal_Entries'
  AND c.name IN (N'Created_By', N'Created_At', N'Updated_By', N'Updated_At', N'RowVersion');

INSERT INTO @Results VALUES (9, N'005', N'أعمدة التدقيق والتزامن في dbo.Journal_Entries',
    CASE WHEN @JournalAuditCols = 5 THEN N'OK' ELSE N'WARN' END,
    N'موجود=' + CAST(@JournalAuditCols AS NVARCHAR(10)) + N' / 5 (Created_By, Created_At, Updated_By, Updated_At, RowVersion)');

-- ----------------------------------------------------------------------------
-- فحص 006: أعمدة تسوية الوكيل الوسيط (الحراجات)
-- ----------------------------------------------------------------------------
DECLARE @AuctionCols INT = 0;
SELECT @AuctionCols = COUNT(1)
FROM sys.columns c
INNER JOIN sys.tables t ON t.object_id = c.object_id
WHERE t.schema_id = SCHEMA_ID(N'dbo')
  AND t.name = N'Auction_Receipt_Headers'
  AND c.name IN (N'Ledger_Journal_ID', N'Settlement_Mode');

DECLARE @HasClearingCol BIT = CASE WHEN COL_LENGTH(N'dbo.Agency_Settings', N'Auction_Clearing_Acc_ID') IS NULL THEN 0 ELSE 1 END;

INSERT INTO @Results VALUES (10, N'006', N'أعمدة تسوية الحراجات (Auction_Receipt_Headers + Clearing)',
    CASE WHEN @AuctionCols = 2 AND @HasClearingCol = 1 THEN N'OK' ELSE N'WARN' END,
    N'أعمدة الرأس=' + CAST(@AuctionCols AS NVARCHAR(10)) + N'/2 | حساب الوسيط=' + CASE WHEN @HasClearingCol = 1 THEN N'موجود' ELSE N'غير موجود (شغّل 006)' END);

-- فحص 007: أعمدة الزكاة في الحراجات
DECLARE @HasZakatHeader BIT = CASE WHEN COL_LENGTH(N'dbo.Auction_Receipt_Headers', N'Total_Zakat_Amount') IS NULL THEN 0 ELSE 1 END;
DECLARE @HasZakatDetail BIT = CASE WHEN COL_LENGTH(N'dbo.Auction_Sales_Details', N'Zakat_Amount') IS NULL THEN 0 ELSE 1 END;

INSERT INTO @Results VALUES (11, N'007', N'أعمدة الزكاة في الحراجات (Total_Zakat_Amount + Zakat_Amount)',
    CASE WHEN @HasZakatHeader = 1 AND @HasZakatDetail = 1 THEN N'OK' ELSE N'WARN' END,
    N'الرأس=' + CASE WHEN @HasZakatHeader = 1 THEN N'موجود' ELSE N'مفقود' END
    + N' | التفاصيل=' + CASE WHEN @HasZakatDetail = 1 THEN N'موجود (شغّل 007 إن لزم)' ELSE N'غير موجود (شغّل 007)' END);

-- فحص 008: جداول معلومات النظام والمفضلة
DECLARE @HasSysInfo BIT = CASE WHEN OBJECT_ID(N'dbo.System_Info', N'U') IS NULL THEN 0 ELSE 1 END;
DECLARE @HasFavs BIT = CASE WHEN OBJECT_ID(N'dbo.User_Favorite_Screens', N'U') IS NULL THEN 0 ELSE 1 END;

INSERT INTO @Results VALUES (12, N'008', N'جداول معلومات النظام والمفضلة (System_Info + User_Favorite_Screens)',
    CASE WHEN @HasSysInfo = 1 AND @HasFavs = 1 THEN N'OK' ELSE N'WARN' END,
    N'System_Info=' + CASE WHEN @HasSysInfo = 1 THEN N'موجود' ELSE N'غير موجود' END
    + N' | User_Favorite_Screens=' + CASE WHEN @HasFavs = 1 THEN N'موجود' ELSE N'غير موجود (شغّل 008)' END);

-- ----------------------------------------------------------------------------
-- عرض النتيجة النهائية
-- ----------------------------------------------------------------------------
SELECT
    DB_NAME() AS [قاعدة البيانات],
    ScriptNo  AS [السكربت],
    CheckItem AS [بند الفحص],
    Status    AS [الحالة],
    Details   AS [التفاصيل]
FROM @Results
ORDER BY Seq;
