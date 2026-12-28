-- Table: [dbo].[System_Record_Locks] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.System_Record_Locks', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[System_Record_Locks] (
    [Table_Name] [nvarchar](128) NOT NULL,
    [Record_ID] [nvarchar](100) NOT NULL,
    [Locked_By_User_ID] [int] NOT NULL,
    [Locked_By_User_Name] [nvarchar](200) NOT NULL,
    [Machine_Name] [nvarchar](150) NOT NULL,
    [Form_Instance_ID] [nvarchar](64) NOT NULL,
    [Locked_At] [datetime] NOT NULL CONSTRAINT [DF_System_Record_Locks_LockedAt] DEFAULT (getdate()),
    [Expires_At] [datetime] NOT NULL,
    CONSTRAINT [PK_System_Record_Locks] PRIMARY KEY CLUSTERED ([Table_Name] ASC, [Record_ID] ASC)
);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_System_Record_Locks_ExpiresAt' AND object_id = OBJECT_ID(N'dbo.System_Record_Locks'))
    CREATE NONCLUSTERED INDEX [IX_System_Record_Locks_ExpiresAt] ON [dbo].[System_Record_Locks] ([Expires_At] ASC);
GO
