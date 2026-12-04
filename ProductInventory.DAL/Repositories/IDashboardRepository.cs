using ProductInventory.DAL.Entities;

namespace ProductInventory.DAL.Repositories;

/// <summary>Active products and units in one category (used by the dashboard).</summary>
public record CategoryStockSummary(string CategoryName, int ProductCount, long Units);

/// <summary>Units sold and money received over a period.</summary>
public record SalesSummary(int Units, decimal Revenue);

/// <summary>Read-only aggregate queries for the dashboard. Only active products are counted.</summary>
public interface IDashboardRepository
{
    Task<int> CountActiveProductsAsync();

    Task<long> SumUnitsAsync();

    /// <summary>Sum of price x stock over all active products.</summary>
    Task<decimal> SumInventoryValueAsync();

    Task<int> CountExpiredAsync(DateTime today);

    Task<int> CountExpiringSoonAsync(DateTime today, DateTime until);

    Task<IReadOnlyList<Product>> GetExpiringSoonAsync(DateTime today, DateTime until, int take);

    Task<IReadOnlyList<CategoryStockSummary>> GetStockByCategoryAsync();

    Task<SalesSummary> GetSalesSinceAsync(DateTime sinceUtc);
}
