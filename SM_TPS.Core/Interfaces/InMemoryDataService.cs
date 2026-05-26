using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SM_TPS.Core.Models;

namespace SM_TPS.Core.Interfaces
{
    /// <summary>
    /// Simulates an asynchronous database by using in-memory collections with Task.Delay
    /// to mimic real I/O latency. Swap this class for a real EF Core implementation
    /// without touching a single ViewModel.
    /// </summary>
    public class InMemoryDataService : IDataService
    {
        private readonly List<Product> _products = new()
        {
            new Product { Id = Guid.NewGuid(), SKU = "ELEC-001", Name = "Wireless Keyboard",   Price = 49.99m,  StockQuantity = 120 },
            new Product { Id = Guid.NewGuid(), SKU = "ELEC-002", Name = "USB-C Hub",            Price = 29.99m,  StockQuantity = 4   },
            new Product { Id = Guid.NewGuid(), SKU = "ELEC-003", Name = "27\" 4K Monitor",      Price = 399.00m, StockQuantity = 18  },
            new Product { Id = Guid.NewGuid(), SKU = "ELEC-004", Name = "Mechanical Mouse",     Price = 74.50m,  StockQuantity = 3   },
            new Product { Id = Guid.NewGuid(), SKU = "ACCS-001", Name = "Laptop Stand",         Price = 34.99m,  StockQuantity = 55  },
            new Product { Id = Guid.NewGuid(), SKU = "ACCS-002", Name = "Webcam 1080p",         Price = 89.99m,  StockQuantity = 22  },
            new Product { Id = Guid.NewGuid(), SKU = "ACCS-003", Name = "Blue-Light Glasses",   Price = 19.99m,  StockQuantity = 0   },
        };

        private readonly List<Transaction> _transactions = new();

        // ─── Products ─────────────────────────────────────────────────────────────

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            await Task.Delay(200); // Simulate DB latency
            return _products.ToList();
        }

        public async Task<Product?> GetProductByIdAsync(Guid id)
        {
            await Task.Delay(50);
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public async Task AddProductAsync(Product product)
        {
            await Task.Delay(100);
            if (product.Id == Guid.Empty) product.Id = Guid.NewGuid();
            _products.Add(product);
        }

        public async Task UpdateProductAsync(Product product)
        {
            await Task.Delay(100);
            var index = _products.FindIndex(p => p.Id == product.Id);
            if (index >= 0) _products[index] = product;
        }

        public async Task DeleteProductAsync(Guid id)
        {
            await Task.Delay(100);
            _products.RemoveAll(p => p.Id == id);
        }

        // ─── Transactions ─────────────────────────────────────────────────────────

        public async Task<IEnumerable<Transaction>> GetAllTransactionsAsync()
        {
            await Task.Delay(200);
            return _transactions.OrderByDescending(t => t.Timestamp).ToList();
        }

        public async Task SaveTransactionAsync(Transaction transaction)
        {
            await Task.Delay(150);
            _transactions.Add(transaction);
        }
    }
}
