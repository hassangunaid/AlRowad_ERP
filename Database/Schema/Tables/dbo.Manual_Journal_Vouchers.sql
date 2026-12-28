-- Table: [dbo].[Manual_Journal_Vouchers] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Manual_Journal_Vouchers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Manual_Journal_Vouchers] (
    [Voucher_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Voucher_No] [nvarchar](50) NOT NULL,
    [Voucher_Date] [datetime] NOT NULL,
    [Notes] [nvarchar](500) NULL,
    [Is_Posted] [bit] NOT NULL CONSTRAINT [DF__Manual_Jo__Is_Po__31D75E8D] DEFAULT ((1)),
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Manual_Jo__Creat__02E7657A] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    CONSTRAINT [PK_Manual_Journal_Vouchers] PRIMARY KEY CLUSTERED ([Voucher_ID] ASC)
);
END;
GO
