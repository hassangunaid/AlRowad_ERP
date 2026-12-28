-- Table: [dbo].[Drivers] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Drivers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Drivers] (
    [Driver_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Driver_Name] [nvarchar](150) NOT NULL,
    [Phone_Number] [nvarchar](50) NULL,
    [License_Number] [nvarchar](50) NULL,
    [Vehicle_Type] [nvarchar](100) NULL,
    [Notes] [nvarchar](300) NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF__Drivers__Is_Dele__77CAB889] DEFAULT ((0)),
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Drivers__Created__78BEDCC2] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    CONSTRAINT [PK__Drivers__F4664ED9CD35AFD0] PRIMARY KEY CLUSTERED ([Driver_ID] ASC),
    CONSTRAINT [UQ__Drivers__25DA59F9068607F4] UNIQUE NONCLUSTERED ([Driver_Name] ASC)
);
END;
GO
