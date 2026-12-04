namespace ProductInventory.BLL.Common;

public static class ProductRules
{
    /// <summary>Products with stock below this number appear in the low-stock list.</summary>
    public const int LowStockThreshold = 5;

    public const int PageSize = 10;

    /// <summary>The page sizes the user can choose from.</summary>
    public static readonly int[] PageSizes = { 10, 25, 50 };

    /// <summary>Products that expire within this many days are flagged "expiring soon".</summary>
    public const int ExpiringSoonDays = 30;

    /// <summary>Rows per page on the stock movements page.</summary>
    public const int MovementsPageSize = 20;

    /// <summary>Movements shown on a product's details page.</summary>
    public const int RecentMovementsCount = 10;

    /// <summary>Rows shown in each dashboard list.</summary>
    public const int DashboardListSize = 5;

    /// <summary>The dashboard counts sales over this many days.</summary>
    public const int SalesPeriodDays = 30;
}
