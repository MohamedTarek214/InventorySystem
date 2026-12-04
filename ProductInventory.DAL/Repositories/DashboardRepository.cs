using Microsoft.EntityFrameworkCore;
using ProductInventory.DAL.Data;
using ProductInventory.DAL.Entities;

namespace ProductInventory.DAL.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly AppDbContext _context;

    public DashboardRepository(AppDbContext context)
    {
        _context = context;
    }

    private IQueryable<Product> ActiveProducts => _context.Products.AsNoTracking().Where(p => p.IsActive);

    public Task<int> CountActiveProductsAsync()
    {
        return ActiveProducts.CountAsync();
    }

    public async Task<long> SumUnitsAsync()
    {
        return await ActiveProducts.SumAsync(p => (long?)p.StockQuantity) ?? 0L;
    }

    public async Task<decimal> SumInventoryValueAsync()
    {
        return await ActiveProducts.SumAsync(p => (decimal?)(p.Price * p.StockQuantity)) ?? 0m;
    }

    public Task<int> CountExpiredAsync(DateTime today)
    {
        return ActiveProducts.CountAsync(p => p.ExpiryDate != null && p.ExpiryDate < today);
    }

    public Task<int> CountExpiringSoonAsync(DateTime today, DateTime until)
    {
        return ActiveProducts.CountAsync(p =>
            p.ExpiryDate != null && p.ExpiryDate >= today && p.ExpiryDate <= until);
    }

    public async Task<IReadOnlyList<Product>> GetExpiringSoonAsync(DateTime today, DateTime until, int take)
    {
        return await ActiveProducts
            .Include(p => p.Category)
            .Where(p => p.ExpiryDate != null && p.ExpiryDate >= today && p.ExpiryDate <= until)
            .OrderBy(p => p.ExpiryDate)
            .ThenBy(p => p.Name)
            .Take(take)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<CategoryStockSummary>> GetStockByCategoryAsync()
    {
        var rows = await ActiveProducts
            .GroupBy(p => p.Category.Name)
            .Select(g => new
            {
                Name = g.Key,
                Count = g.Count(),
                Units = g.Sum(p => (long)p.StockQuantity)
            })
            .OrderBy(x => x.Name)
            .ToListAsync();

        return rows
            .Select(r => new CategoryStockSummary(r.Name, r.Count, r.Units))
            .ToList();
    }

    public async Task<SalesSummary> GetSalesSinceAsync(DateTime sinceUtc)
    {
        var sales = _context.StockMovements
            .AsNoTracking()
            .Where(m => m.Type == StockMovementType.Sale && m.CreatedAt >= sinceUtc);

        // Sale quantities are negative, so flip the sign.
        var units = await sales.SumAsync(m => (int?)(-m.Quantity)) ?? 0;
        var revenue = await sales.SumAsync(m => (decimal?)(-m.Quantity * m.UnitPrice)) ?? 0m;

        return new SalesSummary(units, revenue);
    }
}
