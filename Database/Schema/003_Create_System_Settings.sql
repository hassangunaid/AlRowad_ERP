-- =====================================================================
-- 003_Create_System_Settings.sql
-- الغرض: تأسيس جدول متغيرات الإدارات الموحد (dbo.System_Settings)
--        للتحكم الكامل بعدد الخانات العشرية ومتغيرات كل إدارة مستقبلاً
--        (الحسابات، المبيعات، المخازن، المشتريات، الوكلاء) دون الحاجة
--        لإضافة جداول جديدة مع كل متغير.
-- ملاحظة: السكربت آمن وقابل لإعادة التشغيل (Idempotent).
--         شغّله على AlRowad_ERP_Dev أولاً ثم AlRowad_ERP_Prod.
-- =====================================================================

IF OBJECT_ID(N'dbo.System_Settings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.System_Settings
    (
        Setting_Key   NVARCHAR(100) NOT NULL
            CONSTRAINT PK_System_Settings PRIMARY KEY,
        Module_Key    NVARCHAR(50)  NOT NULL,
        Setting_Value NVARCHAR(500) NULL,
        Value_Type    NVARCHAR(20)  NOT NULL
            CONSTRAINT DF_System_Settings_ValueType DEFAULT (N'STRING'),
        Display_Name  NVARCHAR(150) NOT NULL,
        Description   NVARCHAR(300) NULL,
        Updated_By    INT NULL,
        Updated_At    DATETIME NOT NULL
            CONSTRAINT DF_System_Settings_UpdatedAt DEFAULT (GETDATE())
    );

    CREATE INDEX IX_System_Settings_Module_Key ON dbo.System_Settings (Module_Key);
END
GO

DECLARE @Seed TABLE
(
    SettingKey   NVARCHAR(100),
    ModuleKey    NVARCHAR(50),
    SettingValue NVARCHAR(500),
    ValueType    NVARCHAR(20),
    DisplayName  NVARCHAR(150),
    Description  NVARCHAR(300)
);

INSERT INTO @Seed VALUES
    (N'Accounting.Decimals',             N'Accounting', N'2', N'INT', N'خانات المبالغ المحاسبية',      N'عدد الأرقام بعد الفاصلة العشرية للمبالغ (السندات، القيود، كشوفات الحساب)'),
    (N'Accounting.ExchangeRateDecimals', N'Accounting', N'4', N'INT', N'خانات أسعار الصرف',             N'عدد الأرقام بعد الفاصلة العشرية لسعر الصرف بين العملات'),
    (N'Sales.PriceDecimals',             N'Sales',      N'2', N'INT', N'خانات أسعار البيع',             N'عدد الأرقام بعد الفاصلة العشرية لأسعار البيع في الفواتير'),
    (N'Sales.QuantityDecimals',          N'Sales',      N'2', N'INT', N'خانات كميات المبيعات',          N'عدد الأرقام بعد الفاصلة العشرية لكميات المبيعات'),
    (N'Sales.DiscountDecimals',          N'Sales',      N'2', N'INT', N'خانات الخصومات والنسب',         N'عدد الأرقام بعد الفاصلة العشرية للخصومات والضرائب'),
    (N'Inventory.PriceDecimals',         N'Inventory',  N'2', N'INT', N'خانات أسعار الأصناف المخزنية',  N'عدد الأرقام بعد الفاصلة العشرية لأسعار التكلفة والأصناف'),
    (N'Inventory.QuantityDecimals',      N'Inventory',  N'2', N'INT', N'خانات الكميات المخزنية',        N'عدد الأرقام بعد الفاصلة العشرية للأرصدة والكميات المخزنية');

INSERT INTO dbo.System_Settings (Setting_Key, Module_Key, Setting_Value, Value_Type, Display_Name, Description, Updated_At)
SELECT s.SettingKey, s.ModuleKey, s.SettingValue, s.ValueType, s.DisplayName, s.Description, GETDATE()
FROM @Seed s
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.System_Settings t WHERE t.Setting_Key = s.SettingKey
);
GO
