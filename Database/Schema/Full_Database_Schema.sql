-- =============================================================================
-- AlRowad_ERP Full Database Schema Snapshot (SCHEMA ONLY - ZERO DATA)
-- Database: AlRowad_ERP_Dev
-- Run this script on an empty database in SSMS to recreate all objects.
-- =============================================================================
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- 2. Tables (with PK, UNIQUE, DEFAULT, and CHECK constraints)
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

-- Table: [dbo].[__System_Migrations_History] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.__System_Migrations_History', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[__System_Migrations_History] (
    [MigrationId] [nvarchar](150) NOT NULL,
    [AppliedAt] [datetime] NULL CONSTRAINT [DF____System___Appli__58BC2184] DEFAULT (getdate()),
    [AppliedStatus] [nvarchar](50) NOT NULL,
    CONSTRAINT [PK____System__E5D3573BB482C4E5] PRIMARY KEY CLUSTERED ([MigrationId] ASC)
);
END;
GO

-- Table: [dbo].[Account_Allowed_Currencies] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Account_Allowed_Currencies', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Account_Allowed_Currencies] (
    [Account_Currency_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Acc_ID] [nvarchar](100) NOT NULL,
    [Cur_ID] [int] NOT NULL,
    [Is_Active] [bit] NOT NULL CONSTRAINT [DF__Account_A__Is_Ac__473C8FC7] DEFAULT ((1)),
    [Is_Frozen] [bit] NOT NULL CONSTRAINT [DF__Account_A__Is_Fr__4830B400] DEFAULT ((0)),
    [Is_Default] [bit] NOT NULL CONSTRAINT [DF__Account_A__Is_De__1387E197] DEFAULT ((0)),
    CONSTRAINT [PK_Account_Allowed_Currencies_Final] PRIMARY KEY CLUSTERED ([Account_Currency_ID] ASC)
);
END;
GO

-- Table: [dbo].[Account_Natures] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Account_Natures', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Account_Natures] (
    [Nature_ID] [int] NOT NULL,
    [Nature_Name] [nvarchar](50) NOT NULL,
    CONSTRAINT [PK__Account___2764B7EDC2842B86] PRIMARY KEY CLUSTERED ([Nature_ID] ASC)
);
END;
GO

-- Table: [dbo].[Account_Reports] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Account_Reports', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Account_Reports] (
    [Report_ID] [int] NOT NULL,
    [Report_Name] [nvarchar](50) NOT NULL,
    CONSTRAINT [PK__Account___30FA9DB1DC3E188E] PRIMARY KEY CLUSTERED ([Report_ID] ASC)
);
END;
GO

-- Table: [dbo].[Account_Types] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Account_Types', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Account_Types] (
    [Type_ID] [int] NOT NULL,
    [Type_Name] [nvarchar](50) NOT NULL,
    CONSTRAINT [PK__Account___FE90DDFE8A567109] PRIMARY KEY CLUSTERED ([Type_ID] ASC)
);
END;
GO

-- Table: [dbo].[Accounts] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Accounts', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Accounts] (
    [Acc_ID] [nvarchar](100) NOT NULL,
    [Acc_Name] [nvarchar](250) NOT NULL,
    [Acc_Name_En] [nvarchar](250) NULL,
    [Parent_ID] [nvarchar](100) NULL,
    [Account_Level] [int] NOT NULL CONSTRAINT [DF__Accounts__Accoun__02084FDA] DEFAULT ((1)),
    [Acc_Type] [int] NULL,
    [Acc_Nature] [int] NULL,
    [Report_Type] [int] NULL,
    [Is_Stopped] [bit] NULL CONSTRAINT [DF__Accounts__Is_Sto__02FC7413] DEFAULT ((0)),
    [Cur_ID] [int] NULL CONSTRAINT [DF__Accounts__Cur_ID__2C538F61] DEFAULT ((1)),
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Accounts__Create__05C3D225] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    CONSTRAINT [PK__Accounts__49ACB9A4ADA4D022] PRIMARY KEY CLUSTERED ([Acc_ID] ASC),
    CONSTRAINT [UQ_Acc_ID] UNIQUE NONCLUSTERED ([Acc_ID] ASC),
    CONSTRAINT [UQ_Account_Name] UNIQUE NONCLUSTERED ([Acc_Name] ASC)
);
END;
GO

-- Table: [dbo].[Agency_Settings] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Agency_Settings', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Agency_Settings] (
    [Agency_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Agency_Name] [nvarchar](150) NOT NULL,
    [Default_Farmer_Commission] [decimal](5, 2) NOT NULL CONSTRAINT [DF__Agency_Se__Defau__3F865F66] DEFAULT ((5.00)),
    [Default_Buyer_Commission] [decimal](5, 2) NOT NULL CONSTRAINT [DF__Agency_Se__Defau__407A839F] DEFAULT ((0.00)),
    [Default_Handling_Fee] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Agency_Se__Defau__416EA7D8] DEFAULT ((0.00)),
    [Commission_Income_Account_ID] [nvarchar](100) NULL,
    [Handling_Payable_Account_ID] [nvarchar](100) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Agency_Se__Creat__4262CC11] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    [Agency_Phone1] [nvarchar](50) NULL,
    [Agency_Phone2] [nvarchar](50) NULL,
    [Agency_Address] [nvarchar](255) NULL,
    [Agency_Notes] [nvarchar](MAX) NULL,
    [Farmer_Commission_Percent] [decimal](18, 4) NULL,
    [Buyer_Fee_Per_Package] [decimal](18, 4) NULL,
    [Office_Service_Fee] [decimal](18, 4) NULL,
    [Allow_Override_In_Invoice] [bit] NULL,
    [Acc_Farmer_Commission] [nvarchar](50) NULL,
    [Acc_Buyer_Fee] [nvarchar](50) NULL,
    [Acc_Additional_Discount] [nvarchar](50) NULL,
    [Eng_Agency_Name] [nvarchar](255) NULL,
    [Eng_Agency_Notes] [nvarchar](MAX) NULL,
    [Eng_Agency_Address] [nvarchar](255) NULL,
    [Marketer_Agency_Discount] [decimal](18, 4) NULL CONSTRAINT [DF_Agency_Marketer_Agency_Disc] DEFAULT ((0)),
    [Marketer_Office_Service_Discount] [decimal](18, 4) NULL CONSTRAINT [DF_Agency_Marketer_Office_Disc] DEFAULT ((0)),
    [Marketer_Other_Discount] [decimal](18, 4) NULL CONSTRAINT [DF_Agency_Marketer_Other_Disc] DEFAULT ((0)),
    [Marketer_Extra_Discount_1] [decimal](18, 4) NULL CONSTRAINT [DF_Agency_Marketer_Extra_Disc1] DEFAULT ((0)),
    [Marketer_Extra_Discount_2] [decimal](18, 4) NULL CONSTRAINT [DF_Agency_Marketer_Extra_Disc2] DEFAULT ((0)),
    [Marketer_Trading_Acc_ID] [nvarchar](200) NULL,
    [Marketer_Agency_Discount_Acc_ID] [nvarchar](200) NULL,
    [Marketer_Office_Discount_Acc_ID] [nvarchar](200) NULL,
    [Marketer_Other_Discount_Acc_ID] [nvarchar](200) NULL,
    [Zakat_Acc_ID] [nvarchar](200) NULL,
    [Marketer_Extra_Discount_1_Acc_ID] [nvarchar](200) NULL,
    [Marketer_Extra_Discount_2_Acc_ID] [nvarchar](200) NULL,
    [Zakat_Percent] [decimal](9, 4) NULL CONSTRAINT [DF_Agency_Zakat_Percent] DEFAULT ((0)),
    [Marketer_Agency_Discount_Type] [nvarchar](20) NOT NULL CONSTRAINT [DF_Agency_Mkt_Agency_Type] DEFAULT (N'PERCENT'),
    [Marketer_Office_Service_Discount_Type] [nvarchar](20) NOT NULL CONSTRAINT [DF_Agency_Mkt_Office_Type] DEFAULT (N'FIXED'),
    [Marketer_Other_Discount_Type] [nvarchar](20) NOT NULL CONSTRAINT [DF_Agency_Mkt_Other_Type] DEFAULT (N'FIXED'),
    [Marketer_Extra_Discount_1_Type] [nvarchar](20) NOT NULL CONSTRAINT [DF_Agency_Mkt_Extra1_Type] DEFAULT (N'FIXED'),
    [Marketer_Extra_Discount_2_Type] [nvarchar](20) NOT NULL CONSTRAINT [DF_Agency_Mkt_Extra2_Type] DEFAULT (N'FIXED'),
    [Marketer_Buyer_Commission] [decimal](18, 4) NULL CONSTRAINT [DF_Agency_Mkt_Buyer_Comm] DEFAULT ((0)),
    [Marketer_Buyer_Commission_Type] [nvarchar](20) NOT NULL CONSTRAINT [DF_Agency_Mkt_Buyer_Type] DEFAULT (N'FIXED'),
    [Marketer_Buyer_Commission_Acc_ID] [nvarchar](200) NULL,
    [Zakat_Type] [nvarchar](20) NOT NULL CONSTRAINT [DF_Agency_Zakat_Type] DEFAULT (N'PERCENT'),
    [Farmer_Commission_Type] [nvarchar](20) NOT NULL CONSTRAINT [DF_Agency_Farmer_Comm_Type] DEFAULT (N'PERCENT'),
    [Buyer_Fee_Type] [nvarchar](20) NOT NULL CONSTRAINT [DF_Agency_Buyer_Fee_Type] DEFAULT (N'FIXED'),
    [Office_Service_Fee_Type] [nvarchar](20) NOT NULL CONSTRAINT [DF_Agency_Office_Fee_Type] DEFAULT (N'FIXED'),
    CONSTRAINT [PK__Agency_S__754E0AB4E3E001B3] PRIMARY KEY CLUSTERED ([Agency_ID] ASC)
);
END;
GO

-- Table: [dbo].[Auction_Buyer_Invoices_Details] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Auction_Buyer_Invoices_Details', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Auction_Buyer_Invoices_Details] (
    [Detail_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Invoice_ID] [int] NOT NULL,
    [Source_Auction_Detail_ID] [int] NOT NULL,
    [Source_Receipt_ID] [int] NOT NULL,
    [Item_ID] [int] NOT NULL,
    [Unit_ID] [int] NOT NULL,
    [Quantity] [decimal](18, 4) NOT NULL,
    [Unit_Price] [decimal](18, 4) NOT NULL,
    [Total_Amount] [decimal](18, 4) NOT NULL,
    [Farmer_ID] [nvarchar](50) NOT NULL,
    CONSTRAINT [PK__Auction___4730833183DBA0FF] PRIMARY KEY CLUSTERED ([Detail_ID] ASC)
);
END;
GO

-- Table: [dbo].[Auction_Buyer_Invoices_Header] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Auction_Buyer_Invoices_Header', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Auction_Buyer_Invoices_Header] (
    [Invoice_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Invoice_Code] [nvarchar](30) NOT NULL,
    [Invoice_Date] [datetime] NOT NULL CONSTRAINT [DF__Auction_B__Invoi__54817C4C] DEFAULT (getdate()),
    [Buyer_ID] [nvarchar](20) NOT NULL,
    [Total_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_B__Total__5575A085] DEFAULT ((0.00)),
    [Commission_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_B__Commi__5669C4BE] DEFAULT ((0.00)),
    [Extra_Charges] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_B__Extra__575DE8F7] DEFAULT ((0.00)),
    [Final_Net_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_B__Final__58520D30] DEFAULT ((0.00)),
    [Ledger_Journal_ID] [int] NULL,
    [Notes] [nvarchar](300) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Auction_B__Creat__59463169] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF_BuyerInv_IsDeleted] DEFAULT ((0)),
    [RowVersion] rowversion NOT NULL,
    CONSTRAINT [PK__Auction___0DE60494E7D0BAB9] PRIMARY KEY CLUSTERED ([Invoice_ID] ASC),
    CONSTRAINT [UQ__Auction___0DF7CC155E7C33B3] UNIQUE NONCLUSTERED ([Invoice_Code] ASC)
);
END;
GO

-- Table: [dbo].[Auction_Receipt_Headers] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Auction_Receipt_Headers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Auction_Receipt_Headers] (
    [Receipt_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Receipt_Code] [nvarchar](30) NOT NULL,
    [Receipt_Date] [datetime] NOT NULL CONSTRAINT [DF__Auction_R__Recei__4C214075] DEFAULT (getdate()),
    [Farmer_ID] [nvarchar](50) NOT NULL,
    [Vehicle_Number] [nvarchar](50) NULL,
    [Driver_Name] [nvarchar](120) NULL,
    [Is_Settled] [bit] NOT NULL CONSTRAINT [DF_AuctionReceipt_IsSettled] DEFAULT ((0)),
    [Total_Gross_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_R__Total__4E0988E7] DEFAULT ((0.00)),
    [Total_Commission_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_R__Total__4EFDAD20] DEFAULT ((0.00)),
    [Total_Handling_Fee] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_R__Total__4FF1D159] DEFAULT ((0.00)),
    [Net_Payable_To_Farmer] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_R__Net_P__50E5F592] DEFAULT ((0.00)),
    [Notes] [nvarchar](300) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Auction_R__Creat__51DA19CB] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF_AuctionReceipt_IsDeleted] DEFAULT ((0)),
    [RowVersion] rowversion NOT NULL,
    CONSTRAINT [PK__Auction___38B787CC9821F9FA] PRIMARY KEY CLUSTERED ([Receipt_ID] ASC),
    CONSTRAINT [UQ__Auction___A7C4C0E230CE19B2] UNIQUE NONCLUSTERED ([Receipt_Code] ASC)
);
END;
GO

-- Table: [dbo].[Auction_Sales_Details] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Auction_Sales_Details', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Auction_Sales_Details] (
    [Detail_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Receipt_ID] [int] NOT NULL,
    [Item_ID] [int] NOT NULL,
    [Unit_ID] [int] NOT NULL,
    [Buyer_ID] [nvarchar](20) NOT NULL,
    [Quantity] [decimal](18, 4) NOT NULL,
    [Unit_Price] [decimal](18, 4) NOT NULL,
    [Total_Amount] AS ([Quantity]*[Unit_Price]) PERSISTED,
    [Commission_Rate] [decimal](5, 2) NOT NULL CONSTRAINT [DF__Auction_S__Commi__4727812E] DEFAULT ((0.00)),
    [Commission_Amount] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_S__Commi__481BA567] DEFAULT ((0.00)),
    [Handling_Fee] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_S__Handl__490FC9A0] DEFAULT ((0.00)),
    [Net_To_Farmer] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Auction_S__Net_T__4A03EDD9] DEFAULT ((0.00)),
    [Is_Settled_To_Farmer] [bit] NOT NULL CONSTRAINT [DF__Auction_S__Is_Se__4AF81212] DEFAULT ((0)),
    [Is_Billed_To_Buyer] [bit] NOT NULL CONSTRAINT [DF__Auction_S__Is_Bi__4BEC364B] DEFAULT ((0)),
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Auction_S__Creat__4CE05A84] DEFAULT (getdate()),
    [Buyer_Invoice_ID] [int] NULL,
    CONSTRAINT [PK__Auction___473083317265A80A] PRIMARY KEY CLUSTERED ([Detail_ID] ASC)
);
END;
GO

-- Table: [dbo].[Cash_Voucher_Details] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Cash_Voucher_Details', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Cash_Voucher_Details] (
    [Detail_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Voucher_ID] [int] NOT NULL,
    [Acc_ID] [nvarchar](100) NOT NULL,
    [Amount_Debit] [decimal](18, 2) NULL CONSTRAINT [DF__Payment_V__Amoun__0ABD916C] DEFAULT ((0)),
    [Amount_Credit] [decimal](18, 2) NULL CONSTRAINT [DF__Payment_V__Amoun__0BB1B5A5] DEFAULT ((0)),
    [Currency_ID] [int] NOT NULL,
    [Exchange_Rate] [decimal](18, 6) NULL CONSTRAINT [DF__Payment_V__Excha__0CA5D9DE] DEFAULT ((1)),
    [Notes] [nvarchar](250) NULL,
    [Amount_Foreign] [decimal](18, 2) NULL,
    CONSTRAINT [PK__Payment___473083312941032D] PRIMARY KEY CLUSTERED ([Detail_ID] ASC)
);
END;
GO

-- Table: [dbo].[Cash_Vouchers] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Cash_Vouchers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Cash_Vouchers] (
    [Voucher_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Voucher_No] [nvarchar](50) NOT NULL,
    [Voucher_Date] [datetime] NULL CONSTRAINT [DF__Payment_V__Vouch__0662F0A3] DEFAULT (getdate()),
    [Doc_Type_ID] [int] NOT NULL,
    [Box_Acc_ID] [nvarchar](200) NOT NULL,
    [Amount] [decimal](18, 2) NOT NULL,
    [Cur_ID] [int] NOT NULL,
    [Exchange_Rate] [decimal](18, 4) NULL CONSTRAINT [DF__Payment_V__Excha__075714DC] DEFAULT ((1.0000)),
    [Notes] [nvarchar](500) NULL,
    [Is_Posted] [bit] NULL CONSTRAINT [DF__Payment_V__Is_Po__084B3915] DEFAULT ((0)),
    [Cost_Center_ID] [int] NULL,
    [Ledger_Entry_ID] [int] NULL,
    [Amount_Foreign] [decimal](18, 2) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Cash_Vouc__Creat__000AF8CF] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    [Source_Screen] [nvarchar](100) NOT NULL CONSTRAINT [DF_Cash_Vouchers_Source_Screen] DEFAULT (N'شاشة السندات'),
    CONSTRAINT [PK__Payment___D753929C64000E75] PRIMARY KEY CLUSTERED ([Voucher_ID] ASC),
    CONSTRAINT [UQ_Voucher_No_DocType] UNIQUE NONCLUSTERED ([Voucher_No] ASC, [Doc_Type_ID] ASC)
);
END;
GO

-- Table: [dbo].[Company_Info] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Company_Info', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Company_Info] (
    [Company_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Company_Name_Ar] [nvarchar](250) NOT NULL,
    [Company_Name_En] [nvarchar](250) NULL,
    [Tax_Number] [nvarchar](50) NULL,
    [Commercial_Record] [nvarchar](50) NULL,
    [Address] [nvarchar](500) NULL,
    [Phone] [nvarchar](50) NULL,
    [Email] [nvarchar](100) NULL,
    [Logo] [varbinary](MAX) NULL,
    [Company_Activity_Desc] [nvarchar](500) NULL,
    CONSTRAINT [PK__Company___5F5D1932D2D7EA7A] PRIMARY KEY CLUSTERED ([Company_ID] ASC)
);
END;
GO

-- Table: [dbo].[Cost_Centers] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Cost_Centers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Cost_Centers] (
    [Cost_Center_ID] [int] NOT NULL,
    [Cost_Center_Name] [nvarchar](100) NOT NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Cost_Cent__Creat__0A888742] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    CONSTRAINT [PK__Cost_Cen__F37178BC9B6C18AC] PRIMARY KEY CLUSTERED ([Cost_Center_ID] ASC)
);
END;
GO

-- Table: [dbo].[Currencies] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Currencies', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Currencies] (
    [Cur_ID] [int] NOT NULL,
    [Cur_Name] [nvarchar](100) NOT NULL,
    [Exchange_Rate] [decimal](18, 4) NOT NULL CONSTRAINT [DF_Currencies_Exchange_Rate] DEFAULT ((1.0000)),
    [Cur_Symbol] [nvarchar](20) NOT NULL,
    [Is_Active] [bit] NOT NULL CONSTRAINT [DF_Currencies_Is_Active] DEFAULT ((1)),
    [Min_Exchange_Rate] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Currencie__Min_E__636EBA21] DEFAULT ((1)),
    [Max_Exchange_Rate] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Currencie__Max_E__6462DE5A] DEFAULT ((1)),
    [Is_Base_Currency] [bit] NOT NULL CONSTRAINT [DF__Currencie__Is_Ba__65570293] DEFAULT ((0)),
    [Is_Local_Currency] [bit] NOT NULL CONSTRAINT [DF__Currencie__Is_Lo__6A1BB7B0] DEFAULT ((0)),
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Currencie__Creat__06B7F65E] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF__Currencie__Is_De__5C8CB268] DEFAULT ((0)),
    CONSTRAINT [PK_Currencies] PRIMARY KEY CLUSTERED ([Cur_ID] ASC),
    CONSTRAINT [UQ_Currencies_Symbol] UNIQUE NONCLUSTERED ([Cur_Symbol] ASC),
    CONSTRAINT [CHK_Currencies_ExchangeRate_Bounds] CHECK (([Exchange_Rate]>=[Min_Exchange_Rate] AND [Exchange_Rate]<=[Max_Exchange_Rate])),
    CONSTRAINT [CHK_Currencies_MinMax] CHECK (([Min_Exchange_Rate]<=[Max_Exchange_Rate]))
);
END;
GO

-- Table: [dbo].[Currency_Rates_History] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Currency_Rates_History', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Currency_Rates_History] (
    [History_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Cur_ID] [int] NOT NULL,
    [Exchange_Rate] [decimal](18, 4) NOT NULL,
    [Min_Exchange_Rate] [decimal](18, 4) NOT NULL,
    [Max_Exchange_Rate] [decimal](18, 4) NOT NULL,
    [Change_Date] [datetime] NULL CONSTRAINT [DF__Currency___Chang__68336F3E] DEFAULT (getdate()),
    [Modified_By] [int] NULL,
    CONSTRAINT [PK__Currency__A6BABA3752DF74FE] PRIMARY KEY CLUSTERED ([History_ID] ASC),
    CONSTRAINT [CHK_History_MinMax] CHECK (([Min_Exchange_Rate]<=[Max_Exchange_Rate]))
);
END;
GO

-- Table: [dbo].[Customers] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Customers] (
    [Cust_ID] [nvarchar](20) NOT NULL,
    [Cust_Name] [nvarchar](250) NOT NULL,
    [Cust_Phone] [nvarchar](20) NULL,
    [Cust_Address] [nvarchar](500) NULL,
    [Acc_ID] [nvarchar](100) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Customers__Creat__03DB89B3] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF__Customers__Is_De__42CCE065] DEFAULT ((0)),
    [Deleted_By] [int] NULL,
    [Deleted_At] [datetime] NULL,
    [Is_Auction_Buyer] [bit] NOT NULL CONSTRAINT [DF_Customers_IsAuctionBuyer] DEFAULT ((0)),
    [Buyer_Commission_Rate] [decimal](5, 2) NULL CONSTRAINT [DF_Customers_BuyerComm] DEFAULT ((0.00)),
    CONSTRAINT [PK_Customers_cust_ID] PRIMARY KEY CLUSTERED ([Cust_ID] ASC)
);
END;
GO

-- Table: [dbo].[Doc_Types] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Doc_Types', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Doc_Types] (
    [Doc_Type_ID] [int] NOT NULL,
    [Doc_Name] [nvarchar](50) NOT NULL,
    [Module_Name] [nvarchar](50) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Doc_Types__Creat__0B7CAB7B] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    CONSTRAINT [PK__Doc_Type__EB8EF7963F0CCE8C] PRIMARY KEY CLUSTERED ([Doc_Type_ID] ASC)
);
END;
GO

-- Table: [dbo].[Drivers] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Drivers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Drivers] (
    [Driver_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Driver_Name] [nvarchar](150) NOT NULL,
    [Phone_Number] [nvarchar](50) NULL,
    [License_Number] [nvarchar](50) NULL,
    [Vehicle_Type] [nvarchar](100) NULL,
    [Notes] [nvarchar](300) NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF__Drivers__Is_Dele__77CAB889] DEFAULT ((0)),
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Drivers__Created__78BEDCC2] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    CONSTRAINT [PK__Drivers__F4664ED9CD35AFD0] PRIMARY KEY CLUSTERED ([Driver_ID] ASC),
    CONSTRAINT [UQ__Drivers__25DA59F9068607F4] UNIQUE NONCLUSTERED ([Driver_Name] ASC)
);
END;
GO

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

-- Table: [dbo].[Financial_Periods] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Financial_Periods', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Financial_Periods] (
    [Period_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Period_Name] [nvarchar](100) NOT NULL,
    [Start_Date] [date] NOT NULL,
    [End_Date] [date] NOT NULL,
    [Is_Closed] [bit] NULL CONSTRAINT [DF__Financial__Is_Cl__347EC10E] DEFAULT ((0)),
    [Created_By] [int] NOT NULL,
    [Created_Date] [datetime] NULL CONSTRAINT [DF__Financial__Creat__3572E547] DEFAULT (getdate()),
    CONSTRAINT [PK__Financia__A00CB4ED2A79FFDC] PRIMARY KEY CLUSTERED ([Period_ID] ASC)
);
END;
GO

