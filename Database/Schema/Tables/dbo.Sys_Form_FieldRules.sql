-- Table: [dbo].[Sys_Form_FieldRules] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Sys_Form_FieldRules', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Sys_Form_FieldRules] (
    [RuleID] [int] IDENTITY(1, 1) NOT NULL,
    [FormName] [nvarchar](100) NOT NULL,
    [ControlName] [nvarchar](100) NOT NULL,
    [DisplayLabel] [nvarchar](150) NOT NULL,
    [Is_Required] [bit] NOT NULL CONSTRAINT [DF_Sys_Form_FieldRules_Req] DEFAULT ((1)),
    [Is_Active] [bit] NOT NULL CONSTRAINT [DF_Sys_Form_FieldRules_Act] DEFAULT ((1)),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NOT NULL CONSTRAINT [DF_Sys_Form_FieldRules_Upd] DEFAULT (getdate()),
    CONSTRAINT [PK_Sys_Form_FieldRules] PRIMARY KEY CLUSTERED ([RuleID] ASC),
    CONSTRAINT [UQ_Sys_Form_FieldRules_Form_Control] UNIQUE NONCLUSTERED ([FormName] ASC, [ControlName] ASC)
);
END;
GO
