-- Table: [dbo].[Units] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Units', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Units] (
    [Unit_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Unit_Name] [nvarchar](50) NOT NULL,
    [Conversion_Factor] [decimal](18, 4) NULL CONSTRAINT [DF__Units__Conversio__3F466844] DEFAULT ((1.0000)),
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Units__Created_A__09946309] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF_Units_Is_Deleted] DEFAULT ((0)),
    CONSTRAINT [PK__Units__27556B9856B35D6C] PRIMARY KEY CLUSTERED ([Unit_ID] ASC)
);
END;
GO
