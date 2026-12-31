-- ============================================================================
-- 008_Create_SystemInfo_And_Favorites.sql
-- إنشاء جدول معلومات النظام والإصدار (System_Info)
-- وجدول شاشات المفضلة للمستخدمين (User_Favorite_Screens)
-- آمن لإعادة التشغيل (Idempotent).
-- ============================================================================
SET NOCOUNT ON;

IF OBJECT_ID(N'dbo.System_Info', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.System_Info
    (
        Info_ID         INT            NOT NULL IDENTITY(1, 1) PRIMARY KEY,
        System_Name_Ar  NVARCHAR(150)  NOT NULL,
        System_Name_En  NVARCHAR(150)  NOT NULL,
        Version_Number  NVARCHAR(40)   NOT NULL,
        Release_Date    DATE           NOT NULL,
        Vendor_Name     NVARCHAR(150)  NOT NULL,
        Support_Phone   NVARCHAR(60)   NULL,
        Support_Email   NVARCHAR(120)  NULL,
        License_Info    NVARCHAR(200)  NULL,
        Release_Notes   NVARCHAR(500)  NULL,
        Updated_At      DATETIME       NOT NULL DEFAULT(GETDATE())
    );
END;

IF NOT EXISTS (SELECT 1 FROM dbo.System_Info)
BEGIN
    INSERT INTO dbo.System_Info
        (System_Name_Ar, System_Name_En, Version_Number, Release_Date, Vendor_Name, Support_Phone, Support_Email, License_Info, Release_Notes)
    VALUES
        (
            N'نظام الرواد المتكامل لإدارة الوكالات والمحاسبة',
            N'AlRowad ERP System',
            N'2026.12.1',
            '2026-12-31',
            N'تقنية الشرق للأنظمة المحاسبية',
            N'+967-000-000-000',
            N'support@alrowad-erp.local',
            N'نسخة إنتاجية مرخصة — إدارة الوكيل المسوّق والوكيل الوسيط والحسابات',
            N'تحديث واجهة الأونكس الرئيسية + المفضلة + التنبيهات الرقابية + تقارير الحراجات (RPT15–RPT18)'
        );
END;

IF OBJECT_ID(N'dbo.User_Favorite_Screens', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.User_Favorite_Screens
    (
        Favorite_ID      INT            NOT NULL IDENTITY(1, 1) PRIMARY KEY,
        User_ID          INT            NOT NULL,
        Permission_Code  NVARCHAR(100)  NOT NULL,
        Sort_Order       INT            NOT NULL DEFAULT(100),
        Created_At       DATETIME       NOT NULL DEFAULT(GETDATE()),
        CONSTRAINT FK_UserFavorites_Users FOREIGN KEY (User_ID) REFERENCES dbo.Users(User_ID) ON DELETE CASCADE,
        CONSTRAINT UQ_User_Favorite_Screens UNIQUE (User_ID, Permission_Code)
    );
END;
GO
