-- Table: [dbo].[Stores] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Stores', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Stores] (
    [Store_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Store_Name] [nvarchar](100) NOT NULL,
    [Store_Location] [nvarchar](200) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Stores__Created___08A03ED0] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF__Stores__Is_Delet__5B988E2F] DEFAULT ((0)),
    CONSTRAINT [PK__Stores__A0F15B0120DDEBF8] PRIMARY KEY CLUSTERED ([Store_ID] ASC)
);
END;
GO
