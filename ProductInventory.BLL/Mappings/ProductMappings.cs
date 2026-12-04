using ProductInventory.BLL.ViewModels;
using ProductInventory.DAL.Entities;

namespace ProductInventory.BLL.Mappings;

public static class ProductMappings
{
    /// <summary>Expects <see cref="Product.Category"/> (and optionally Supplier) to be loaded.</summary>
    public static ProductViewModel ToViewModel(this Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        SKU = product.SKU,
        Description = product.Description,
        Price = product.Price,
        StockQuantity = product.StockQuantity,
        CategoryId = product.CategoryId,
        CategoryName = product.Category?.Name ?? string.Empty,
        SupplierId = product.SupplierId,
        SupplierName = product.Supplier?.Name,
        IsActive = product.IsActive,
        CreatedAt = product.CreatedAt,
        ExpiryDate = product.ExpiryDate
    };

    public static ProductFormViewModel ToFormViewModel(this Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        SKU = product.SKU,
        Description = product.Description,
        Price = product.Price,
        StockQuantity = product.StockQuantity,
        CategoryId = product.CategoryId,
        SupplierId = product.SupplierId,
        ExpiryDate = product.ExpiryDate
    };

    public static StockChangeViewModel ToStockChangeViewModel(this Product product) => new()
    {
        Id = product.Id,
        ProductName = product.Name,
        SKU = product.SKU,
        CurrentStock = product.StockQuantity,
        UnitPrice = product.Price
    };

    /// <summary>Expects <see cref="StockMovement.Product"/> to be loaded.</summary>
    public static StockMovementViewModel ToViewModel(this StockMovement movement) => new()
    {
        Id = movement.Id,
        ProductId = movement.ProductId,
        ProductName = movement.Product?.Name ?? string.Empty,
        SKU = movement.Product?.SKU ?? string.Empty,
        Type = movement.Type,
        Quantity = movement.Quantity,
        StockAfter = movement.StockAfter,
        UnitPrice = movement.UnitPrice,
        Note = movement.Note,
        PerformedBy = movement.PerformedBy,
        CreatedAt = movement.CreatedAt
    };
}
