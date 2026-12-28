-- Table: [dbo].[System_Audit_Log] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.System_Audit_Log', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[System_Audit_Log] (
    [Log_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Table_Name] [nvarchar](100) NOT NULL,
    [Record_ID] [nvarchar](100) NOT NULL,
    [Action_Type] [nvarchar](20) NOT NULL,
    [User_ID] [int] NOT NULL,
    [Action_Timestamp] [datetime] NOT NULL CONSTRAINT [DF__System_Au__Actio__7E22B05D] DEFAULT (getdate()),
    [Old_Values] [nvarchar](MAX) NULL,
    [New_Values] [nvarchar](MAX) NULL,
    [Notes] [nvarchar](500) NULL,
    CONSTRAINT [PK__System_A__2D26E7AE7DD4B562] PRIMARY KEY CLUSTERED ([Log_ID] ASC)
);
END;
GO
