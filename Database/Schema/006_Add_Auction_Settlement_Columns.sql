-- ============================================================================
-- 006_Add_Auction_Settlement_Columns.sql
-- ترحيل آمن وقابل لإعادة التشغيل (Idempotent) لدعم مسارَي الوكيل الوسيط (الحراجات):
--   • الوضع الافتراضي AGGREGATED: قيد محاسبي واحد متوازن عند «تجميع الحراجات»
--   • الوضع المنفصل SEPARATE: قيد تسوية المزارع في الرأس + قيد المشتري عبر حساب وسيط
-- لا يحذف أي بيانات ولا يمس أي جدول قائم خارج الأعمدة المضافة.
-- ============================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- 1) عمود القيد المحاسبي ووضع التسوية في رأس استلام/بيع الحراج
IF OBJECT_ID(N'dbo.Auction_Receipt_Headers', N'U') IS NOT NULL
BEGIN
    IF COL_LENGTH(N'dbo.Auction_Receipt_Headers', N'Ledger_Journal_ID') IS NULL
    BEGIN
        ALTER TABLE [dbo].[Auction_Receipt_Headers] ADD [Ledger_Journal_ID] INT NULL;
        PRINT N'OK: تم إضافة Ledger_Journal_ID إلى dbo.Auction_Receipt_Headers.';
    END

    IF COL_LENGTH(N'dbo.Auction_Receipt_Headers', N'Settlement_Mode') IS NULL
    BEGIN
        ALTER TABLE [dbo].[Auction_Receipt_Headers]
            ADD [Settlement_Mode] NVARCHAR(20) NOT NULL
            CONSTRAINT [DF_AuctionReceipt_SettlementMode] DEFAULT (N'AGGREGATED');
        PRINT N'OK: تم إضافة Settlement_Mode إلى dbo.Auction_Receipt_Headers.';
    END

    IF OBJECT_ID(N'dbo.FK_AuctionReceipt_Journal', N'F') IS NULL
       AND OBJECT_ID(N'dbo.Journal_Entries', N'U') IS NOT NULL
    BEGIN
        ALTER TABLE [dbo].[Auction_Receipt_Headers] WITH CHECK
            ADD CONSTRAINT [FK_AuctionReceipt_Journal]
            FOREIGN KEY ([Ledger_Journal_ID]) REFERENCES [dbo].[Journal_Entries] ([Journal_ID]);
        PRINT N'OK: تم إضافة العلاقة FK_AuctionReceipt_Journal.';
    END
END

-- 2) حساب وسيط الحراجات (يُستخدم فقط عند تفعيل الوضع المنفصل SEPARATE)
IF OBJECT_ID(N'dbo.Agency_Settings', N'U') IS NOT NULL
BEGIN
    IF COL_LENGTH(N'dbo.Agency_Settings', N'Auction_Clearing_Acc_ID') IS NULL
    BEGIN
        ALTER TABLE [dbo].[Agency_Settings] ADD [Auction_Clearing_Acc_ID] NVARCHAR(100) NULL;
        PRINT N'OK: تم إضافة Auction_Clearing_Acc_ID إلى dbo.Agency_Settings.';
    END
END

COMMIT TRANSACTION;
GO
