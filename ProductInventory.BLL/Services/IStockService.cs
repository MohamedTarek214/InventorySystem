using ProductInventory.BLL.Common;
using ProductInventory.BLL.ViewModels;
using ProductInventory.DAL.Entities;

namespace ProductInventory.BLL.Services;

public interface IStockService
{
    Task<StockChangeViewModel?> GetForRestockAsync(int productId);
    Task<StockChangeViewModel?> GetForSaleAsync(int productId);

    /// <summary>Adds <paramref name="quantity"/> items to the stock and records a Restock movement.</summary>
    Task<ServiceResult> RestockAsync(int productId, int quantity, string? note, string performedBy);

    /// <summary>Removes <paramref name="quantity"/> items from the stock (never below 0) and records a Sale movement.</summary>
    Task<ServiceResult> SellAsync(int productId, int quantity, string? note, string performedBy);

    Task<StockMovementListViewModel> GetMovementsAsync(int? productId, StockMovementType? type, int page);
}
