-- Table: [dbo].[Item_Balances] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Item_Balances', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Item_Balances] (
    [Balance_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Item_ID] [int] NOT NULL,
    [Store_ID] [int] NOT NULL,
    [Quantity] [decimal](18, 4) NULL CONSTRAINT [DF__Item_Bala__Quant__51300E55] DEFAULT ((0.0)),
    CONSTRAINT [PK__Item_Bal__853A3157E7268E0D] PRIMARY KEY CLUSTERED ([Balance_ID] ASC)
);
END;
GO
