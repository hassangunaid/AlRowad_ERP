-- Table: [dbo].[Customers] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Customers] (
    [Cust_ID] [nvarchar](20) NOT NULL,
    [Cust_Name] [nvarchar](250) NOT NULL,
    [Cust_Phone] [nvarchar](20) NULL,
    [Cust_Address] [nvarchar](500) NULL,
    [Acc_ID] [nvarchar](100) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Customers__Creat__03DB89B3] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF__Customers__Is_De__42CCE065] DEFAULT ((0)),
    [Deleted_By] [int] NULL,
    [Deleted_At] [datetime] NULL,
    [Is_Auction_Buyer] [bit] NOT NULL CONSTRAINT [DF_Customers_IsAuctionBuyer] DEFAULT ((0)),
    [Buyer_Commission_Rate] [decimal](5, 2) NULL CONSTRAINT [DF_Customers_BuyerComm] DEFAULT ((0.00)),
    CONSTRAINT [PK_Customers_cust_ID] PRIMARY KEY CLUSTERED ([Cust_ID] ASC)
);
END;
GO
