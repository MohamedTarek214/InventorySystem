using ProductInventory.BLL.Common;
using ProductInventory.BLL.Mappings;
using ProductInventory.BLL.ViewModels;
using ProductInventory.DAL.Entities;
using ProductInventory.DAL.Exceptions;
using ProductInventory.DAL.Repositories;

namespace ProductInventory.BLL.Services;

public class StockService : IStockService
{
    private const string ConflictMessage =
        "The stock of this product was changed by someone else a moment ago. Please check the current stock and try again.";

    private readonly IProductRepository _products;
    private readonly IStockMovementRepository _movements;

    public StockService(IProductRepository products, IStockMovementRepository movements)
    {
        _products = products;
        _movements = movements;
    }

    public async Task<StockChangeViewModel?> GetForRestockAsync(int productId)
    {
        var product = await FindActiveAsync(productId);
        return product?.ToStockChangeViewModel();
    }

    public async Task<StockChangeViewModel?> GetForSaleAsync(int productId)
    {
        var product = await FindActiveAsync(productId);
        return product?.ToStockChangeViewModel();
    }

    // ---------- Restock ----------

    public async Task<ServiceResult> RestockAsync(int productId, int quantity, string? note, string performedBy)
    {
        if (quantity <= 0)
        {
            return ServiceResult.Invalid(nameof(StockChangeViewModel.Quantity), "Quantity must be greater than 0.");
        }

        var product = await FindActiveAsync(productId);
        if (product is null)
        {
            return ServiceResult.NotFound();
        }

        if ((long)product.StockQuantity + quantity > int.MaxValue)
        {
            return ServiceResult.Invalid(nameof(StockChangeViewModel.Quantity), "The resulting stock quantity is too large.");
        }

        product.StockQuantity += quantity;
        product.StockMovements.Add(new StockMovement
        {
            Type = StockMovementType.Restock,
            Quantity = quantity,
            StockAfter = product.StockQuantity,
            Note = NormalizeNote(note),
            PerformedBy = performedBy
        });

        return await SaveAsync(product);
    }

    // ---------- Sale ----------

    public async Task<ServiceResult> SellAsync(int productId, int quantity, string? note, string performedBy)
    {
        if (quantity <= 0)
        {
            return ServiceResult.Invalid(nameof(StockChangeViewModel.Quantity), "Quantity must be greater than 0.");
        }

        var product = await FindActiveAsync(productId);
        if (product is null)
        {
            return ServiceResult.NotFound();
        }

        // Stock can never go below zero.
        if (quantity > product.StockQuantity)
        {
            return ServiceResult.Invalid(
                nameof(StockChangeViewModel.Quantity),
                $"Not enough stock. Available: {product.StockQuantity}.");
        }

        product.StockQuantity -= quantity;
        product.StockMovements.Add(new StockMovement
        {
            Type = StockMovementType.Sale,
            Quantity = -quantity,
            StockAfter = product.StockQuantity,
            UnitPrice = product.Price,
            Note = NormalizeNote(note),
            PerformedBy = performedBy
        });

        return await SaveAsync(product);
    }

    // ---------- History ----------

    public async Task<StockMovementListViewModel> GetMovementsAsync(int? productId, StockMovementType? type, int page)
    {
        const int pageSize = ProductRules.MovementsPageSize;
        page = Math.Max(1, page);

        var (items, totalCount) = await _movements.GetPagedAsync(productId, type, page, pageSize);

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        if (totalPages > 0 && page > totalPages)
        {
            page = totalPages;
            (items, totalCount) = await _movements.GetPagedAsync(productId, type, page, pageSize);
        }

        string? productName = null;
        if (productId.HasValue)
        {
            productName = (await _products.GetByIdAsync(productId.Value))?.Name;
        }

        return new StockMovementListViewModel
        {
            Movements = items.Select(m => m.ToViewModel()).ToList(),
            ProductId = productId,
            ProductName = productName,
            Type = type,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    // ---------- Helpers ----------

    private async Task<ServiceResult> SaveAsync(Product product)
    {
        try
        {
            // Product stock + the new movement are saved in one transaction.
            await _products.UpdateAsync(product);
        }
        catch (ConcurrencyConflictException)
        {
            // Two people changed the same product at the same time; the second one is rejected.
            return ServiceResult.Invalid(nameof(StockChangeViewModel.Quantity), ConflictMessage);
        }

        return ServiceResult.Ok();
    }

    private async Task<Product?> FindActiveAsync(int id)
    {
        var product = await _products.GetByIdAsync(id);
        return product is { IsActive: true } ? product : null;
    }

    private static string? NormalizeNote(string? note)
        => string.IsNullOrWhiteSpace(note) ? null : note.Trim();
}
