using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductInventory.BLL.Common;
using ProductInventory.BLL.Services;

namespace ProductInventory.PL.Controllers;

// Every logged-in user can open the reports; anonymous visitors are sent to the login page.
[Authorize]
public class ReportsController : Controller
{
    private readonly IProductExportService _exportService;
    private readonly ISalesExportService _salesExportService;

    public ReportsController(IProductExportService exportService, ISalesExportService salesExportService)
    {
        _exportService = exportService;
        _salesExportService = salesExportService;
    }

    // GET: /Reports
    public IActionResult Index()
    {
        return View(ProductReports.All);
    }

    // GET: /Reports/Download?type=LowStock
    public async Task<IActionResult> Download(ProductReportType type)
    {
        if (!Enum.IsDefined(type))
        {
            return NotFound();
        }

        var file = await _exportService.ExportReportAsync(type, User.Identity?.Name ?? "unknown");
        return File(file.Content, ExcelFile.ContentType, file.FileName);
    }

    // GET: /Reports/Sales?from=2026-12-01&to=2026-12-31
    // The sales report (sold products). Leave the dates empty for all sales.
    public async Task<IActionResult> Sales([FromQuery(Name = "from")] DateTime? fromDate, [FromQuery(Name = "to")] DateTime? toDate)
    {
        var file = await _salesExportService.ExportSalesAsync(fromDate, toDate, User.Identity?.Name ?? "unknown");
        return File(file.Content, ExcelFile.ContentType, file.FileName);
    }
}
