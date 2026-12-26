-- =====================================================================
-- 002_Create_User_Permissions.sql (مسودة للمراجعة — لا يُنفّذ تلقائياً)
-- الغرض: تأسيس جدول الصلاحيات وجدول ربط صلاحيات المستخدمين لربطه
--        لاحقاً مع UserSession.HasPermission(...) وشاشة إدارة الصلاحيات.
-- ملاحظة: السكربت آمن وقابل لإعادة التشغيل (Idempotent).
--         المستخدم ذو Is_SuperAdmin = 1 يحتفظ بكامل الصلاحيات دائماً.
-- =====================================================================

IF OBJECT_ID(N'dbo.Permissions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Permissions
    (
        Permission_Code NVARCHAR(100) NOT NULL
            CONSTRAINT PK_Permissions PRIMARY KEY,
        Module_Name     NVARCHAR(100) NOT NULL,
        Display_Name    NVARCHAR(150) NOT NULL,
        Sort_Order      INT NOT NULL
            CONSTRAINT DF_Permissions_SortOrder DEFAULT (0),
        Is_Active       BIT NOT NULL
            CONSTRAINT DF_Permissions_IsActive DEFAULT (1)
    );
END
GO

IF OBJECT_ID(N'dbo.User_Permissions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.User_Permissions
    (
        User_ID         INT NOT NULL,
        Permission_Code NVARCHAR(100) NOT NULL,
        Can_View        BIT NOT NULL CONSTRAINT DF_UserPerm_View   DEFAULT (0),
        Can_Add         BIT NOT NULL CONSTRAINT DF_UserPerm_Add    DEFAULT (0),
        Can_Edit        BIT NOT NULL CONSTRAINT DF_UserPerm_Edit   DEFAULT (0),
        Can_Delete      BIT NOT NULL CONSTRAINT DF_UserPerm_Delete DEFAULT (0),
        Can_Print       BIT NOT NULL CONSTRAINT DF_UserPerm_Print  DEFAULT (0),
        Updated_By      INT NULL,
        Updated_At      DATETIME NOT NULL CONSTRAINT DF_UserPerm_UpdatedAt DEFAULT (GETDATE()),
        CONSTRAINT PK_User_Permissions PRIMARY KEY (User_ID, Permission_Code),
        CONSTRAINT FK_User_Permissions_Users
            FOREIGN KEY (User_ID) REFERENCES dbo.Users(User_ID),
        CONSTRAINT FK_User_Permissions_Permissions
            FOREIGN KEY (Permission_Code) REFERENCES dbo.Permissions(Permission_Code)
    );
END
GO

-- بذر صلاحيات الشاشات الأساسية (قابل للتوسيع دون التأثير على السجلات القائمة)
DECLARE @Seed TABLE (Code NVARCHAR(100), ModuleName NVARCHAR(100), DisplayName NVARCHAR(150), SortOrder INT);
INSERT INTO @Seed (Code, ModuleName, DisplayName, SortOrder) VALUES
    (N'UnitsForm',                   N'إدارة النظام',           N'تهيئة الوحدات',            10),
    (N'Currencies',                  N'إدارة النظام',           N'تهيئة العملات',            20),
    (N'Frm_ThemeManager',            N'إدارة النظام',           N'إدارة الشاشات والثيمات',   30),
    (N'Frm_CompanyInfo',             N'إدارة النظام',           N'بيانات المؤسسة',           40),
    (N'FrmBackupSettings',           N'إدارة النظام',           N'النسخ الاحتياطي',          50),
    (N'Frm_Users',                   N'إدارة النظام',           N'بيانات المستخدمين',        60),
    (N'Frm_OpeningBalances',         N'إدارة الحسابات',         N'الأرصدة الافتتاحية',       110),
    (N'AccountsForm',                N'إدارة الحسابات',         N'دليل الحسابات',            120),
    (N'ReceiptVoucher',              N'إدارة الحسابات',         N'سند قبض',                  130),
    (N'PaymentVoucher',              N'إدارة الحسابات',         N'سند صرف',                  140),
    (N'Frm_AccountStatement',        N'إدارة الحسابات',         N'تقرير كشف حساب',           150),
    (N'Frm_QuickAccountReview',      N'إدارة الحسابات',         N'شاشة التدخل السريع',       160),
    (N'Customers',                   N'المبيعات والمشتريات',    N'بيانات العملاء',           210),
    (N'Suppliers',                   N'المبيعات والمشتريات',    N'بيانات الموردين',          220),
    (N'Items',                       N'المخازن',                N'بيانات الأصناف',           310),
    (N'AgencySettingsForm',          N'نظام إدارة الوكلاء',     N'إعدادات نظام الوكلاء',     410),
    (N'DriverForm',                  N'نظام إدارة الوكلاء',     N'بيانات السائقين',          420),
    (N'ShipmentReceiptForm',         N'نظام إدارة الوكلاء',     N'بيانات الحمولة',           430),
    (N'ShipmentEvaluationForm',      N'نظام إدارة الوكلاء',     N'تقييم الحمولات',           440),
    (N'FarmerInvoiceForm',           N'نظام إدارة الوكلاء',     N'فاتورة المزارع/الشراء',    450),
    (N'Frm_MarketerOperationsReport',N'نظام إدارة الوكلاء',     N'تقارير الحمولات',          460);

INSERT INTO dbo.Permissions (Permission_Code, Module_Name, Display_Name, Sort_Order, Is_Active)
SELECT s.Code, s.ModuleName, s.DisplayName, s.SortOrder, 1
FROM @Seed s
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Permissions p WHERE p.Permission_Code = s.Code
);
GO
