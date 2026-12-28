-- Table: [dbo].[Auction_Buyer_Invoices_Header] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Auction_Buyer_Invoices_Header', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Auction_Buyer_Invoices_Header] (
    [Invoice_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Invoice_Code] [nvarchar](30) NOT NULL,
    [Invoice_Date] [datetime] NOT NULL CONSTRAINT [DF__Auction_B__Invoi__54817C4C] DEFAULT (getdate()),
    [Buyer_ID] [nvarchar](20) NOT NULL,
    [Total_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_B__Total__5575A085] DEFAULT ((0.00)),
    [Commission_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_B__Commi__5669C4BE] DEFAULT ((0.00)),
    [Extra_Charges] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_B__Extra__575DE8F7] DEFAULT ((0.00)),
    [Final_Net_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_B__Final__58520D30] DEFAULT ((0.00)),
    [Ledger_Journal_ID] [int] NULL,
    [Notes] [nvarchar](300) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Auction_B__Creat__59463169] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF_BuyerInv_IsDeleted] DEFAULT ((0)),
    [RowVersion] rowversion NOT NULL,
    CONSTRAINT [PK__Auction___0DE60494E7D0BAB9] PRIMARY KEY CLUSTERED ([Invoice_ID] ASC),
    CONSTRAINT [UQ__Auction___0DF7CC155E7C33B3] UNIQUE NONCLUSTERED ([Invoice_Code] ASC)
);
END;
GO
