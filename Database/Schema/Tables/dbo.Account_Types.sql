-- Table: [dbo].[Account_Types] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Account_Types', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Account_Types] (
    [Type_ID] [int] NOT NULL,
    [Type_Name] [nvarchar](50) NOT NULL,
    CONSTRAINT [PK__Account___FE90DDFE8A567109] PRIMARY KEY CLUSTERED ([Type_ID] ASC)
);
END;
GO
