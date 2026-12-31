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
IF OBJECT_ID(N'dbo.FK_AuctionReceipt_Journal', N'F') IS NULL
    ALTER TABLE [dbo].[Auction_Receipt_Headers] WITH CHECK ADD CONSTRAINT [FK_AuctionReceipt_Journal] FOREIGN KEY ([Ledger_Journal_ID]) REFERENCES [dbo].[Journal_Entries] ([Journal_ID]);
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
IF OBJECT_ID(N'dbo.FK_UserFavorites_Users', N'F') IS NULL
    ALTER TABLE [dbo].[User_Favorite_Screens] WITH CHECK ADD CONSTRAINT [FK_UserFavorites_Users] FOREIGN KEY ([User_ID]) REFERENCES [dbo].[Users] ([User_ID]) ON DELETE CASCADE;
GO
IF OBJECT_ID(N'dbo.FK_User_Permissions_Permissions', N'F') IS NULL
    ALTER TABLE [dbo].[User_Permissions] WITH CHECK ADD CONSTRAINT [FK_User_Permissions_Permissions] FOREIGN KEY ([Permission_Code]) REFERENCES [dbo].[Permissions] ([Permission_Code]);
GO
IF OBJECT_ID(N'dbo.FK_User_Permissions_Users', N'F') IS NULL
    ALTER TABLE [dbo].[User_Permissions] WITH CHECK ADD CONSTRAINT [FK_User_Permissions_Users] FOREIGN KEY ([User_ID]) REFERENCES [dbo].[Users] ([User_ID]);
GO
