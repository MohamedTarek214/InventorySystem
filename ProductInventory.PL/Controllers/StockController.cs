using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductInventory.BLL.Common;
using ProductInventory.BLL.Services;
using ProductInventory.BLL.ViewModels;
using ProductInventory.DAL.Entities;

namespace ProductInventory.PL.Controllers;

[Authorize]
public class StockController : Controller
{
    private readonly IStockService _stockService;

    public StockController(IStockService stockService)
    {
        _stockService = stockService;
    }

    private string CurrentUserName => User.Identity?.Name ?? "unknown";

    // GET: /Stock/Movements?productId=3&type=Sale&page=2
    public async Task<IActionResult> Movements(int? productId, StockMovementType? type, int page = 1)
    {
        var model = await _stockService.GetMovementsAsync(productId, type, page);
        return View(model);
    }

    // ---------- Restock (Admin only) ----------

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Restock(int id)
    {
        var model = await _stockService.GetForRestockAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restock(int id, StockChangeViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (ModelState.IsValid)
        {
            var result = await _stockService.RestockAsync(id, model.Quantity!.Value, model.Note, CurrentUserName);
            if (result.Status == ResultStatus.NotFound)
            {
                return NotFound();
            }

            if (result.Succeeded)
            {
                TempData["Success"] = $"Stock updated: {model.Quantity} item(s) added.";
                return RedirectToAction("Index", "Products");
            }

            AddErrors(result);
        }

        return await ReloadFormAsync(id, model, forSale: false);
    }

    // ---------- Sell (any logged-in user) ----------

    public async Task<IActionResult> Sell(int id)
    {
        var model = await _stockService.GetForSaleAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sell(int id, StockChangeViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (ModelState.IsValid)
        {
            var result = await _stockService.SellAsync(id, model.Quantity!.Value, model.Note, CurrentUserName);
            if (result.Status == ResultStatus.NotFound)
            {
                return NotFound();
            }

            if (result.Succeeded)
            {
                TempData["Success"] = $"Sale recorded: {model.Quantity} item(s) removed from stock.";
                return RedirectToAction("Index", "Products");
            }

            AddErrors(result);
        }

        return await ReloadFormAsync(id, model, forSale: true);
    }

    // ---------- Helpers ----------

    /// <summary>Re-loads the display values (name, current stock) and keeps what the user typed.</summary>
    private async Task<IActionResult> ReloadFormAsync(int id, StockChangeViewModel posted, bool forSale)
    {
        var view = forSale
            ? await _stockService.GetForSaleAsync(id)
            : await _stockService.GetForRestockAsync(id);

        if (view is null)
        {
            return NotFound();
        }

        view.Quantity = posted.Quantity;
        view.Note = posted.Note;
        return View(view);
    }

    private void AddErrors(ServiceResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(error.Field, error.Message);
        }
    }
}
