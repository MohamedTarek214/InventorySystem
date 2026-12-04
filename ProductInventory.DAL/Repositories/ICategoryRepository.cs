using ProductInventory.DAL.Entities;

namespace ProductInventory.DAL.Repositories;

public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> GetAllAsync();

    /// <summary>Every category with the number of active products in it.</summary>
    Task<IReadOnlyList<(Category Category, int ProductCount)>> GetAllWithProductCountAsync();

    /// <summary>Returns the category (tracked) or null.</summary>
    Task<Category?> GetByIdAsync(int id);

    Task<bool> NameExistsAsync(string name, int? excludeId = null);

    /// <summary>True if any product (even a soft-deleted one) uses this category.</summary>
    Task<bool> HasProductsAsync(int id);

    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(Category category);
}
