using ProductInventory.BLL.Common;
using ProductInventory.BLL.Mappings;
using ProductInventory.BLL.ViewModels;
using ProductInventory.DAL.Entities;
using ProductInventory.DAL.Exceptions;
using ProductInventory.DAL.Repositories;

namespace ProductInventory.BLL.Services;

public class ProductService : IProductService
{
    private const string SkuTakenMessage = "A product with this SKU already exists. Please use a different SKU.";
    private const string ConflictMessage = "This product was changed by someone else. Please reload the page and try again.";

    private readonly IProductRepository _repository;
    private readonly ICategoryRepository _categories;
    private readonly ISupplierRepository _suppliers;
    private readonly IStockMovementRepository _movements;

    public ProductService(
        IProductRepository repository,
        ICategoryRepository categories,
        ISupplierRepository suppliers,
        IStockMovementRepository movements)
    {
        _repository = repository;
        _categories = categories;
        _suppliers = suppliers;
        _movements = movements;
    }

    // ---------- Read ----------

    public async Task<ProductListViewModel> GetProductsAsync(ProductListQuery query)
    {
        // Only the page sizes offered in the UI are accepted.
        var pageSize = ProductRules.PageSizes.Contains(query.PageSize) ? query.PageSize : ProductRules.PageSize;
        var page = Math.Max(1, query.Page);
        var filter = query.ToFilter();

        var (items, totalCount) = await _repository.GetPagedAsync(filter, query.Sort, query.Desc, page, pageSize);

        // The requested page is past the end (e.g. after a filter): go back to the last page.
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        if (totalPages > 0 && page > totalPages)
        {
            page = totalPages;
            (items, totalCount) = await _repository.GetPagedAsync(filter, query.Sort, query.Desc, page, pageSize);
        }

        // Show the values that were really used (e.g. the corrected page size).
        query.Page = page;
        query.PageSize = pageSize;

        return new ProductListViewModel
        {
            Products = items.Select(p => p.ToViewModel()).ToList(),
            Query = query,
            Categories = await GetCategoryLookupsAsync(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<IReadOnlyList<ProductViewModel>> GetLowStockAsync()
    {
        var products = await _repository.GetLowStockAsync(ProductRules.LowStockThreshold);
        return products.Select(p => p.ToViewModel()).ToList();
    }

    public async Task<ProductViewModel?> GetByIdAsync(int id)
    {
        var product = await FindActiveAsync(id);
        return product?.ToViewModel();
    }

    public async Task<ProductViewModel?> GetDetailsAsync(int id)
    {
        var product = await FindActiveAsync(id);
        if (product is null)
        {
            return null;
        }

        var model = product.ToViewModel();
        var recent = await _movements.GetRecentForProductAsync(id, ProductRules.RecentMovementsCount);
        model.RecentMovements = recent.Select(m => m.ToViewModel()).ToList();
        return model;
    }

    public async Task<ProductFormViewModel> GetNewFormAsync()
    {
        var model = new ProductFormViewModel();
        await PopulateOptionsAsync(model);
        return model;
    }

    public async Task<ProductFormViewModel?> GetForEditAsync(int id)
    {
        var product = await FindActiveAsync(id);
        if (product is null)
        {
            return null;
        }

        var model = product.ToFormViewModel();
        await PopulateOptionsAsync(model);
        return model;
    }

    public async Task PopulateOptionsAsync(ProductFormViewModel model)
    {
        model.Categories = await GetCategoryLookupsAsync();

        var suppliers = await _suppliers.GetAllAsync();
        model.Suppliers = suppliers.Select(s => new LookupItem(s.Id, s.Name)).ToList();
    }

    // ---------- Create ----------

    public async Task<ServiceResult> CreateAsync(ProductFormViewModel model, string performedBy)
    {
        var sku = NormalizeSku(model.SKU);

        var violation = await CheckBusinessRulesAsync(model, sku, excludeProductId: null);
        if (violation is not null)
        {
            return violation;
        }

        var product = new Product
        {
            Name = model.Name.Trim(),
            SKU = sku,
            Description = NormalizeText(model.Description),
            Price = model.Price,
            StockQuantity = model.StockQuantity,
            CategoryId = model.CategoryId!.Value,
            SupplierId = model.SupplierId,
            ExpiryDate = model.ExpiryDate?.Date
        };

        // The first line of the product's stock history. It is saved together with the product.
        if (product.StockQuantity > 0)
        {
            product.StockMovements.Add(new StockMovement
            {
                Type = StockMovementType.Initial,
                Quantity = product.StockQuantity,
                StockAfter = product.StockQuantity,
                Note = "Initial stock",
                PerformedBy = performedBy
            });
        }

        try
        {
            await _repository.AddAsync(product);
        }
        catch (DuplicateSkuException)
        {
            // Another request saved the same SKU between our check and the insert.
            return ServiceResult.Invalid(nameof(ProductFormViewModel.SKU), SkuTakenMessage);
        }

        return ServiceResult.Ok();
    }

    // ---------- Update ----------

    public async Task<ServiceResult> UpdateAsync(int id, ProductFormViewModel model, string performedBy)
    {
        var product = await FindActiveAsync(id);
        if (product is null)
        {
            return ServiceResult.NotFound();
        }

        var sku = NormalizeSku(model.SKU);

        var violation = await CheckBusinessRulesAsync(model, sku, excludeProductId: id);
        if (violation is not null)
        {
            return violation;
        }

        var stockChange = model.StockQuantity - product.StockQuantity;

        product.Name = model.Name.Trim();
        product.SKU = sku;
        product.Description = NormalizeText(model.Description);
        product.Price = model.Price;
        product.StockQuantity = model.StockQuantity;
        product.CategoryId = model.CategoryId!.Value;
        product.SupplierId = model.SupplierId;
        product.ExpiryDate = model.ExpiryDate?.Date;

        // Changing the stock by hand must still leave a trace in the stock history.
        if (stockChange != 0)
        {
            product.StockMovements.Add(new StockMovement
            {
                Type = StockMovementType.Adjustment,
                Quantity = stockChange,
                StockAfter = product.StockQuantity,
                Note = "Stock edited from the product form",
                PerformedBy = performedBy
            });
        }

        try
        {
            await _repository.UpdateAsync(product);
        }
        catch (DuplicateSkuException)
        {
            return ServiceResult.Invalid(nameof(ProductFormViewModel.SKU), SkuTakenMessage);
        }
        catch (ConcurrencyConflictException)
        {
            return ServiceResult.Invalid(string.Empty, ConflictMessage);
        }

        return ServiceResult.Ok();
    }

    // ---------- Delete (soft delete) ----------

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var product = await FindActiveAsync(id);
        if (product is null)
        {
            return ServiceResult.NotFound();
        }

        // Soft delete: keep the row (and its stock history), just hide it.
        product.IsActive = false;

        try
        {
            await _repository.UpdateAsync(product);
        }
        catch (ConcurrencyConflictException)
        {
            return ServiceResult.Invalid(string.Empty, ConflictMessage);
        }

        return ServiceResult.Ok();
    }

    // ---------- Helpers ----------

    /// <summary>Inactive (soft-deleted) products are treated as "not found".</summary>
    private async Task<Product?> FindActiveAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        return product is { IsActive: true } ? product : null;
    }

    private async Task<IReadOnlyList<LookupItem>> GetCategoryLookupsAsync()
    {
        var categories = await _categories.GetAllAsync();
        return categories.Select(c => new LookupItem(c.Id, c.Name, c.RequiresExpiryDate)).ToList();
    }

    /// <summary>Rules that need more than a single field: category / supplier exist, expiry date, unique SKU.</summary>
    private async Task<ServiceResult?> CheckBusinessRulesAsync(ProductFormViewModel model, string sku, int? excludeProductId)
    {
        var category = await _categories.GetByIdAsync(model.CategoryId!.Value);
        if (category is null)
        {
            return ServiceResult.Invalid(nameof(ProductFormViewModel.CategoryId), "The selected category does not exist.");
        }

        if (category.RequiresExpiryDate && model.ExpiryDate is null)
        {
            return ServiceResult.Invalid(
                nameof(ProductFormViewModel.ExpiryDate),
                $"Expiry date is required for {category.Name} products.");
        }

        if (model.SupplierId.HasValue && await _suppliers.GetByIdAsync(model.SupplierId.Value) is null)
        {
            return ServiceResult.Invalid(nameof(ProductFormViewModel.SupplierId), "The selected supplier does not exist.");
        }

        if (await _repository.SkuExistsAsync(sku, excludeProductId))
        {
            return ServiceResult.Invalid(nameof(ProductFormViewModel.SKU), SkuTakenMessage);
        }

        return null;
    }

    private static string NormalizeSku(string sku) => sku.Trim().ToUpperInvariant();

    private static string? NormalizeText(string? text)
        => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
