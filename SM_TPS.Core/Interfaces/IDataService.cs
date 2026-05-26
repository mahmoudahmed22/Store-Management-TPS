using System.Collections.Generic;
using System.Threading.Tasks;
using SM_TPS.Core.Models;

namespace SM_TPS.Core.Interfaces
{
    /// <summary>
    /// Defines the contract for all data persistence operations.
    /// Using an interface allows us to swap between in-memory, SQLite, or SQL Server
    /// implementations without changing any ViewModel code (Dependency Inversion Principle).
    /// </summary>
    public interface IDataService
    {
        // ─── Product / Inventory ──────────────────────────────────────────────────
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(System.Guid id);
        Task AddProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(System.Guid id);

        // ─── Transactions ─────────────────────────────────────────────────────────
        Task<IEnumerable<Transaction>> GetAllTransactionsAsync();
        Task SaveTransactionAsync(Transaction transaction);
    }
}
