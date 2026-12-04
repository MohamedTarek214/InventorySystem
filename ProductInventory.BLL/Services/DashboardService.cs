using ProductInventory.BLL.Common;
using ProductInventory.BLL.Mappings;
using ProductInventory.BLL.ViewModels;
using ProductInventory.DAL.Repositories;

namespace ProductInventory.BLL.Services;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboard;
    private readonly IProductRepository _products;
    private readonly IStockMovementRepository _movements;

    public DashboardService(
        IDashboardRepository dashboard,
        IProductRepository products,
        IStockMovementRepository movements)
    {
        _dashboard = dashboard;
        _products = products;
        _movements = movements;
    }

    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        var today = DateTime.Today;
        var expiringUntil = today.AddDays(ProductRules.ExpiringSoonDays);
        var salesSince = DateTime.UtcNow.AddDays(-ProductRules.SalesPeriodDays);

        // The queries run one after another: a DbContext cannot run two queries at the same time.
        var lowStock = await _products.GetLowStockAsync(ProductRules.LowStockThreshold);
        var expiringSoon = await _dashboard.GetExpiringSoonAsync(today, expiringUntil, ProductRules.DashboardListSize);
        var recentMovements = await _movements.GetRecentAsync(ProductRules.DashboardListSize);
        var stockByCategory = await _dashboard.GetStockByCategoryAsync();
        var sales = await _dashboard.GetSalesSinceAsync(salesSince);

        return new DashboardViewModel
        {
            TotalProducts = await _dashboard.CountActiveProductsAsync(),
            TotalUnits = await _dashboard.SumUnitsAsync(),
            InventoryValue = await _dashboard.SumInventoryValueAsync(),

            LowStockCount = lowStock.Count,
            OutOfStockCount = lowStock.Count(p => p.StockQuantity == 0),
            ExpiringSoonCount = await _dashboard.CountExpiringSoonAsync(today, expiringUntil),
            ExpiredCount = await _dashboard.CountExpiredAsync(today),

            SalesPeriodDays = ProductRules.SalesPeriodDays,
            SalesUnits = sales.Units,
            SalesRevenue = sales.Revenue,

            LowStock = lowStock.Take(ProductRules.DashboardListSize).Select(p => p.ToViewModel()).ToList(),
            ExpiringSoon = expiringSoon.Select(p => p.ToViewModel()).ToList(),
            RecentMovements = recentMovements.Select(m => m.ToViewModel()).ToList(),
            StockByCategory = stockByCategory
                .Select(c => new StockByCategoryItem(c.CategoryName, c.ProductCount, c.Units))
                .ToList()
        };
    }
}
