using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductInventory.BLL.Common;
using ProductInventory.BLL.Services;
using ProductInventory.BLL.ViewModels;

namespace ProductInventory.PL.Controllers;

[Authorize]
public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly IProductExportService _exportService;

    public ProductsController(IProductService productService, IProductExportService exportService)
    {
        _productService = productService;
        _exportService = exportService;
    }

    private string CurrentUserName => User.Identity?.Name ?? "unknown";

    // GET: /Products?search=abc&categoryId=2&stock=LowStock&minPrice=10&sort=Price&desc=true&page=2&pageSize=25
    public async Task<IActionResult> Index(ProductListQuery query)
    {
        var model = await _productService.GetProductsAsync(query);
        return View(model);
    }

    // GET: /Products/Export?...same query string as Index...
    // Downloads an Excel file with every product the list would show (all pages).
    public async Task<IActionResult> Export(ProductListQuery query)
    {
        var file = await _exportService.ExportProductsAsync(query, CurrentUserName);
        return File(file.Content, ExcelFile.ContentType, file.FileName);
    }

    // GET: /Products/LowStock
    public async Task<IActionResult> LowStock()
    {
        var model = await _productService.GetLowStockAsync();
        return View(model);
    }

    // GET: /Products/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetDetailsAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    // ---------- Create ----------

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        var model = await _productService.GetNewFormAsync();
        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await _productService.PopulateOptionsAsync(model);
            return View(model);
        }

        var result = await _productService.CreateAsync(model, CurrentUserName);
        if (!result.Succeeded)
        {
            AddErrors(result);
            await _productService.PopulateOptionsAsync(model);
            return View(model);
        }

        TempData["Success"] = "Product created successfully.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- Edit ----------

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _productService.GetForEditAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await _productService.PopulateOptionsAsync(model);
            return View(model);
        }

        var result = await _productService.UpdateAsync(id, model, CurrentUserName);
        if (result.Status == ResultStatus.NotFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            AddErrors(result);
            await _productService.PopulateOptionsAsync(model);
            return View(model);
        }

        TempData["Success"] = "Product updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- Delete (soft delete) ----------

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _productService.DeleteAsync(id);
        if (result.Status == ResultStatus.NotFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            TempData["Error"] = result.Errors.FirstOrDefault()?.Message ?? "The product could not be deleted.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Product deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private void AddErrors(ServiceResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(error.Field, error.Message);
        }
    }
}
