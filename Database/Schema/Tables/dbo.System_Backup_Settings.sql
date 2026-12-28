-- Table: [dbo].[System_Backup_Settings] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.System_Backup_Settings', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[System_Backup_Settings] (
    [Setting_Id] [int] IDENTITY(1, 1) NOT NULL,
    [Backup_Path] [nvarchar](500) NOT NULL,
    [Auto_Backup_Enabled] [bit] NOT NULL CONSTRAINT [DF__System_Ba__Auto___1FD8A9E3] DEFAULT ((1)),
    [Backup_Interval_Hours] [int] NOT NULL CONSTRAINT [DF__System_Ba__Backu__20CCCE1C] DEFAULT ((24)),
    [Last_Backup_Date] [datetime] NULL,
    [Max_Backup_Files] [int] NOT NULL CONSTRAINT [DF__System_Ba__Max_B__21C0F255] DEFAULT ((7)),
    [Created_By] [int] NOT NULL CONSTRAINT [DF__System_Ba__Creat__22B5168E] DEFAULT ((1)),
    [CreatedAt] [datetime2](7) NOT NULL CONSTRAINT [DF__System_Ba__Creat__23A93AC7] DEFAULT (getdate()),
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF__System_Ba__Is_De__249D5F00] DEFAULT ((0)),
    [Modified_At] [datetime2](7) NULL,
    [Modified_By] [int] NULL,
    [Cloud_Backup_Enabled] [bit] NOT NULL CONSTRAINT [DF__System_Ba__Cloud__25918339] DEFAULT ((0)),
    [Cloud_Backup_Path] [nvarchar](500) NULL,
    CONSTRAINT [PK__System_B__04909365056B7A58] PRIMARY KEY CLUSTERED ([Setting_Id] ASC)
);
END;
GO
