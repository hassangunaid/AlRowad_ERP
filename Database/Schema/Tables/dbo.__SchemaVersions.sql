-- Table: [dbo].[__SchemaVersions] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.__SchemaVersions', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[__SchemaVersions] (
    [Version_Id] [int] IDENTITY(1, 1) NOT NULL,
    [Patch_Name] [nvarchar](150) NOT NULL,
    [Applied_At] [datetime2](7) NOT NULL CONSTRAINT [DF____SchemaV__Appli__1CFC3D38] DEFAULT (getdate()),
    [Checksum] [char](64) NULL,
    CONSTRAINT [PK____Schema__00E03D2FEB93B5BB] PRIMARY KEY CLUSTERED ([Version_Id] ASC),
    CONSTRAINT [UQ____Schema__783982E68BA87B2D] UNIQUE NONCLUSTERED ([Patch_Name] ASC)
);
END;
GO
