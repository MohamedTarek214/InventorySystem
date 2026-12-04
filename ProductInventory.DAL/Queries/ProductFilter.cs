namespace ProductInventory.DAL.Queries;

public enum StockStatus
{
    All,
    InStock,      // stock > 0
    LowStock,     // stock below the threshold (includes 0)
    OutOfStock    // stock = 0
}

public enum ExpiryStatus
{
    All,
    Expired,
    ExpiringSoon,
    NoExpiryDate,

    /// <summary>Used by the "Expiry" report: already expired, or expiring within the warning period.</summary>
    ExpiredOrExpiringSoon
}

public enum ProductSortField
{
    Name,
    Sku,
    Category,
    Price,
    Stock,
    Expiry,
    Created
}

/// <summary>Everything a product list can be filtered by. Only active products are ever returned.</summary>
public class ProductFilter
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public StockStatus StockStatus { get; set; } = StockStatus.All;
    public ExpiryStatus ExpiryStatus { get; set; } = ExpiryStatus.All;
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    /// <summary>Stock below this number counts as "low stock" (set by the service).</summary>
    public int LowStockThreshold { get; set; }

    /// <summary>Products expiring within this many days count as "expiring soon" (set by the service).</summary>
    public int ExpiringSoonDays { get; set; }
}
