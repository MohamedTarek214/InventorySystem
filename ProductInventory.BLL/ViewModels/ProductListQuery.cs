using ProductInventory.BLL.Common;
using ProductInventory.DAL.Queries;
using System.Globalization;

namespace ProductInventory.BLL.ViewModels;

/// <summary>Everything the product list page can ask for. Bound from the query string:
/// ?search=abc&amp;categoryId=2&amp;stock=LowStock&amp;sort=Price&amp;desc=true&amp;page=2</summary>
public class ProductListQuery
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public StockStatus Stock { get; set; } = StockStatus.All;
    public ExpiryStatus Expiry { get; set; } = ExpiryStatus.All;
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    public ProductSortField Sort { get; set; } = ProductSortField.Name;
    public bool Desc { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = ProductRules.PageSize;

    /// <summary>True when the user narrowed the list down in any way.</summary>
    public bool HasActiveFilters =>
        !string.IsNullOrWhiteSpace(Search)
        || CategoryId.HasValue
        || Stock != StockStatus.All
        || Expiry != ExpiryStatus.All
        || MinPrice.HasValue
        || MaxPrice.HasValue;

    public ProductFilter ToFilter()
    {
        var min = MinPrice;
        var max = MaxPrice;

        // "from 100 to 10" makes no sense: swap them instead of showing nothing.
        if (min.HasValue && max.HasValue && min > max)
        {
            (min, max) = (max, min);
        }

        return new ProductFilter
        {
            Search = Search,
            CategoryId = CategoryId,
            StockStatus = Stock,
            ExpiryStatus = Expiry,
            MinPrice = min,
            MaxPrice = max,
            LowStockThreshold = ProductRules.LowStockThreshold,
            ExpiringSoonDays = ProductRules.ExpiringSoonDays
        };
    }

    /// <summary>The current query as route values, so links (sort headers, pager, export) keep the filters.
    /// Pass a value to override the current sort, direction or page.</summary>
    public Dictionary<string, string> ToRouteValues(ProductSortField? sort = null, bool? desc = null, int? page = null)
    {
        var values = new Dictionary<string, string>();

        if (!string.IsNullOrWhiteSpace(Search)) values["search"] = Search.Trim();
        if (CategoryId.HasValue) values["categoryId"] = CategoryId.Value.ToString(CultureInfo.InvariantCulture);
        if (Stock != StockStatus.All) values["stock"] = Stock.ToString();
        if (Expiry != ExpiryStatus.All) values["expiry"] = Expiry.ToString();
        if (MinPrice.HasValue) values["minPrice"] = MinPrice.Value.ToString(CultureInfo.InvariantCulture);
        if (MaxPrice.HasValue) values["maxPrice"] = MaxPrice.Value.ToString(CultureInfo.InvariantCulture);

        values["sort"] = (sort ?? Sort).ToString();
        values["desc"] = (desc ?? Desc) ? "true" : "false";
        values["pageSize"] = PageSize.ToString(CultureInfo.InvariantCulture);
        values["page"] = (page ?? Page).ToString(CultureInfo.InvariantCulture);

        return values;
    }
}