-- Table: [dbo].[Invoice_Details] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Invoice_Details', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Invoice_Details] (
    [Invoice_Detail_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Invoice_ID] [int] NOT NULL,
    [Item_ID] [int] NOT NULL,
    [Store_ID] [int] NOT NULL,
    [Unit_ID] [int] NOT NULL,
    [Quantity] [decimal](18, 4) NOT NULL,
    [Price] [decimal](18, 2) NOT NULL,
    [Total_Line] [decimal](18, 2) NOT NULL,
    CONSTRAINT [PK__Invoice___A0B1FB2BF6C7F4C5] PRIMARY KEY CLUSTERED ([Invoice_Detail_ID] ASC)
);
END;
GO

-- Table: [dbo].[Invoice_Header] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Invoice_Header', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Invoice_Header] (
    [Invoice_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Invoice_No] [nvarchar](50) NOT NULL,
    [Invoice_Date] [datetime] NULL CONSTRAINT [DF__Invoice_H__Invoi__753864A1] DEFAULT (getdate()),
    [Doc_Type_ID] [int] NOT NULL,
    [Cust_ID] [nvarchar](20) NOT NULL,
    [Supp_ID] [nvarchar](50) NULL,
    [Cur_ID] [int] NOT NULL,
    [Exchange_Rate] [decimal](18, 4) NULL CONSTRAINT [DF__Invoice_H__Excha__762C88DA] DEFAULT ((1.0000)),
    [Total_Before_Tax] [decimal](18, 2) NULL CONSTRAINT [DF__Invoice_H__Total__7720AD13] DEFAULT ((0.00)),
    [Tax_Amount] [decimal](18, 2) NULL CONSTRAINT [DF__Invoice_H__Tax_A__7814D14C] DEFAULT ((0.00)),
    [Net_Total] [decimal](18, 2) NULL CONSTRAINT [DF__Invoice_H__Net_T__7908F585] DEFAULT ((0.00)),
    [Notes] [nvarchar](MAX) NULL,
    [Is_Posted] [bit] NULL CONSTRAINT [DF__Invoice_H__Is_Po__79FD19BE] DEFAULT ((0)),
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Invoice_H__Creat__00FF1D08] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    CONSTRAINT [PK__Invoice___0DE60494B943A62E] PRIMARY KEY CLUSTERED ([Invoice_ID] ASC)
);
END;
GO

-- Table: [dbo].[Item_Balances] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Item_Balances', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Item_Balances] (
    [Balance_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Item_ID] [int] NOT NULL,
    [Store_ID] [int] NOT NULL,
    [Quantity] [decimal](18, 4) NULL CONSTRAINT [DF__Item_Bala__Quant__51300E55] DEFAULT ((0.0)),
    CONSTRAINT [PK__Item_Bal__853A3157E7268E0D] PRIMARY KEY CLUSTERED ([Balance_ID] ASC)
);
END;
GO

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

-- Table: [dbo].[Journal_Details] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Journal_Details', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Journal_Details] (
    [Journal_Detail_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Journal_ID] [int] NOT NULL,
    [Acc_ID] [nvarchar](100) NOT NULL,
    [Debit] [decimal](18, 2) NULL CONSTRAINT [DF__Journal_D__Debit__6F7F8B4B] DEFAULT ((0.00)),
    [Credit] [decimal](18, 2) NULL CONSTRAINT [DF__Journal_D__Credi__7073AF84] DEFAULT ((0.00)),
    [Description] [nvarchar](250) NULL,
    [Cur_ID] [int] NULL,
    [Exchange_Rate] [decimal](18, 4) NULL CONSTRAINT [DF__Journal_D__Excha__2A363CC5] DEFAULT ((1.0000)),
    [Foreign_Debit] [decimal](18, 4) NULL CONSTRAINT [DF__Journal_D__Forei__2B2A60FE] DEFAULT ((0)),
    [Foreign_Credit] [decimal](18, 4) NULL CONSTRAINT [DF__Journal_D__Forei__2C1E8537] DEFAULT ((0)),
    CONSTRAINT [PK__Journal___BADFEF5D69015E13] PRIMARY KEY CLUSTERED ([Journal_Detail_ID] ASC)
);
END;
GO

-- Table: [dbo].[Journal_Entries] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Journal_Entries', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Journal_Entries] (
    [Journal_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Entry_Date] [datetime] NOT NULL,
    [Description] [nvarchar](500) NULL,
    [Reference_No] [nvarchar](50) NOT NULL,
    [Entry_Type] [int] NOT NULL,
    [Is_Posted] [bit] NOT NULL CONSTRAINT [DF_Journal_Entries_Is_Posted] DEFAULT ((0)),
    [Display_Doc_No] [nvarchar](50) NULL,
    CONSTRAINT [PK_Journal_Entries] PRIMARY KEY CLUSTERED ([Journal_ID] ASC)
);
END;
GO

-- Table: [dbo].[Journal_Types] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Journal_Types', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Journal_Types] (
    [Type_ID] [int] NOT NULL,
    [Type_Name_Ar] [nvarchar](100) NOT NULL,
    [Prefix] [nvarchar](20) NULL,
    [Current_Serial] [bigint] NOT NULL CONSTRAINT [DF__Journal_T__Curre__2F1AED73] DEFAULT ((0)),
    CONSTRAINT [PK__Journal___FE90DDFE0ED7C592] PRIMARY KEY CLUSTERED ([Type_ID] ASC)
);
END;
GO

-- Table: [dbo].[Manual_Journal_Voucher_Details] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Manual_Journal_Voucher_Details', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Manual_Journal_Voucher_Details] (
    [Voucher_Detail_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Voucher_ID] [int] NOT NULL,
    [Acc_ID] [nvarchar](100) NOT NULL,
    [Debit] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Manual_Jo__Debit__34B3CB38] DEFAULT ((0)),
    [Credit] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Manual_Jo__Credi__35A7EF71] DEFAULT ((0)),
    [Cur_ID] [int] NOT NULL,
    [Exchange_Rate] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Manual_Jo__Excha__369C13AA] DEFAULT ((1.0000)),
    [Foreign_Debit] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Manual_Jo__Forei__379037E3] DEFAULT ((0)),
    [Foreign_Credit] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Manual_Jo__Forei__38845C1C] DEFAULT ((0)),
    [Description] [nvarchar](250) NULL,
    CONSTRAINT [PK_Manual_Journal_Voucher_Details] PRIMARY KEY CLUSTERED ([Voucher_Detail_ID] ASC)
);
END;
GO

-- Table: [dbo].[Manual_Journal_Vouchers] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Manual_Journal_Vouchers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Manual_Journal_Vouchers] (
    [Voucher_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Voucher_No] [nvarchar](50) NOT NULL,
    [Voucher_Date] [datetime] NOT NULL,
    [Notes] [nvarchar](500) NULL,
    [Is_Posted] [bit] NOT NULL CONSTRAINT [DF__Manual_Jo__Is_Po__31D75E8D] DEFAULT ((1)),
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Manual_Jo__Creat__02E7657A] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    CONSTRAINT [PK_Manual_Journal_Vouchers] PRIMARY KEY CLUSTERED ([Voucher_ID] ASC)
);
END;
GO

-- Table: [dbo].[Payment_Methods] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Payment_Methods', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Payment_Methods] (
    [Method_ID] [int] NOT NULL,
    [Method_Name] [nvarchar](50) NOT NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Payment_M__Creat__0C70CFB4] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF__Payment_M__Is_De__5D80D6A1] DEFAULT ((0)),
    CONSTRAINT [PK__Payment___FB48B3C433EF32AF] PRIMARY KEY CLUSTERED ([Method_ID] ASC)
);
END;
GO

-- Table: [dbo].[Permissions] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Permissions', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Permissions] (
    [Permission_Code] [nvarchar](100) NOT NULL,
    [Module_Name] [nvarchar](100) NOT NULL,
    [Display_Name] [nvarchar](150) NOT NULL,
    [Sort_Order] [int] NOT NULL CONSTRAINT [DF_Permissions_SortOrder] DEFAULT ((0)),
    [Is_Active] [bit] NOT NULL CONSTRAINT [DF_Permissions_IsActive] DEFAULT ((1)),
    CONSTRAINT [PK_Permissions] PRIMARY KEY CLUSTERED ([Permission_Code] ASC)
);
END;
GO

-- Table: [dbo].[Posting_Errors] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Posting_Errors', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Posting_Errors] (
    [Error_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Ref_No] [nvarchar](50) NULL,
    [Error_Msg] [nvarchar](MAX) NULL,
    [Post_Date] [datetime] NULL CONSTRAINT [DF__Posting_E__Post___3F6663D5] DEFAULT (getdate()),
    [Is_Resolved] [bit] NULL CONSTRAINT [DF__Posting_E__Is_Re__405A880E] DEFAULT ((0)),
    CONSTRAINT [PK__Posting___7A235C0A9B4602BA] PRIMARY KEY CLUSTERED ([Error_ID] ASC)
);
END;
GO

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

-- Table: [dbo].[Shipment_Receipt_Headers] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Shipment_Receipt_Headers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Shipment_Receipt_Headers] (
    [Shipment_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Shipment_Code] [nvarchar](30) NOT NULL,
    [Receipt_Date] [datetime] NOT NULL CONSTRAINT [DF__Shipment___Recei__1F4E99FE] DEFAULT (getdate()),
    [Driver_Name] [nvarchar](120) NOT NULL,
    [Vehicle_Number] [nvarchar](50) NULL,
    [Driver_Phone] [nvarchar](50) NULL,
    [Status_Code] [nvarchar](20) NOT NULL CONSTRAINT [DF__Shipment___Statu__2042BE37] DEFAULT ('ESTIMATED'),
    [Total_Estimated_Value] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Shipment___Total__2136E270] DEFAULT ((0.00)),
    [Total_Actual_Value] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Shipment___Total__222B06A9] DEFAULT ((0.00)),
    [Notes] [nvarchar](300) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Shipment___Creat__231F2AE2] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF_Shipment_IsDeleted] DEFAULT ((0)),
    [RowVersion] rowversion NOT NULL,
    CONSTRAINT [PK__Shipment__438FE282C06FEC1A] PRIMARY KEY CLUSTERED ([Shipment_ID] ASC),
    CONSTRAINT [UQ__Shipment__39F73035F2E6FC73] UNIQUE NONCLUSTERED ([Shipment_Code] ASC)
);
END;
GO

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

-- Table: [dbo].[Stores] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Stores', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Stores] (
    [Store_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Store_Name] [nvarchar](100) NOT NULL,
    [Store_Location] [nvarchar](200) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Stores__Created___08A03ED0] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF__Stores__Is_Delet__5B988E2F] DEFAULT ((0)),
    CONSTRAINT [PK__Stores__A0F15B0120DDEBF8] PRIMARY KEY CLUSTERED ([Store_ID] ASC)
);
END;
GO

-- Table: [dbo].[Suppliers] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Suppliers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Suppliers] (
    [Supp_ID] [nvarchar](50) NOT NULL,
    [Supp_Name] [nvarchar](250) NOT NULL,
    [Supp_Phone] [nvarchar](20) NULL,
    [Supp_Address] [nvarchar](500) NULL,
    [Acc_ID] [nvarchar](100) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Suppliers__Creat__04CFADEC] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF__Suppliers__Is_De__5AA469F6] DEFAULT ((0)),
    [Is_Farmer] [bit] NOT NULL CONSTRAINT [DF_Suppliers_IsFarmer] DEFAULT ((0)),
    [Default_Commission_Rate] [decimal](5, 2) NULL CONSTRAINT [DF_Suppliers_DefComm] DEFAULT ((0.00)),
    [Default_Handling_Fee] [decimal](18, 4) NULL CONSTRAINT [DF_Suppliers_DefHandling] DEFAULT ((0.00)),
    CONSTRAINT [PK_Suppliers] PRIMARY KEY CLUSTERED ([Supp_ID] ASC)
);
END;
GO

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

-- Table: [dbo].[Sys_Theme_Tokens] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Sys_Theme_Tokens', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Sys_Theme_Tokens] (
    [TokenID] [int] IDENTITY(1, 1) NOT NULL,
    [ThemeID] [int] NOT NULL,
    [TokenKey] [nvarchar](100) NOT NULL,
    [TokenValue] [nvarchar](500) NULL,
    CONSTRAINT [PK_Sys_Theme_Tokens] PRIMARY KEY CLUSTERED ([TokenID] ASC),
    CONSTRAINT [UQ_Sys_Theme_Tokens_ThemeID_TokenKey] UNIQUE NONCLUSTERED ([ThemeID] ASC, [TokenKey] ASC)
);
END;
GO

-- Table: [dbo].[Sys_Themes] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Sys_Themes', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Sys_Themes] (
    [ThemeID] [int] IDENTITY(1, 1) NOT NULL,
    [ThemeName] [nvarchar](150) NOT NULL,
    [Is_Default] [bit] NOT NULL CONSTRAINT [DF_Sys_Themes_IsDefault] DEFAULT ((0)),
    [Is_Active] [bit] NOT NULL CONSTRAINT [DF_Sys_Themes_IsActive] DEFAULT ((1)),
    [Is_Predefined] [bit] NOT NULL CONSTRAINT [DF_Sys_Themes_IsPredefined] DEFAULT ((0)),
    CONSTRAINT [PK_Sys_Themes] PRIMARY KEY CLUSTERED ([ThemeID] ASC)
);
END;
GO

-- Table: [dbo].[Sys_User_Themes] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Sys_User_Themes', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Sys_User_Themes] (
    [User_ID] [int] NOT NULL,
    [ThemeID] [int] NOT NULL,
    [Updated_At] [datetime] NOT NULL CONSTRAINT [DF_Sys_User_Themes_UpdatedAt] DEFAULT (getdate()),
    CONSTRAINT [PK_Sys_User_Themes] PRIMARY KEY CLUSTERED ([User_ID] ASC)
);
END;
GO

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

-- Table: [dbo].[System_Audit_Log] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.System_Audit_Log', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[System_Audit_Log] (
    [Log_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Table_Name] [nvarchar](100) NOT NULL,
    [Record_ID] [nvarchar](100) NOT NULL,
    [Action_Type] [nvarchar](20) NOT NULL,
    [User_ID] [int] NOT NULL,
    [Action_Timestamp] [datetime] NOT NULL CONSTRAINT [DF__System_Au__Actio__7E22B05D] DEFAULT (getdate()),
    [Old_Values] [nvarchar](MAX) NULL,
    [New_Values] [nvarchar](MAX) NULL,
    [Notes] [nvarchar](500) NULL,
    CONSTRAINT [PK__System_A__2D26E7AE7DD4B562] PRIMARY KEY CLUSTERED ([Log_ID] ASC)
);
END;
GO

-- Table: [dbo].[System_Backup_Settings] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.System_Backup_Settings', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[System_Backup_Settings] (
    [Setting_Id] [int] IDENTITY(1, 1) NOT NULL,
    [Backup_Path] [nvarchar](500) NOT NULL,
    [Auto_Backup_Enabled] [bit] NOT NULL CONSTRAINT [DF__System_Ba__Auto___1FD8A9E3] DEFAULT ((1)),
    [Backup_Interval_Hours] [int] NOT NULL CONSTRAINT [DF__System_Ba__Backu__20CCCE1C] DEFAULT ((24)),
    [Last_Backup_Date] [datetime] NULL,
    [Max_Backup_Files] [int] NOT NULL CONSTRAINT [DF__System_Ba__Max_B__21C0F255] DEFAULT ((7)),
    [Created_By] [int] NOT NULL CONSTRAINT [DF__System_Ba__Creat__22B5168E] DEFAULT ((1)),
    [CreatedAt] [datetime2](7) NOT NULL CONSTRAINT [DF__System_Ba__Creat__23A93AC7] DEFAULT (getdate()),
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF__System_Ba__Is_De__249D5F00] DEFAULT ((0)),
    [Modified_At] [datetime2](7) NULL,
    [Modified_By] [int] NULL,
    [Cloud_Backup_Enabled] [bit] NOT NULL CONSTRAINT [DF__System_Ba__Cloud__25918339] DEFAULT ((0)),
    [Cloud_Backup_Path] [nvarchar](500) NULL,
    CONSTRAINT [PK__System_B__04909365056B7A58] PRIMARY KEY CLUSTERED ([Setting_Id] ASC)
);
END;
GO

-- Table: [dbo].[System_Error_Catalog] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.System_Error_Catalog', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[System_Error_Catalog] (
    [Error_Code] [nvarchar](30) NOT NULL,
    [Category] [nvarchar](60) NOT NULL,
    [Friendly_Message] [nvarchar](300) NOT NULL,
    [Support_Hint] [nvarchar](300) NULL,
    [Technical_Note] [nvarchar](300) NULL,
    [Is_Active] [bit] NOT NULL CONSTRAINT [DF_ErrorCatalog_IsActive] DEFAULT ((1)),
    CONSTRAINT [PK_System_Error_Catalog] PRIMARY KEY CLUSTERED ([Error_Code] ASC)
);
END;
GO

-- Table: [dbo].[System_Error_Logs] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.System_Error_Logs', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[System_Error_Logs] (
    [LogID] [int] IDENTITY(1, 1) NOT NULL,
    [ErrorMessage] [nvarchar](MAX) NOT NULL,
    [StackTrace] [nvarchar](MAX) NULL,
    [ThreadType] [nvarchar](50) NULL,
    [User_ID] [int] NULL,
    [Created_Date] [datetime] NULL CONSTRAINT [DF__System_Er__Creat__31A25463] DEFAULT (getdate()),
    CONSTRAINT [PK__System_E__5E5499A8B08C2DB2] PRIMARY KEY CLUSTERED ([LogID] ASC)
);
END;
GO

-- Table: [dbo].[System_Ledger] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.System_Ledger', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[System_Ledger] (
    [Ledger_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Doc_Type_ID] [int] NULL,
    [Doc_ID] [int] NULL,
    [Acc_ID] [nvarchar](100) NULL,
    [Debit_Local] [decimal](18, 2) NULL,
    [Credit_Local] [decimal](18, 2) NULL,
    [Currency_ID] [int] NULL,
    [Amount_Foreign] [decimal](18, 2) NULL,
    [Exchange_Rate] [decimal](18, 6) NULL,
    [Post_Date] [datetime] NULL CONSTRAINT [DF__System_Le__Post___125EB334] DEFAULT (getdate()),
    [Notes] [nvarchar](500) NULL,
    [Source_Doc_No] [nvarchar](50) NULL,
    CONSTRAINT [PK__System_L__16FE93F0D37AA64F] PRIMARY KEY CLUSTERED ([Ledger_ID] ASC)
);
END;
GO

-- Table: [dbo].[System_Record_Locks] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.System_Record_Locks', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[System_Record_Locks] (
    [Table_Name] [nvarchar](128) NOT NULL,
    [Record_ID] [nvarchar](100) NOT NULL,
    [Locked_By_User_ID] [int] NOT NULL,
    [Locked_By_User_Name] [nvarchar](200) NOT NULL,
    [Machine_Name] [nvarchar](150) NOT NULL,
    [Form_Instance_ID] [nvarchar](64) NOT NULL,
    [Locked_At] [datetime] NOT NULL CONSTRAINT [DF_System_Record_Locks_LockedAt] DEFAULT (getdate()),
    [Expires_At] [datetime] NOT NULL,
    CONSTRAINT [PK_System_Record_Locks] PRIMARY KEY CLUSTERED ([Table_Name] ASC, [Record_ID] ASC)
);
END;
GO

-- Table: [dbo].[System_Settings] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.System_Settings', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[System_Settings] (
    [Setting_Key] [nvarchar](100) NOT NULL,
    [Module_Key] [nvarchar](50) NOT NULL,
    [Setting_Value] [nvarchar](500) NULL,
    [Value_Type] [nvarchar](20) NOT NULL CONSTRAINT [DF_System_Settings_ValueType] DEFAULT (N'STRING'),
    [Display_Name] [nvarchar](150) NOT NULL,
    [Description] [nvarchar](300) NULL,
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NOT NULL CONSTRAINT [DF_System_Settings_UpdatedAt] DEFAULT (getdate()),
    CONSTRAINT [PK_System_Settings] PRIMARY KEY CLUSTERED ([Setting_Key] ASC)
);
END;
GO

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

-- Table: [dbo].[Units] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Units', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Units] (
    [Unit_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Unit_Name] [nvarchar](50) NOT NULL,
    [Conversion_Factor] [decimal](18, 4) NULL CONSTRAINT [DF__Units__Conversio__3F466844] DEFAULT ((1.0000)),
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Units__Created_A__09946309] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF_Units_Is_Deleted] DEFAULT ((0)),
    CONSTRAINT [PK__Units__27556B9856B35D6C] PRIMARY KEY CLUSTERED ([Unit_ID] ASC)
);
END;
GO

-- Table: [dbo].[User_Permissions] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.User_Permissions', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[User_Permissions] (
    [User_ID] [int] NOT NULL,
    [Permission_Code] [nvarchar](100) NOT NULL,
    [Can_View] [bit] NOT NULL CONSTRAINT [DF_UserPerm_View] DEFAULT ((0)),
    [Can_Add] [bit] NOT NULL CONSTRAINT [DF_UserPerm_Add] DEFAULT ((0)),
    [Can_Edit] [bit] NOT NULL CONSTRAINT [DF_UserPerm_Edit] DEFAULT ((0)),
    [Can_Delete] [bit] NOT NULL CONSTRAINT [DF_UserPerm_Delete] DEFAULT ((0)),
    [Can_Print] [bit] NOT NULL CONSTRAINT [DF_UserPerm_Print] DEFAULT ((0)),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NOT NULL CONSTRAINT [DF_UserPerm_UpdatedAt] DEFAULT (getdate()),
    CONSTRAINT [PK_User_Permissions] PRIMARY KEY CLUSTERED ([User_ID] ASC, [Permission_Code] ASC)
);
END;
GO

-- Table: [dbo].[Users] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Users] (
    [User_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Username] [nvarchar](100) NOT NULL,
    [Password_Hash] [nvarchar](255) NOT NULL,
    [Full_Name] [nvarchar](250) NULL,
    [Is_Active] [bit] NOT NULL CONSTRAINT [DF__Users__Is_Active__795DFB40] DEFAULT ((1)),
    [Is_SuperAdmin] [bit] NOT NULL CONSTRAINT [DF__Users__Is_SuperA__7A521F79] DEFAULT ((0)),
    [Created_By] [int] NULL,
    [Created_At] [datetime] NOT NULL CONSTRAINT [DF__Users__Created_A__7B4643B2] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    CONSTRAINT [PK__Users__206D9190AC3091AF] PRIMARY KEY CLUSTERED ([User_ID] ASC),
    CONSTRAINT [UQ_Users_Username] UNIQUE NONCLUSTERED ([Username] ASC)
);
END;
GO

