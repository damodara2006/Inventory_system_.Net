using System;
using System.Collections.Generic;
using System.Linq;

namespace Inventory_system
{
    public class InventoryService
    {
        private readonly InventoryDbContext _context;

        public InventoryService(string connectionString)
        {
            _context = new InventoryDbContext(connectionString);
        }

        // Event raised when inventory changes (product added/updated or stock transaction occurred)
        public event EventHandler? StockChanged;

        protected virtual void OnStockChanged()
        {
            StockChanged?.Invoke(this, EventArgs.Empty);
        }

        public List<Product> GetAllProducts() => _context.GetAllProducts();
        public Product GetProduct(int productId) => _context.GetProductById(productId);
        public int AddProduct(Product product)
        {
            var id = _context.AddProduct(product);
            if (id > 0) OnStockChanged();
            return id;
        }
        public bool UpdateProduct(Product product)
        {
            var ok = _context.UpdateProduct(product);
            if (ok) OnStockChanged();
            return ok;
        }

        public bool ReceiveStock(int productId, int quantity, string reference = null, string notes = null)
        {
            var transaction = new StockTransaction
            {
                ProductID = productId,
                TransactionType = "IN",
                Quantity = quantity,
                Reference = reference,
                Notes = notes
            };

            var result = _context.AddStockTransaction(transaction);
            if (result) OnStockChanged();
            return result;
        }

        public bool SellProduct(int productId, int quantity, string reference = null, string notes = null)
        {
            var product = _context.GetProductById(productId);
            if (product == null || product.Quantity < quantity)
            {
                throw new InvalidOperationException("Insufficient stock for this product.");
            }

            var transaction = new StockTransaction
            {
                ProductID = productId,
                TransactionType = "OUT",
                Quantity = quantity,
                Reference = reference,
                Notes = notes
            };

            var result = _context.AddStockTransaction(transaction);
            if (result) OnStockChanged();
            return result;
        }

        public List<Supplier> GetAllSuppliers() => _context.GetAllSuppliers();
        public List<StockTransaction> GetTransactionHistory(int? productId = null)
            => _context.GetStockTransactions(productId);
        public List<InventoryAlert> GetAlerts() => _context.GetLowStockAlerts();
        public bool HasLowStockAlerts() => _context.GetLowStockAlerts().Count > 0;
    }
}