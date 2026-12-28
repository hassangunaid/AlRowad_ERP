-- Table: [dbo].[Sys_Theme_Tokens] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Sys_Theme_Tokens', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Sys_Theme_Tokens] (
    [TokenID] [int] IDENTITY(1, 1) NOT NULL,
    [ThemeID] [int] NOT NULL,
    [TokenKey] [nvarchar](100) NOT NULL,
    [TokenValue] [nvarchar](500) NULL,
    CONSTRAINT [PK_Sys_Theme_Tokens] PRIMARY KEY CLUSTERED ([TokenID] ASC),
    CONSTRAINT [UQ_Sys_Theme_Tokens_ThemeID_TokenKey] UNIQUE NONCLUSTERED ([ThemeID] ASC, [TokenKey] ASC)
);
END;
GO
