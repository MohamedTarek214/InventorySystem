namespace ProductInventory.BLL.ViewModels;

public class ProductListViewModel
{
    public IReadOnlyList<ProductViewModel> Products { get; set; } = new List<ProductViewModel>();

    /// <summary>The filters, sort order and page size that produced this page.</summary>
    public ProductListQuery Query { get; set; } = new();

    /// <summary>All categories, for the filter drop-down.</summary>
    public IReadOnlyList<LookupItem> Categories { get; set; } = new List<LookupItem>();

    public int Page { get; set; } = 1;
    public int PageSize { get; set; }
    public int TotalCount { get; set; }

    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;

    /// <summary>1-based number of the first / last product on this page (0 when the list is empty).</summary>
    public int FirstItem => TotalCount == 0 ? 0 : (Page - 1) * PageSize + 1;
    public int LastItem => TotalCount == 0 ? 0 : FirstItem + Products.Count - 1;
}
