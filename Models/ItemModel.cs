using System.Collections.Generic;

namespace AlRowad_ERP.Models
{
    public class ItemUnitModel
    {
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public decimal ConversionFactor { get; set; }
        public string Barcode { get; set; }
        public decimal SalesPrice { get; set; }
        public bool IsDefaultSale { get; set; }
        public bool IsDefaultPurchase { get; set; }
        public bool IsActive { get; set; } // true = نشط، false = موقوف
    }

    public class ItemSaveModel
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int BaseUnitId { get; set; }
        public string BaseUnitName { get; set; }
        public decimal DefaultPrice { get; set; }
        public int UserId { get; set; }
        public byte[] RowVersion { get; set; }
        public List<ItemUnitModel> Units { get; set; } = new List<ItemUnitModel>();
    }
}