-- Table: [dbo].[Journal_Types] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Journal_Types', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Journal_Types] (
    [Type_ID] [int] NOT NULL,
    [Type_Name_Ar] [nvarchar](100) NOT NULL,
    [Prefix] [nvarchar](20) NULL,
    [Current_Serial] [bigint] NOT NULL CONSTRAINT [DF__Journal_T__Curre__2F1AED73] DEFAULT ((0)),
    CONSTRAINT [PK__Journal___FE90DDFE0ED7C592] PRIMARY KEY CLUSTERED ([Type_ID] ASC)
);
END;
GO
