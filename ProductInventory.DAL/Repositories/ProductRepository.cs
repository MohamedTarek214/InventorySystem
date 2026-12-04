using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ProductInventory.DAL.Data;
using ProductInventory.DAL.Entities;
using ProductInventory.DAL.Exceptions;
using ProductInventory.DAL.Queries;

namespace ProductInventory.DAL.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
        ProductFilter filter, ProductSortField sort, bool descending, int page, int pageSize)
    {
        var query = ApplyFilter(filter);

        var totalCount = await query.CountAsync();

        var items = await ApplySort(WithRelations(query), sort, descending)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(ProductFilter filter, ProductSortField sort, bool descending)
    {
        return await ApplySort(WithRelations(ApplyFilter(filter)), sort, descending).ToListAsync();
    }

    public async Task<IReadOnlyList<Product>> GetLowStockAsync(int threshold)
    {
        return await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.StockQuantity < threshold)
            .OrderBy(p => p.StockQuantity)
            .ThenBy(p => p.Name)
            .ToListAsync();
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        return _context.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public Task<bool> SkuExistsAsync(string sku, int? excludeProductId = null)
    {
        return _context.Products.AnyAsync(p =>
            p.SKU == sku && (excludeProductId == null || p.Id != excludeProductId));
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await SaveAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        // The product is already tracked (it was loaded by GetByIdAsync), so EF Core knows what changed.
        // Calling Update() here would mark every reachable entity as modified.
        await SaveAsync();
    }

    // ---------- Filtering and sorting ----------

    private static IQueryable<Product> WithRelations(IQueryable<Product> query)
    {
        return query
            .Include(p => p.Category)
            .Include(p => p.Supplier);
    }

    private IQueryable<Product> ApplyFilter(ProductFilter filter)
    {
        // Soft-deleted (inactive) products are hidden everywhere.
        var query = _context.Products
            .AsNoTracking()
            .Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.SKU.Contains(term));
        }

        if (filter.CategoryId.HasValue)
        {
            var selected = filter.CategoryId.Value;
            query = query.Where(p => p.CategoryId == selected);
        }

        var threshold = filter.LowStockThreshold;
        query = filter.StockStatus switch
        {
            StockStatus.InStock => query.Where(p => p.StockQuantity > 0),
            StockStatus.LowStock => query.Where(p => p.StockQuantity < threshold),
            StockStatus.OutOfStock => query.Where(p => p.StockQuantity == 0),
            _ => query
        };

        if (filter.MinPrice.HasValue)
        {
            var min = filter.MinPrice.Value;
            query = query.Where(p => p.Price >= min);
        }

        if (filter.MaxPrice.HasValue)
        {
            var max = filter.MaxPrice.Value;
            query = query.Where(p => p.Price <= max);
        }

        var today = DateTime.Today;
        var soonUntil = today.AddDays(filter.ExpiringSoonDays);
        query = filter.ExpiryStatus switch
        {
            ExpiryStatus.Expired => query.Where(p => p.ExpiryDate != null && p.ExpiryDate < today),
            ExpiryStatus.ExpiringSoon => query.Where(p => p.ExpiryDate != null && p.ExpiryDate >= today && p.ExpiryDate <= soonUntil),
            ExpiryStatus.NoExpiryDate => query.Where(p => p.ExpiryDate == null),
            ExpiryStatus.ExpiredOrExpiringSoon => query.Where(p => p.ExpiryDate != null && p.ExpiryDate <= soonUntil),
            _ => query
        };

        return query;
    }

    private static IOrderedQueryable<Product> ApplySort(IQueryable<Product> query, ProductSortField sort, bool descending)
    {
        IOrderedQueryable<Product> ordered = sort switch
        {
            ProductSortField.Sku => descending ? query.OrderByDescending(p => p.SKU) : query.OrderBy(p => p.SKU),
            ProductSortField.Category => descending ? query.OrderByDescending(p => p.Category.Name) : query.OrderBy(p => p.Category.Name),
            ProductSortField.Price => descending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
            ProductSortField.Stock => descending ? query.OrderByDescending(p => p.StockQuantity) : query.OrderBy(p => p.StockQuantity),
            ProductSortField.Created => descending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),

            // Products without an expiry date always go last.
            ProductSortField.Expiry => descending
                ? query.OrderBy(p => p.ExpiryDate == null).ThenByDescending(p => p.ExpiryDate)
                : query.OrderBy(p => p.ExpiryDate == null).ThenBy(p => p.ExpiryDate),

            _ => descending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name)
        };

        // Same value in the sorted column? Fall back to Id so paging is stable.
        return ordered.ThenBy(p => p.Id);
    }

    private async Task SaveAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            // Someone else changed (or deleted) the row after we loaded it.
            throw new ConcurrencyConflictException(ex);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            // 2601 = duplicate key in a unique index, 2627 = unique constraint violation.
            throw new DuplicateSkuException(ex);
        }
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
        => ex.InnerException is SqlException { Number: 2601 or 2627 };
}
