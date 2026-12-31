-- Table: [dbo].[Auction_Receipt_Headers] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Auction_Receipt_Headers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Auction_Receipt_Headers] (
    [Receipt_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Receipt_Code] [nvarchar](30) NOT NULL,
    [Receipt_Date] [datetime] NOT NULL CONSTRAINT [DF__Auction_R__Recei__4C214075] DEFAULT (getdate()),
    [Farmer_ID] [nvarchar](50) NOT NULL,
    [Vehicle_Number] [nvarchar](50) NULL,
    [Driver_Name] [nvarchar](120) NULL,
    [Is_Settled] [bit] NOT NULL CONSTRAINT [DF_AuctionReceipt_IsSettled] DEFAULT ((0)),
    [Total_Gross_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_R__Total__4E0988E7] DEFAULT ((0.00)),
    [Total_Commission_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_R__Total__4EFDAD20] DEFAULT ((0.00)),
    [Total_Handling_Fee] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_R__Total__4FF1D159] DEFAULT ((0.00)),
    [Net_Payable_To_Farmer] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_R__Net_P__50E5F592] DEFAULT ((0.00)),
    [Notes] [nvarchar](300) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Auction_R__Creat__51DA19CB] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF_AuctionReceipt_IsDeleted] DEFAULT ((0)),
    [RowVersion] rowversion NOT NULL,
    [Ledger_Journal_ID] [int] NULL,
    [Settlement_Mode] [nvarchar](20) NOT NULL CONSTRAINT [DF_AuctionReceipt_SettlementMode] DEFAULT (N'AGGREGATED'),
    [Total_Zakat_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF_Auction_Headers_Total_Zakat] DEFAULT ((0)),
    CONSTRAINT [PK__Auction___38B787CC9821F9FA] PRIMARY KEY CLUSTERED ([Receipt_ID] ASC),
    CONSTRAINT [UQ__Auction___A7C4C0E230CE19B2] UNIQUE NONCLUSTERED ([Receipt_Code] ASC)
);
END;
GO
