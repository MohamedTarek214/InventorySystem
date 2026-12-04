using ProductInventory.BLL.ViewModels;

namespace ProductInventory.BLL.Services;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardAsync();
}
