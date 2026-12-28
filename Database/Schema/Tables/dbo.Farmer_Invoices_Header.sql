-- Table: [dbo].[Farmer_Invoices_Header] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Farmer_Invoices_Header', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Farmer_Invoices_Header] (
    [Invoice_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Invoice_Code] [nvarchar](30) NOT NULL,
    [Invoice_Date] [datetime] NOT NULL CONSTRAINT [DF__Farmer_In__Invoi__7246E95D] DEFAULT (getdate()),
    [Farmer_ID] [nvarchar](50) NOT NULL,
    [Total_Gross_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Farmer_In__Total__733B0D96] DEFAULT ((0.00)),
    [Total_Discounts] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Farmer_In__Total__742F31CF] DEFAULT ((0.00)),
    [Total_Extra_Expenses] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Farmer_In__Total__75235608] DEFAULT ((0.00)),
    [Net_Payable_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Farmer_In__Net_P__76177A41] DEFAULT ((0.00)),
    [Ledger_Journal_ID] [int] NULL,
    [Notes] [nvarchar](300) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Farmer_In__Creat__770B9E7A] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF_FarmerInvoice_IsDeleted] DEFAULT ((0)),
    [RowVersion] rowversion NOT NULL,
    [Agency_Discount_Amount] [decimal](18, 2) NOT NULL CONSTRAINT [DF_FIH_AgencyDisc] DEFAULT ((0)),
    [Zakat_Amount] [decimal](18, 2) NOT NULL CONSTRAINT [DF_FIH_Zakat] DEFAULT ((0)),
    [Office_Discount_Amount] [decimal](18, 2) NOT NULL CONSTRAINT [DF_FIH_OfficeDisc] DEFAULT ((0)),
    [Other_Discount_Amount] [decimal](18, 2) NOT NULL CONSTRAINT [DF_FIH_OtherDisc] DEFAULT ((0)),
    CONSTRAINT [PK__Farmer_I__0DE60494CE0F2CBE] PRIMARY KEY CLUSTERED ([Invoice_ID] ASC),
    CONSTRAINT [UQ__Farmer_I__0DF7CC15612D3043] UNIQUE NONCLUSTERED ([Invoice_Code] ASC)
);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_FarmerInvoices_FarmerID' AND object_id = OBJECT_ID(N'dbo.Farmer_Invoices_Header'))
    CREATE NONCLUSTERED INDEX [IX_FarmerInvoices_FarmerID] ON [dbo].[Farmer_Invoices_Header] ([Farmer_ID] ASC);
GO
