using ProductInventory.BLL.Common;
using ProductInventory.BLL.ViewModels;

namespace ProductInventory.BLL.Services;

public interface ISupplierService
{
    Task<IReadOnlyList<SupplierViewModel>> GetAllAsync();
    Task<SupplierFormViewModel?> GetForEditAsync(int id);
    Task<ServiceResult> CreateAsync(SupplierFormViewModel model);
    Task<ServiceResult> UpdateAsync(int id, SupplierFormViewModel model);

    /// <summary>Fails (validation error) while products still use the supplier.</summary>
    Task<ServiceResult> DeleteAsync(int id);
}
