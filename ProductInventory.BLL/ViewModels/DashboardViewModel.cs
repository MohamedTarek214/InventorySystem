namespace ProductInventory.BLL.ViewModels;

public record StockByCategoryItem(string Category, int Products, long Units);

public class DashboardViewModel
{
    public int TotalProducts { get; set; }
    public long TotalUnits { get; set; }
    public decimal InventoryValue { get; set; }

    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
    public int ExpiringSoonCount { get; set; }
    public int ExpiredCount { get; set; }

    public int SalesPeriodDays { get; set; }
    public int SalesUnits { get; set; }
    public decimal SalesRevenue { get; set; }

    public IReadOnlyList<ProductViewModel> LowStock { get; set; } = new List<ProductViewModel>();
    public IReadOnlyList<ProductViewModel> ExpiringSoon { get; set; } = new List<ProductViewModel>();
    public IReadOnlyList<StockMovementViewModel> RecentMovements { get; set; } = new List<StockMovementViewModel>();
    public IReadOnlyList<StockByCategoryItem> StockByCategory { get; set; } = new List<StockByCategoryItem>();
}
