-- Table: [dbo].[Company_Info] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Company_Info', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Company_Info] (
    [Company_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Company_Name_Ar] [nvarchar](250) NOT NULL,
    [Company_Name_En] [nvarchar](250) NULL,
    [Tax_Number] [nvarchar](50) NULL,
    [Commercial_Record] [nvarchar](50) NULL,
    [Address] [nvarchar](500) NULL,
    [Phone] [nvarchar](50) NULL,
    [Email] [nvarchar](100) NULL,
    [Logo] [varbinary](MAX) NULL,
    [Company_Activity_Desc] [nvarchar](500) NULL,
    CONSTRAINT [PK__Company___5F5D1932D2D7EA7A] PRIMARY KEY CLUSTERED ([Company_ID] ASC)
);
END;
GO
