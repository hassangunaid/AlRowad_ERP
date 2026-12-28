-- Table: [dbo].[Cash_Voucher_Details] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Cash_Voucher_Details', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Cash_Voucher_Details] (
    [Detail_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Voucher_ID] [int] NOT NULL,
    [Acc_ID] [nvarchar](100) NOT NULL,
    [Amount_Debit] [decimal](18, 2) NULL CONSTRAINT [DF__Payment_V__Amoun__0ABD916C] DEFAULT ((0)),
    [Amount_Credit] [decimal](18, 2) NULL CONSTRAINT [DF__Payment_V__Amoun__0BB1B5A5] DEFAULT ((0)),
    [Currency_ID] [int] NOT NULL,
    [Exchange_Rate] [decimal](18, 6) NULL CONSTRAINT [DF__Payment_V__Excha__0CA5D9DE] DEFAULT ((1)),
    [Notes] [nvarchar](250) NULL,
    [Amount_Foreign] [decimal](18, 2) NULL,
    CONSTRAINT [PK__Payment___473083312941032D] PRIMARY KEY CLUSTERED ([Detail_ID] ASC)
);
END;
GO
