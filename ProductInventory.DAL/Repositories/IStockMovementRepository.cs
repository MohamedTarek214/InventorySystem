using ProductInventory.DAL.Entities;

namespace ProductInventory.DAL.Repositories;

public interface IStockMovementRepository
{
    /// <summary>Newest first. Optionally filtered by product and/or movement type.</summary>
    Task<(IReadOnlyList<StockMovement> Items, int TotalCount)> GetPagedAsync(
        int? productId, StockMovementType? type, int page, int pageSize);

    /// <summary>The latest movements of all products (with the product loaded).</summary>
    Task<IReadOnlyList<StockMovement>> GetRecentAsync(int take);

    /// <summary>The latest movements of one product.</summary>
    Task<IReadOnlyList<StockMovement>> GetRecentForProductAsync(int productId, int take);

    /// <summary>Every Sale movement in a period (UTC), newest first, with the product and its category loaded.
    /// <paramref name="fromUtc"/> is inclusive, <paramref name="toExclusiveUtc"/> is exclusive; null = no limit.</summary>
    Task<IReadOnlyList<StockMovement>> GetSalesAsync(DateTime? fromUtc, DateTime? toExclusiveUtc);
}
