using Microsoft.EntityFrameworkCore;
using ProductInventory.DAL.Data;
using ProductInventory.DAL.Entities;

namespace ProductInventory.DAL.Repositories;

public class StockMovementRepository : IStockMovementRepository
{
    private readonly AppDbContext _context;

    public StockMovementRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<StockMovement> Items, int TotalCount)> GetPagedAsync(
        int? productId, StockMovementType? type, int page, int pageSize)
    {
        var query = _context.StockMovements.AsNoTracking();

        if (productId.HasValue)
        {
            var selectedProduct = productId.Value;
            query = query.Where(m => m.ProductId == selectedProduct);
        }

        if (type.HasValue)
        {
            var selectedType = type.Value;
            query = query.Where(m => m.Type == selectedType);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .Include(m => m.Product)
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<StockMovement>> GetRecentAsync(int take)
    {
        return await _context.StockMovements
            .AsNoTracking()
            .Include(m => m.Product)
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)
            .Take(take)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<StockMovement>> GetRecentForProductAsync(int productId, int take)
    {
        return await _context.StockMovements
            .AsNoTracking()
            .Include(m => m.Product)
            .Where(m => m.ProductId == productId)
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)
            .Take(take)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<StockMovement>> GetSalesAsync(DateTime? fromUtc, DateTime? toExclusiveUtc)
    {
        var query = _context.StockMovements
            .AsNoTracking()
            .Where(m => m.Type == StockMovementType.Sale);

        if (fromUtc.HasValue)
        {
            var fromValue = fromUtc.Value;
            query = query.Where(m => m.CreatedAt >= fromValue);
        }

        if (toExclusiveUtc.HasValue)
        {
            var toValue = toExclusiveUtc.Value;
            query = query.Where(m => m.CreatedAt < toValue);
        }

        return await query
            .Include(m => m.Product)
                .ThenInclude(p => p.Category)
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)
            .ToListAsync();
    }
}
