-- Table: [dbo].[System_Settings] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.System_Settings', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[System_Settings] (
    [Setting_Key] [nvarchar](100) NOT NULL,
    [Module_Key] [nvarchar](50) NOT NULL,
    [Setting_Value] [nvarchar](500) NULL,
    [Value_Type] [nvarchar](20) NOT NULL CONSTRAINT [DF_System_Settings_ValueType] DEFAULT (N'STRING'),
    [Display_Name] [nvarchar](150) NOT NULL,
    [Description] [nvarchar](300) NULL,
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NOT NULL CONSTRAINT [DF_System_Settings_UpdatedAt] DEFAULT (getdate()),
    CONSTRAINT [PK_System_Settings] PRIMARY KEY CLUSTERED ([Setting_Key] ASC)
);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_System_Settings_Module_Key' AND object_id = OBJECT_ID(N'dbo.System_Settings'))
    CREATE NONCLUSTERED INDEX [IX_System_Settings_Module_Key] ON [dbo].[System_Settings] ([Module_Key] ASC);
GO
