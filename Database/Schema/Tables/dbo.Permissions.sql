-- Table: [dbo].[Permissions] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Permissions', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Permissions] (
    [Permission_Code] [nvarchar](100) NOT NULL,
    [Module_Name] [nvarchar](100) NOT NULL,
    [Display_Name] [nvarchar](150) NOT NULL,
    [Sort_Order] [int] NOT NULL CONSTRAINT [DF_Permissions_SortOrder] DEFAULT ((0)),
    [Is_Active] [bit] NOT NULL CONSTRAINT [DF_Permissions_IsActive] DEFAULT ((1)),
    CONSTRAINT [PK_Permissions] PRIMARY KEY CLUSTERED ([Permission_Code] ASC)
);
END;
GO
