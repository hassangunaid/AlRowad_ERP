-- Table: [dbo].[System_Info] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.System_Info', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[System_Info] (
    [Info_ID] [int] IDENTITY(1, 1) NOT NULL,
    [System_Name_Ar] [nvarchar](150) NOT NULL,
    [System_Name_En] [nvarchar](150) NOT NULL,
    [Version_Number] [nvarchar](40) NOT NULL,
    [Release_Date] [date] NOT NULL,
    [Vendor_Name] [nvarchar](150) NOT NULL,
    [Support_Phone] [nvarchar](60) NULL,
    [Support_Email] [nvarchar](120) NULL,
    [License_Info] [nvarchar](200) NULL,
    [Release_Notes] [nvarchar](500) NULL,
    [Updated_At] [datetime] NOT NULL CONSTRAINT [DF__System_In__Updat__7E62A77F] DEFAULT (getdate()),
    CONSTRAINT [PK__System_I__072F050794B90532] PRIMARY KEY CLUSTERED ([Info_ID] ASC)
);
END;
GO
