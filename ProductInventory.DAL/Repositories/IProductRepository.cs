using ProductInventory.DAL.Entities;
using ProductInventory.DAL.Queries;

namespace ProductInventory.DAL.Repositories;

public interface IProductRepository
{
    /// <summary>Active products only (with category and supplier), filtered, sorted and paged.</summary>
    Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
        ProductFilter filter, ProductSortField sort, bool descending, int page, int pageSize);

    /// <summary>Same filter and sort as <see cref="GetPagedAsync"/> but every matching row (used by the Excel export).</summary>
    Task<IReadOnlyList<Product>> GetAllAsync(ProductFilter filter, ProductSortField sort, bool descending);

    /// <summary>Active products whose stock is below the given threshold.</summary>
    Task<IReadOnlyList<Product>> GetLowStockAsync(int threshold);

    /// <summary>Returns the product (tracked, with category and supplier) or null. Does not filter on IsActive.</summary>
    Task<Product?> GetByIdAsync(int id);

    Task<bool> SkuExistsAsync(string sku, int? excludeProductId = null);

    /// <summary>Inserts the product and any stock movements attached to it in one save.</summary>
    Task AddAsync(Product product);

    /// <summary>Saves the changes made to a product that was loaded with <see cref="GetByIdAsync"/>
    /// (including new stock movements added to it).</summary>
    Task UpdateAsync(Product product);
}
