-- ============================================================================
-- 007_Add_Auction_Zakat_Column.sql
-- الغرض: إضافة أعمدة الزكاة على سطور فاتورة الحراج الفوري (Zakat_Amount)
--        ورأس فاتورة الحراج (Total_Zakat_Amount) بحيث تُحسب الزكاة على السطر
--        ويكون الخصم الإضافي على مستوى كل الحراج (الرأس).
-- آمن للتنفيذ المتكرر (Idempotent).
-- ============================================================================

SET NOCOUNT ON;
GO

IF OBJECT_ID(N'dbo.Auction_Sales_Details', N'U') IS NOT NULL
BEGIN
    IF COL_LENGTH(N'dbo.Auction_Sales_Details', N'Zakat_Amount') IS NULL
    BEGIN
        ALTER TABLE [dbo].[Auction_Sales_Details]
            ADD [Zakat_Amount] DECIMAL(18, 4) NOT NULL CONSTRAINT [DF_Auction_Details_Zakat] DEFAULT ((0));
        PRINT N'OK: تم إضافة العمود Zakat_Amount إلى dbo.Auction_Sales_Details.';
    END
END
GO

IF OBJECT_ID(N'dbo.Auction_Receipt_Headers', N'U') IS NOT NULL
BEGIN
    IF COL_LENGTH(N'dbo.Auction_Receipt_Headers', N'Total_Zakat_Amount') IS NULL
    BEGIN
        ALTER TABLE [dbo].[Auction_Receipt_Headers]
            ADD [Total_Zakat_Amount] DECIMAL(18, 4) NOT NULL CONSTRAINT [DF_Auction_Headers_Total_Zakat] DEFAULT ((0));
        PRINT N'OK: تم إضافة العمود Total_Zakat_Amount إلى dbo.Auction_Receipt_Headers.';
    END
END
GO
