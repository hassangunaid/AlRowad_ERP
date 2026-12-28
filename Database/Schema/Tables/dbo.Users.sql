-- Table: [dbo].[Users] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Users] (
    [User_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Username] [nvarchar](100) NOT NULL,
    [Password_Hash] [nvarchar](255) NOT NULL,
    [Full_Name] [nvarchar](250) NULL,
    [Is_Active] [bit] NOT NULL CONSTRAINT [DF__Users__Is_Active__795DFB40] DEFAULT ((1)),
    [Is_SuperAdmin] [bit] NOT NULL CONSTRAINT [DF__Users__Is_SuperA__7A521F79] DEFAULT ((0)),
    [Created_By] [int] NULL,
    [Created_At] [datetime] NOT NULL CONSTRAINT [DF__Users__Created_A__7B4643B2] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    CONSTRAINT [PK__Users__206D9190AC3091AF] PRIMARY KEY CLUSTERED ([User_ID] ASC),
    CONSTRAINT [UQ_Users_Username] UNIQUE NONCLUSTERED ([Username] ASC)
);
END;
GO
