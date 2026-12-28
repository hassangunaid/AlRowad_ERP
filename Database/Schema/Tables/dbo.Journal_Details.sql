-- Table: [dbo].[Journal_Details] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Journal_Details', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Journal_Details] (
    [Journal_Detail_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Journal_ID] [int] NOT NULL,
    [Acc_ID] [nvarchar](100) NOT NULL,
    [Debit] [decimal](18, 2) NULL CONSTRAINT [DF__Journal_D__Debit__6F7F8B4B] DEFAULT ((0.00)),
    [Credit] [decimal](18, 2) NULL CONSTRAINT [DF__Journal_D__Credi__7073AF84] DEFAULT ((0.00)),
    [Description] [nvarchar](250) NULL,
    [Cur_ID] [int] NULL,
    [Exchange_Rate] [decimal](18, 4) NULL CONSTRAINT [DF__Journal_D__Excha__2A363CC5] DEFAULT ((1.0000)),
    [Foreign_Debit] [decimal](18, 4) NULL CONSTRAINT [DF__Journal_D__Forei__2B2A60FE] DEFAULT ((0)),
    [Foreign_Credit] [decimal](18, 4) NULL CONSTRAINT [DF__Journal_D__Forei__2C1E8537] DEFAULT ((0)),
    CONSTRAINT [PK__Journal___BADFEF5D69015E13] PRIMARY KEY CLUSTERED ([Journal_Detail_ID] ASC)
);
END;
GO
