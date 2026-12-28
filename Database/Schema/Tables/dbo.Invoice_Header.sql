-- Table: [dbo].[Invoice_Header] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Invoice_Header', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Invoice_Header] (
    [Invoice_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Invoice_No] [nvarchar](50) NOT NULL,
    [Invoice_Date] [datetime] NULL CONSTRAINT [DF__Invoice_H__Invoi__753864A1] DEFAULT (getdate()),
    [Doc_Type_ID] [int] NOT NULL,
    [Cust_ID] [nvarchar](20) NOT NULL,
    [Supp_ID] [nvarchar](50) NULL,
    [Cur_ID] [int] NOT NULL,
    [Exchange_Rate] [decimal](18, 4) NULL CONSTRAINT [DF__Invoice_H__Excha__762C88DA] DEFAULT ((1.0000)),
    [Total_Before_Tax] [decimal](18, 2) NULL CONSTRAINT [DF__Invoice_H__Total__7720AD13] DEFAULT ((0.00)),
    [Tax_Amount] [decimal](18, 2) NULL CONSTRAINT [DF__Invoice_H__Tax_A__7814D14C] DEFAULT ((0.00)),
    [Net_Total] [decimal](18, 2) NULL CONSTRAINT [DF__Invoice_H__Net_T__7908F585] DEFAULT ((0.00)),
    [Notes] [nvarchar](MAX) NULL,
    [Is_Posted] [bit] NULL CONSTRAINT [DF__Invoice_H__Is_Po__79FD19BE] DEFAULT ((0)),
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Invoice_H__Creat__00FF1D08] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    CONSTRAINT [PK__Invoice___0DE60494B943A62E] PRIMARY KEY CLUSTERED ([Invoice_ID] ASC)
);
END;
GO
