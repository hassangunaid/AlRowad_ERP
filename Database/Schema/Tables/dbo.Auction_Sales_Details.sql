-- Table: [dbo].[Auction_Sales_Details] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Auction_Sales_Details', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Auction_Sales_Details] (
    [Detail_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Receipt_ID] [int] NOT NULL,
    [Item_ID] [int] NOT NULL,
    [Unit_ID] [int] NOT NULL,
    [Buyer_ID] [nvarchar](20) NOT NULL,
    [Quantity] [decimal](18, 4) NOT NULL,
    [Unit_Price] [decimal](18, 4) NOT NULL,
    [Total_Amount] AS ([Quantity]*[Unit_Price]) PERSISTED,
    [Commission_Rate] [decimal](5, 2) NOT NULL CONSTRAINT [DF__Auction_S__Commi__4727812E] DEFAULT ((0.00)),
    [Commission_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_S__Commi__481BA567] DEFAULT ((0.00)),
    [Handling_Fee] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_S__Handl__490FC9A0] DEFAULT ((0.00)),
    [Net_To_Farmer] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_S__Net_T__4A03EDD9] DEFAULT ((0.00)),
    [Is_Settled_To_Farmer] [bit] NOT NULL CONSTRAINT [DF__Auction_S__Is_Se__4AF81212] DEFAULT ((0)),
    [Is_Billed_To_Buyer] [bit] NOT NULL CONSTRAINT [DF__Auction_S__Is_Bi__4BEC364B] DEFAULT ((0)),
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Auction_S__Creat__4CE05A84] DEFAULT (getdate()),
    [Buyer_Invoice_ID] [int] NULL,
    [Zakat_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF_Auction_Details_Zakat] DEFAULT ((0)),
    CONSTRAINT [PK__Auction___473083317265A80A] PRIMARY KEY CLUSTERED ([Detail_ID] ASC)
);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AuctionSales_ReceiptID' AND object_id = OBJECT_ID(N'dbo.Auction_Sales_Details'))
    CREATE NONCLUSTERED INDEX [IX_AuctionSales_ReceiptID] ON [dbo].[Auction_Sales_Details] ([Receipt_ID] ASC);
GO
