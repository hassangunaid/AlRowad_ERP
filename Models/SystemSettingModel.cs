using System;

namespace AlRowad_ERP.Models
{
    public sealed class SystemSettingItemDto
    {
        public string SettingKey { get; set; } = string.Empty;
        public string ModuleKey { get; set; } = string.Empty;
        public string SettingValue { get; set; } = string.Empty;
        public string ValueType { get; set; } = "STRING";
        public string DisplayName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime? UpdatedAt { get; set; }
    }

    public sealed class ModuleDecimalSettingsDto
    {
        public int AccountingDecimals { get; set; } = 2;
        public int ExchangeRateDecimals { get; set; } = 4;
        public int SalesPriceDecimals { get; set; } = 2;
        public int SalesQuantityDecimals { get; set; } = 2;
        public int SalesDiscountDecimals { get; set; } = 2;
        public int InventoryPriceDecimals { get; set; } = 2;
        public int InventoryQuantityDecimals { get; set; } = 2;
    }
}
