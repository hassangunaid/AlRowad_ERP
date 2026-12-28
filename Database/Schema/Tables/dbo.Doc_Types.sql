-- Table: [dbo].[Doc_Types] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Doc_Types', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Doc_Types] (
    [Doc_Type_ID] [int] NOT NULL,
    [Doc_Name] [nvarchar](50) NOT NULL,
    [Module_Name] [nvarchar](50) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Doc_Types__Creat__0B7CAB7B] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    CONSTRAINT [PK__Doc_Type__EB8EF7963F0CCE8C] PRIMARY KEY CLUSTERED ([Doc_Type_ID] ASC)
);
END;
GO
