-- Table: [dbo].[Shipment_Statuses] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Shipment_Statuses', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Shipment_Statuses] (
    [Status_Code] [nvarchar](20) NOT NULL,
    [Status_Name_Ar] [nvarchar](100) NOT NULL,
    [Status_Name_En] [nvarchar](100) NULL,
    [Sort_Order] [int] NOT NULL CONSTRAINT [DF__Shipment___Sort___5540965B] DEFAULT ((1)),
    [Is_Active] [bit] NOT NULL CONSTRAINT [DF__Shipment___Is_Ac__5634BA94] DEFAULT ((1)),
    [Description] [nvarchar](300) NULL,
    CONSTRAINT [PK_Shipment_Statuses] PRIMARY KEY CLUSTERED ([Status_Code] ASC)
);
END;
GO
