-- Table: [dbo].[Account_Natures] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Account_Natures', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Account_Natures] (
    [Nature_ID] [int] NOT NULL,
    [Nature_Name] [nvarchar](50) NOT NULL,
    CONSTRAINT [PK__Account___2764B7EDC2842B86] PRIMARY KEY CLUSTERED ([Nature_ID] ASC)
);
END;
GO
