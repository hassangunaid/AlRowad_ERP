-- Table: [dbo].[System_Shortcuts] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.System_Shortcuts', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[System_Shortcuts] (
    [Operation_Name] [nvarchar](50) NOT NULL,
    [Modifier_Key] [nvarchar](20) NULL,
    [Primary_Key] [nvarchar](50) NULL,
    CONSTRAINT [PK__System_S__E2A0F5940FEA5763] PRIMARY KEY CLUSTERED ([Operation_Name] ASC)
);
END;
GO
