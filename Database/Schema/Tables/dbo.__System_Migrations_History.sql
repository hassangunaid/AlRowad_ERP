-- Table: [dbo].[__System_Migrations_History] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.__System_Migrations_History', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[__System_Migrations_History] (
    [MigrationId] [nvarchar](150) NOT NULL,
    [AppliedAt] [datetime] NULL CONSTRAINT [DF____System___Appli__58BC2184] DEFAULT (getdate()),
    [AppliedStatus] [nvarchar](50) NOT NULL,
    CONSTRAINT [PK____System__E5D3573BB482C4E5] PRIMARY KEY CLUSTERED ([MigrationId] ASC)
);
END;
GO
