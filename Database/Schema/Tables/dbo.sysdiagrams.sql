-- Table: [dbo].[sysdiagrams] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.sysdiagrams', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[sysdiagrams] (
    [name] [sysname] NOT NULL,
    [principal_id] [int] NOT NULL,
    [diagram_id] [int] IDENTITY(1, 1) NOT NULL,
    [version] [int] NULL,
    [definition] [varbinary](MAX) NULL,
    CONSTRAINT [PK__sysdiagr__C2B05B6107EFF5CC] PRIMARY KEY CLUSTERED ([diagram_id] ASC),
    CONSTRAINT [UK_principal_name] UNIQUE NONCLUSTERED ([principal_id] ASC, [name] ASC)
);
END;
GO
