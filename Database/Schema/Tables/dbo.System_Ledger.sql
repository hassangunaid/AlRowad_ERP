-- Table: [dbo].[System_Ledger] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.System_Ledger', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[System_Ledger] (
    [Ledger_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Doc_Type_ID] [int] NULL,
    [Doc_ID] [int] NULL,
    [Acc_ID] [nvarchar](100) NULL,
    [Debit_Local] [decimal](18, 2) NULL,
    [Credit_Local] [decimal](18, 2) NULL,
    [Currency_ID] [int] NULL,
    [Amount_Foreign] [decimal](18, 2) NULL,
    [Exchange_Rate] [decimal](18, 6) NULL,
    [Post_Date] [datetime] NULL CONSTRAINT [DF__System_Le__Post___125EB334] DEFAULT (getdate()),
    [Notes] [nvarchar](500) NULL,
    [Source_Doc_No] [nvarchar](50) NULL,
    CONSTRAINT [PK__System_L__16FE93F0D37AA64F] PRIMARY KEY CLUSTERED ([Ledger_ID] ASC)
);
END;
GO
