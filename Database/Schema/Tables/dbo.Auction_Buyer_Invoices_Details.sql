-- Table: [dbo].[Auction_Buyer_Invoices_Details] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Auction_Buyer_Invoices_Details', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Auction_Buyer_Invoices_Details] (
    [Detail_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Invoice_ID] [int] NOT NULL,
    [Source_Auction_Detail_ID] [int] NOT NULL,
    [Source_Receipt_ID] [int] NOT NULL,
    [Item_ID] [int] NOT NULL,
    [Unit_ID] [int] NOT NULL,
    [Quantity] [decimal](18, 4) NOT NULL,
    [Unit_Price] [decimal](18, 4) NOT NULL,
    [Total_Amount] [decimal](18, 4) NOT NULL,
    [Farmer_ID] [nvarchar](50) NOT NULL,
    CONSTRAINT [PK__Auction___4730833183DBA0FF] PRIMARY KEY CLUSTERED ([Detail_ID] ASC)
);
END;
GO
