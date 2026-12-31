using System;
using System.Collections.Generic;

namespace AlRowad_ERP.Models
{
    public static class AuctionSettlementModes
    {
        public const string Aggregated = "AGGREGATED";
        public const string Separate = "SEPARATE";
    }

    public sealed class AuctionPolicyDefaultsDto
    {
        public decimal FarmerCommissionValue { get; set; }
        public string FarmerCommissionType { get; set; } = "PERCENT";
        public string FarmerCommissionAccId { get; set; } = string.Empty;

        public decimal BuyerFeeValue { get; set; }
        public string BuyerFeeType { get; set; } = "FIXED";
        public string BuyerFeeAccId { get; set; } = string.Empty;

        public decimal HandlingFeeValue { get; set; }
        public string HandlingFeeType { get; set; } = "FIXED";
        public string HandlingFeeAccId { get; set; } = string.Empty;

        public decimal ZakatValue { get; set; }
        public string ZakatType { get; set; } = "PERCENT";
        public string ZakatAccId { get; set; } = string.Empty;

        public string ClearingAccId { get; set; } = string.Empty;
        public bool AllowOverrideInInvoice { get; set; }
    }

    public sealed class AuctionSaleLineDto
    {
        public int DetailId { get; set; }
        public int ReceiptId { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int UnitId { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public string BuyerId { get; set; } = string.Empty;
        public string BuyerName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal CommissionRate { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal HandlingFee { get; set; }
        public decimal ZakatAmount { get; set; }
        public decimal NetToFarmer { get; set; }
        public bool IsSettledToFarmer { get; set; }
        public bool IsBilledToBuyer { get; set; }
        public int? BuyerInvoiceId { get; set; }
    }

    public sealed class AuctionReceiptSaveModel
    {
        public int ReceiptId { get; set; }
        public string ReceiptCode { get; set; } = string.Empty;
        public DateTime ReceiptDate { get; set; } = DateTime.Today;
        public string FarmerId { get; set; } = string.Empty;
        public string VehicleNumber { get; set; } = string.Empty;
        public string DriverName { get; set; } = string.Empty;
        public string SettlementMode { get; set; } = AuctionSettlementModes.Aggregated;
        public decimal TotalGrossAmount { get; set; }
        public decimal TotalCommissionAmount { get; set; }
        public decimal TotalZakatAmount { get; set; }
        public decimal TotalHandlingFee { get; set; }
        public decimal NetPayableToFarmer { get; set; }
        public string Notes { get; set; } = string.Empty;
        public int UserId { get; set; }
        public byte[] RowVersion { get; set; }
        public List<AuctionSaleLineDto> Lines { get; set; } = new List<AuctionSaleLineDto>();
    }

    public sealed class AuctionReceiptDetailsDto
    {
        public int ReceiptId { get; set; }
        public string ReceiptCode { get; set; } = string.Empty;
        public DateTime ReceiptDate { get; set; }
        public string FarmerId { get; set; } = string.Empty;
        public string FarmerName { get; set; } = string.Empty;
        public string VehicleNumber { get; set; } = string.Empty;
        public string DriverName { get; set; } = string.Empty;
        public bool IsSettled { get; set; }
        public string SettlementMode { get; set; } = AuctionSettlementModes.Aggregated;
        public int? LedgerJournalId { get; set; }
        public bool IsJournalPosted { get; set; }
        public decimal TotalGrossAmount { get; set; }
        public decimal TotalCommissionAmount { get; set; }
        public decimal TotalZakatAmount { get; set; }
        public decimal TotalHandlingFee { get; set; }
        public decimal NetPayableToFarmer { get; set; }
        public string Notes { get; set; } = string.Empty;
        public byte[] RowVersion { get; set; }
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public string UpdatedByName { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
        public List<AuctionSaleLineDto> Lines { get; set; } = new List<AuctionSaleLineDto>();
    }

    public sealed class AuctionAvailableSaleLineDto
    {
        public bool IsSelected { get; set; }
        public int DetailId { get; set; }
        public int ReceiptId { get; set; }
        public string ReceiptCode { get; set; } = string.Empty;
        public DateTime ReceiptDate { get; set; }
        public string SettlementMode { get; set; } = AuctionSettlementModes.Aggregated;
        public bool IsSettledToFarmer { get; set; }
        public string FarmerId { get; set; } = string.Empty;
        public string FarmerName { get; set; } = string.Empty;
        public string BuyerId { get; set; } = string.Empty;
        public string BuyerName { get; set; } = string.Empty;
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int UnitId { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal HandlingFee { get; set; }
        public decimal NetToFarmer { get; set; }
    }

    public sealed class AuctionBuyerInvoiceDetailDto
    {
        public int DetailId { get; set; }
        public int InvoiceId { get; set; }
        public int SourceAuctionDetailId { get; set; }
        public int SourceReceiptId { get; set; }
        public string ReceiptCode { get; set; } = string.Empty;
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int UnitId { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public string FarmerId { get; set; } = string.Empty;
        public string FarmerName { get; set; } = string.Empty;
        public decimal CommissionAmount { get; set; }
        public decimal HandlingFee { get; set; }
        public decimal NetToFarmer { get; set; }
        public string SettlementMode { get; set; } = AuctionSettlementModes.Aggregated;
        public bool IsSettledToFarmer { get; set; }
    }

    public sealed class AuctionBuyerInvoiceSaveModel
    {
        public int InvoiceId { get; set; }
        public string InvoiceCode { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; } = DateTime.Today;
        public string BuyerId { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal ExtraCharges { get; set; }
        public decimal FinalNetAmount { get; set; }
        public int? LedgerJournalId { get; set; }
        public string Notes { get; set; } = string.Empty;
        public int UserId { get; set; }
        public byte[] RowVersion { get; set; }
        public List<AuctionBuyerInvoiceDetailDto> Details { get; set; } = new List<AuctionBuyerInvoiceDetailDto>();
    }

    public sealed class AuctionBuyerInvoiceDetailsDto
    {
        public int InvoiceId { get; set; }
        public string InvoiceCode { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public string BuyerId { get; set; } = string.Empty;
        public string BuyerName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal ExtraCharges { get; set; }
        public decimal FinalNetAmount { get; set; }
        public int? LedgerJournalId { get; set; }
        public bool IsJournalPosted { get; set; }
        public string Notes { get; set; } = string.Empty;
        public byte[] RowVersion { get; set; }
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public string UpdatedByName { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
        public List<AuctionBuyerInvoiceDetailDto> Details { get; set; } = new List<AuctionBuyerInvoiceDetailDto>();
    }

    public sealed class AuctionSettlementSummaryDto
    {
        public int ReceiptId { get; set; }
        public string ReceiptCode { get; set; } = string.Empty;
        public DateTime ReceiptDate { get; set; }
        public string FarmerId { get; set; } = string.Empty;
        public string FarmerName { get; set; } = string.Empty;
        public string SettlementMode { get; set; } = AuctionSettlementModes.Separate;
        public bool IsSettled { get; set; }
        public int? LedgerJournalId { get; set; }
        public bool IsJournalPosted { get; set; }
        public decimal TotalGrossAmount { get; set; }
        public decimal TotalCommissionAmount { get; set; }
        public decimal TotalHandlingFee { get; set; }
        public decimal NetPayableToFarmer { get; set; }
        public int LineCount { get; set; }
    }

    public sealed class AuctionJournalLineDto
    {
        public string AccountId { get; set; } = string.Empty;
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public sealed class AuctionLinePricingResult
    {
        public decimal GrossTotal { get; set; }
        public decimal CommissionRate { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal HandlingFee { get; set; }
        public decimal ZakatAmount { get; set; }
        public decimal NetToFarmer { get; set; }
    }

    public sealed class AuctionBuyerTotalsResult
    {
        public decimal TotalAmount { get; set; }
        public decimal BuyerFeeAmount { get; set; }
        public decimal ExtraCharges { get; set; }
        public decimal FinalNetAmount { get; set; }
    }

    public sealed class AuctionReceiptReportDto
    {
        public int Receipt_ID { get; set; }
        public string Receipt_Code { get; set; } = string.Empty;
        public DateTime Receipt_Date { get; set; }
        public string Farmer_ID { get; set; } = string.Empty;
        public string Farmer_Name { get; set; } = string.Empty;
        public string Vehicle_Number { get; set; } = string.Empty;
        public string Driver_Name { get; set; } = string.Empty;
        public int? Ledger_Journal_ID { get; set; }
        public string Header_Notes { get; set; } = string.Empty;
        public decimal Header_Handling_Fee { get; set; }
        public decimal Total_Zakat_Amount { get; set; }
        public decimal Header_Net_Payable { get; set; }
        public string Net_Payable_Words { get; set; } = string.Empty;
        public string Created_By { get; set; } = string.Empty;
        public DateTime? Created_At { get; set; }
        public string Updated_By { get; set; } = string.Empty;
        public DateTime? Updated_At { get; set; }

        public int Line_No { get; set; }
        public string Item_Name { get; set; } = string.Empty;
        public string Unit_Name { get; set; } = string.Empty;
        public string Buyer_Name { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal Unit_Price { get; set; }
        public decimal Total_Amount { get; set; }
        public decimal Commission_Amount { get; set; }
        public decimal Zakat_Amount { get; set; }
        public decimal Net_To_Farmer { get; set; }
    }

    public sealed class AuctionBuyerInvoiceReportDto
    {
        public int Invoice_ID { get; set; }
        public string Invoice_Code { get; set; } = string.Empty;
        public DateTime Invoice_Date { get; set; }
        public string Buyer_ID { get; set; } = string.Empty;
        public string Buyer_Name { get; set; } = string.Empty;
        public int? Ledger_Journal_ID { get; set; }
        public string Header_Notes { get; set; } = string.Empty;
        public decimal Buyer_Fee_Amount { get; set; }
        public decimal Extra_Charges { get; set; }
        public decimal Final_Net_Amount { get; set; }
        public string Final_Net_Words { get; set; } = string.Empty;
        public string Created_By { get; set; } = string.Empty;
        public DateTime? Created_At { get; set; }
        public string Updated_By { get; set; } = string.Empty;
        public DateTime? Updated_At { get; set; }

        public int Line_No { get; set; }
        public string Receipt_Code { get; set; } = string.Empty;
        public DateTime Receipt_Date { get; set; }
        public string Farmer_Name { get; set; } = string.Empty;
        public string Item_Name { get; set; } = string.Empty;
        public string Unit_Name { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal Unit_Price { get; set; }
        public decimal Total_Amount { get; set; }
    }

    public sealed class EvaluationAssistantReportDto
    {
        public string Row_Type { get; set; } = "DETAIL";
        public string Filter_Summary { get; set; } = string.Empty;
        public string Sort_Summary { get; set; } = string.Empty;
        public string Grand_Summary { get; set; } = string.Empty;
        public string Shipment_Code { get; set; } = string.Empty;
        public string Receipt_Date_Text { get; set; } = string.Empty;
        public string Farmer_Name { get; set; } = string.Empty;
        public string Item_Name { get; set; } = string.Empty;
        public string Unit_Name { get; set; } = string.Empty;
        public string Status_Name { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal Estimated_Price { get; set; }
        public decimal Estimated_Total { get; set; }
        public decimal Actual_Price { get; set; }
        public decimal Actual_Total { get; set; }
        public decimal Net_Amount { get; set; }
        public string Invoiced_Status { get; set; } = string.Empty;
    }

    public sealed class AuctionSettlementReportDto
    {
        public string Clearing_Account_Info { get; set; } = string.Empty;
        public int Line_No { get; set; }
        public string Receipt_Code { get; set; } = string.Empty;
        public DateTime Receipt_Date { get; set; }
        public string Farmer_Name { get; set; } = string.Empty;
        public int Line_Count { get; set; }
        public decimal Total_Gross { get; set; }
        public decimal Total_Commission { get; set; }
        public decimal Total_Handling { get; set; }
        public decimal Net_Payable { get; set; }
        public string Settlement_Status { get; set; } = string.Empty;
        public string Journal_No { get; set; } = string.Empty;
    }
}
