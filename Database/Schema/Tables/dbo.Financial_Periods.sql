-- Table: [dbo].[Financial_Periods] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Financial_Periods', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Financial_Periods] (
    [Period_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Period_Name] [nvarchar](100) NOT NULL,
    [Start_Date] [date] NOT NULL,
    [End_Date] [date] NOT NULL,
    [Is_Closed] [bit] NULL CONSTRAINT [DF__Financial__Is_Cl__347EC10E] DEFAULT ((0)),
    [Created_By] [int] NOT NULL,
    [Created_Date] [datetime] NULL CONSTRAINT [DF__Financial__Creat__3572E547] DEFAULT (getdate()),
    CONSTRAINT [PK__Financia__A00CB4ED2A79FFDC] PRIMARY KEY CLUSTERED ([Period_ID] ASC)
);
END;
GO
