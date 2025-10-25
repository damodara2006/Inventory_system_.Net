namespace Inventory_system
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public int MinStockLevel { get; set; }
        public bool IsActive { get; set; }
        public System.DateTime CreatedDate { get; set; }

        public bool IsLowStock => Quantity <= MinStockLevel && Quantity > 0;

        public string StockStatus => Quantity == 0 ? "Out of Stock" : (IsLowStock ? "Low" : "OK");
    }
}