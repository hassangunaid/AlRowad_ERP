-- Table: [dbo].[Farmer_Invoices_Details] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Farmer_Invoices_Details', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Farmer_Invoices_Details] (
    [Detail_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Invoice_ID] [int] NOT NULL,
    [Source_Shipment_Detail_ID] [int] NULL,
    [Item_ID] [int] NOT NULL,
    [Unit_ID] [int] NOT NULL,
    [Quantity] [decimal](18, 4) NOT NULL,
    [Actual_Price] [decimal](18, 4) NOT NULL,
    [Discount_Numeric] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Farmer_In__Disco__7CC477D0] DEFAULT ((0.00)),
    [Discount_Rate_1] [decimal](5, 2) NOT NULL CONSTRAINT [DF__Farmer_In__Disco__7DB89C09] DEFAULT ((0.00)),
    [Discount_Rate_2] [decimal](5, 2) NOT NULL CONSTRAINT [DF__Farmer_In__Disco__7EACC042] DEFAULT ((0.00)),
    [Extra_Expense] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Farmer_In__Extra__7FA0E47B] DEFAULT ((0.00)),
    [Net_Amount] [decimal](18, 4) NOT NULL,
    [Driver_Name] [nvarchar](120) NULL,
    [Vehicle_Number] [nvarchar](50) NULL,
    [Count_Discount] [decimal](18, 2) NOT NULL CONSTRAINT [DF_FID_CountDisc] DEFAULT ((0)),
    [Agency_Discount_Amount] [decimal](18, 2) NOT NULL CONSTRAINT [DF_FID_AgencyDisc] DEFAULT ((0)),
    [Zakat_Amount] [decimal](18, 2) NOT NULL CONSTRAINT [DF_FID_ZakatAmt] DEFAULT ((0)),
    [Notes] [nvarchar](500) NULL,
    [Line_Gross_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF_FID_LineGrossAmount] DEFAULT ((0)),
    CONSTRAINT [PK__Farmer_I__473083314CF4BD11] PRIMARY KEY CLUSTERED ([Detail_ID] ASC)
);
END;
GO
