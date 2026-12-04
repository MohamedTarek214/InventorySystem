using ProductInventory.DAL.Entities;

namespace ProductInventory.DAL.Repositories;

public interface ISupplierRepository
{
    Task<IReadOnlyList<Supplier>> GetAllAsync();

    /// <summary>Every supplier with the number of active products they supply.</summary>
    Task<IReadOnlyList<(Supplier Supplier, int ProductCount)>> GetAllWithProductCountAsync();

    /// <summary>Returns the supplier (tracked) or null.</summary>
    Task<Supplier?> GetByIdAsync(int id);

    Task<bool> NameExistsAsync(string name, int? excludeId = null);

    /// <summary>True if any product (even a soft-deleted one) uses this supplier.</summary>
    Task<bool> HasProductsAsync(int id);

    Task AddAsync(Supplier supplier);
    Task UpdateAsync(Supplier supplier);
    Task DeleteAsync(Supplier supplier);
}
