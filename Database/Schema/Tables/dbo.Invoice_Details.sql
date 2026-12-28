-- Table: [dbo].[Invoice_Details] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Invoice_Details', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Invoice_Details] (
    [Invoice_Detail_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Invoice_ID] [int] NOT NULL,
    [Item_ID] [int] NOT NULL,
    [Store_ID] [int] NOT NULL,
    [Unit_ID] [int] NOT NULL,
    [Quantity] [decimal](18, 4) NOT NULL,
    [Price] [decimal](18, 2) NOT NULL,
    [Total_Line] [decimal](18, 2) NOT NULL,
    CONSTRAINT [PK__Invoice___A0B1FB2BF6C7F4C5] PRIMARY KEY CLUSTERED ([Invoice_Detail_ID] ASC)
);
END;
GO
