-- Table: [dbo].[Items] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Items', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Items] (
    [Item_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Item_Name] [nvarchar](100) NOT NULL,
    [Base_Unit_ID] [int] NULL,
    [Default_Price] [decimal](18, 2) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Items__Created_A__07AC1A97] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF__Items__Is_Delete__59B045BD] DEFAULT ((0)),
    [Min_Sale_Price] [decimal](18, 4) NULL CONSTRAINT [DF__Items__Min_Sale___5E74FADA] DEFAULT ((0)),
    [Reorder_Level] [decimal](18, 4) NULL CONSTRAINT [DF__Items__Reorder_L__5F691F13] DEFAULT ((0)),
    CONSTRAINT [PK__Items__3FB50F943FF70278] PRIMARY KEY CLUSTERED ([Item_ID] ASC)
);
END;
GO
