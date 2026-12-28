-- Table: [dbo].[Posting_Errors] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Posting_Errors', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Posting_Errors] (
    [Error_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Ref_No] [nvarchar](50) NULL,
    [Error_Msg] [nvarchar](MAX) NULL,
    [Post_Date] [datetime] NULL CONSTRAINT [DF__Posting_E__Post___3F6663D5] DEFAULT (getdate()),
    [Is_Resolved] [bit] NULL CONSTRAINT [DF__Posting_E__Is_Re__405A880E] DEFAULT ((0)),
    CONSTRAINT [PK__Posting___7A235C0A9B4602BA] PRIMARY KEY CLUSTERED ([Error_ID] ASC)
);
END;
GO
