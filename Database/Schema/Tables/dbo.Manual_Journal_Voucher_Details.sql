-- Table: [dbo].[Manual_Journal_Voucher_Details] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Manual_Journal_Voucher_Details', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Manual_Journal_Voucher_Details] (
    [Voucher_Detail_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Voucher_ID] [int] NOT NULL,
    [Acc_ID] [nvarchar](100) NOT NULL,
    [Debit] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Manual_Jo__Debit__34B3CB38] DEFAULT ((0)),
    [Credit] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Manual_Jo__Credi__35A7EF71] DEFAULT ((0)),
    [Cur_ID] [int] NOT NULL,
    [Exchange_Rate] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Manual_Jo__Excha__369C13AA] DEFAULT ((1.0000)),
    [Foreign_Debit] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Manual_Jo__Forei__379037E3] DEFAULT ((0)),
    [Foreign_Credit] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Manual_Jo__Forei__38845C1C] DEFAULT ((0)),
    [Description] [nvarchar](250) NULL,
    CONSTRAINT [PK_Manual_Journal_Voucher_Details] PRIMARY KEY CLUSTERED ([Voucher_Detail_ID] ASC)
);
END;
GO