-- 3. Non-constraint Indexes
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AuctionSales_ReceiptID' AND object_id = OBJECT_ID(N'dbo.Auction_Sales_Details'))
    CREATE NONCLUSTERED INDEX [IX_AuctionSales_ReceiptID] ON [dbo].[Auction_Sales_Details] ([Receipt_ID] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_FarmerInvoices_FarmerID' AND object_id = OBJECT_ID(N'dbo.Farmer_Invoices_Header'))
    CREATE NONCLUSTERED INDEX [IX_FarmerInvoices_FarmerID] ON [dbo].[Farmer_Invoices_Header] ([Farmer_ID] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ShipmentDetails_FarmerID' AND object_id = OBJECT_ID(N'dbo.Shipment_Receipt_Details'))
    CREATE NONCLUSTERED INDEX [IX_ShipmentDetails_FarmerID] ON [dbo].[Shipment_Receipt_Details] ([Farmer_ID] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ShipmentDetails_ShipmentID' AND object_id = OBJECT_ID(N'dbo.Shipment_Receipt_Details'))
    CREATE NONCLUSTERED INDEX [IX_ShipmentDetails_ShipmentID] ON [dbo].[Shipment_Receipt_Details] ([Shipment_ID] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Sys_Themes_SingleDefault' AND object_id = OBJECT_ID(N'dbo.Sys_Themes'))
    CREATE UNIQUE NONCLUSTERED INDEX [UX_Sys_Themes_SingleDefault] ON [dbo].[Sys_Themes] ([Is_Default] ASC) WHERE ([Is_Default]=(1));
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_System_Record_Locks_ExpiresAt' AND object_id = OBJECT_ID(N'dbo.System_Record_Locks'))
    CREATE NONCLUSTERED INDEX [IX_System_Record_Locks_ExpiresAt] ON [dbo].[System_Record_Locks] ([Expires_At] ASC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_System_Settings_Module_Key' AND object_id = OBJECT_ID(N'dbo.System_Settings'))
    CREATE NONCLUSTERED INDEX [IX_System_Settings_Module_Key] ON [dbo].[System_Settings] ([Module_Key] ASC);
GO


-- 4. Foreign Keys
-- Foreign Keys for AlRowad_ERP_Dev (run after all CREATE TABLE statements)
IF OBJECT_ID(N'dbo.FK_Account_Allowed_Currencies_Currencies', N'F') IS NULL
    ALTER TABLE [dbo].[Account_Allowed_Currencies] WITH CHECK ADD CONSTRAINT [FK_Account_Allowed_Currencies_Currencies] FOREIGN KEY ([Cur_ID]) REFERENCES [dbo].[Currencies] ([Cur_ID]) ON DELETE CASCADE ON UPDATE CASCADE;
GO
IF OBJECT_ID(N'dbo.FK_Accounts_Account_Natures', N'F') IS NULL
    ALTER TABLE [dbo].[Accounts] WITH CHECK ADD CONSTRAINT [FK_Accounts_Account_Natures] FOREIGN KEY ([Acc_Nature]) REFERENCES [dbo].[Account_Natures] ([Nature_ID]);
GO
IF OBJECT_ID(N'dbo.FK_Accounts_Account_Reports', N'F') IS NULL
    ALTER TABLE [dbo].[Accounts] WITH CHECK ADD CONSTRAINT [FK_Accounts_Account_Reports] FOREIGN KEY ([Report_Type]) REFERENCES [dbo].[Account_Reports] ([Report_ID]);
GO
IF OBJECT_ID(N'dbo.FK_Accounts_Account_Types', N'F') IS NULL
    ALTER TABLE [dbo].[Accounts] WITH CHECK ADD CONSTRAINT [FK_Accounts_Account_Types] FOREIGN KEY ([Acc_Type]) REFERENCES [dbo].[Account_Types] ([Type_ID]);
GO
IF OBJECT_ID(N'dbo.FK_Accounts_Currencies', N'F') IS NULL
    ALTER TABLE [dbo].[Accounts] WITH CHECK ADD CONSTRAINT [FK_Accounts_Currencies] FOREIGN KEY ([Cur_ID]) REFERENCES [dbo].[Currencies] ([Cur_ID]);
GO
IF OBJECT_ID(N'dbo.FK_Accounts_Parent', N'F') IS NULL
    ALTER TABLE [dbo].[Accounts] WITH CHECK ADD CONSTRAINT [FK_Accounts_Parent] FOREIGN KEY ([Parent_ID]) REFERENCES [dbo].[Accounts] ([Acc_ID]);
GO
IF OBJECT_ID(N'dbo.FK_AgencySettings_HandlingAcc', N'F') IS NULL
    ALTER TABLE [dbo].[Agency_Settings] WITH CHECK ADD CONSTRAINT [FK_AgencySettings_HandlingAcc] FOREIGN KEY ([Handling_Payable_Account_ID]) REFERENCES [dbo].[Accounts] ([Acc_ID]);
GO
IF OBJECT_ID(N'dbo.FK_AgencySettings_IncomeAcc', N'F') IS NULL
    ALTER TABLE [dbo].[Agency_Settings] WITH CHECK ADD CONSTRAINT [FK_AgencySettings_IncomeAcc] FOREIGN KEY ([Commission_Income_Account_ID]) REFERENCES [dbo].[Accounts] ([Acc_ID]);
GO
IF OBJECT_ID(N'dbo.FK_BuyerInvDetails_Farmer', N'F') IS NULL
    ALTER TABLE [dbo].[Auction_Buyer_Invoices_Details] WITH CHECK ADD CONSTRAINT [FK_BuyerInvDetails_Farmer] FOREIGN KEY ([Farmer_ID]) REFERENCES [dbo].[Suppliers] ([Supp_ID]);
GO
IF OBJECT_ID(N'dbo.FK_BuyerInvDetails_Header', N'F') IS NULL
    ALTER TABLE [dbo].[Auction_Buyer_Invoices_Details] WITH CHECK ADD CONSTRAINT [FK_BuyerInvDetails_Header] FOREIGN KEY ([Invoice_ID]) REFERENCES [dbo].[Auction_Buyer_Invoices_Header] ([Invoice_ID]);
GO
IF OBJECT_ID(N'dbo.FK_BuyerInvDetails_Item', N'F') IS NULL
    ALTER TABLE [dbo].[Auction_Buyer_Invoices_Details] WITH CHECK ADD CONSTRAINT [FK_BuyerInvDetails_Item] FOREIGN KEY ([Item_ID]) REFERENCES [dbo].[Items] ([Item_ID]);
GO
IF OBJECT_ID(N'dbo.FK_BuyerInvDetails_Receipt', N'F') IS NULL
    ALTER TABLE [dbo].[Auction_Buyer_Invoices_Details] WITH CHECK ADD CONSTRAINT [FK_BuyerInvDetails_Receipt] FOREIGN KEY ([Source_Receipt_ID]) REFERENCES [dbo].[Auction_Receipt_Headers] ([Receipt_ID]);
GO
IF OBJECT_ID(N'dbo.FK_BuyerInvDetails_SourceAuction', N'F') IS NULL
    ALTER TABLE [dbo].[Auction_Buyer_Invoices_Details] WITH CHECK ADD CONSTRAINT [FK_BuyerInvDetails_SourceAuction] FOREIGN KEY ([Source_Auction_Detail_ID]) REFERENCES [dbo].[Auction_Sales_Details] ([Detail_ID]);
GO
IF OBJECT_ID(N'dbo.FK_BuyerInvDetails_Unit', N'F') IS NULL
    ALTER TABLE [dbo].[Auction_Buyer_Invoices_Details] WITH CHECK ADD CONSTRAINT [FK_BuyerInvDetails_Unit] FOREIGN KEY ([Unit_ID]) REFERENCES [dbo].[Units] ([Unit_ID]);
GO
IF OBJECT_ID(N'dbo.FK_BuyerInv_Customer', N'F') IS NULL
    ALTER TABLE [dbo].[Auction_Buyer_Invoices_Header] WITH CHECK ADD CONSTRAINT [FK_BuyerInv_Customer] FOREIGN KEY ([Buyer_ID]) REFERENCES [dbo].[Customers] ([Cust_ID]);
GO
IF OBJECT_ID(N'dbo.FK_BuyerInv_Journal', N'F') IS NULL
    ALTER TABLE [dbo].[Auction_Buyer_Invoices_Header] WITH CHECK ADD CONSTRAINT [FK_BuyerInv_Journal] FOREIGN KEY ([Ledger_Journal_ID]) REFERENCES [dbo].[Journal_Entries] ([Journal_ID]);
GO
IF OBJECT_ID(N'dbo.FK_AuctionReceipt_Farmer', N'F') IS NULL
    ALTER TABLE [dbo].[Auction_Receipt_Headers] WITH CHECK ADD CONSTRAINT [FK_AuctionReceipt_Farmer] FOREIGN KEY ([Farmer_ID]) REFERENCES [dbo].[Suppliers] ([Supp_ID]);
GO
IF OBJECT_ID(N'dbo.FK_AuctionSales_Buyer', N'F') IS NULL
    ALTER TABLE [dbo].[Auction_Sales_Details] WITH CHECK ADD CONSTRAINT [FK_AuctionSales_Buyer] FOREIGN KEY ([Buyer_ID]) REFERENCES [dbo].[Customers] ([Cust_ID]);
GO
IF OBJECT_ID(N'dbo.FK_AuctionSales_BuyerInvoice', N'F') IS NULL
    ALTER TABLE [dbo].[Auction_Sales_Details] WITH CHECK ADD CONSTRAINT [FK_AuctionSales_BuyerInvoice] FOREIGN KEY ([Buyer_Invoice_ID]) REFERENCES [dbo].[Auction_Buyer_Invoices_Header] ([Invoice_ID]);
GO
IF OBJECT_ID(N'dbo.FK_AuctionSales_Header', N'F') IS NULL
    ALTER TABLE [dbo].[Auction_Sales_Details] WITH CHECK ADD CONSTRAINT [FK_AuctionSales_Header] FOREIGN KEY ([Receipt_ID]) REFERENCES [dbo].[Auction_Receipt_Headers] ([Receipt_ID]);
GO
IF OBJECT_ID(N'dbo.FK_AuctionSales_Item', N'F') IS NULL
    ALTER TABLE [dbo].[Auction_Sales_Details] WITH CHECK ADD CONSTRAINT [FK_AuctionSales_Item] FOREIGN KEY ([Item_ID]) REFERENCES [dbo].[Items] ([Item_ID]);
GO
IF OBJECT_ID(N'dbo.FK_AuctionSales_Unit', N'F') IS NULL
    ALTER TABLE [dbo].[Auction_Sales_Details] WITH CHECK ADD CONSTRAINT [FK_AuctionSales_Unit] FOREIGN KEY ([Unit_ID]) REFERENCES [dbo].[Units] ([Unit_ID]);
GO
IF OBJECT_ID(N'dbo.FK_Details_Accounts', N'F') IS NULL
    ALTER TABLE [dbo].[Cash_Voucher_Details] WITH CHECK ADD CONSTRAINT [FK_Details_Accounts] FOREIGN KEY ([Acc_ID]) REFERENCES [dbo].[Accounts] ([Acc_ID]);
GO
IF OBJECT_ID(N'dbo.FK_Details_Currencies', N'F') IS NULL
    ALTER TABLE [dbo].[Cash_Voucher_Details] WITH CHECK ADD CONSTRAINT [FK_Details_Currencies] FOREIGN KEY ([Currency_ID]) REFERENCES [dbo].[Currencies] ([Cur_ID]);
GO
IF OBJECT_ID(N'dbo.FK_Details_Vouchers', N'F') IS NULL
    ALTER TABLE [dbo].[Cash_Voucher_Details] WITH CHECK ADD CONSTRAINT [FK_Details_Vouchers] FOREIGN KEY ([Voucher_ID]) REFERENCES [dbo].[Cash_Vouchers] ([Voucher_ID]);
GO
IF OBJECT_ID(N'dbo.FK_PaymentVouchers_DocTypes', N'F') IS NULL
    ALTER TABLE [dbo].[Cash_Vouchers] WITH CHECK ADD CONSTRAINT [FK_PaymentVouchers_DocTypes] FOREIGN KEY ([Doc_Type_ID]) REFERENCES [dbo].[Doc_Types] ([Doc_Type_ID]);
GO
IF OBJECT_ID(N'dbo.FK_CurHistory_Currencies', N'F') IS NULL
    ALTER TABLE [dbo].[Currency_Rates_History] WITH CHECK ADD CONSTRAINT [FK_CurHistory_Currencies] FOREIGN KEY ([Cur_ID]) REFERENCES [dbo].[Currencies] ([Cur_ID]) ON DELETE CASCADE;
GO
IF OBJECT_ID(N'dbo.FK_Customers_Accounts', N'F') IS NULL
    ALTER TABLE [dbo].[Customers] WITH CHECK ADD CONSTRAINT [FK_Customers_Accounts] FOREIGN KEY ([Acc_ID]) REFERENCES [dbo].[Accounts] ([Acc_ID]);
GO
IF OBJECT_ID(N'dbo.FK_FarmerInvDetails_Header', N'F') IS NULL
    ALTER TABLE [dbo].[Farmer_Invoices_Details] WITH CHECK ADD CONSTRAINT [FK_FarmerInvDetails_Header] FOREIGN KEY ([Invoice_ID]) REFERENCES [dbo].[Farmer_Invoices_Header] ([Invoice_ID]);
GO
IF OBJECT_ID(N'dbo.FK_FarmerInvDetails_Item', N'F') IS NULL
    ALTER TABLE [dbo].[Farmer_Invoices_Details] WITH CHECK ADD CONSTRAINT [FK_FarmerInvDetails_Item] FOREIGN KEY ([Item_ID]) REFERENCES [dbo].[Items] ([Item_ID]);
GO
IF OBJECT_ID(N'dbo.FK_FarmerInvDetails_ShipmentDetail', N'F') IS NULL
    ALTER TABLE [dbo].[Farmer_Invoices_Details] WITH CHECK ADD CONSTRAINT [FK_FarmerInvDetails_ShipmentDetail] FOREIGN KEY ([Source_Shipment_Detail_ID]) REFERENCES [dbo].[Shipment_Receipt_Details] ([Detail_ID]);
GO
IF OBJECT_ID(N'dbo.FK_FarmerInvDetails_Unit', N'F') IS NULL
    ALTER TABLE [dbo].[Farmer_Invoices_Details] WITH CHECK ADD CONSTRAINT [FK_FarmerInvDetails_Unit] FOREIGN KEY ([Unit_ID]) REFERENCES [dbo].[Units] ([Unit_ID]);
GO
IF OBJECT_ID(N'dbo.FK_FarmerInvoice_Farmer', N'F') IS NULL
    ALTER TABLE [dbo].[Farmer_Invoices_Header] WITH CHECK ADD CONSTRAINT [FK_FarmerInvoice_Farmer] FOREIGN KEY ([Farmer_ID]) REFERENCES [dbo].[Suppliers] ([Supp_ID]);
GO
IF OBJECT_ID(N'dbo.FK_FarmerInvoice_Journal', N'F') IS NULL
    ALTER TABLE [dbo].[Farmer_Invoices_Header] WITH CHECK ADD CONSTRAINT [FK_FarmerInvoice_Journal] FOREIGN KEY ([Ledger_Journal_ID]) REFERENCES [dbo].[Journal_Entries] ([Journal_ID]);
GO
IF OBJECT_ID(N'dbo.FK_InvoiceDetails_Header', N'F') IS NULL
    ALTER TABLE [dbo].[Invoice_Details] WITH CHECK ADD CONSTRAINT [FK_InvoiceDetails_Header] FOREIGN KEY ([Invoice_ID]) REFERENCES [dbo].[Invoice_Header] ([Invoice_ID]) ON DELETE CASCADE;
GO
IF OBJECT_ID(N'dbo.FK_InvoiceDetails_Items', N'F') IS NULL
    ALTER TABLE [dbo].[Invoice_Details] WITH CHECK ADD CONSTRAINT [FK_InvoiceDetails_Items] FOREIGN KEY ([Item_ID]) REFERENCES [dbo].[Items] ([Item_ID]);
GO
IF OBJECT_ID(N'dbo.FK_InvoiceDetails_Stores', N'F') IS NULL
    ALTER TABLE [dbo].[Invoice_Details] WITH CHECK ADD CONSTRAINT [FK_InvoiceDetails_Stores] FOREIGN KEY ([Store_ID]) REFERENCES [dbo].[Stores] ([Store_ID]);
GO
IF OBJECT_ID(N'dbo.FK_InvoiceDetails_Units', N'F') IS NULL
    ALTER TABLE [dbo].[Invoice_Details] WITH CHECK ADD CONSTRAINT [FK_InvoiceDetails_Units] FOREIGN KEY ([Unit_ID]) REFERENCES [dbo].[Units] ([Unit_ID]);
GO
IF OBJECT_ID(N'dbo.FK_InvoiceHeader_Customers', N'F') IS NULL
    ALTER TABLE [dbo].[Invoice_Header] WITH CHECK ADD CONSTRAINT [FK_InvoiceHeader_Customers] FOREIGN KEY ([Cust_ID]) REFERENCES [dbo].[Customers] ([Cust_ID]);
GO
IF OBJECT_ID(N'dbo.FK_InvoiceHeader_DocTypes', N'F') IS NULL
    ALTER TABLE [dbo].[Invoice_Header] WITH CHECK ADD CONSTRAINT [FK_InvoiceHeader_DocTypes] FOREIGN KEY ([Doc_Type_ID]) REFERENCES [dbo].[Doc_Types] ([Doc_Type_ID]);
GO
IF OBJECT_ID(N'dbo.FK_InvoiceHeader_Suppliers', N'F') IS NULL
    ALTER TABLE [dbo].[Invoice_Header] WITH CHECK ADD CONSTRAINT [FK_InvoiceHeader_Suppliers] FOREIGN KEY ([Supp_ID]) REFERENCES [dbo].[Suppliers] ([Supp_ID]);
GO
IF OBJECT_ID(N'dbo.FK_ItemBal_Item', N'F') IS NULL
    ALTER TABLE [dbo].[Item_Balances] WITH CHECK ADD CONSTRAINT [FK_ItemBal_Item] FOREIGN KEY ([Item_ID]) REFERENCES [dbo].[Items] ([Item_ID]);
GO
IF OBJECT_ID(N'dbo.FK_ItemBal_Store', N'F') IS NULL
    ALTER TABLE [dbo].[Item_Balances] WITH CHECK ADD CONSTRAINT [FK_ItemBal_Store] FOREIGN KEY ([Store_ID]) REFERENCES [dbo].[Stores] ([Store_ID]);
GO
IF OBJECT_ID(N'dbo.FK_ItemUnits_Items', N'F') IS NULL
    ALTER TABLE [dbo].[Item_Units] WITH CHECK ADD CONSTRAINT [FK_ItemUnits_Items] FOREIGN KEY ([Item_ID]) REFERENCES [dbo].[Items] ([Item_ID]) ON DELETE CASCADE;
GO
IF OBJECT_ID(N'dbo.FK_ItemUnits_Units', N'F') IS NULL
    ALTER TABLE [dbo].[Item_Units] WITH CHECK ADD CONSTRAINT [FK_ItemUnits_Units] FOREIGN KEY ([Unit_ID]) REFERENCES [dbo].[Units] ([Unit_ID]) ON DELETE CASCADE;
GO
IF OBJECT_ID(N'dbo.FK__Items__Base_Unit__4222D4EF', N'F') IS NULL
    ALTER TABLE [dbo].[Items] WITH CHECK ADD CONSTRAINT [FK__Items__Base_Unit__4222D4EF] FOREIGN KEY ([Base_Unit_ID]) REFERENCES [dbo].[Units] ([Unit_ID]);
GO
IF OBJECT_ID(N'dbo.FK_Items_Units', N'F') IS NULL
    ALTER TABLE [dbo].[Items] WITH CHECK ADD CONSTRAINT [FK_Items_Units] FOREIGN KEY ([Base_Unit_ID]) REFERENCES [dbo].[Units] ([Unit_ID]) ON UPDATE CASCADE;
GO
IF OBJECT_ID(N'dbo.FK_Journal_Details_Journal_Entries', N'F') IS NULL
    ALTER TABLE [dbo].[Journal_Details] WITH CHECK ADD CONSTRAINT [FK_Journal_Details_Journal_Entries] FOREIGN KEY ([Journal_ID]) REFERENCES [dbo].[Journal_Entries] ([Journal_ID]) ON DELETE CASCADE;
GO
IF OBJECT_ID(N'dbo.FK_JournalDetails_Accounts', N'F') IS NULL
    ALTER TABLE [dbo].[Journal_Details] WITH CHECK ADD CONSTRAINT [FK_JournalDetails_Accounts] FOREIGN KEY ([Acc_ID]) REFERENCES [dbo].[Accounts] ([Acc_ID]);
GO
IF OBJECT_ID(N'dbo.FK_Manual_Details_Header', N'F') IS NULL
    ALTER TABLE [dbo].[Manual_Journal_Voucher_Details] WITH CHECK ADD CONSTRAINT [FK_Manual_Details_Header] FOREIGN KEY ([Voucher_ID]) REFERENCES [dbo].[Manual_Journal_Vouchers] ([Voucher_ID]) ON DELETE CASCADE;
GO
IF OBJECT_ID(N'dbo.FK_ShipmentDetails_Farmer', N'F') IS NULL
    ALTER TABLE [dbo].[Shipment_Receipt_Details] WITH CHECK ADD CONSTRAINT [FK_ShipmentDetails_Farmer] FOREIGN KEY ([Farmer_ID]) REFERENCES [dbo].[Suppliers] ([Supp_ID]);
GO
IF OBJECT_ID(N'dbo.FK_ShipmentDetails_Header', N'F') IS NULL
    ALTER TABLE [dbo].[Shipment_Receipt_Details] WITH CHECK ADD CONSTRAINT [FK_ShipmentDetails_Header] FOREIGN KEY ([Shipment_ID]) REFERENCES [dbo].[Shipment_Receipt_Headers] ([Shipment_ID]);
GO
IF OBJECT_ID(N'dbo.FK_ShipmentDetails_Item', N'F') IS NULL
    ALTER TABLE [dbo].[Shipment_Receipt_Details] WITH CHECK ADD CONSTRAINT [FK_ShipmentDetails_Item] FOREIGN KEY ([Item_ID]) REFERENCES [dbo].[Items] ([Item_ID]);
GO
IF OBJECT_ID(N'dbo.FK_ShipmentDetails_Unit', N'F') IS NULL
    ALTER TABLE [dbo].[Shipment_Receipt_Details] WITH CHECK ADD CONSTRAINT [FK_ShipmentDetails_Unit] FOREIGN KEY ([Unit_ID]) REFERENCES [dbo].[Units] ([Unit_ID]);
GO
IF OBJECT_ID(N'dbo.FK_ShipmentHeaders_StatusCode', N'F') IS NULL
    ALTER TABLE [dbo].[Shipment_Receipt_Headers] WITH CHECK ADD CONSTRAINT [FK_ShipmentHeaders_StatusCode] FOREIGN KEY ([Status_Code]) REFERENCES [dbo].[Shipment_Statuses] ([Status_Code]);
GO
IF OBJECT_ID(N'dbo.FK_Suppliers_Accounts', N'F') IS NULL
    ALTER TABLE [dbo].[Suppliers] WITH CHECK ADD CONSTRAINT [FK_Suppliers_Accounts] FOREIGN KEY ([Acc_ID]) REFERENCES [dbo].[Accounts] ([Acc_ID]);
GO
IF OBJECT_ID(N'dbo.FK_Sys_Theme_Tokens_Sys_Themes', N'F') IS NULL
    ALTER TABLE [dbo].[Sys_Theme_Tokens] WITH CHECK ADD CONSTRAINT [FK_Sys_Theme_Tokens_Sys_Themes] FOREIGN KEY ([ThemeID]) REFERENCES [dbo].[Sys_Themes] ([ThemeID]);
GO
IF OBJECT_ID(N'dbo.FK_Sys_User_Themes_Theme', N'F') IS NULL
    ALTER TABLE [dbo].[Sys_User_Themes] WITH CHECK ADD CONSTRAINT [FK_Sys_User_Themes_Theme] FOREIGN KEY ([ThemeID]) REFERENCES [dbo].[Sys_Themes] ([ThemeID]);
GO
IF OBJECT_ID(N'dbo.FK_Sys_User_Themes_Users', N'F') IS NULL
    ALTER TABLE [dbo].[Sys_User_Themes] WITH CHECK ADD CONSTRAINT [FK_Sys_User_Themes_Users] FOREIGN KEY ([User_ID]) REFERENCES [dbo].[Users] ([User_ID]);
GO
IF OBJECT_ID(N'dbo.FK_AuditLog_Users', N'F') IS NULL
    ALTER TABLE [dbo].[System_Audit_Log] WITH CHECK ADD CONSTRAINT [FK_AuditLog_Users] FOREIGN KEY ([User_ID]) REFERENCES [dbo].[Users] ([User_ID]);
GO
IF OBJECT_ID(N'dbo.FK_Ledger_Accounts', N'F') IS NULL
    ALTER TABLE [dbo].[System_Ledger] WITH CHECK ADD CONSTRAINT [FK_Ledger_Accounts] FOREIGN KEY ([Acc_ID]) REFERENCES [dbo].[Accounts] ([Acc_ID]);
GO
IF OBJECT_ID(N'dbo.FK_User_Permissions_Permissions', N'F') IS NULL
    ALTER TABLE [dbo].[User_Permissions] WITH CHECK ADD CONSTRAINT [FK_User_Permissions_Permissions] FOREIGN KEY ([Permission_Code]) REFERENCES [dbo].[Permissions] ([Permission_Code]);
GO
IF OBJECT_ID(N'dbo.FK_User_Permissions_Users', N'F') IS NULL
    ALTER TABLE [dbo].[User_Permissions] WITH CHECK ADD CONSTRAINT [FK_User_Permissions_Users] FOREIGN KEY ([User_ID]) REFERENCES [dbo].[Users] ([User_ID]);
GO


-- 5. Functions

	CREATE FUNCTION dbo.fn_diagramobjects() 
	RETURNS int
	WITH EXECUTE AS N'dbo'
	AS
	BEGIN
		declare @id_upgraddiagrams		int
		declare @id_sysdiagrams			int
		declare @id_helpdiagrams		int
		declare @id_helpdiagramdefinition	int
		declare @id_creatediagram	int
		declare @id_renamediagram	int
		declare @id_alterdiagram 	int 
		declare @id_dropdiagram		int
		declare @InstalledObjects	int

		select @InstalledObjects = 0

		select 	@id_upgraddiagrams = object_id(N'dbo.sp_upgraddiagrams'),
			@id_sysdiagrams = object_id(N'dbo.sysdiagrams'),
			@id_helpdiagrams = object_id(N'dbo.sp_helpdiagrams'),
			@id_helpdiagramdefinition = object_id(N'dbo.sp_helpdiagramdefinition'),
			@id_creatediagram = object_id(N'dbo.sp_creatediagram'),
			@id_renamediagram = object_id(N'dbo.sp_renamediagram'),
			@id_alterdiagram = object_id(N'dbo.sp_alterdiagram'), 
			@id_dropdiagram = object_id(N'dbo.sp_dropdiagram')

		if @id_upgraddiagrams is not null
			select @InstalledObjects = @InstalledObjects + 1
		if @id_sysdiagrams is not null
			select @InstalledObjects = @InstalledObjects + 2
		if @id_helpdiagrams is not null
			select @InstalledObjects = @InstalledObjects + 4
		if @id_helpdiagramdefinition is not null
			select @InstalledObjects = @InstalledObjects + 8
		if @id_creatediagram is not null
			select @InstalledObjects = @InstalledObjects + 16
		if @id_renamediagram is not null
			select @InstalledObjects = @InstalledObjects + 32
		if @id_alterdiagram  is not null
			select @InstalledObjects = @InstalledObjects + 64
		if @id_dropdiagram is not null
			select @InstalledObjects = @InstalledObjects + 128
		
		return @InstalledObjects 
	END
GO

-- 6. Views
-- 🚀 تحديث الـ View ليقوم بجلب اسم العملة بدلاً من الكود الرقمي
CREATE   VIEW Vw_Account_Active_Currencies
AS
SELECT 
    a.Acc_ID AS [رقم_الحساب],
    a.Acc_Name AS [اسم_الحساب],
    a.Account_Level AS [المستوى],
    -- 👈 تعديل عبقري: جلب اسم العملة من جدول العملات مباشرة
    c.Cur_Name AS [العملة_المفعلة], 
    CASE 
        WHEN ac.Is_Frozen = 1 THEN N'مجمّدة'
        ELSE N'نشطة'
    END AS [حالة_العملة]
FROM dbo.Account_Allowed_Currencies ac
INNER JOIN dbo.Accounts a ON LTRIM(RTRIM(a.Acc_ID)) = LTRIM(RTRIM(ac.Acc_ID))
-- 👈 ربط جدول العملات الأساسي (تأكد من أن اسم الجدول Currencies واسم الحقل Cur_Name مطابق عندك)
INNER JOIN dbo.Currencies c ON ac.Cur_ID = c.Cur_ID 
WHERE ac.Is_Active = 1;
GO



-- ========================================================
-- [المرحلة 4]: تحديث الفيو الكلي ليعمل بشكل مرن ونظيف
-- ========================================================
CREATE   VIEW Vw_Full_Accounts_Directory_With_Currencies
AS
SELECT 
    ac.Account_Currency_ID AS [Account_Currency_ID],
    a.Acc_ID AS [رقم_الحساب],
    a.Acc_Name AS [اسم_الحساب],
    a.Acc_Type AS [المستوى], 
    ISNULL(c.Cur_Name, N'---') AS [العملة_المفعلة], 
    CASE 
        WHEN ac.Is_Frozen = 1 THEN N'مجمّدة'
        WHEN ac.Is_Active = 1 THEN N'نشطة'
        ELSE N'---'
    END AS [حالة_العملة]
FROM dbo.Accounts_Chart a
LEFT JOIN dbo.Account_Allowed_Currencies ac ON a.Acc_ID = ac.Acc_ID
LEFT JOIN dbo.Currencies c ON ac.Cur_ID = c.Cur_ID;
GO

-- 7. Stored Procedures

CREATE PROCEDURE [dbo].[GetAccountStatement]
    @AccID NVARCHAR(100),
    @FromDate DATETIME,
    @ToDate DATETIME,
    @CurrencyID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @StartDate DATETIME = CAST(@FromDate AS DATE);
    DECLARE @EndDateExclusive DATETIME = DATEADD(DAY, 1, CAST(@ToDate AS DATE));

    ;WITH PostedTransactions AS (
        SELECT
            je.Journal_ID AS Source_ID,
            je.Entry_Date AS Trans_Date,
            ISNULL(NULLIF(LTRIM(RTRIM(d.Description)), N''), ISNULL(NULLIF(LTRIM(RTRIM(je.Description)), N''), N'قيد يومية')) AS Description,
            CASE
                WHEN ISNULL(d.Cur_ID, 1) <> 1 AND ISNULL(d.Foreign_Debit, 0) > 0
                    THEN CAST(d.Foreign_Debit AS DECIMAL(18,2))
                ELSE CAST(ISNULL(d.Debit, 0.00) AS DECIMAL(18,2))
            END AS Debit,
            CASE
                WHEN ISNULL(d.Cur_ID, 1) <> 1 AND ISNULL(d.Foreign_Credit, 0) > 0
                    THEN CAST(d.Foreign_Credit AS DECIMAL(18,2))
                ELSE CAST(ISNULL(d.Credit, 0.00) AS DECIMAL(18,2))
            END AS Credit,
            N'مرحّل' AS Post_Status,
            ISNULL(d.Cur_ID, 1) AS Currency_ID,
            ISNULL(c.Cur_Name, N'ريال يمني') AS Currency_Name,
            ISNULL(je.Entry_Type, 1) AS Entry_Type
        FROM dbo.Journal_Details d
        INNER JOIN dbo.Journal_Entries je ON d.Journal_ID = je.Journal_ID
        LEFT JOIN dbo.Currencies c ON ISNULL(d.Cur_ID, 1) = c.Cur_ID
        WHERE LTRIM(RTRIM(d.Acc_ID)) = LTRIM(RTRIM(@AccID))
          AND ISNULL(je.Is_Posted, 0) = 1
          AND je.Entry_Date < @EndDateExclusive
          AND (@CurrencyID IS NULL OR @CurrencyID = 0 OR ISNULL(d.Cur_ID, 1) = @CurrencyID)
    ),
    ActiveCurrencies AS (
        SELECT DISTINCT Currency_ID, Currency_Name FROM PostedTransactions
    ),
    OpeningBalancesPerCurrency AS (
        SELECT
            ac.Currency_ID,
            ac.Currency_Name,
            ISNULL(SUM(t.Debit - t.Credit), 0.00) AS OpeningBalance
        FROM ActiveCurrencies ac
        LEFT JOIN PostedTransactions t
            ON ac.Currency_ID = t.Currency_ID
           AND (t.Trans_Date < @StartDate OR t.Entry_Type = 0)
        GROUP BY ac.Currency_ID, ac.Currency_Name
    ),
    StatementCTE AS (
        SELECT
            0 AS Source_ID,
            @StartDate AS Trans_Date,
            N'الرصيد الإفتتاحي' AS Description,
            CASE WHEN OpeningBalance >= 0 THEN ABS(OpeningBalance) ELSE 0.00 END AS Debit,
            CASE WHEN OpeningBalance < 0  THEN ABS(OpeningBalance) ELSE 0.00 END AS Credit,
            N'' AS Post_Status,
            Currency_ID,
            Currency_Name,
            0 AS OrderSort
        FROM OpeningBalancesPerCurrency

        UNION ALL

        SELECT
            Source_ID,
            Trans_Date,
            Description,
            Debit,
            Credit,
            Post_Status,
            Currency_ID,
            Currency_Name,
            1 AS OrderSort
        FROM PostedTransactions
        WHERE Trans_Date >= @StartDate
          AND Trans_Date < @EndDateExclusive
          AND Entry_Type <> 0
    )
    SELECT
        Source_ID,
        Trans_Date,
        Description,
        Debit,
        Credit,
        Post_Status,
        Currency_ID,
        Currency_Name,
        SUM(Debit - Credit) OVER (
            PARTITION BY Currency_ID
            ORDER BY OrderSort, Trans_Date, Source_ID
            ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
        ) AS Running_Balance
    FROM StatementCTE
    ORDER BY Currency_ID, OrderSort, Trans_Date, Source_ID;
END
GO

CREATE PROCEDURE [dbo].[GetAllowedCurrencies]
    @AccID NVARCHAR(100),         -- تم التعديل ليقبل كود الحساب النصي
    @ParentAccID NVARCHAR(100) = NULL 
AS
BEGIN
    SET NOCOUNT ON;

    -- إذا كان هناك حساب أب، نجلب فقط العملات المربوطة به (القيد الصارم)
    IF @ParentAccID IS NOT NULL AND @ParentAccID <> ''
    BEGIN
        SELECT c.Cur_ID, c.Cur_Name
        FROM Account_Allowed_Currencies ac
        INNER JOIN Currencies c ON ac.Cur_ID = c.Cur_ID
        WHERE ac.Acc_ID = @ParentAccID AND ac.Is_Active = 1;
    END
    -- جلب العملات الحالية للحساب إذا كنا في وضع التعديل
    ELSE IF @AccID IS NOT NULL AND @AccID <> ''
    BEGIN
        SELECT Cur_ID, Cur_Name FROM Currencies WHERE Is_Active = 1;
    END
    ELSE
    BEGIN
        SELECT Cur_ID, Cur_Name FROM Currencies WHERE Is_Active = 1;
    END
END;
GO


CREATE PROCEDURE [dbo].[GetUnpostedAccountStatement]
    @AccID NVARCHAR(100),
    @FromDate DATETIME,
    @ToDate DATETIME,
    @CurrencyID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @StartDate DATETIME = CAST(@FromDate AS DATE);
    DECLARE @EndDateExclusive DATETIME = DATEADD(DAY, 1, CAST(@ToDate AS DATE));

    ;WITH AllTransactions AS (
        SELECT
            je.Journal_ID AS Source_ID,
            je.Entry_Date AS Trans_Date,
            ISNULL(NULLIF(LTRIM(RTRIM(d.Description)), N''), ISNULL(NULLIF(LTRIM(RTRIM(je.Description)), N''), N'قيد يومية')) AS Description,
            CASE
                WHEN ISNULL(d.Cur_ID, 1) <> 1 AND ISNULL(d.Foreign_Debit, 0) > 0
                    THEN CAST(d.Foreign_Debit AS DECIMAL(18,2))
                ELSE CAST(ISNULL(d.Debit, 0.00) AS DECIMAL(18,2))
            END AS Debit,
            CASE
                WHEN ISNULL(d.Cur_ID, 1) <> 1 AND ISNULL(d.Foreign_Credit, 0) > 0
                    THEN CAST(d.Foreign_Credit AS DECIMAL(18,2))
                ELSE CAST(ISNULL(d.Credit, 0.00) AS DECIMAL(18,2))
            END AS Credit,
            CASE
                WHEN ISNULL(je.Is_Posted, 0) = 1 THEN N'مرحّل'
                ELSE N'غير مرحّل (مسودة)'
            END AS Post_Status,
            ISNULL(d.Cur_ID, 1) AS Currency_ID,
            ISNULL(c.Cur_Name, N'ريال يمني') AS Currency_Name,
            ISNULL(je.Entry_Type, 1) AS Entry_Type
        FROM dbo.Journal_Details d
        INNER JOIN dbo.Journal_Entries je ON d.Journal_ID = je.Journal_ID
        LEFT JOIN dbo.Currencies c ON ISNULL(d.Cur_ID, 1) = c.Cur_ID
        WHERE LTRIM(RTRIM(d.Acc_ID)) = LTRIM(RTRIM(@AccID))
          AND je.Entry_Date < @EndDateExclusive
          AND (@CurrencyID IS NULL OR @CurrencyID = 0 OR ISNULL(d.Cur_ID, 1) = @CurrencyID)
    ),
    ActiveCurrencies AS (
        SELECT DISTINCT Currency_ID, Currency_Name FROM AllTransactions
    ),
    OpeningBalancesPerCurrency AS (
        SELECT
            ac.Currency_ID,
            ac.Currency_Name,
            ISNULL(SUM(t.Debit - t.Credit), 0.00) AS OpeningBalance
        FROM ActiveCurrencies ac
        LEFT JOIN AllTransactions t
            ON ac.Currency_ID = t.Currency_ID
           AND (t.Trans_Date < @StartDate OR t.Entry_Type = 0)
        GROUP BY ac.Currency_ID, ac.Currency_Name
    ),
    StatementCTE AS (
        SELECT
            0 AS Source_ID,
            @StartDate AS Trans_Date,
            N'الرصيد الإفتتاحي' AS Description,
            CASE WHEN OpeningBalance >= 0 THEN ABS(OpeningBalance) ELSE 0.00 END AS Debit,
            CASE WHEN OpeningBalance < 0  THEN ABS(OpeningBalance) ELSE 0.00 END AS Credit,
            N'' AS Post_Status,
            Currency_ID,
            Currency_Name,
            0 AS OrderSort
        FROM OpeningBalancesPerCurrency

        UNION ALL

        SELECT
            Source_ID,
            Trans_Date,
            Description,
            Debit,
            Credit,
            Post_Status,
            Currency_ID,
            Currency_Name,
            1 AS OrderSort
        FROM AllTransactions
        WHERE Trans_Date >= @StartDate
          AND Trans_Date < @EndDateExclusive
          AND Entry_Type <> 0
    )
    SELECT
        Source_ID,
        Trans_Date,
        Description,
        Debit,
        Credit,
        Post_Status,
        Currency_ID,
        Currency_Name,
        SUM(Debit - Credit) OVER (
            PARTITION BY Currency_ID
            ORDER BY OrderSort, Trans_Date, Source_ID
            ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
        ) AS Running_Balance
    FROM StatementCTE
    ORDER BY Currency_ID, OrderSort, Trans_Date, Source_ID;
END
GO


	CREATE PROCEDURE dbo.sp_alterdiagram
	(
		@diagramname 	sysname,
		@owner_id	int	= null,
		@version 	int,
		@definition 	varbinary(max)
	)
	WITH EXECUTE AS 'dbo'
	AS
	BEGIN
		set nocount on
	
		declare @theId 			int
		declare @retval 		int
		declare @IsDbo 			int
		
		declare @UIDFound 		int
		declare @DiagId			int
		declare @ShouldChangeUID	int
	
		if(@diagramname is null)
		begin
			RAISERROR ('Invalid ARG', 16, 1)
			return -1
		end
	
		execute as caller;
		select @theId = DATABASE_PRINCIPAL_ID();	 
		select @IsDbo = IS_MEMBER(N'db_owner'); 
		if(@owner_id is null)
			select @owner_id = @theId;
		revert;
	
		select @ShouldChangeUID = 0
		select @DiagId = diagram_id, @UIDFound = principal_id from dbo.sysdiagrams where principal_id = @owner_id and name = @diagramname 
		
		if(@DiagId IS NULL or (@IsDbo = 0 and @theId <> @UIDFound))
		begin
			RAISERROR ('Diagram does not exist or you do not have permission.', 16, 1);
			return -3
		end
	
		if(@IsDbo <> 0)
		begin
			if(@UIDFound is null or USER_NAME(@UIDFound) is null) -- invalid principal_id
			begin
				select @ShouldChangeUID = 1 ;
			end
		end

		-- update dds data			
		update dbo.sysdiagrams set definition = @definition where diagram_id = @DiagId ;

		-- change owner
		if(@ShouldChangeUID = 1)
			update dbo.sysdiagrams set principal_id = @theId where diagram_id = @DiagId ;

		-- update dds version
		if(@version is not null)
			update dbo.sysdiagrams set version = @version where diagram_id = @DiagId ;

		return 0
	END
GO


	CREATE PROCEDURE dbo.sp_creatediagram
	(
		@diagramname 	sysname,
		@owner_id		int	= null, 	
		@version 		int,
		@definition 	varbinary(max)
	)
	WITH EXECUTE AS 'dbo'
	AS
	BEGIN
		set nocount on
	
		declare @theId int
		declare @retval int
		declare @IsDbo	int
		declare @userName sysname
		if(@version is null or @diagramname is null)
		begin
			RAISERROR (N'E_INVALIDARG', 16, 1);
			return -1
		end
	
		execute as caller;
		select @theId = DATABASE_PRINCIPAL_ID(); 
		select @IsDbo = IS_MEMBER(N'db_owner');
		revert; 
		
		if @owner_id is null
		begin
			select @owner_id = @theId;
		end
		else
		begin
			if @theId <> @owner_id
			begin
				if @IsDbo = 0
				begin
					RAISERROR (N'E_INVALIDARG', 16, 1);
					return -1
				end
				select @theId = @owner_id
			end
		end
		-- next 2 line only for test, will be removed after define name unique
		if EXISTS(select diagram_id from dbo.sysdiagrams where principal_id = @theId and name = @diagramname)
		begin
			RAISERROR ('The name is already used.', 16, 1);
			return -2
		end
	
		insert into dbo.sysdiagrams(name, principal_id , version, definition)
				VALUES(@diagramname, @theId, @version, @definition) ;
		
		select @retval = @@IDENTITY 
		return @retval
	END
GO


	CREATE PROCEDURE dbo.sp_dropdiagram
	(
		@diagramname 	sysname,
		@owner_id	int	= null
	)
	WITH EXECUTE AS 'dbo'
	AS
	BEGIN
		set nocount on
		declare @theId 			int
		declare @IsDbo 			int
		
		declare @UIDFound 		int
		declare @DiagId			int
	
		if(@diagramname is null)
		begin
			RAISERROR ('Invalid value', 16, 1);
			return -1
		end
	
		EXECUTE AS CALLER;
		select @theId = DATABASE_PRINCIPAL_ID();
		select @IsDbo = IS_MEMBER(N'db_owner'); 
		if(@owner_id is null)
			select @owner_id = @theId;
		REVERT; 
		
		select @DiagId = diagram_id, @UIDFound = principal_id from dbo.sysdiagrams where principal_id = @owner_id and name = @diagramname 
		if(@DiagId IS NULL or (@IsDbo = 0 and @UIDFound <> @theId))
		begin
			RAISERROR ('Diagram does not exist or you do not have permission.', 16, 1)
			return -3
		end
	
		delete from dbo.sysdiagrams where diagram_id = @DiagId;
	
		return 0;
	END
GO


CREATE PROCEDURE dbo.sp_GetExtendedAccountStatement
    @FromDate               DATETIME,
    @ToDate                 DATETIME,
    @ParentAccountFrom      NVARCHAR(200) = NULL,
    @ParentAccountTo        NVARCHAR(200) = NULL,
    @AnalyticAccountFrom    NVARCHAR(200) = NULL,
    @AnalyticAccountTo      NVARCHAR(200) = NULL,
    @IncludeSubAccounts     BIT           = 1,
    @HideZeroBalance        BIT           = 1,
    @ShowOpeningBalanceRow  BIT           = 1,
    @CurrencyID             INT           = NULL,
    @CurrencyMode           INT           = 0,
    @ViewMode               INT           = 1,
    @PostingMode            INT           = 2,
    @ShowDocumentDetails    BIT           = 0,
    @DocumentType           INT           = 0,
    @SearchText             NVARCHAR(300) = NULL,
    @AmountFrom             DECIMAL(18,2) = NULL,
    @AmountTo               DECIMAL(18,2) = NULL,
    @ShowAuditInfo          BIT           = 0
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FromDateClean   DATETIME      = CAST(@FromDate AS DATE);
    DECLARE @ToDateExclusive DATETIME      = DATEADD(DAY, 1, CAST(@ToDate AS DATE));
    DECLARE @ParentFrom      NVARCHAR(200) = NULLIF(LTRIM(RTRIM(@ParentAccountFrom)), N'');
    DECLARE @ParentTo        NVARCHAR(200) = NULLIF(LTRIM(RTRIM(@ParentAccountTo)), N'');
    DECLARE @AnalyticFrom    NVARCHAR(200) = NULLIF(LTRIM(RTRIM(@AnalyticAccountFrom)), N'');
    DECLARE @AnalyticTo      NVARCHAR(200) = NULLIF(LTRIM(RTRIM(@AnalyticAccountTo)), N'');
    DECLARE @SearchClean     NVARCHAR(300) = NULLIF(LTRIM(RTRIM(@SearchText)), N'');
    DECLARE @CurFilter       INT           = CASE WHEN ISNULL(@CurrencyID, 0) > 0 THEN @CurrencyID ELSE NULL END;

    IF @ParentFrom IS NOT NULL AND @ParentTo IS NULL SET @ParentTo = @ParentFrom;
    IF @AnalyticFrom IS NOT NULL AND @AnalyticTo IS NULL SET @AnalyticTo = @AnalyticFrom;

    DECLARE @IncludeUnposted  BIT = CASE WHEN @PostingMode IN (1, 3, 5) THEN 1 ELSE 0 END;
    DECLARE @IncludeShipments BIT = CASE WHEN @PostingMode IN (3, 4, 5, 6) THEN 1 ELSE 0 END;
    DECLARE @EvaluatedOnly    BIT = CASE WHEN @PostingMode IN (3, 4) THEN 1 ELSE 0 END;

    DECLARE @LocalCurID   INT           = 1;
    DECLARE @LocalCurName NVARCHAR(200) = N'ريال';

    SELECT TOP 1
        @LocalCurID   = Cur_ID,
        @LocalCurName = Cur_Name
    FROM dbo.Currencies
    WHERE ISNULL(Is_Deleted, 0) = 0
      AND (ISNULL(Is_Local_Currency, 0) = 1 OR ISNULL(Is_Base_Currency, 0) = 1)
    ORDER BY ISNULL(Is_Local_Currency, 0) DESC, ISNULL(Is_Base_Currency, 0) DESC, Cur_ID ASC;

    CREATE TABLE #TargetAccounts
    (
        Acc_ID          NVARCHAR(200) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY,
        Acc_Name        NVARCHAR(500) NULL,
        Parent_Acc_ID   NVARCHAR(200) NULL,
        Parent_Acc_Name NVARCHAR(500) NULL,
        Account_Level   INT           NULL
    );

    ;WITH ParentSeed AS (
        SELECT LTRIM(RTRIM(a.Acc_ID)) AS Acc_ID
        FROM dbo.Accounts a
        WHERE (@ParentFrom IS NULL OR LTRIM(RTRIM(a.Acc_ID)) >= @ParentFrom)
          AND (@ParentTo   IS NULL OR LTRIM(RTRIM(a.Acc_ID)) <= @ParentTo)
    ),
    RecursiveBranch AS (
        SELECT Acc_ID FROM ParentSeed
        UNION ALL
        SELECT LTRIM(RTRIM(c.Acc_ID))
        FROM dbo.Accounts c
        INNER JOIN RecursiveBranch rb
            ON LTRIM(RTRIM(c.Parent_ID)) = rb.Acc_ID
        WHERE @IncludeSubAccounts = 1
          AND LTRIM(RTRIM(c.Acc_ID)) <> LTRIM(RTRIM(c.Parent_ID))
    )
    INSERT INTO #TargetAccounts (Acc_ID, Acc_Name, Parent_Acc_ID, Parent_Acc_Name, Account_Level)
    SELECT DISTINCT
        LTRIM(RTRIM(a.Acc_ID)) AS Acc_ID,
        a.Acc_Name,
        ISNULL(LTRIM(RTRIM(p.Acc_ID)), N'') AS Parent_Acc_ID,
        ISNULL(p.Acc_Name, N'') AS Parent_Acc_Name,
        a.Account_Level
    FROM dbo.Accounts a
    LEFT JOIN dbo.Accounts p
        ON LTRIM(RTRIM(p.Acc_ID)) = LTRIM(RTRIM(a.Parent_ID))
    WHERE (
            (@ParentFrom IS NULL AND @ParentTo IS NULL)
            OR LTRIM(RTRIM(a.Acc_ID)) IN (SELECT Acc_ID FROM RecursiveBranch)
          )
      AND (@AnalyticFrom IS NULL OR LTRIM(RTRIM(a.Acc_ID)) >= @AnalyticFrom)
      AND (@AnalyticTo   IS NULL OR LTRIM(RTRIM(a.Acc_ID)) <= @AnalyticTo)
      AND (
            @AnalyticFrom IS NOT NULL
            OR @AnalyticTo IS NOT NULL
            OR @ParentFrom IS NOT NULL
            OR ISNULL(a.Account_Level, 5) = 5
          )
    OPTION (MAXRECURSION 30);

    CREATE TABLE #AllMovements
    (
        Acc_ID                 NVARCHAR(200) COLLATE DATABASE_DEFAULT NOT NULL,
        Journal_ID             INT           NOT NULL,
        Source_ID              INT           NOT NULL,
        Display_Doc_No         NVARCHAR(100) NULL,
        Entry_Type             INT           NOT NULL,
        Doc_Category           INT           NOT NULL,
        Doc_Type_Name          NVARCHAR(150) NULL,
        Trans_Date             DATETIME      NOT NULL,
        Description            NVARCHAR(1000) NULL,
        Document_Details_Text  NVARCHAR(MAX) NULL,
        Original_Cur_ID        INT           NOT NULL,
        Original_Cur_Name      NVARCHAR(200) NULL,
        Exchange_Rate          DECIMAL(18,4) NOT NULL,
        Eff_Currency_ID        INT           NOT NULL,
        Eff_Currency_Name      NVARCHAR(200) NULL,
        Debit                  DECIMAL(18,2) NOT NULL,
        Credit                 DECIMAL(18,2) NOT NULL,
        Foreign_Debit          DECIMAL(18,2) NOT NULL,
        Foreign_Credit         DECIMAL(18,2) NOT NULL,
        Post_Status            NVARCHAR(100) NULL,
        Created_By_Name        NVARCHAR(200) NULL,
        Created_At             DATETIME      NULL,
        Updated_At             DATETIME      NULL
    );

    INSERT INTO #AllMovements
    SELECT
        ta.Acc_ID,
        je.Journal_ID,
        COALESCE(cv.Voucher_ID, mjv.Voucher_ID, fih.Invoice_ID, abih.Invoice_ID, je.Journal_ID) AS Source_ID,
        COALESCE(NULLIF(LTRIM(RTRIM(je.Display_Doc_No)), N''), NULLIF(LTRIM(RTRIM(je.Reference_No)), N''), CAST(je.Journal_ID AS NVARCHAR(50))) AS Display_Doc_No,
        ISNULL(je.Entry_Type, 1) AS Entry_Type,
        CASE
            WHEN fih.Invoice_ID IS NOT NULL  THEN 4
            WHEN abih.Invoice_ID IS NOT NULL THEN 5
            WHEN mjv.Voucher_ID IS NOT NULL  THEN 3
            WHEN ISNULL(cv.Doc_Type_ID, je.Entry_Type) = 1 THEN 1
            WHEN ISNULL(cv.Doc_Type_ID, je.Entry_Type) = 2 THEN 2
            ELSE 3
        END AS Doc_Category,
        COALESCE(
            CASE WHEN fih.Invoice_ID  IS NOT NULL THEN N'فاتورة شراء مزارع' END,
            CASE WHEN abih.Invoice_ID IS NOT NULL THEN N'فاتورة مشتري مزاد' END,
            dt.Doc_Name,
            jt.Type_Name_Ar,
            N'قيد محاسبي'
        ) AS Doc_Type_Name,
        je.Entry_Date AS Trans_Date,
        ISNULL(NULLIF(LTRIM(RTRIM(jd.Description)), N''), ISNULL(LTRIM(RTRIM(je.Description)), N'')) AS Description,
        CASE
            WHEN @ShowDocumentDetails = 0 THEN N''
            WHEN fih.Invoice_ID IS NOT NULL THEN
                ISNULL(STUFF((
                    SELECT N' | ' + ISNULL(i.Item_Name, N'')
                           + N' (' + CAST(CAST(fd.Quantity AS DECIMAL(18,2)) AS NVARCHAR(30))
                           + N' ' + ISNULL(u.Unit_Name, N'')
                           + N' × ' + CAST(CAST(fd.Actual_Price AS DECIMAL(18,2)) AS NVARCHAR(30))
                           + N' = ' + CAST(CAST(fd.Net_Amount AS DECIMAL(18,2)) AS NVARCHAR(30)) + N')'
                    FROM dbo.Farmer_Invoices_Details fd
                    LEFT JOIN dbo.Items i ON i.Item_ID = fd.Item_ID
                    LEFT JOIN dbo.Units u ON u.Unit_ID = fd.Unit_ID
                    WHERE fd.Invoice_ID = fih.Invoice_ID
                    FOR XML PATH(''), TYPE
                ).value('.', 'NVARCHAR(MAX)'), 1, 3, N''), N'')
            ELSE
                ISNULL(STUFF((
                    SELECT N' | ' + ISNULL(oppA.Acc_Name, opp.Acc_ID)
                           + CASE WHEN ISNULL(opp.Debit, 0) > 0
                                  THEN N' (مدين: ' + CAST(CAST(opp.Debit AS DECIMAL(18,2)) AS NVARCHAR(30)) + N')'
                                  ELSE N' (دائن: ' + CAST(CAST(opp.Credit AS DECIMAL(18,2)) AS NVARCHAR(30)) + N')'
                             END
                    FROM dbo.Journal_Details opp
                    LEFT JOIN dbo.Accounts oppA ON LTRIM(RTRIM(oppA.Acc_ID)) = LTRIM(RTRIM(opp.Acc_ID))
                    WHERE opp.Journal_ID = je.Journal_ID
                      AND opp.Journal_Detail_ID <> jd.Journal_Detail_ID
                    FOR XML PATH(''), TYPE
                ).value('.', 'NVARCHAR(MAX)'), 1, 3, N''), N'')
        END AS Document_Details_Text,
        ISNULL(jd.Cur_ID, @LocalCurID) AS Original_Cur_ID,
        ISNULL(c.Cur_Name, @LocalCurName) AS Original_Cur_Name,
        CASE WHEN ISNULL(jd.Exchange_Rate, 0) > 0 THEN jd.Exchange_Rate ELSE 1.0000 END AS Exchange_Rate,
        CASE WHEN @CurrencyMode = 1 THEN @LocalCurID ELSE ISNULL(jd.Cur_ID, @LocalCurID) END AS Eff_Currency_ID,
        CASE WHEN @CurrencyMode = 1 THEN @LocalCurName ELSE ISNULL(c.Cur_Name, @LocalCurName) END AS Eff_Currency_Name,
        CASE
            WHEN @CurrencyMode = 1 THEN ISNULL(jd.Debit, 0)
            WHEN ISNULL(c.Is_Local_Currency, 0) = 1 OR ISNULL(c.Is_Base_Currency, 0) = 1 OR ISNULL(jd.Exchange_Rate, 1) = 1
                 THEN ISNULL(jd.Debit, 0)
            WHEN ISNULL(jd.Foreign_Debit, 0) > 0 THEN jd.Foreign_Debit
            ELSE ROUND(ISNULL(jd.Debit, 0) / NULLIF(ISNULL(jd.Exchange_Rate, 1), 0), 2)
        END AS Debit,
        CASE
            WHEN @CurrencyMode = 1 THEN ISNULL(jd.Credit, 0)
            WHEN ISNULL(c.Is_Local_Currency, 0) = 1 OR ISNULL(c.Is_Base_Currency, 0) = 1 OR ISNULL(jd.Exchange_Rate, 1) = 1
                 THEN ISNULL(jd.Credit, 0)
            WHEN ISNULL(jd.Foreign_Credit, 0) > 0 THEN jd.Foreign_Credit
            ELSE ROUND(ISNULL(jd.Credit, 0) / NULLIF(ISNULL(jd.Exchange_Rate, 1), 0), 2)
        END AS Credit,
        ISNULL(jd.Foreign_Debit, 0)  AS Foreign_Debit,
        ISNULL(jd.Foreign_Credit, 0) AS Foreign_Credit,
        CASE WHEN ISNULL(je.Is_Posted, 0) = 1 THEN N'مرحّل' ELSE N'غير مرحّل' END AS Post_Status,
        CASE WHEN @ShowAuditInfo = 1 THEN COALESCE(u.Full_Name, u.Username, N'') ELSE N'' END AS Created_By_Name,
        CASE WHEN @ShowAuditInfo = 1 THEN COALESCE(cv.Created_At, mjv.Created_At, fih.Created_At) ELSE NULL END AS Created_At,
        CASE WHEN @ShowAuditInfo = 1 THEN COALESCE(cv.Updated_At, mjv.Updated_At, fih.Updated_At) ELSE NULL END AS Updated_At
    FROM dbo.Journal_Details jd
    INNER JOIN dbo.Journal_Entries je
        ON je.Journal_ID = jd.Journal_ID
    INNER JOIN #TargetAccounts ta
        ON ta.Acc_ID = LTRIM(RTRIM(jd.Acc_ID))
    LEFT JOIN dbo.Currencies c
        ON c.Cur_ID = ISNULL(jd.Cur_ID, @LocalCurID)
    LEFT JOIN dbo.Doc_Types dt
        ON dt.Doc_Type_ID = je.Entry_Type
    LEFT JOIN dbo.Journal_Types jt
        ON jt.Type_ID = je.Entry_Type
    OUTER APPLY (
        SELECT TOP 1 v.Voucher_ID, v.Doc_Type_ID, v.Created_By, v.Created_At, v.Updated_At
        FROM dbo.Cash_Vouchers v
        WHERE LTRIM(RTRIM(v.Voucher_No)) = LTRIM(RTRIM(je.Reference_No))
          AND v.Doc_Type_ID = je.Entry_Type
        ORDER BY v.Voucher_ID DESC
    ) cv
    OUTER APPLY (
        SELECT TOP 1 m.Voucher_ID, m.Created_By, m.Created_At, m.Updated_At
        FROM dbo.Manual_Journal_Vouchers m
        WHERE LTRIM(RTRIM(m.Voucher_No)) = LTRIM(RTRIM(je.Reference_No))
        ORDER BY m.Voucher_ID DESC
    ) mjv
    OUTER APPLY (
        SELECT TOP 1 f.Invoice_ID, f.Created_By, f.Created_At, f.Updated_At
        FROM dbo.Farmer_Invoices_Header f
        WHERE f.Ledger_Journal_ID = je.Journal_ID
          AND ISNULL(f.Is_Deleted, 0) = 0
        ORDER BY f.Invoice_ID DESC
    ) fih
    OUTER APPLY (
        SELECT TOP 1 b.Invoice_ID
        FROM dbo.Auction_Buyer_Invoices_Header b
        WHERE b.Ledger_Journal_ID = je.Journal_ID
        ORDER BY b.Invoice_ID DESC
    ) abih
    LEFT JOIN dbo.Users u
        ON u.User_ID = COALESCE(cv.Created_By, mjv.Created_By, fih.Created_By)
    WHERE je.Entry_Date < @ToDateExclusive
      AND (@IncludeUnposted = 1 OR ISNULL(je.Is_Posted, 0) = 1)
      AND (@CurFilter IS NULL OR ISNULL(jd.Cur_ID, @LocalCurID) = @CurFilter);

    IF @IncludeShipments = 1 AND (@DocumentType = 0) AND (@CurFilter IS NULL OR @CurFilter = @LocalCurID)
    BEGIN
        INSERT INTO #AllMovements
        SELECT
            ta.Acc_ID,
            0 AS Journal_ID,
            sh.Shipment_ID AS Source_ID,
            sh.Shipment_Code AS Display_Doc_No,
            6 AS Entry_Type,
            6 AS Doc_Category,
            CASE
                WHEN sh.Status_Code = N'EVALUATED' OR ISNULL(sd.Actual_Price, 0) > 0
                     THEN N'حمولة مقيّمة (غير مفوترة)'
                ELSE N'حمولة تقديرية (غير مفوترة)'
            END AS Doc_Type_Name,
            sh.Receipt_Date AS Trans_Date,
            N'حمولة رقم ' + ISNULL(sh.Shipment_Code, N'')
                + N' - ' + ISNULL(i.Item_Name, N'')
                + CASE WHEN NULLIF(LTRIM(RTRIM(sd.Notes)), N'') IS NOT NULL THEN N' | ' + LTRIM(RTRIM(sd.Notes)) ELSE N'' END AS Description,
            CASE
                WHEN @ShowDocumentDetails = 0 THEN N''
                ELSE N'الصنف: ' + ISNULL(i.Item_Name, N'')
                     + N' | الوحدة: ' + ISNULL(u.Unit_Name, N'')
                     + N' | الكمية: ' + CAST(CAST(sd.Quantity AS DECIMAL(18,2)) AS NVARCHAR(30))
                     + N' | السائق: ' + ISNULL(sh.Driver_Name, N'-')
                     + CASE WHEN NULLIF(LTRIM(RTRIM(sh.Vehicle_Number)), N'') IS NOT NULL
                            THEN N' | المركبة: ' + LTRIM(RTRIM(sh.Vehicle_Number))
                            ELSE N'' END
            END AS Document_Details_Text,
            @LocalCurID   AS Original_Cur_ID,
            @LocalCurName AS Original_Cur_Name,
            1.0000        AS Exchange_Rate,
            @LocalCurID   AS Eff_Currency_ID,
            @LocalCurName AS Eff_Currency_Name,
            0.00          AS Debit,
            CAST(
                CASE
                    WHEN @EvaluatedOnly = 1 THEN
                        CASE WHEN ISNULL(sd.Net_Amount, 0) > 0 THEN sd.Net_Amount ELSE ISNULL(sd.Actual_Total, 0) END
                    ELSE
                        CASE
                            WHEN ISNULL(sd.Net_Amount, 0) > 0   THEN sd.Net_Amount
                            WHEN ISNULL(sd.Actual_Total, 0) > 0 THEN sd.Actual_Total
                            ELSE ISNULL(sd.Estimated_Total, 0)
                        END
                END AS DECIMAL(18,2)
            ) AS Credit,
            0.00 AS Foreign_Debit,
            0.00 AS Foreign_Credit,
            CASE
                WHEN sh.Status_Code = N'EVALUATED' OR ISNULL(sd.Actual_Price, 0) > 0
                     THEN N'مقيّمة غير مفوترة'
                ELSE N'تقديرية غير مفوترة'
            END AS Post_Status,
            CASE WHEN @ShowAuditInfo = 1 THEN COALESCE(usr.Full_Name, usr.Username, N'') ELSE N'' END AS Created_By_Name,
            CASE WHEN @ShowAuditInfo = 1 THEN sh.Created_At ELSE NULL END AS Created_At,
            CASE WHEN @ShowAuditInfo = 1 THEN sh.Updated_At ELSE NULL END AS Updated_At
        FROM dbo.Shipment_Receipt_Details sd
        INNER JOIN dbo.Shipment_Receipt_Headers sh
            ON sh.Shipment_ID = sd.Shipment_ID
        INNER JOIN dbo.Suppliers sup
            ON LTRIM(RTRIM(sup.Supp_ID)) = LTRIM(RTRIM(sd.Farmer_ID))
           AND ISNULL(sup.Is_Deleted, 0) = 0
        INNER JOIN #TargetAccounts ta
            ON ta.Acc_ID = LTRIM(RTRIM(sup.Acc_ID))
        LEFT JOIN dbo.Items i ON i.Item_ID = sd.Item_ID
        LEFT JOIN dbo.Units u ON u.Unit_ID = sd.Unit_ID
        LEFT JOIN dbo.Users usr ON usr.User_ID = sh.Created_By
        WHERE ISNULL(sh.Is_Deleted, 0) = 0
          AND sh.Status_Code <> N'CANCELLED'
          AND ISNULL(sd.Is_Invoiced_To_Farmer, 0) = 0
          AND sd.Farmer_Invoice_ID IS NULL
          AND sh.Receipt_Date < @ToDateExclusive
          AND (
                @EvaluatedOnly = 0
                OR sh.Status_Code = N'EVALUATED'
                OR ISNULL(sd.Actual_Price, 0) > 0
              );
    END

    IF @DocumentType > 0
    BEGIN
        DELETE FROM #AllMovements WHERE Doc_Category <> @DocumentType;
    END

    ;WITH OpeningCTE AS (
        SELECT
            Acc_ID,
            Eff_Currency_ID,
            Eff_Currency_Name,
            SUM(Debit - Credit) AS Opening_Net
        FROM #AllMovements
        WHERE Trans_Date < @FromDateClean
           OR Entry_Type = 0
        GROUP BY Acc_ID, Eff_Currency_ID, Eff_Currency_Name
    ),
    PeriodCTE AS (
        SELECT *
        FROM #AllMovements
        WHERE Trans_Date >= @FromDateClean
          AND Trans_Date <  @ToDateExclusive
          AND Entry_Type <> 0
          AND (
                @SearchClean IS NULL
                OR Description LIKE N'%' + @SearchClean + N'%'
                OR Display_Doc_No LIKE N'%' + @SearchClean + N'%'
                OR Document_Details_Text LIKE N'%' + @SearchClean + N'%'
              )
          AND (
                @AmountFrom IS NULL
                OR (CASE WHEN Debit > Credit THEN Debit ELSE Credit END) >= @AmountFrom
              )
          AND (
                @AmountTo IS NULL
                OR (CASE WHEN Debit > Credit THEN Debit ELSE Credit END) <= @AmountTo
              )
    ),
    ActiveAccountCurrency AS (
        SELECT Acc_ID, Eff_Currency_ID, Eff_Currency_Name FROM OpeningCTE WHERE @ShowOpeningBalanceRow = 1
        UNION
        SELECT Acc_ID, Eff_Currency_ID, Eff_Currency_Name FROM PeriodCTE
        UNION
        SELECT ta.Acc_ID, @LocalCurID, @LocalCurName
        FROM #TargetAccounts ta
        WHERE @HideZeroBalance = 0
    ),
    FilteredAccountCurrency AS (
        SELECT
            aac.Acc_ID,
            aac.Eff_Currency_ID,
            aac.Eff_Currency_Name,
            CASE WHEN @ShowOpeningBalanceRow = 1 THEN ISNULL(op.Opening_Net, 0.00) ELSE 0.00 END AS Opening_Net,
            ISNULL(ps.Period_Debit, 0.00) AS Period_Debit,
            ISNULL(ps.Period_Credit, 0.00) AS Period_Credit,
            ISNULL(ps.Mov_Count, 0) AS Mov_Count
        FROM ActiveAccountCurrency aac
        LEFT JOIN OpeningCTE op
            ON op.Acc_ID = aac.Acc_ID AND op.Eff_Currency_ID = aac.Eff_Currency_ID
        LEFT JOIN (
            SELECT
                Acc_ID,
                Eff_Currency_ID,
                SUM(Debit) AS Period_Debit,
                SUM(Credit) AS Period_Credit,
                COUNT(1) AS Mov_Count
            FROM PeriodCTE
            GROUP BY Acc_ID, Eff_Currency_ID
        ) ps
            ON ps.Acc_ID = aac.Acc_ID AND ps.Eff_Currency_ID = aac.Eff_Currency_ID
        WHERE @HideZeroBalance = 0
           OR ISNULL(ps.Mov_Count, 0) > 0
           OR (@ShowOpeningBalanceRow = 1 AND ISNULL(op.Opening_Net, 0.00) <> 0.00)
    )
    SELECT
        ta.Parent_Acc_ID,
        ta.Parent_Acc_Name,
        ta.Acc_ID,
        ta.Acc_Name,
        res.Row_Type,
        res.Currency_ID,
        res.Currency_Name,
        res.Original_Cur_Name,
        res.Exchange_Rate,
        res.Trans_Date,
        res.Journal_ID,
        res.Source_ID,
        res.Display_Doc_No,
        res.Doc_Type_Name,
        res.Description,
        res.Document_Details_Text,
        res.Opening_Balance,
        res.Debit,
        res.Credit,
        res.Foreign_Debit,
        res.Foreign_Credit,
        res.Post_Status,
        res.Created_By_Name,
        res.Created_At,
        res.Updated_At,
        res.Movements_Count
    FROM (
        SELECT
            fac.Acc_ID,
            2 AS Row_Type,
            fac.Eff_Currency_ID AS Currency_ID,
            fac.Eff_Currency_Name AS Currency_Name,
            fac.Eff_Currency_Name AS Original_Cur_Name,
            CAST(1.0000 AS DECIMAL(18,4)) AS Exchange_Rate,
            @ToDate AS Trans_Date,
            0 AS Journal_ID,
            0 AS Source_ID,
            N'' AS Display_Doc_No,
            N'ملخص حركة الحساب' AS Doc_Type_Name,
            N'إجمالي حركات الفترة (' + CAST(fac.Mov_Count AS NVARCHAR(20)) + N' حركة)' AS Description,
            N'' AS Document_Details_Text,
            fac.Opening_Net AS Opening_Balance,
            CASE WHEN @ShowOpeningBalanceRow = 1 AND fac.Opening_Net > 0 THEN fac.Opening_Net ELSE 0.00 END + fac.Period_Debit  AS Debit,
            CASE WHEN @ShowOpeningBalanceRow = 1 AND fac.Opening_Net < 0 THEN ABS(fac.Opening_Net) ELSE 0.00 END + fac.Period_Credit AS Credit,
            CAST(0.00 AS DECIMAL(18,2)) AS Foreign_Debit,
            CAST(0.00 AS DECIMAL(18,2)) AS Foreign_Credit,
            N'' AS Post_Status,
            N'' AS Created_By_Name,
            CAST(NULL AS DATETIME) AS Created_At,
            CAST(NULL AS DATETIME) AS Updated_At,
            fac.Mov_Count AS Movements_Count
        FROM FilteredAccountCurrency fac
        WHERE @ViewMode = 2

        UNION ALL

        SELECT
            fac.Acc_ID,
            0 AS Row_Type,
            fac.Eff_Currency_ID AS Currency_ID,
            fac.Eff_Currency_Name AS Currency_Name,
            fac.Eff_Currency_Name AS Original_Cur_Name,
            CAST(1.0000 AS DECIMAL(18,4)) AS Exchange_Rate,
            @FromDateClean AS Trans_Date,
            0 AS Journal_ID,
            0 AS Source_ID,
            N'' AS Display_Doc_No,
            N'' AS Doc_Type_Name,
            N'الرصيد الإفتتاحي' AS Description,
            N'' AS Document_Details_Text,
            fac.Opening_Net AS Opening_Balance,
            CASE WHEN fac.Opening_Net > 0 THEN fac.Opening_Net ELSE 0.00 END AS Debit,
            CASE WHEN fac.Opening_Net < 0 THEN ABS(fac.Opening_Net) ELSE 0.00 END AS Credit,
            CAST(0.00 AS DECIMAL(18,2)) AS Foreign_Debit,
            CAST(0.00 AS DECIMAL(18,2)) AS Foreign_Credit,
            N'' AS Post_Status,
            N'' AS Created_By_Name,
            CAST(NULL AS DATETIME) AS Created_At,
            CAST(NULL AS DATETIME) AS Updated_At,
            0 AS Movements_Count
        FROM FilteredAccountCurrency fac
        WHERE @ViewMode IN (1, 3)
          AND @ShowOpeningBalanceRow = 1

        UNION ALL

        SELECT
            p.Acc_ID,
            1 AS Row_Type,
            p.Eff_Currency_ID AS Currency_ID,
            p.Eff_Currency_Name AS Currency_Name,
            p.Original_Cur_Name,
            p.Exchange_Rate,
            p.Trans_Date,
            p.Journal_ID,
            p.Source_ID,
            p.Display_Doc_No,
            p.Doc_Type_Name,
            p.Description,
            p.Document_Details_Text,
            fac.Opening_Net AS Opening_Balance,
            p.Debit,
            p.Credit,
            p.Foreign_Debit,
            p.Foreign_Credit,
            p.Post_Status,
            p.Created_By_Name,
            p.Created_At,
            p.Updated_At,
            1 AS Movements_Count
        FROM PeriodCTE p
        INNER JOIN FilteredAccountCurrency fac
            ON fac.Acc_ID = p.Acc_ID AND fac.Eff_Currency_ID = p.Eff_Currency_ID
        WHERE @ViewMode IN (1, 3)
    ) res
    INNER JOIN #TargetAccounts ta
        ON ta.Acc_ID = res.Acc_ID
    ORDER BY
        CASE WHEN @ViewMode = 3 THEN ta.Parent_Acc_ID ELSE N'' END,
        ta.Acc_ID,
        res.Currency_ID,
        res.Row_Type,
        res.Trans_Date,
        res.Journal_ID,
        res.Source_ID;

    DROP TABLE #AllMovements;
    DROP TABLE #TargetAccounts;
END
GO


CREATE PROCEDURE dbo.sp_GetMarketerOperationsReport
(
    @FromDate          DATETIME      = NULL,
    @ToDate            DATETIME      = NULL,
    @DateReference     INT           = 1,    -- 1=تاريخ الحمولة/العملية، 2=تاريخ فاتورة المزارع
    @ReportMode        INT           = 1,    -- 1..5 السابقة | 6=كشف تحميل البوابير التفصيلي | 7=ملخص البوابير المضغوط | 8=خلاصة الأصناف ومتوسط تكلفة السلة
    @GroupByMode       INT           = 0,    -- 0=بدون، 1=المزارع، 2=الصنف والوحدة، 3=السائق والمركبة، 4=رقم الحمولة، 5=اليوم، 6=الشهر
    @SortByMode        INT           = 1,    -- 1=التاريخ تصاعدي، 2=التاريخ تنازلي، 3=الأعلى كمية، 4=الأعلى صافي قيمة، 5=الأعلى انحرافاً

    @FarmerFrom        NVARCHAR(100) = NULL,
    @FarmerTo          NVARCHAR(100) = NULL,
    @ItemID            INT           = NULL,
    @UnitID            INT           = NULL,
    @DriverFilter      NVARCHAR(240) = NULL,
    @StatusCode        NVARCHAR(40)  = NULL,
    @InvoiceStatus     INT           = 0,    -- 0=الكل، 1=مفوتر فقط، 2=غير مفوتر فقط
    @SourceType        INT           = 0,    -- 0=الكل، 1=منزّل من حمولة فقط، 2=إدخال مباشر فقط

    @ShipmentCodeFrom  NVARCHAR(60)  = NULL,
    @ShipmentCodeTo    NVARCHAR(60)  = NULL,
    @InvoiceCodeFrom   NVARCHAR(60)  = NULL,
    @InvoiceCodeTo     NVARCHAR(60)  = NULL,
    @QtyFrom           DECIMAL(18,2) = NULL,
    @QtyTo             DECIMAL(18,2) = NULL,
    @PriceFrom         DECIMAL(18,2) = NULL,
    @PriceTo           DECIMAL(18,2) = NULL,
    @VarianceFilter    INT           = 0,    -- 0=الكل، 1=ذات فارق فقط، 2=الفعلي أقل من التقديري، 3=الفعلي أعلى من التقديري
    @SearchText        NVARCHAR(300) = NULL,
    @PriceBasis        INT           = 0     -- 0=تلقائي (فعلي ثم تقديري)، 1=تقديري فقط، 2=فعلي فقط
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @FarmerFrom       = NULLIF(LTRIM(RTRIM(@FarmerFrom)), N'');
    SET @FarmerTo         = NULLIF(LTRIM(RTRIM(@FarmerTo)), N'');
    SET @DriverFilter     = NULLIF(LTRIM(RTRIM(@DriverFilter)), N'');
    SET @StatusCode       = NULLIF(LTRIM(RTRIM(@StatusCode)), N'');
    SET @ShipmentCodeFrom = NULLIF(LTRIM(RTRIM(@ShipmentCodeFrom)), N'');
    SET @ShipmentCodeTo   = NULLIF(LTRIM(RTRIM(@ShipmentCodeTo)), N'');
    SET @InvoiceCodeFrom  = NULLIF(LTRIM(RTRIM(@InvoiceCodeFrom)), N'');
    SET @InvoiceCodeTo    = NULLIF(LTRIM(RTRIM(@InvoiceCodeTo)), N'');
    SET @SearchText       = NULLIF(LTRIM(RTRIM(@SearchText)), N'');

    IF @ItemID <= 0 SET @ItemID = NULL;
    IF @UnitID <= 0 SET @UnitID = NULL;

    DECLARE @EffectiveGroupBy INT = CASE WHEN @ReportMode = 4 AND @GroupByMode = 0 THEN 1 ELSE @GroupByMode END;

    -- معامل التحويل المرجعي لكل صنف من Item_Units (السلة=2 مقابل نصف السلة=1)
    ;WITH ItemBasketFactor AS
    (
        SELECT
            Item_ID,
            MAX(CASE WHEN ISNULL(Conversion_Factor, 0) > 0 THEN Conversion_Factor ELSE CAST(1.0 AS DECIMAL(18,4)) END) AS Max_Factor
        FROM dbo.Item_Units
        GROUP BY Item_ID
    ),
    InvoiceLineStats AS
    (
        SELECT
            FD.Invoice_ID,
            COUNT(1) AS LineCnt,
            SUM(ABS(ISNULL(FD.Net_Amount, 0))) AS SumLineNet
        FROM dbo.Farmer_Invoices_Details FD
        INNER JOIN dbo.Farmer_Invoices_Header FH
            ON FH.Invoice_ID = FD.Invoice_ID
           AND ISNULL(FH.Is_Deleted, 0) = 0
        GROUP BY FD.Invoice_ID
    ),
    ShipmentSourced AS
    (
        SELECT
            SD.Detail_ID AS Line_Order_ID,
            CAST(SH.Receipt_Date AS DATETIME) AS Operation_Date,
            CAST(Inv.Invoice_Date AS DATETIME) AS Invoice_Date,
            SH.Shipment_ID,
            ISNULL(SH.Shipment_Code, N'') AS Shipment_Code,
            ISNULL(Inv.Invoice_ID, 0) AS Invoice_ID,
            ISNULL(Inv.Invoice_Code, N'') AS Invoice_Code,
            CAST(1 AS INT) AS Source_Type,
            N'حمولة / تقييم' AS Source_Type_Label,
            ISNULL(SH.Status_Code, N'ESTIMATED') AS Status_Code,
            ISNULL(SS.Status_Name_Ar, ISNULL(SH.Status_Code, N'')) AS Status_Name_Ar,
            CAST(CASE WHEN ISNULL(SD.Is_Invoiced_To_Farmer, 0) = 1 OR Inv.Invoice_ID IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS Is_Invoiced,
            ISNULL(SD.Farmer_ID, N'') AS Farmer_ID,
            ISNULL(S.Supp_Name, ISNULL(SD.Farmer_ID, N'')) AS Farmer_Name,
            ISNULL(SD.Item_ID, 0) AS Item_ID,
            ISNULL(I.Item_Name, CAST(SD.Item_ID AS NVARCHAR(50))) AS Item_Name,
            ISNULL(SD.Unit_ID, 0) AS Unit_ID,
            ISNULL(U.Unit_Name, CAST(SD.Unit_ID AS NVARCHAR(50))) AS Unit_Name,
            ISNULL(NULLIF(LTRIM(RTRIM(Inv.Driver_Name)), N''), ISNULL(SH.Driver_Name, N'')) AS Driver_Name,
            ISNULL(NULLIF(LTRIM(RTRIM(Inv.Vehicle_Number)), N''), ISNULL(SH.Vehicle_Number, N'')) AS Vehicle_Number,

            CAST(CASE
                    WHEN ISNULL(IU.Conversion_Factor, 0) > 0 THEN IU.Conversion_Factor
                    WHEN ISNULL(U.Conversion_Factor, 0) > 0  THEN U.Conversion_Factor
                    ELSE 1.0
                 END AS DECIMAL(18,4)) AS Line_Factor,
            CAST(CASE
                    WHEN ISNULL(IBF.Max_Factor, 0) > 1.0 THEN IBF.Max_Factor
                    WHEN ISNULL(U.Unit_Name, N'') LIKE N'%نص%' THEN 2.0
                    WHEN ISNULL(IU.Conversion_Factor, 0) > 0 THEN IU.Conversion_Factor
                    ELSE 1.0
                 END AS DECIMAL(18,4)) AS Ref_Basket_Factor,

            CAST(ISNULL(Inv.Quantity, ISNULL(SD.Quantity, 0)) AS DECIMAL(18,2)) AS Quantity,
            CAST(ISNULL(SD.Estimated_Discount, 0) AS DECIMAL(18,2)) AS Estimated_Discount,
            CAST(ISNULL(Inv.Count_Discount, ISNULL(SD.Discount_Numeric, 0)) AS DECIMAL(18,2)) AS Count_Discount,
            CAST(ISNULL(SD.Estimated_Price, 0) AS DECIMAL(18,4)) AS Estimated_Price,
            CAST(ISNULL(Inv.Actual_Price, ISNULL(SD.Actual_Price, 0)) AS DECIMAL(18,4)) AS Actual_Price,
            CAST(ISNULL(SD.Estimated_Total, 0) AS DECIMAL(18,4)) AS Raw_Estimated_Total,
            CAST(CASE WHEN ISNULL(Inv.Line_Gross_Amount, 0) > 0 THEN Inv.Line_Gross_Amount ELSE ISNULL(SD.Actual_Total, 0) END AS DECIMAL(18,4)) AS Raw_Actual_Total,

            CAST(ISNULL(Inv.Agency_Discount_Amount, ISNULL(SD.Agency_Discount_Amount, 0)) AS DECIMAL(18,2)) AS Agency_Discount_Amount,
            CAST(ISNULL(Inv.Zakat_Amount, ISNULL(SD.Zakat_Amount, 0)) AS DECIMAL(18,2)) AS Zakat_Amount,
            CAST(
                CASE
                    WHEN ISNULL(SD.Office_Discount_Amount, 0) > 0 THEN SD.Office_Discount_Amount
                    WHEN Inv.Invoice_ID IS NOT NULL AND ISNULL(Inv.Header_Office_Discount, 0) > 0 THEN
                        CASE
                            WHEN ISNULL(Inv.SumLineNet, 0) > 0 THEN ROUND(Inv.Header_Office_Discount * (ABS(ISNULL(Inv.Net_Amount, 0)) / Inv.SumLineNet), 2)
                            ELSE ROUND(Inv.Header_Office_Discount / NULLIF(Inv.LineCnt, 0), 2)
                        END
                    ELSE 0
                END AS DECIMAL(18,2)
            ) AS Office_Discount_Amount,
            CAST(
                CASE
                    WHEN Inv.Invoice_ID IS NOT NULL AND ISNULL(Inv.Header_Other_Discount, 0) > 0 THEN
                        CASE
                            WHEN ISNULL(Inv.SumLineNet, 0) > 0 THEN ROUND(Inv.Header_Other_Discount * (ABS(ISNULL(Inv.Net_Amount, 0)) / Inv.SumLineNet), 2)
                            ELSE ROUND(Inv.Header_Other_Discount / NULLIF(Inv.LineCnt, 0), 2)
                        END
                    ELSE 0
                END AS DECIMAL(18,2)
            ) AS Other_Discount_Amount,
            CAST(ISNULL(Inv.Extra_Expense, ISNULL(SD.Extra_Expense, 0)) AS DECIMAL(18,2)) AS Extra_Expense,
            CAST(ISNULL(Inv.Net_Amount, ISNULL(SD.Net_Amount, 0)) AS DECIMAL(18,2)) AS Raw_Net_Amount,

            LTRIM(RTRIM(CONCAT(
                ISNULL(NULLIF(LTRIM(RTRIM(SD.Notes)), N''), N''),
                CASE WHEN NULLIF(LTRIM(RTRIM(SD.Notes)), N'') IS NOT NULL AND NULLIF(LTRIM(RTRIM(Inv.Line_Notes)), N'') IS NOT NULL THEN N' | ' ELSE N'' END,
                ISNULL(NULLIF(LTRIM(RTRIM(Inv.Line_Notes)), N''), N''),
                CASE WHEN (NULLIF(LTRIM(RTRIM(SD.Notes)), N'') IS NOT NULL OR NULLIF(LTRIM(RTRIM(Inv.Line_Notes)), N'') IS NOT NULL)
                          AND NULLIF(LTRIM(RTRIM(SH.Notes)), N'') IS NOT NULL THEN N' | ' ELSE N'' END,
                ISNULL(NULLIF(LTRIM(RTRIM(SH.Notes)), N''), N'')
            ))) AS Notes,

            ISNULL(NULLIF(LTRIM(RTRIM(UC.Full_Name)), N''), ISNULL(UC.Username, N'')) AS Created_By_Name,
            ISNULL(Inv.Created_At, SH.Created_At) AS Created_At,
            ISNULL(Inv.Updated_At, SH.Updated_At) AS Updated_At
        FROM dbo.Shipment_Receipt_Details SD
        INNER JOIN dbo.Shipment_Receipt_Headers SH
            ON SH.Shipment_ID = SD.Shipment_ID
           AND ISNULL(SH.Is_Deleted, 0) = 0
        LEFT JOIN dbo.Shipment_Statuses SS ON SS.Status_Code = SH.Status_Code
        LEFT JOIN dbo.Suppliers S          ON S.Supp_ID = SD.Farmer_ID
        LEFT JOIN dbo.Items I              ON I.Item_ID = SD.Item_ID
        LEFT JOIN dbo.Units U              ON U.Unit_ID = SD.Unit_ID
        LEFT JOIN dbo.Item_Units IU        ON IU.Item_ID = SD.Item_ID AND IU.Unit_ID = SD.Unit_ID
        LEFT JOIN ItemBasketFactor IBF     ON IBF.Item_ID = SD.Item_ID
        LEFT JOIN dbo.Users UC             ON UC.User_ID = SH.Created_By
        OUTER APPLY
        (
            SELECT TOP 1
                FH.Invoice_ID, FH.Invoice_Code, FH.Invoice_Date, FH.Created_At, FH.Updated_At,
                ISNULL(FH.Office_Discount_Amount, 0) AS Header_Office_Discount,
                ISNULL(FH.Other_Discount_Amount, 0) AS Header_Other_Discount,
                FD.Quantity,
                ISNULL(FD.Count_Discount, ISNULL(FD.Discount_Numeric, 0)) AS Count_Discount,
                FD.Actual_Price, ISNULL(FD.Line_Gross_Amount, 0) AS Line_Gross_Amount,
                FD.Agency_Discount_Amount, FD.Zakat_Amount, FD.Extra_Expense,
                FD.Net_Amount, FD.Driver_Name, FD.Vehicle_Number, FD.Notes AS Line_Notes,
                ISNULL(LS.LineCnt, 1) AS LineCnt,
                ISNULL(LS.SumLineNet, 0) AS SumLineNet
            FROM dbo.Farmer_Invoices_Details FD
            INNER JOIN dbo.Farmer_Invoices_Header FH
                ON FH.Invoice_ID = FD.Invoice_ID AND ISNULL(FH.Is_Deleted, 0) = 0
            LEFT JOIN InvoiceLineStats LS ON LS.Invoice_ID = FH.Invoice_ID
            WHERE FD.Source_Shipment_Detail_ID = SD.Detail_ID
            ORDER BY FH.Invoice_ID DESC
        ) Inv
    ),
    DirectInvoices AS
    (
        SELECT
            FD.Detail_ID AS Line_Order_ID,
            CAST(FH.Invoice_Date AS DATETIME) AS Operation_Date,
            CAST(FH.Invoice_Date AS DATETIME) AS Invoice_Date,
            CAST(0 AS INT) AS Shipment_ID,
            N'' AS Shipment_Code,
            FH.Invoice_ID,
            ISNULL(FH.Invoice_Code, N'') AS Invoice_Code,
            CAST(2 AS INT) AS Source_Type,
            N'إدخال مباشر' AS Source_Type_Label,
            N'DIRECT_INVOICE' AS Status_Code,
            N'فاتورة مباشرة' AS Status_Name_Ar,
            CAST(1 AS BIT) AS Is_Invoiced,
            ISNULL(FH.Farmer_ID, N'') AS Farmer_ID,
            ISNULL(S.Supp_Name, ISNULL(FH.Farmer_ID, N'')) AS Farmer_Name,
            ISNULL(FD.Item_ID, 0) AS Item_ID,
            ISNULL(I.Item_Name, CAST(FD.Item_ID AS NVARCHAR(50))) AS Item_Name,
            ISNULL(FD.Unit_ID, 0) AS Unit_ID,
            ISNULL(U.Unit_Name, CAST(FD.Unit_ID AS NVARCHAR(50))) AS Unit_Name,
            ISNULL(FD.Driver_Name, N'') AS Driver_Name,
            ISNULL(FD.Vehicle_Number, N'') AS Vehicle_Number,

            CAST(CASE
                    WHEN ISNULL(IU.Conversion_Factor, 0) > 0 THEN IU.Conversion_Factor
                    WHEN ISNULL(U.Conversion_Factor, 0) > 0  THEN U.Conversion_Factor
                    ELSE 1.0
                 END AS DECIMAL(18,4)) AS Line_Factor,
            CAST(CASE
                    WHEN ISNULL(IBF.Max_Factor, 0) > 1.0 THEN IBF.Max_Factor
                    WHEN ISNULL(U.Unit_Name, N'') LIKE N'%نص%' THEN 2.0
                    WHEN ISNULL(IU.Conversion_Factor, 0) > 0 THEN IU.Conversion_Factor
                    ELSE 1.0
                 END AS DECIMAL(18,4)) AS Ref_Basket_Factor,

            CAST(ISNULL(FD.Quantity, 0) AS DECIMAL(18,2)) AS Quantity,
            CAST(0 AS DECIMAL(18,2)) AS Estimated_Discount,
            CAST(ISNULL(FD.Count_Discount, ISNULL(FD.Discount_Numeric, 0)) AS DECIMAL(18,2)) AS Count_Discount,
            CAST(0 AS DECIMAL(18,4)) AS Estimated_Price,
            CAST(ISNULL(FD.Actual_Price, 0) AS DECIMAL(18,4)) AS Actual_Price,
            CAST(0 AS DECIMAL(18,4)) AS Raw_Estimated_Total,
            CAST(ISNULL(FD.Line_Gross_Amount, 0) AS DECIMAL(18,4)) AS Raw_Actual_Total,

            CAST(ISNULL(FD.Agency_Discount_Amount, 0) AS DECIMAL(18,2)) AS Agency_Discount_Amount,
            CAST(ISNULL(FD.Zakat_Amount, 0) AS DECIMAL(18,2)) AS Zakat_Amount,
            CAST(
                CASE
                    WHEN ISNULL(FH.Office_Discount_Amount, 0) > 0 THEN
                        CASE
                            WHEN ISNULL(LS.SumLineNet, 0) > 0 THEN ROUND(FH.Office_Discount_Amount * (ABS(ISNULL(FD.Net_Amount, 0)) / LS.SumLineNet), 2)
                            ELSE ROUND(FH.Office_Discount_Amount / NULLIF(LS.LineCnt, 0), 2)
                        END
                    ELSE 0
                END AS DECIMAL(18,2)
            ) AS Office_Discount_Amount,
            CAST(
                CASE
                    WHEN ISNULL(FH.Other_Discount_Amount, 0) > 0 THEN
                        CASE
                            WHEN ISNULL(LS.SumLineNet, 0) > 0 THEN ROUND(FH.Other_Discount_Amount * (ABS(ISNULL(FD.Net_Amount, 0)) / LS.SumLineNet), 2)
                            ELSE ROUND(FH.Other_Discount_Amount / NULLIF(LS.LineCnt, 0), 2)
                        END
                    ELSE 0
                END AS DECIMAL(18,2)
            ) AS Other_Discount_Amount,
            CAST(ISNULL(FD.Extra_Expense, 0) AS DECIMAL(18,2)) AS Extra_Expense,
            CAST(ISNULL(FD.Net_Amount, 0) AS DECIMAL(18,2)) AS Raw_Net_Amount,

            LTRIM(RTRIM(CONCAT(
                ISNULL(NULLIF(LTRIM(RTRIM(FD.Notes)), N''), N''),
                CASE WHEN NULLIF(LTRIM(RTRIM(FD.Notes)), N'') IS NOT NULL AND NULLIF(LTRIM(RTRIM(FH.Notes)), N'') IS NOT NULL THEN N' | ' ELSE N'' END,
                ISNULL(NULLIF(LTRIM(RTRIM(FH.Notes)), N''), N'')
            ))) AS Notes,

            ISNULL(NULLIF(LTRIM(RTRIM(UC.Full_Name)), N''), ISNULL(UC.Username, N'')) AS Created_By_Name,
            FH.Created_At,
            FH.Updated_At
        FROM dbo.Farmer_Invoices_Details FD
        INNER JOIN dbo.Farmer_Invoices_Header FH
            ON FH.Invoice_ID = FD.Invoice_ID AND ISNULL(FH.Is_Deleted, 0) = 0
        LEFT JOIN InvoiceLineStats LS      ON LS.Invoice_ID = FH.Invoice_ID
        LEFT JOIN dbo.Suppliers S          ON S.Supp_ID = FH.Farmer_ID
        LEFT JOIN dbo.Items I              ON I.Item_ID = FD.Item_ID
        LEFT JOIN dbo.Units U              ON U.Unit_ID = FD.Unit_ID
        LEFT JOIN dbo.Item_Units IU        ON IU.Item_ID = FD.Item_ID AND IU.Unit_ID = FD.Unit_ID
        LEFT JOIN ItemBasketFactor IBF     ON IBF.Item_ID = FD.Item_ID
        LEFT JOIN dbo.Users UC             ON UC.User_ID = FH.Created_By
        WHERE ISNULL(FD.Source_Shipment_Detail_ID, 0) = 0
    ),
    UnifiedRaw AS
    (
        SELECT * FROM ShipmentSourced
        UNION ALL
        SELECT * FROM DirectInvoices
    ),
    Enriched AS
    (
        SELECT
            U.*,
            CAST(CASE WHEN (U.Quantity - U.Count_Discount) > 0 THEN (U.Quantity - U.Count_Discount) ELSE 0 END AS DECIMAL(18,2)) AS Net_Quantity,
            CAST(
                CASE
                    WHEN U.Raw_Estimated_Total > 0 THEN ROUND(U.Raw_Estimated_Total, 2)
                    ELSE ROUND((CASE WHEN (U.Quantity - U.Estimated_Discount) > 0 THEN (U.Quantity - U.Estimated_Discount) ELSE 0 END) * U.Estimated_Price, 2)
                END AS DECIMAL(18,2)
            ) AS Estimated_Total,
            CAST(
                CASE
                    WHEN U.Raw_Actual_Total > 0 THEN ROUND(U.Raw_Actual_Total, 2)
                    ELSE ROUND((CASE WHEN (U.Quantity - U.Count_Discount) > 0 THEN (U.Quantity - U.Count_Discount) ELSE 0 END) * U.Actual_Price, 2)
                END AS DECIMAL(18,2)
            ) AS Actual_Gross_Total,
            CAST(U.Agency_Discount_Amount + U.Zakat_Amount + U.Office_Discount_Amount + U.Other_Discount_Amount + U.Extra_Expense AS DECIMAL(18,2)) AS Total_All_Discounts,
            CAST(
                CASE
                    WHEN U.Raw_Net_Amount <> 0 THEN U.Raw_Net_Amount
                    WHEN U.Actual_Price > 0 OR U.Raw_Actual_Total > 0 THEN
                        (CASE WHEN U.Raw_Actual_Total > 0 THEN ROUND(U.Raw_Actual_Total, 2)
                              ELSE ROUND((CASE WHEN (U.Quantity - U.Count_Discount) > 0 THEN (U.Quantity - U.Count_Discount) ELSE 0 END) * U.Actual_Price, 2) END)
                        - (U.Agency_Discount_Amount + U.Zakat_Amount + U.Office_Discount_Amount + U.Other_Discount_Amount + U.Extra_Expense)
                    ELSE 0
                END AS DECIMAL(18,2)
            ) AS Net_Amount,
            CASE
                WHEN U.Source_Type = 2 THEN N'مفوتر (إدخال مباشر)'
                WHEN U.Is_Invoiced = 1 THEN N'مكتمل (مفوتر)'
                WHEN U.Status_Code = N'CANCELLED' THEN N'ملغى'
                WHEN U.Actual_Price > 0 OR U.Raw_Actual_Total > 0 OR U.Raw_Net_Amount > 0 OR U.Status_Code IN (N'EVALUATED', N'PARTIALLY_INVOICED')
                    THEN N'مقيّم بانتظار الفوترة'
                ELSE N'بانتظار التقييم الفعلي'
            END AS Pipeline_Stage,
            CASE
                WHEN U.Is_Invoiced = 1 OR U.Status_Code = N'CANCELLED' THEN 0
                ELSE DATEDIFF(DAY, CAST(U.Operation_Date AS DATE), CAST(GETDATE() AS DATE))
            END AS Pending_Days,
            CAST(U.Line_Factor / NULLIF(U.Ref_Basket_Factor, 0) AS DECIMAL(18,6)) AS Scale_To_Basket,
            CAST(CASE WHEN U.Line_Factor < U.Ref_Basket_Factor OR U.Unit_Name LIKE N'%نص%' THEN 1 ELSE 0 END AS BIT) AS Is_Half_Unit
        FROM UnifiedRaw U
    ),
    WithManifestCalc AS
    (
        SELECT
            E.*,
            CAST(CASE WHEN E.Source_Type = 1 AND (E.Actual_Price > 0 OR E.Actual_Gross_Total > 0) THEN E.Actual_Price - E.Estimated_Price ELSE 0 END AS DECIMAL(18,4)) AS Price_Variance,
            CAST(CASE WHEN E.Source_Type = 1 AND (E.Actual_Price > 0 OR E.Actual_Gross_Total > 0) THEN E.Actual_Gross_Total - E.Estimated_Total ELSE 0 END AS DECIMAL(18,2)) AS Value_Variance,
            CAST(CASE WHEN E.Source_Type = 1 AND (E.Actual_Price > 0 OR E.Actual_Gross_Total > 0) AND E.Estimated_Total > 0
                      THEN ROUND(((E.Actual_Gross_Total - E.Estimated_Total) / E.Estimated_Total) * 100.0, 2) ELSE 0 END AS DECIMAL(18,2)) AS Variance_Percent,

            -- تحويل الأنصاف إلى سلات وفق معامل التحويل في Item_Units
            CAST(CASE WHEN E.Is_Half_Unit = 1 THEN E.Quantity ELSE 0 END AS DECIMAL(18,2)) AS Half_Quantity,
            CAST(ROUND(E.Quantity * E.Scale_To_Basket, 2) AS DECIMAL(18,2)) AS Basket_Quantity,
            CAST(ROUND(
                (CASE
                    WHEN @PriceBasis = 1 THEN E.Estimated_Discount
                    WHEN @PriceBasis = 2 THEN E.Count_Discount
                    WHEN (E.Actual_Price > 0 OR E.Actual_Gross_Total > 0) THEN E.Count_Discount
                    ELSE E.Estimated_Discount
                 END) * E.Scale_To_Basket, 2) AS DECIMAL(18,2)) AS Basket_Discount,
            CAST(
                CASE
                    WHEN @PriceBasis = 1 THEN E.Estimated_Price
                    WHEN @PriceBasis = 2 THEN E.Actual_Price
                    WHEN (E.Actual_Price > 0 OR E.Actual_Gross_Total > 0) THEN E.Actual_Price
                    ELSE E.Estimated_Price
                END AS DECIMAL(18,4)) AS Basis_Raw_Price,
            CAST(
                CASE
                    WHEN @PriceBasis = 1 THEN E.Estimated_Total
                    WHEN @PriceBasis = 2 THEN E.Actual_Gross_Total
                    WHEN (E.Actual_Price > 0 OR E.Actual_Gross_Total > 0) THEN E.Actual_Gross_Total
                    ELSE E.Estimated_Total
                END AS DECIMAL(18,2)) AS Basis_Raw_Total
        FROM Enriched E
    ),
    WithBasketNet AS
    (
        SELECT
            W.*,
            CAST(CASE WHEN (W.Basket_Quantity - W.Basket_Discount) > 0 THEN (W.Basket_Quantity - W.Basket_Discount) ELSE 0 END AS DECIMAL(18,2)) AS Basket_Net_Quantity,
            CAST(
                CASE
                    WHEN (W.Basket_Quantity - W.Basket_Discount) <= 0 THEN 0
                    WHEN W.Basis_Raw_Total > 0 THEN ROUND(W.Basis_Raw_Total, 2)
                    ELSE ROUND((W.Basket_Quantity - W.Basket_Discount) * (W.Basis_Raw_Price / NULLIF(W.Scale_To_Basket, 0)), 2)
                END AS DECIMAL(18,2)) AS Manifest_Total
        FROM WithManifestCalc W
    ),
    Filtered AS
    (
        SELECT
            V.*,
            -- سعر السلة بدقة 4 خانات، مع 0 عند تصفير صافي الكمية
            CAST(
                CASE
                    WHEN V.Basket_Net_Quantity <= 0 THEN 0
                    WHEN V.Manifest_Total > 0 THEN ROUND(CAST(V.Manifest_Total AS DECIMAL(18,6)) / CAST(V.Basket_Net_Quantity AS DECIMAL(18,6)), 4)
                    WHEN V.Basis_Raw_Price > 0 THEN ROUND(CAST(V.Basis_Raw_Price AS DECIMAL(18,6)) / NULLIF(V.Scale_To_Basket, 0), 4)
                    ELSE 0
                END AS DECIMAL(18,4)) AS Basket_Unit_Price,
            -- كشف السعر الكسري (لفة): مثل 10000 ÷ 3 = 3333.3333 -> 1 | أما 11000 ÷ 4 = 2750 أو صافي الكمية 0 -> 0
            CAST(
                CASE
                    WHEN V.Basket_Net_Quantity > 0 AND V.Manifest_Total > 0
                         AND ABS(
                             (CAST(V.Manifest_Total AS DECIMAL(18,6)) / CAST(V.Basket_Net_Quantity AS DECIMAL(18,6)))
                             - ROUND(CAST(V.Manifest_Total AS DECIMAL(18,6)) / CAST(V.Basket_Net_Quantity AS DECIMAL(18,6)), 2)
                         ) >= 0.0005
                    THEN 1
                    ELSE 0
                END AS BIT) AS Is_Laffa,
            CASE @EffectiveGroupBy
                WHEN 1 THEN ISNULL(V.Farmer_ID, N'')
                WHEN 2 THEN CONCAT(CAST(V.Item_ID AS NVARCHAR(20)), N'-', CAST(V.Unit_ID AS NVARCHAR(20)))
                WHEN 3 THEN CONCAT(ISNULL(V.Driver_Name, N'غير محدد'), N'|', ISNULL(V.Vehicle_Number, N''))
                WHEN 4 THEN CASE WHEN V.Shipment_ID > 0 THEN V.Shipment_Code ELSE CONCAT(N'INV-', V.Invoice_Code) END
                WHEN 5 THEN CONVERT(NVARCHAR(10), V.Operation_Date, 111)
                WHEN 6 THEN CONVERT(NVARCHAR(7), V.Operation_Date, 111)
                ELSE N'ALL'
            END AS Group_Key,
            CASE @EffectiveGroupBy
                WHEN 1 THEN CONCAT(N'المزارع: ', V.Farmer_ID, N' - ', V.Farmer_Name)
                WHEN 2 THEN CONCAT(N'الصنف: ', V.Item_Name, N' (', V.Unit_Name, N')')
                WHEN 3 THEN CONCAT(N'السائق: ', ISNULL(NULLIF(V.Driver_Name, N''), N'غير محدد'),
                                   CASE WHEN NULLIF(V.Vehicle_Number, N'') IS NOT NULL THEN CONCAT(N' | المركبة: ', V.Vehicle_Number) ELSE N'' END)
                WHEN 4 THEN CASE
                                WHEN V.Shipment_ID > 0 THEN CONCAT(N'حمولة رقم: ', V.Shipment_Code, N' (', CONVERT(NVARCHAR(10), V.Operation_Date, 111), N') - ', V.Driver_Name)
                                ELSE CONCAT(N'فاتورة مباشرة رقم: ', V.Invoice_Code, N' (', CONVERT(NVARCHAR(10), V.Operation_Date, 111), N')')
                            END
                WHEN 5 THEN CONCAT(N'تاريخ اليوم: ', CONVERT(NVARCHAR(10), V.Operation_Date, 111))
                WHEN 6 THEN CONCAT(N'الشهر: ', CONVERT(NVARCHAR(7), V.Operation_Date, 111))
                ELSE N'كافة العمليات'
            END AS Group_Title
        FROM WithBasketNet V
        WHERE
            (
                (@ReportMode = 1)
                OR (@ReportMode = 2 AND V.Source_Type = 1)
                OR (@ReportMode = 3 AND V.Is_Invoiced = 1)
                OR (@ReportMode = 4)
                OR (@ReportMode = 5 AND V.Is_Invoiced = 0 AND V.Status_Code <> N'CANCELLED')
                OR (@ReportMode IN (6, 7, 8) AND V.Source_Type = 1 AND V.Status_Code <> N'CANCELLED')
            )
            AND (
                (@DateReference = 2 AND V.Invoice_Date IS NOT NULL
                    AND (@FromDate IS NULL OR CAST(V.Invoice_Date AS DATE) >= CAST(@FromDate AS DATE))
                    AND (@ToDate   IS NULL OR CAST(V.Invoice_Date AS DATE) <= CAST(@ToDate   AS DATE)))
                OR
                (@DateReference <> 2
                    AND (@FromDate IS NULL OR CAST(V.Operation_Date AS DATE) >= CAST(@FromDate AS DATE))
                    AND (@ToDate   IS NULL OR CAST(V.Operation_Date AS DATE) <= CAST(@ToDate   AS DATE)))
            )
            AND (@FarmerFrom IS NULL OR V.Farmer_ID >= @FarmerFrom)
            AND (@FarmerTo   IS NULL OR V.Farmer_ID <= @FarmerTo)
            AND (@ItemID IS NULL OR V.Item_ID = @ItemID)
            AND (@UnitID IS NULL OR V.Unit_ID = @UnitID)
            AND (@DriverFilter IS NULL OR V.Driver_Name LIKE N'%' + @DriverFilter + N'%' OR V.Vehicle_Number LIKE N'%' + @DriverFilter + N'%')
            AND (@StatusCode IS NULL OR V.Status_Code = @StatusCode)
            AND (@InvoiceStatus = 0 OR (@InvoiceStatus = 1 AND V.Is_Invoiced = 1) OR (@InvoiceStatus = 2 AND V.Is_Invoiced = 0))
            AND (@SourceType = 0 OR V.Source_Type = @SourceType)
            AND (@ShipmentCodeFrom IS NULL OR (V.Shipment_Code <> N'' AND V.Shipment_Code >= @ShipmentCodeFrom))
            AND (@ShipmentCodeTo   IS NULL OR (V.Shipment_Code <> N'' AND V.Shipment_Code <= @ShipmentCodeTo))
            AND (@InvoiceCodeFrom  IS NULL OR (V.Invoice_Code  <> N'' AND V.Invoice_Code  >= @InvoiceCodeFrom))
            AND (@InvoiceCodeTo    IS NULL OR (V.Invoice_Code  <> N'' AND V.Invoice_Code  <= @InvoiceCodeTo))
            AND (@QtyFrom   IS NULL OR V.Quantity     >= @QtyFrom)
            AND (@QtyTo     IS NULL OR V.Quantity     <= @QtyTo)
            AND (@PriceFrom IS NULL OR V.Actual_Price >= @PriceFrom)
            AND (@PriceTo   IS NULL OR V.Actual_Price <= @PriceTo)
            AND (@VarianceFilter = 0 OR (@VarianceFilter = 1 AND V.Value_Variance <> 0) OR (@VarianceFilter = 2 AND V.Value_Variance < 0) OR (@VarianceFilter = 3 AND V.Value_Variance > 0))
            AND (
                @SearchText IS NULL
                OR V.Notes LIKE N'%' + @SearchText + N'%'
                OR V.Shipment_Code LIKE N'%' + @SearchText + N'%'
                OR V.Invoice_Code LIKE N'%' + @SearchText + N'%'
                OR V.Farmer_Name LIKE N'%' + @SearchText + N'%'
                OR V.Item_Name LIKE N'%' + @SearchText + N'%'
                OR V.Driver_Name LIKE N'%' + @SearchText + N'%'
                OR V.Vehicle_Number LIKE N'%' + @SearchText + N'%'
            )
    )
    SELECT *
    INTO #FilteredMarketerOps
    FROM Filtered;

    -- =========================================================================
    -- النمط 6: كشف تحميل البوابير التفصيلي (Row_Kind=1 تفاصيل + Row_Kind=3 ملخص أصناف لكل بابور)
    -- والنمط 7: ملخص البوابير المضغوط (Row_Kind=3 فقط لكل بابور)
    -- =========================================================================
    IF @ReportMode IN (6, 7)
    BEGIN
        SELECT
            M.Row_Kind, M.Group_Key, M.Group_Title,
            M.Operation_Date, M.Invoice_Date, M.Shipment_ID, M.Shipment_Code, M.Invoice_ID, M.Invoice_Code,
            M.Source_Type, M.Source_Type_Label, M.Status_Code, M.Status_Name_Ar, M.Is_Invoiced, M.Pipeline_Stage, M.Pending_Days,
            M.Farmer_ID, M.Farmer_Name, M.Item_ID, M.Item_Name, M.Unit_ID, M.Unit_Name, M.Driver_Name, M.Vehicle_Number,
            M.Quantity, M.Estimated_Discount, M.Count_Discount, M.Net_Quantity,
            M.Estimated_Price, M.Actual_Price, M.Min_Actual_Price, M.Max_Actual_Price, M.Avg_Actual_Price,
            M.Price_Variance, M.Estimated_Total, M.Actual_Gross_Total, M.Value_Variance, M.Variance_Percent,
            M.Agency_Discount_Amount, M.Zakat_Amount, M.Office_Discount_Amount, M.Other_Discount_Amount, M.Extra_Expense, M.Total_All_Discounts, M.Net_Amount,
            M.Shipments_Count, M.Invoices_Count, M.Lines_Count, M.Notes, M.Created_By_Name, M.Created_At, M.Updated_At,
            M.Half_Quantity, M.Basket_Quantity, M.Basket_Discount, M.Basket_Net_Quantity, M.Basket_Unit_Price, M.Manifest_Total, M.Is_Laffa
        FROM
        (
            -- سطور التفاصيل (للنمط 6 فقط)
            SELECT
                CAST(1 AS INT) AS Row_Kind,
                CAST(F.Shipment_ID AS NVARCHAR(50)) AS Group_Key,
                CONCAT(N'البابور / ', ISNULL(NULLIF(F.Driver_Name, N''), N'غير محدد'),
                       CASE WHEN NULLIF(F.Vehicle_Number, N'') IS NOT NULL THEN CONCAT(N' (', F.Vehicle_Number, N')') ELSE N'' END,
                       N'  |  حمولة رقم: ', F.Shipment_Code,
                       N'  |  التاريخ: ', CONVERT(NVARCHAR(10), F.Operation_Date, 111)) AS Group_Title,
                F.Operation_Date, F.Invoice_Date, F.Shipment_ID, F.Shipment_Code, F.Invoice_ID, F.Invoice_Code,
                F.Source_Type, F.Source_Type_Label, F.Status_Code, F.Status_Name_Ar, F.Is_Invoiced, F.Pipeline_Stage, F.Pending_Days,
                F.Farmer_ID, F.Farmer_Name, F.Item_ID, F.Item_Name, F.Unit_ID, F.Unit_Name, F.Driver_Name, F.Vehicle_Number,
                F.Quantity, F.Estimated_Discount, F.Count_Discount, F.Net_Quantity,
                F.Estimated_Price, F.Actual_Price, F.Actual_Price AS Min_Actual_Price, F.Actual_Price AS Max_Actual_Price, F.Actual_Price AS Avg_Actual_Price,
                F.Price_Variance, F.Estimated_Total, F.Actual_Gross_Total, F.Value_Variance, F.Variance_Percent,
                F.Agency_Discount_Amount, F.Zakat_Amount, F.Office_Discount_Amount, F.Other_Discount_Amount, F.Extra_Expense, F.Total_All_Discounts, F.Net_Amount,
                CAST(1 AS INT) AS Shipments_Count, CASE WHEN F.Invoice_ID > 0 THEN 1 ELSE 0 END AS Invoices_Count, CAST(1 AS INT) AS Lines_Count,
                F.Notes, F.Created_By_Name, F.Created_At, F.Updated_At,
                F.Half_Quantity, F.Basket_Quantity, F.Basket_Discount, F.Basket_Net_Quantity, F.Basket_Unit_Price, F.Manifest_Total, F.Is_Laffa,
                F.Line_Order_ID
            FROM #FilteredMarketerOps F
            WHERE @ReportMode = 6

            UNION ALL

            -- سطور ملخص الأصناف لكل بابور (تظهر أسفل كل بابور في النمط 6، وتشكل جسم النمط 7)
            SELECT
                CAST(3 AS INT) AS Row_Kind,
                CAST(F.Shipment_ID AS NVARCHAR(50)) AS Group_Key,
                CONCAT(N'البابور / ', ISNULL(NULLIF(MAX(F.Driver_Name), N''), N'غير محدد'),
                       CASE WHEN NULLIF(MAX(F.Vehicle_Number), N'') IS NOT NULL THEN CONCAT(N' (', MAX(F.Vehicle_Number), N')') ELSE N'' END,
                       N'  |  حمولة رقم: ', MAX(F.Shipment_Code),
                       N'  |  التاريخ: ', CONVERT(NVARCHAR(10), MIN(F.Operation_Date), 111)) AS Group_Title,
                MIN(F.Operation_Date) AS Operation_Date, MAX(F.Invoice_Date) AS Invoice_Date,
                F.Shipment_ID, MAX(F.Shipment_Code) AS Shipment_Code, CAST(0 AS INT) AS Invoice_ID, N'' AS Invoice_Code,
                CAST(1 AS INT) AS Source_Type, N'ملخص بابور' AS Source_Type_Label, MAX(F.Status_Code) AS Status_Code, MAX(F.Status_Name_Ar) AS Status_Name_Ar,
                CAST(0 AS BIT) AS Is_Invoiced, N'' AS Pipeline_Stage, CAST(0 AS INT) AS Pending_Days,
                N'' AS Farmer_ID, CONCAT(N'إجمالي ', MAX(F.Item_Name)) AS Farmer_Name,
                F.Item_ID, MAX(F.Item_Name) AS Item_Name, CAST(0 AS INT) AS Unit_ID, N'' AS Unit_Name,
                MAX(F.Driver_Name) AS Driver_Name, MAX(F.Vehicle_Number) AS Vehicle_Number,
                CAST(SUM(F.Quantity) AS DECIMAL(18,2)), CAST(SUM(F.Estimated_Discount) AS DECIMAL(18,2)),
                CAST(SUM(F.Count_Discount) AS DECIMAL(18,2)), CAST(SUM(F.Net_Quantity) AS DECIMAL(18,2)),
                CAST(0 AS DECIMAL(18,4)), CAST(0 AS DECIMAL(18,4)), CAST(0 AS DECIMAL(18,4)), CAST(0 AS DECIMAL(18,4)), CAST(0 AS DECIMAL(18,4)),
                CAST(0 AS DECIMAL(18,4)), CAST(SUM(F.Estimated_Total) AS DECIMAL(18,2)), CAST(SUM(F.Actual_Gross_Total) AS DECIMAL(18,2)),
                CAST(SUM(F.Value_Variance) AS DECIMAL(18,2)), CAST(0 AS DECIMAL(18,2)),
                CAST(SUM(F.Agency_Discount_Amount) AS DECIMAL(18,2)), CAST(SUM(F.Zakat_Amount) AS DECIMAL(18,2)),
                CAST(SUM(F.Office_Discount_Amount) AS DECIMAL(18,2)), CAST(SUM(F.Other_Discount_Amount) AS DECIMAL(18,2)),
                CAST(SUM(F.Extra_Expense) AS DECIMAL(18,2)), CAST(SUM(F.Total_All_Discounts) AS DECIMAL(18,2)),
                CAST(SUM(F.Net_Amount) AS DECIMAL(18,2)),
                CAST(1 AS INT) AS Shipments_Count, COUNT(DISTINCT NULLIF(F.Invoice_ID, 0)) AS Invoices_Count, COUNT(1) AS Lines_Count,
                N'' AS Notes, N'' AS Created_By_Name, CAST(NULL AS DATETIME), CAST(NULL AS DATETIME),
                CAST(SUM(F.Half_Quantity) AS DECIMAL(18,2)) AS Half_Quantity,
                CAST(SUM(F.Basket_Quantity) AS DECIMAL(18,2)) AS Basket_Quantity,
                CAST(SUM(F.Basket_Discount) AS DECIMAL(18,2)) AS Basket_Discount,
                CAST(SUM(F.Basket_Net_Quantity) AS DECIMAL(18,2)) AS Basket_Net_Quantity,
                CAST(CASE WHEN SUM(F.Basket_Net_Quantity) > 0 THEN ROUND(SUM(F.Manifest_Total) / SUM(F.Basket_Net_Quantity), 2) ELSE 0 END AS DECIMAL(18,4)) AS Basket_Unit_Price,
                CAST(SUM(F.Manifest_Total) AS DECIMAL(18,2)) AS Manifest_Total,
                CAST(0 AS BIT) AS Is_Laffa,
                CAST(0 AS INT) AS Line_Order_ID
            FROM #FilteredMarketerOps F
            GROUP BY F.Shipment_ID, F.Item_ID
        ) M
        ORDER BY M.Operation_Date ASC, M.Shipment_ID ASC, M.Row_Kind ASC, M.Item_ID ASC, M.Line_Order_ID ASC;
    END
    -- =========================================================================
    -- النمط 8: خلاصة الأصناف ومتوسط تكلفة السلة عبر البوابير (نموذج.pdf ص 5-6)
    -- =========================================================================
    ELSE IF @ReportMode = 8
    BEGIN
        SELECT
            CAST(4 AS INT) AS Row_Kind,
            CAST(F.Item_ID AS NVARCHAR(50)) AS Group_Key,
            MAX(F.Item_Name) AS Group_Title,
            MIN(F.Operation_Date) AS Operation_Date,
            MAX(F.Invoice_Date) AS Invoice_Date,
            F.Shipment_ID,
            MAX(F.Shipment_Code) AS Shipment_Code,
            CAST(0 AS INT) AS Invoice_ID,
            N'' AS Invoice_Code,
            CAST(1 AS INT) AS Source_Type,
            N'خلاصة صنف' AS Source_Type_Label,
            MAX(F.Status_Code) AS Status_Code,
            MAX(F.Status_Name_Ar) AS Status_Name_Ar,
            CAST(0 AS BIT) AS Is_Invoiced,
            N'' AS Pipeline_Stage,
            CAST(0 AS INT) AS Pending_Days,
            N'' AS Farmer_ID,
            ISNULL(NULLIF(MAX(F.Driver_Name), N''), MAX(F.Shipment_Code)) AS Farmer_Name,
            F.Item_ID,
            MAX(F.Item_Name) AS Item_Name,
            CAST(0 AS INT) AS Unit_ID,
            N'سلة' AS Unit_Name,
            MAX(F.Driver_Name) AS Driver_Name,
            MAX(F.Vehicle_Number) AS Vehicle_Number,

            CAST(SUM(F.Quantity) AS DECIMAL(18,2)) AS Quantity,
            CAST(SUM(F.Estimated_Discount) AS DECIMAL(18,2)) AS Estimated_Discount,
            CAST(SUM(F.Count_Discount) AS DECIMAL(18,2)) AS Count_Discount,
            CAST(SUM(F.Net_Quantity) AS DECIMAL(18,2)) AS Net_Quantity,
            CAST(0 AS DECIMAL(18,4)) AS Estimated_Price,
            CAST(CASE WHEN SUM(F.Basket_Net_Quantity) > 0 THEN ROUND(SUM(F.Manifest_Total) / SUM(F.Basket_Net_Quantity), 2) ELSE 0 END AS DECIMAL(18,4)) AS Actual_Price,
            CAST(ISNULL(MIN(NULLIF(F.Basket_Unit_Price, 0)), 0) AS DECIMAL(18,4)) AS Min_Actual_Price,
            CAST(ISNULL(MAX(NULLIF(F.Basket_Unit_Price, 0)), 0) AS DECIMAL(18,4)) AS Max_Actual_Price,
            CAST(CASE WHEN SUM(F.Basket_Net_Quantity) > 0 THEN ROUND(SUM(F.Manifest_Total) / SUM(F.Basket_Net_Quantity), 2) ELSE 0 END AS DECIMAL(18,4)) AS Avg_Actual_Price,
            CAST(0 AS DECIMAL(18,4)) AS Price_Variance,
            CAST(SUM(F.Estimated_Total) AS DECIMAL(18,2)) AS Estimated_Total,
            CAST(SUM(F.Actual_Gross_Total) AS DECIMAL(18,2)) AS Actual_Gross_Total,
            CAST(SUM(F.Value_Variance) AS DECIMAL(18,2)) AS Value_Variance,
            CAST(0 AS DECIMAL(18,2)) AS Variance_Percent,
            CAST(SUM(F.Agency_Discount_Amount) AS DECIMAL(18,2)) AS Agency_Discount_Amount,
            CAST(SUM(F.Zakat_Amount) AS DECIMAL(18,2)) AS Zakat_Amount,
            CAST(SUM(F.Office_Discount_Amount) AS DECIMAL(18,2)) AS Office_Discount_Amount,
            CAST(SUM(F.Other_Discount_Amount) AS DECIMAL(18,2)) AS Other_Discount_Amount,
            CAST(SUM(F.Extra_Expense) AS DECIMAL(18,2)) AS Extra_Expense,
            CAST(SUM(F.Total_All_Discounts) AS DECIMAL(18,2)) AS Total_All_Discounts,
            CAST(SUM(F.Net_Amount) AS DECIMAL(18,2)) AS Net_Amount,
            CAST(1 AS INT) AS Shipments_Count,
            COUNT(DISTINCT NULLIF(F.Invoice_ID, 0)) AS Invoices_Count,
            COUNT(1) AS Lines_Count,
            N'' AS Notes,
            N'' AS Created_By_Name,
            CAST(NULL AS DATETIME) AS Created_At,
            CAST(NULL AS DATETIME) AS Updated_At,

            CAST(SUM(F.Half_Quantity) AS DECIMAL(18,2)) AS Half_Quantity,
            CAST(SUM(F.Basket_Quantity) AS DECIMAL(18,2)) AS Basket_Quantity,
            CAST(SUM(F.Basket_Discount) AS DECIMAL(18,2)) AS Basket_Discount,
            CAST(SUM(F.Basket_Net_Quantity) AS DECIMAL(18,2)) AS Basket_Net_Quantity,
            CAST(CASE WHEN SUM(F.Basket_Net_Quantity) > 0 THEN ROUND(SUM(F.Manifest_Total) / SUM(F.Basket_Net_Quantity), 2) ELSE 0 END AS DECIMAL(18,4)) AS Basket_Unit_Price,
            CAST(SUM(F.Manifest_Total) AS DECIMAL(18,2)) AS Manifest_Total,
            CAST(0 AS BIT) AS Is_Laffa
        FROM #FilteredMarketerOps F
        GROUP BY F.Item_ID, F.Shipment_ID
        ORDER BY F.Item_ID ASC, MIN(F.Operation_Date) ASC, F.Shipment_ID ASC;
    END
    -- =========================================================================
    -- النمط 4: التجميعي متعدد الأبعاد (كما هو)
    -- =========================================================================
    ELSE IF @ReportMode = 4
    BEGIN
        SELECT
            CAST(2 AS INT) AS Row_Kind, F.Group_Key, F.Group_Title,
            MIN(F.Operation_Date) AS Operation_Date, MAX(F.Invoice_Date) AS Invoice_Date,
            CAST(0 AS INT) AS Shipment_ID, CASE WHEN @EffectiveGroupBy = 4 THEN MAX(F.Shipment_Code) ELSE N'' END AS Shipment_Code,
            CAST(0 AS INT) AS Invoice_ID, N'' AS Invoice_Code, CAST(0 AS INT) AS Source_Type, N'تجميعي' AS Source_Type_Label,
            N'' AS Status_Code, N'' AS Status_Name_Ar, CAST(0 AS BIT) AS Is_Invoiced,
            CONCAT(N'حمولات: ', CAST(COUNT(DISTINCT NULLIF(F.Shipment_ID, 0)) AS NVARCHAR(20)), N' | فواتير: ', CAST(COUNT(DISTINCT NULLIF(F.Invoice_ID, 0)) AS NVARCHAR(20))) AS Pipeline_Stage,
            ISNULL(MAX(F.Pending_Days), 0) AS Pending_Days,
            CASE WHEN @EffectiveGroupBy = 1 THEN MAX(F.Farmer_ID) ELSE N'' END AS Farmer_ID,
            CASE WHEN @EffectiveGroupBy = 1 THEN MAX(F.Farmer_Name) ELSE F.Group_Title END AS Farmer_Name,
            CASE WHEN @EffectiveGroupBy = 2 THEN MAX(F.Item_ID) ELSE 0 END AS Item_ID,
            CASE WHEN @EffectiveGroupBy = 2 THEN MAX(F.Item_Name) ELSE N'' END AS Item_Name,
            CASE WHEN @EffectiveGroupBy = 2 THEN MAX(F.Unit_ID) ELSE 0 END AS Unit_ID,
            CASE WHEN @EffectiveGroupBy = 2 THEN MAX(F.Unit_Name) ELSE N'' END AS Unit_Name,
            CASE WHEN @EffectiveGroupBy = 3 THEN MAX(F.Driver_Name) ELSE N'' END AS Driver_Name,
            CASE WHEN @EffectiveGroupBy = 3 THEN MAX(F.Vehicle_Number) ELSE N'' END AS Vehicle_Number,
            CAST(SUM(F.Quantity) AS DECIMAL(18,2)) AS Quantity,
            CAST(SUM(F.Estimated_Discount) AS DECIMAL(18,2)) AS Estimated_Discount,
            CAST(SUM(F.Count_Discount) AS DECIMAL(18,2)) AS Count_Discount,
            CAST(SUM(F.Net_Quantity) AS DECIMAL(18,2)) AS Net_Quantity,
            CAST(ISNULL(AVG(NULLIF(F.Estimated_Price, 0)), 0) AS DECIMAL(18,4)) AS Estimated_Price,
            CAST(CASE WHEN SUM(F.Net_Quantity) > 0 THEN SUM(F.Actual_Gross_Total) / SUM(F.Net_Quantity) ELSE 0 END AS DECIMAL(18,4)) AS Actual_Price,
            CAST(ISNULL(MIN(NULLIF(F.Actual_Price, 0)), 0) AS DECIMAL(18,4)) AS Min_Actual_Price,
            CAST(ISNULL(MAX(NULLIF(F.Actual_Price, 0)), 0) AS DECIMAL(18,4)) AS Max_Actual_Price,
            CAST(CASE WHEN SUM(F.Net_Quantity) > 0 THEN SUM(F.Actual_Gross_Total) / SUM(F.Net_Quantity) ELSE 0 END AS DECIMAL(18,4)) AS Avg_Actual_Price,
            CAST(ISNULL(CASE WHEN SUM(F.Net_Quantity) > 0 THEN SUM(F.Actual_Gross_Total) / SUM(F.Net_Quantity) ELSE 0 END, 0) - ISNULL(AVG(NULLIF(F.Estimated_Price, 0)), 0) AS DECIMAL(18,4)) AS Price_Variance,
            CAST(SUM(F.Estimated_Total) AS DECIMAL(18,2)) AS Estimated_Total,
            CAST(SUM(F.Actual_Gross_Total) AS DECIMAL(18,2)) AS Actual_Gross_Total,
            CAST(SUM(F.Value_Variance) AS DECIMAL(18,2)) AS Value_Variance,
            CAST(CASE WHEN SUM(F.Estimated_Total) > 0 THEN ROUND((SUM(F.Value_Variance) / SUM(F.Estimated_Total)) * 100.0, 2) ELSE 0 END AS DECIMAL(18,2)) AS Variance_Percent,
            CAST(SUM(F.Agency_Discount_Amount) AS DECIMAL(18,2)) AS Agency_Discount_Amount,
            CAST(SUM(F.Zakat_Amount) AS DECIMAL(18,2)) AS Zakat_Amount,
            CAST(SUM(F.Office_Discount_Amount) AS DECIMAL(18,2)) AS Office_Discount_Amount,
            CAST(SUM(F.Other_Discount_Amount) AS DECIMAL(18,2)) AS Other_Discount_Amount,
            CAST(SUM(F.Extra_Expense) AS DECIMAL(18,2)) AS Extra_Expense,
            CAST(SUM(F.Total_All_Discounts) AS DECIMAL(18,2)) AS Total_All_Discounts,
            CAST(SUM(F.Net_Amount) AS DECIMAL(18,2)) AS Net_Amount,
            COUNT(DISTINCT NULLIF(F.Shipment_ID, 0)) AS Shipments_Count,
            COUNT(DISTINCT NULLIF(F.Invoice_ID, 0)) AS Invoices_Count,
            COUNT(1) AS Lines_Count,
            N'' AS Notes, N'' AS Created_By_Name, CAST(NULL AS DATETIME) AS Created_At, CAST(NULL AS DATETIME) AS Updated_At,
            CAST(SUM(F.Half_Quantity) AS DECIMAL(18,2)) AS Half_Quantity,
            CAST(SUM(F.Basket_Quantity) AS DECIMAL(18,2)) AS Basket_Quantity,
            CAST(SUM(F.Basket_Discount) AS DECIMAL(18,2)) AS Basket_Discount,
            CAST(SUM(F.Basket_Net_Quantity) AS DECIMAL(18,2)) AS Basket_Net_Quantity,
            CAST(CASE WHEN SUM(F.Basket_Net_Quantity) > 0 THEN ROUND(SUM(F.Manifest_Total) / SUM(F.Basket_Net_Quantity), 2) ELSE 0 END AS DECIMAL(18,4)) AS Basket_Unit_Price,
            CAST(SUM(F.Manifest_Total) AS DECIMAL(18,2)) AS Manifest_Total,
            CAST(0 AS BIT) AS Is_Laffa
        FROM #FilteredMarketerOps F
        GROUP BY F.Group_Key, F.Group_Title
        ORDER BY
            CASE WHEN @SortByMode = 3 THEN SUM(F.Quantity) END DESC,
            CASE WHEN @SortByMode = 4 THEN SUM(F.Net_Amount) END DESC,
            CASE WHEN @SortByMode = 5 THEN ABS(SUM(F.Value_Variance)) END DESC,
            CASE WHEN @SortByMode = 2 THEN MAX(F.Operation_Date) END DESC,
            CASE WHEN @SortByMode = 1 THEN MIN(F.Operation_Date) END ASC,
            F.Group_Key ASC;
    END
    -- =========================================================================
    -- الأنماط 1، 2، 3، 5 (كما هي)
    -- =========================================================================
    ELSE
    BEGIN
        SELECT
            CAST(1 AS INT) AS Row_Kind, F.Group_Key, F.Group_Title,
            F.Operation_Date, F.Invoice_Date, F.Shipment_ID, F.Shipment_Code, F.Invoice_ID, F.Invoice_Code,
            F.Source_Type, F.Source_Type_Label, F.Status_Code, F.Status_Name_Ar, F.Is_Invoiced, F.Pipeline_Stage, F.Pending_Days,
            F.Farmer_ID, F.Farmer_Name, F.Item_ID, F.Item_Name, F.Unit_ID, F.Unit_Name, F.Driver_Name, F.Vehicle_Number,
            F.Quantity, F.Estimated_Discount, F.Count_Discount, F.Net_Quantity,
            F.Estimated_Price, F.Actual_Price, F.Actual_Price AS Min_Actual_Price, F.Actual_Price AS Max_Actual_Price, F.Actual_Price AS Avg_Actual_Price,
            F.Price_Variance, F.Estimated_Total, F.Actual_Gross_Total, F.Value_Variance, F.Variance_Percent,
            F.Agency_Discount_Amount, F.Zakat_Amount, F.Office_Discount_Amount, F.Other_Discount_Amount, F.Extra_Expense, F.Total_All_Discounts, F.Net_Amount,
            CASE WHEN F.Shipment_ID > 0 THEN 1 ELSE 0 END AS Shipments_Count,
            CASE WHEN F.Invoice_ID  > 0 THEN 1 ELSE 0 END AS Invoices_Count,
            CAST(1 AS INT) AS Lines_Count,
            F.Notes, F.Created_By_Name, F.Created_At, F.Updated_At,
            F.Half_Quantity, F.Basket_Quantity, F.Basket_Discount, F.Basket_Net_Quantity, F.Basket_Unit_Price, F.Manifest_Total, F.Is_Laffa
        FROM #FilteredMarketerOps F
        ORDER BY
            CASE WHEN @EffectiveGroupBy <> 0 THEN F.Group_Key ELSE N'' END ASC,
            CASE WHEN @SortByMode = 3 THEN F.Quantity END DESC,
            CASE WHEN @SortByMode = 4 THEN F.Net_Amount END DESC,
            CASE WHEN @SortByMode = 5 THEN ABS(F.Value_Variance) END DESC,
            CASE WHEN @SortByMode = 2 THEN F.Operation_Date END DESC,
            CASE WHEN @SortByMode = 1 THEN F.Operation_Date END ASC,
            F.Shipment_ID ASC, F.Invoice_ID ASC, F.Line_Order_ID ASC;
    END

    DROP TABLE #FilteredMarketerOps;
END
GO


	CREATE PROCEDURE dbo.sp_helpdiagramdefinition
	(
		@diagramname 	sysname,
		@owner_id	int	= null 		
	)
	WITH EXECUTE AS N'dbo'
	AS
	BEGIN
		set nocount on

		declare @theId 		int
		declare @IsDbo 		int
		declare @DiagId		int
		declare @UIDFound	int
	
		if(@diagramname is null)
		begin
			RAISERROR (N'E_INVALIDARG', 16, 1);
			return -1
		end
	
		execute as caller;
		select @theId = DATABASE_PRINCIPAL_ID();
		select @IsDbo = IS_MEMBER(N'db_owner');
		if(@owner_id is null)
			select @owner_id = @theId;
		revert; 
	
		select @DiagId = diagram_id, @UIDFound = principal_id from dbo.sysdiagrams where principal_id = @owner_id and name = @diagramname;
		if(@DiagId IS NULL or (@IsDbo = 0 and @UIDFound <> @theId ))
		begin
			RAISERROR ('Diagram does not exist or you do not have permission.', 16, 1);
			return -3
		end

		select version, definition FROM dbo.sysdiagrams where diagram_id = @DiagId ; 
		return 0
	END
GO


	CREATE PROCEDURE dbo.sp_helpdiagrams
	(
		@diagramname sysname = NULL,
		@owner_id int = NULL
	)
	WITH EXECUTE AS N'dbo'
	AS
	BEGIN
		DECLARE @user sysname
		DECLARE @dboLogin bit
		EXECUTE AS CALLER;
			SET @user = USER_NAME();
			SET @dboLogin = CONVERT(bit,IS_MEMBER('db_owner'));
		REVERT;
		SELECT
			[Database] = DB_NAME(),
			[Name] = name,
			[ID] = diagram_id,
			[Owner] = USER_NAME(principal_id),
			[OwnerID] = principal_id
		FROM
			sysdiagrams
		WHERE
			(@dboLogin = 1 OR USER_NAME(principal_id) = @user) AND
			(@diagramname IS NULL OR name = @diagramname) AND
			(@owner_id IS NULL OR principal_id = @owner_id)
		ORDER BY
			4, 5, 1
	END
GO


	CREATE PROCEDURE dbo.sp_renamediagram
	(
		@diagramname 		sysname,
		@owner_id		int	= null,
		@new_diagramname	sysname
	
	)
	WITH EXECUTE AS 'dbo'
	AS
	BEGIN
		set nocount on
		declare @theId 			int
		declare @IsDbo 			int
		
		declare @UIDFound 		int
		declare @DiagId			int
		declare @DiagIdTarg		int
		declare @u_name			sysname
		if((@diagramname is null) or (@new_diagramname is null))
		begin
			RAISERROR ('Invalid value', 16, 1);
			return -1
		end
	
		EXECUTE AS CALLER;
		select @theId = DATABASE_PRINCIPAL_ID();
		select @IsDbo = IS_MEMBER(N'db_owner'); 
		if(@owner_id is null)
			select @owner_id = @theId;
		REVERT;
	
		select @u_name = USER_NAME(@owner_id)
	
		select @DiagId = diagram_id, @UIDFound = principal_id from dbo.sysdiagrams where principal_id = @owner_id and name = @diagramname 
		if(@DiagId IS NULL or (@IsDbo = 0 and @UIDFound <> @theId))
		begin
			RAISERROR ('Diagram does not exist or you do not have permission.', 16, 1)
			return -3
		end
	
		-- if((@u_name is not null) and (@new_diagramname = @diagramname))	-- nothing will change
		--	return 0;
	
		if(@u_name is null)
			select @DiagIdTarg = diagram_id from dbo.sysdiagrams where principal_id = @theId and name = @new_diagramname
		else
			select @DiagIdTarg = diagram_id from dbo.sysdiagrams where principal_id = @owner_id and name = @new_diagramname
	
		if((@DiagIdTarg is not null) and  @DiagId <> @DiagIdTarg)
		begin
			RAISERROR ('The name is already used.', 16, 1);
			return -2
		end		
	
		if(@u_name is null)
			update dbo.sysdiagrams set [name] = @new_diagramname, principal_id = @theId where diagram_id = @DiagId
		else
			update dbo.sysdiagrams set [name] = @new_diagramname where diagram_id = @DiagId
		return 0
	END
GO


	CREATE PROCEDURE dbo.sp_upgraddiagrams
	AS
	BEGIN
		IF OBJECT_ID(N'dbo.sysdiagrams') IS NOT NULL
			return 0;
	
		CREATE TABLE dbo.sysdiagrams
		(
			name sysname NOT NULL,
			principal_id int NOT NULL,	-- we may change it to varbinary(85)
			diagram_id int PRIMARY KEY IDENTITY,
			version int,
	
			definition varbinary(max)
			CONSTRAINT UK_principal_name UNIQUE
			(
				principal_id,
				name
			)
		);


		/* Add this if we need to have some form of extended properties for diagrams */
		/*
		IF OBJECT_ID(N'dbo.sysdiagram_properties') IS NULL
		BEGIN
			CREATE TABLE dbo.sysdiagram_properties
			(
				diagram_id int,
				name sysname,
				value varbinary(max) NOT NULL
			)
		END
		*/

		IF OBJECT_ID(N'dbo.dtproperties') IS NOT NULL
		begin
			insert into dbo.sysdiagrams
			(
				[name],
				[principal_id],
				[version],
				[definition]
			)
			select	 
				convert(sysname, dgnm.[uvalue]),
				DATABASE_PRINCIPAL_ID(N'dbo'),			-- will change to the sid of sa
				0,							-- zero for old format, dgdef.[version],
				dgdef.[lvalue]
			from dbo.[dtproperties] dgnm
				inner join dbo.[dtproperties] dggd on dggd.[property] = 'DtgSchemaGUID' and dggd.[objectid] = dgnm.[objectid]	
				inner join dbo.[dtproperties] dgdef on dgdef.[property] = 'DtgSchemaDATA' and dgdef.[objectid] = dgnm.[objectid]
				
			where dgnm.[property] = 'DtgSchemaNAME' and dggd.[uvalue] like N'_EA3E6268-D998-11CE-9454-00AA00A3F36E_' 
			return 2;
		end
		return 1;
	END
GO

-- 8. Triggers
CREATE TRIGGER TR_Protect_Account_Level_Change
ON Accounts
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- التحقق: لو تم تغيير مستوى حساب (له عملات مربوطة) إلى مستوى رئيسي أقل من 4
    IF EXISTS (
        SELECT 1 
        FROM inserted i
        JOIN deleted d ON i.Acc_ID = d.Acc_ID
        JOIN Account_Allowed_Currencies ac ON i.Acc_ID = ac.Acc_ID
        WHERE i.Account_Level NOT IN (4, 5) AND d.Account_Level IN (4, 5)
    )
    BEGIN
        RAISERROR (N'عذراً، لا يمكن تحويل هذا الحساب إلى حساب رئيسي لأنه يحتوي على عملات مسموحة مربوطة به بالفعل.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

CREATE TRIGGER TR_Validate_Account_Level_Calculated
ON Accounts
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- التحقق: إذا كان الحساب المضاف أو المعدل له أب (Parent_ID ليس فارغاً)
    -- ومستوى الابن (Account_Level) لا يساوي (مستوى الأب + 1)
    IF EXISTS (
        SELECT 1 
        FROM inserted i
        JOIN Accounts p ON i.Parent_ID = p.Acc_ID
        WHERE i.Parent_ID IS NOT NULL 
          AND i.Parent_ID <> ''
          AND i.Parent_ID <> '0'
          AND i.Parent_ID <> 'root'
          -- الشرط الصارم: مستوى الابن يجب أن يكون تماماً مستوى الأب + 1
          AND i.Account_Level <> (p.Account_Level + 1)
    )
    BEGIN
        -- إلغاء العملية بالكامل وعرض رسالة الخطأ الدستورية
        RAISERROR (N'فشلت العملية! طبقاً لدستور النظام، مستوى الحساب الابن يجب أن يكون تالياً مباشرة لمستوى الحساب الأب (مستوى الأب + 1).', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

CREATE TRIGGER TR_Validate_Account_Parent_Sequence
ON Accounts
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- التحقق: إذا كان الحساب له أب (Parent_ID ليس فارغاً) 
    -- ورقم الحساب (Acc_ID) لا يبدأ بنص رقم الأب (Parent_ID)
    IF EXISTS (
        SELECT 1 
        FROM inserted i
        WHERE i.Parent_ID IS NOT NULL 
          AND i.Parent_ID <> ''
          AND i.Parent_ID <> '0'
          AND i.Parent_ID <> 'root'
          -- الشرط السحري: إذا كان رقم الحساب لا يبدأ برقم الأب
          AND i.Acc_ID NOT LIKE i.Parent_ID + '%'
    )
    BEGIN
        -- إلغاء العملية وعرض رسالة الخطأ الدستورية
        RAISERROR (N'فشلت العملية! طبقاً لدستور النظام، يجب أن يبدأ رقم الحساب الفرعي برقم الحساب الأب التابع له (التسلسل الشجري الذكي معطل أو خاطئ).', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- 1. 🎯 مشغل الحماية المتبادلة والتوليد الآلي لحسابات العملاء
CREATE   TRIGGER trg_Columns_Integrity_Customers
ON Customers
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @Cust_ID NVARCHAR(50), @Cust_Name NVARCHAR(250), @Acc_ID NVARCHAR(50), @Parent_ID NVARCHAR(50);
        SELECT @Cust_ID = Cust_ID, @Cust_Name = Cust_Name, @Acc_ID = Acc_ID FROM inserted;
        
        -- اشتقاق رقم حساب الأب تلقائياً من أول 6 خانات للرقم الممرر
        SET @Parent_ID = SUBSTRING(@Acc_ID, 1, 6);

        -- الشرط الصارم: إذا لم يكن الحساب المالي موجوداً في الدليل، قم بزراعته فوراً بالترميز العربي
        IF NOT EXISTS (SELECT 1 FROM Accounts WHERE Acc_ID = @Acc_ID)
        BEGIN
            INSERT INTO Accounts (Acc_ID, Acc_Name, Is_Stopped, Account_Level, Parent_ID, Acc_Type, Acc_Nature, Report_Type)
            VALUES (@Acc_ID, N'حساب العميل: ' + @Cust_Name, 0, 5, @Parent_ID, 1, 1, 1);
        END

        -- إتمام عملية حفظ كرت العميل بأمان بعد استيفاء الشرط المحاسبي التبادلي
        INSERT INTO Customers (Cust_ID, Cust_Name, Cust_Phone, Cust_Address, Acc_ID)
        SELECT Cust_ID, Cust_Name, Cust_Phone, Cust_Address, Acc_ID FROM inserted;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW; -- إطلاق الاستثناء صريحاً ليراه كود السي شارب في الواجهة
    END CATCH
END;
GO

CREATE   TRIGGER trg_Columns_Integrity_Suppliers
ON Suppliers
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @Supp_ID NVARCHAR(50), @Supp_Name NVARCHAR(250), @Acc_ID NVARCHAR(50), @Parent_ID NVARCHAR(50);
        SELECT @Supp_ID = Supp_ID, @Supp_Name = Supp_Name, @Acc_ID = Acc_ID FROM inserted;
        
        -- اشتقاق رقم حساب الأب شجرياً من أول 6 خانات للرقم الممرر (210101 مثلاً)
        SET @Parent_ID = SUBSTRING(@Acc_ID, 1, 6);

        -- الشرط الصارم: إذا لم يكن الحساب المالي موجوداً في الدليل، قم بزراعته فوراً تلبية للتلازم التبادلي
        -- (طبيعة الحساب 2 دائن للموردين، والتقرير 1 ميزانية عمومية)
        IF NOT EXISTS (SELECT 1 FROM Accounts WHERE Acc_ID = @Acc_ID)
        BEGIN
            INSERT INTO Accounts (Acc_ID, Acc_Name, Is_Stopped, Account_Level, Parent_ID, Acc_Type, Acc_Nature, Report_Type)
            VALUES (@Acc_ID, N'حساب المورد: ' + @Supp_Name, 0, 5, @Parent_ID, 1, 2, 1);
        END

        -- إتمام عملية حفظ كرت المورد بأمان في جدول الموردين بعد استيفاء الشرط المحاسبي
        INSERT INTO Suppliers (Supp_ID, Supp_Name, Supp_Phone, Supp_Address, Acc_ID)
        SELECT Supp_ID, Supp_Name, Supp_Phone, Supp_Address, Acc_ID FROM inserted;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        -- التراجع الآمن عن العملية كاملة في حال حدوث أي استثناء حماية للبيانات
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW; -- إعادة إطلاق الاستثناء صريحاً ليلتقطه كود السي شارب في الواجهة الخلفية
    END CATCH
END;
GO

