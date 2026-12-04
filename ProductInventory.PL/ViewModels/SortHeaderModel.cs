using ProductInventory.BLL.ViewModels;
using ProductInventory.DAL.Queries;

namespace ProductInventory.PL.ViewModels;

/// <summary>Data for one clickable column header in the product table.</summary>
public record SortHeaderModel(string Label, ProductSortField Field, ProductListQuery Query, string CssClass = "");
