-- Table: [dbo].[Sys_Themes] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Sys_Themes', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Sys_Themes] (
    [ThemeID] [int] IDENTITY(1, 1) NOT NULL,
    [ThemeName] [nvarchar](150) NOT NULL,
    [Is_Default] [bit] NOT NULL CONSTRAINT [DF_Sys_Themes_IsDefault] DEFAULT ((0)),
    [Is_Active] [bit] NOT NULL CONSTRAINT [DF_Sys_Themes_IsActive] DEFAULT ((1)),
    [Is_Predefined] [bit] NOT NULL CONSTRAINT [DF_Sys_Themes_IsPredefined] DEFAULT ((0)),
    CONSTRAINT [PK_Sys_Themes] PRIMARY KEY CLUSTERED ([ThemeID] ASC)
);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Sys_Themes_SingleDefault' AND object_id = OBJECT_ID(N'dbo.Sys_Themes'))
    CREATE UNIQUE NONCLUSTERED INDEX [UX_Sys_Themes_SingleDefault] ON [dbo].[Sys_Themes] ([Is_Default] ASC) WHERE ([Is_Default]=(1));
GO
