using ProductInventory.BLL.Common;
using ProductInventory.BLL.ViewModels;

namespace ProductInventory.BLL.Services;

public interface IProductService
{
    Task<ProductListViewModel> GetProductsAsync(ProductListQuery query);
    Task<IReadOnlyList<ProductViewModel>> GetLowStockAsync();
    Task<ProductViewModel?> GetByIdAsync(int id);

    /// <summary>Like <see cref="GetByIdAsync"/> but also loads the latest stock movements.</summary>
    Task<ProductViewModel?> GetDetailsAsync(int id);

    /// <summary>An empty form with the category / supplier drop-downs filled.</summary>
    Task<ProductFormViewModel> GetNewFormAsync();
    Task<ProductFormViewModel?> GetForEditAsync(int id);

    /// <summary>Fills the category / supplier drop-downs (needed again after a failed POST).</summary>
    Task PopulateOptionsAsync(ProductFormViewModel model);

    Task<ServiceResult> CreateAsync(ProductFormViewModel model, string performedBy);
    Task<ServiceResult> UpdateAsync(int id, ProductFormViewModel model, string performedBy);
    Task<ServiceResult> DeleteAsync(int id);
}
