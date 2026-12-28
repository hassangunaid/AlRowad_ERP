-- Table: [dbo].[Cost_Centers] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Cost_Centers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Cost_Centers] (
    [Cost_Center_ID] [int] NOT NULL,
    [Cost_Center_Name] [nvarchar](100) NOT NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Cost_Cent__Creat__0A888742] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    CONSTRAINT [PK__Cost_Cen__F37178BC9B6C18AC] PRIMARY KEY CLUSTERED ([Cost_Center_ID] ASC)
);
END;
GO
