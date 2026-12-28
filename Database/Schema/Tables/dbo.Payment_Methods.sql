-- Table: [dbo].[Payment_Methods] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Payment_Methods', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Payment_Methods] (
    [Method_ID] [int] NOT NULL,
    [Method_Name] [nvarchar](50) NOT NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Payment_M__Creat__0C70CFB4] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF__Payment_M__Is_De__5D80D6A1] DEFAULT ((0)),
    CONSTRAINT [PK__Payment___FB48B3C433EF32AF] PRIMARY KEY CLUSTERED ([Method_ID] ASC)
);
END;
GO
