-- Table: [dbo].[Sys_User_Themes] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Sys_User_Themes', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Sys_User_Themes] (
    [User_ID] [int] NOT NULL,
    [ThemeID] [int] NOT NULL,
    [Updated_At] [datetime] NOT NULL CONSTRAINT [DF_Sys_User_Themes_UpdatedAt] DEFAULT (getdate()),
    CONSTRAINT [PK_Sys_User_Themes] PRIMARY KEY CLUSTERED ([User_ID] ASC)
);
END;
GO
