namespace Inventory_system
{
    public class InventoryAlert
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int CurrentQuantity { get; set; }
        public int MinStockLevel { get; set; }
        public string AlertType { get; set; }
        public string Message { get; set; }
    }
}