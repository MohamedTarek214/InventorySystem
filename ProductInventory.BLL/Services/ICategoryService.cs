using ProductInventory.BLL.Common;
using ProductInventory.BLL.ViewModels;

namespace ProductInventory.BLL.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryViewModel>> GetAllAsync();
    Task<CategoryFormViewModel?> GetForEditAsync(int id);
    Task<ServiceResult> CreateAsync(CategoryFormViewModel model);
    Task<ServiceResult> UpdateAsync(int id, CategoryFormViewModel model);

    /// <summary>Fails (validation error) while products still use the category.</summary>
    Task<ServiceResult> DeleteAsync(int id);
}
