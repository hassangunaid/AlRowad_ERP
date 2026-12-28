-- Table: [dbo].[Cash_Vouchers] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Cash_Vouchers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Cash_Vouchers] (
    [Voucher_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Voucher_No] [nvarchar](50) NOT NULL,
    [Voucher_Date] [datetime] NULL CONSTRAINT [DF__Payment_V__Vouch__0662F0A3] DEFAULT (getdate()),
    [Doc_Type_ID] [int] NOT NULL,
    [Box_Acc_ID] [nvarchar](200) NOT NULL,
    [Amount] [decimal](18, 2) NOT NULL,
    [Cur_ID] [int] NOT NULL,
    [Exchange_Rate] [decimal](18, 4) NULL CONSTRAINT [DF__Payment_V__Excha__075714DC] DEFAULT ((1.0000)),
    [Notes] [nvarchar](500) NULL,
    [Is_Posted] [bit] NULL CONSTRAINT [DF__Payment_V__Is_Po__084B3915] DEFAULT ((0)),
    [Cost_Center_ID] [int] NULL,
    [Ledger_Entry_ID] [int] NULL,
    [Amount_Foreign] [decimal](18, 2) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Cash_Vouc__Creat__000AF8CF] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    [Source_Screen] [nvarchar](100) NOT NULL CONSTRAINT [DF_Cash_Vouchers_Source_Screen] DEFAULT (N'شاشة السندات'),
    CONSTRAINT [PK__Payment___D753929C64000E75] PRIMARY KEY CLUSTERED ([Voucher_ID] ASC),
    CONSTRAINT [UQ_Voucher_No_DocType] UNIQUE NONCLUSTERED ([Voucher_No] ASC, [Doc_Type_ID] ASC)
);
END;
GO
