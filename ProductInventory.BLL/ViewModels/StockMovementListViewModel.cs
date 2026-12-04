using ProductInventory.DAL.Entities;

namespace ProductInventory.BLL.ViewModels;

public class StockMovementListViewModel
{
    public IReadOnlyList<StockMovementViewModel> Movements { get; set; } = new List<StockMovementViewModel>();

    /// <summary>When set, only this product's movements are shown.</summary>
    public int? ProductId { get; set; }
    public string? ProductName { get; set; }

    public StockMovementType? Type { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; }
    public int TotalCount { get; set; }

    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
}
