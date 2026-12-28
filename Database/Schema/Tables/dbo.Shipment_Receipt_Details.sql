-- Table: [dbo].[Shipment_Receipt_Details] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Shipment_Receipt_Details', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Shipment_Receipt_Details] (
    [Detail_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Shipment_ID] [int] NOT NULL,
    [Farmer_ID] [nvarchar](50) NOT NULL,
    [Item_ID] [int] NOT NULL,
    [Unit_ID] [int] NOT NULL,
    [Quantity] [decimal](18, 4) NOT NULL,
    [Estimated_Price] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Shipment___Estim__6304A5CD] DEFAULT ((0.00)),
    [Actual_Price] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Shipment___Actua__63F8CA06] DEFAULT ((0.00)),
    [Discount_Numeric] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Shipment___Disco__64ECEE3F] DEFAULT ((0.00)),
    [Discount_Rate_1] [decimal](5, 2) NOT NULL CONSTRAINT [DF__Shipment___Disco__65E11278] DEFAULT ((0.00)),
    [Discount_Rate_2] [decimal](5, 2) NOT NULL CONSTRAINT [DF__Shipment___Disco__66D536B1] DEFAULT ((0.00)),
    [Extra_Expense] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Shipment___Extra__67C95AEA] DEFAULT ((0.00)),
    [Actual_Total] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Shipment___Actua__68BD7F23] DEFAULT ((0.00)),
    [Net_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Shipment___Net_A__69B1A35C] DEFAULT ((0.00)),
    [Is_Invoiced_To_Farmer] [bit] NOT NULL CONSTRAINT [DF__Shipment___Is_In__6AA5C795] DEFAULT ((0)),
    [Farmer_Invoice_ID] [int] NULL,
    [Notes] [nvarchar](250) NULL,
    [Estimated_Discount] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Shipment___Estim__73FA27A5] DEFAULT ((0.00)),
    [Agency_Discount_Amount] [decimal](18, 2) NOT NULL CONSTRAINT [DF_SRD_AgencyDisc] DEFAULT ((0)),
    [Zakat_Amount] [decimal](18, 2) NOT NULL CONSTRAINT [DF_SRD_Zakat] DEFAULT ((0)),
    [Office_Discount_Amount] [decimal](18, 2) NOT NULL CONSTRAINT [DF_SRD_Office_Discount_Amount] DEFAULT ((0)),
    [Estimated_Total] [decimal](18, 4) NOT NULL CONSTRAINT [DF_SRD_EstTotalTmp] DEFAULT ((0)),
    CONSTRAINT [PK__Shipment__47308331DE7103FB] PRIMARY KEY CLUSTERED ([Detail_ID] ASC)
);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ShipmentDetails_FarmerID' AND object_id = OBJECT_ID(N'dbo.Shipment_Receipt_Details'))
    CREATE NONCLUSTERED INDEX [IX_ShipmentDetails_FarmerID] ON [dbo].[Shipment_Receipt_Details] ([Farmer_ID] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ShipmentDetails_ShipmentID' AND object_id = OBJECT_ID(N'dbo.Shipment_Receipt_Details'))
    CREATE NONCLUSTERED INDEX [IX_ShipmentDetails_ShipmentID] ON [dbo].[Shipment_Receipt_Details] ([Shipment_ID] ASC);
GO
