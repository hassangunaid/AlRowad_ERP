-- Table: [dbo].[Journal_Entries] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Journal_Entries', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Journal_Entries] (
    [Journal_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Entry_Date] [datetime] NOT NULL,
    [Description] [nvarchar](500) NULL,
    [Reference_No] [nvarchar](50) NOT NULL,
    [Entry_Type] [int] NOT NULL,
    [Is_Posted] [bit] NOT NULL CONSTRAINT [DF_Journal_Entries_Is_Posted] DEFAULT ((0)),
    [Display_Doc_No] [nvarchar](50) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF_Journal_Entries_Created_At] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    CONSTRAINT [PK_Journal_Entries] PRIMARY KEY CLUSTERED ([Journal_ID] ASC)
);
END;
GO
