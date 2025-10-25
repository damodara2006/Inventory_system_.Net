using System;
using System.Collections.Generic;
using System.Linq;

namespace Inventory_system
{
    // Simple in-memory stand-in for a database context to make the app runnable for testing.
    public class InventoryDbContext
    {
        private readonly List<Product> _products = new List<Product>();
        private readonly List<Supplier> _suppliers = new List<Supplier>();
        private readonly List<StockTransaction> _transactions = new List<StockTransaction>();
        private int _nextProductId = 1;
        private int _nextTransactionId = 1;

        public InventoryDbContext(string connectionString)
        {
            // connectionString ignored in in-memory implementation
            SeedData();
        }

        private void SeedData()
        {
            // Add some suppliers
            _suppliers.Add(new Supplier { SupplierID = 1, SupplierName = "Default Supplier", ContactName = "Alice", Phone = "123-4567", Email = "alice@example.com", Address = "123 Main St" });

            // Add some products
            _products.Add(new Product
            {
                ProductID = _nextProductId++,
                Name = "Widget A",
                Description = "A basic widget",
                Quantity = 10,
                Price = 9.99m,
                SupplierID = 1,
                SupplierName = "Default Supplier",
                MinStockLevel = 5,
                IsActive = true,
                CreatedDate = DateTime.Now
            });

            _products.Add(new Product
            {
                ProductID = _nextProductId++,
                Name = "Gadget B",
                Description = "A useful gadget",
                Quantity = 0,
                Price = 19.99m,
                SupplierID = 1,
                SupplierName = "Default Supplier",
                MinStockLevel = 2,
                IsActive = true,
                CreatedDate = DateTime.Now
            });
        }

        public List<Product> GetAllProducts()
        {
            return _products.Where(p => p.IsActive).Select(p => CloneProductWithSupplierName(p)).ToList();
        }

        public Product GetProductById(int productId)
        {
            var p = _products.FirstOrDefault(x => x.ProductID == productId);
            return p == null ? null : CloneProductWithSupplierName(p);
        }

        public int AddProduct(Product product)
        {
            var p = new Product
            {
                ProductID = _nextProductId++,
                Name = product.Name,
                Description = product.Description,
                Quantity = product.Quantity,
                Price = product.Price,
                SupplierID = product.SupplierID,
                SupplierName = _suppliers.FirstOrDefault(s => s.SupplierID == product.SupplierID)?.SupplierName,
                MinStockLevel = product.MinStockLevel,
                IsActive = true,
                CreatedDate = DateTime.Now
            };
            _products.Add(p);
            return p.ProductID;
        }

        public bool UpdateProduct(Product product)
        {
            var existing = _products.FirstOrDefault(x => x.ProductID == product.ProductID);
            if (existing == null) return false;
            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.SupplierID = product.SupplierID;
            existing.SupplierName = _suppliers.FirstOrDefault(s => s.SupplierID == product.SupplierID)?.SupplierName;
            existing.MinStockLevel = product.MinStockLevel;
            return true;
        }

        public bool AddStockTransaction(StockTransaction transaction)
        {
            var product = _products.FirstOrDefault(p => p.ProductID == transaction.ProductID);
            if (product == null) return false;

            if (transaction.TransactionType == "IN") product.Quantity += transaction.Quantity;
            else product.Quantity -= transaction.Quantity;

            transaction.TransactionID = _nextTransactionId++;
            transaction.TransactionDate = DateTime.Now;
            transaction.ProductName = product.Name;
            _transactions.Add(transaction);
            return true;
        }

        public List<StockTransaction> GetStockTransactions(int? productId = null)
        {
            var q = _transactions.AsEnumerable();
            if (productId.HasValue) q = q.Where(t => t.ProductID == productId.Value);
            return q.OrderByDescending(t => t.TransactionDate).ToList();
        }

        public List<Supplier> GetAllSuppliers()
        {
            return _suppliers.ToList();
        }

        public List<InventoryAlert> GetLowStockAlerts()
        {
            var alerts = new List<InventoryAlert>();
            foreach (var p in _products.Where(x => x.IsActive))
            {
                if (p.Quantity <= p.MinStockLevel)
                {
                    var type = p.Quantity == 0 ? "OutOfStock" : "LowStock";
                    var message = p.Quantity == 0 ? $"{p.Name} is out of stock!" : $"{p.Name} is running low. Current: {p.Quantity}, Minimum: {p.MinStockLevel}";
                    alerts.Add(new InventoryAlert
                    {
                        ProductID = p.ProductID,
                        ProductName = p.Name,
                        CurrentQuantity = p.Quantity,
                        MinStockLevel = p.MinStockLevel,
                        AlertType = type,
                        Message = message
                    });
                }
            }
            return alerts;
        }

        private Product CloneProductWithSupplierName(Product p)
        {
            return new Product
            {
                ProductID = p.ProductID,
                Name = p.Name,
                Description = p.Description,
                Quantity = p.Quantity,
                Price = p.Price,
                SupplierID = p.SupplierID,
                SupplierName = p.SupplierName,
                MinStockLevel = p.MinStockLevel,
                IsActive = p.IsActive,
                CreatedDate = p.CreatedDate
            };
        }
    }
}