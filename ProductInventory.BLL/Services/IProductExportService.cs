using ProductInventory.BLL.Common;
using ProductInventory.BLL.ViewModels;

namespace ProductInventory.BLL.Services;

public interface IProductExportService
{
    /// <summary>Exports exactly what the product list shows (same search, filters and sort), but every page.</summary>
    Task<ExcelFile> ExportProductsAsync(ProductListQuery query, string generatedBy);

    /// <summary>Builds one of the ready-made reports (in stock, low stock, out of stock, expiry, full inventory).</summary>
    Task<ExcelFile> ExportReportAsync(ProductReportType type, string generatedBy);
}
