using ProductInventory.BLL.Common;

namespace ProductInventory.BLL.Services;

public interface ISalesExportService
{
    /// <summary>Builds the sales report (.xlsx) for the days between <paramref name="from"/> and <paramref name="to"/>
    /// (both included, local dates; null = no limit). It is built from the stock ledger: every movement of type "Sale".</summary>
    Task<ExcelFile> ExportSalesAsync(DateTime? from, DateTime? to, string generatedBy);
}
