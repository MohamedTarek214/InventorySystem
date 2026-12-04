namespace ProductInventory.BLL.Common;

public enum ProductReportType
{
    InStock,
    LowStock,
    OutOfStock,
    Expiry,
    FullInventory
}

public record ReportInfo(ProductReportType Type, string Title, string Description, string FileName);

/// <summary>The ready-made Excel reports. Used by the Reports page and by the export service.</summary>
public static class ProductReports
{
    public static IReadOnlyList<ReportInfo> All { get; } = new List<ReportInfo>
    {
        new(ProductReportType.InStock,
            "Products in stock",
            "Every product that has at least one item in stock, with quantity, price and stock value.",
            "products-in-stock"),

        new(ProductReportType.LowStock,
            $"Low stock products (below {ProductRules.LowStockThreshold})",
            "Products that need restocking soon, including the ones that are already out of stock.",
            "low-stock"),

        new(ProductReportType.OutOfStock,
            "Out of stock products",
            "Products with no items left in stock.",
            "out-of-stock"),

        new(ProductReportType.Expiry,
            $"Expired and expiring products (next {ProductRules.ExpiringSoonDays} days)",
            "Products that have already expired or will expire soon, oldest expiry date first.",
            "expiry"),

        new(ProductReportType.FullInventory,
            "Full inventory",
            "All active products with their stock status. Includes totals and a per-category summary.",
            "full-inventory")
    };

    public static ReportInfo Get(ProductReportType type)
        => All.First(r => r.Type == type);
}
