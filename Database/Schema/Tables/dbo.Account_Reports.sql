-- Table: [dbo].[Account_Reports] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Account_Reports', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Account_Reports] (
    [Report_ID] [int] NOT NULL,
    [Report_Name] [nvarchar](50) NOT NULL,
    CONSTRAINT [PK__Account___30FA9DB1DC3E188E] PRIMARY KEY CLUSTERED ([Report_ID] ASC)
);
END;
GO
