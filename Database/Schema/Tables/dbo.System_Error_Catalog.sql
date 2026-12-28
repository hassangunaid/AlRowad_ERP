-- Table: [dbo].[System_Error_Catalog] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.System_Error_Catalog', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[System_Error_Catalog] (
    [Error_Code] [nvarchar](30) NOT NULL,
    [Category] [nvarchar](60) NOT NULL,
    [Friendly_Message] [nvarchar](300) NOT NULL,
    [Support_Hint] [nvarchar](300) NULL,
    [Technical_Note] [nvarchar](300) NULL,
    [Is_Active] [bit] NOT NULL CONSTRAINT [DF_ErrorCatalog_IsActive] DEFAULT ((1)),
    CONSTRAINT [PK_System_Error_Catalog] PRIMARY KEY CLUSTERED ([Error_Code] ASC)
);
END;
GO
