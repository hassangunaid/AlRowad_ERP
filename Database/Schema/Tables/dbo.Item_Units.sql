-- Table: [dbo].[Item_Units] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Item_Units', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Item_Units] (
    [Item_ID] [int] NOT NULL,
    [Unit_ID] [int] NOT NULL,
    [Conversion_Factor] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Item_Unit__Conve__422DC1E7] DEFAULT ((1)),
    [Barcode] [nvarchar](50) NULL,
    [Sales_Price] [decimal](18, 2) NULL,
    [Is_Default_Sale] [bit] NOT NULL CONSTRAINT [DF__Item_Unit__Is_De__4321E620] DEFAULT ((0)),
    [Is_Default_Purchase] [bit] NOT NULL CONSTRAINT [DF__Item_Unit__Is_De__44160A59] DEFAULT ((0)),
    [Is_Active] [bit] NOT NULL CONSTRAINT [DF__Item_Unit__Is_Ac__46F27704] DEFAULT ((1)),
    CONSTRAINT [PK_Item_Units] PRIMARY KEY CLUSTERED ([Item_ID] ASC, [Unit_ID] ASC)
);
END;
GO
