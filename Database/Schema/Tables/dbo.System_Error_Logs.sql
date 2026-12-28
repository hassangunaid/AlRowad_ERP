-- Table: [dbo].[System_Error_Logs] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.System_Error_Logs', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[System_Error_Logs] (
    [LogID] [int] IDENTITY(1, 1) NOT NULL,
    [ErrorMessage] [nvarchar](MAX) NOT NULL,
    [StackTrace] [nvarchar](MAX) NULL,
    [ThreadType] [nvarchar](50) NULL,
    [User_ID] [int] NULL,
    [Created_Date] [datetime] NULL CONSTRAINT [DF__System_Er__Creat__31A25463] DEFAULT (getdate()),
    CONSTRAINT [PK__System_E__5E5499A8B08C2DB2] PRIMARY KEY CLUSTERED ([LogID] ASC)
);
END;
GO
