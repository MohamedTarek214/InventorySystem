using ProductInventory.BLL.Common;
using System.ComponentModel.DataAnnotations;

namespace ProductInventory.BLL.ViewModels;

public class ProductViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    [Display(Name = "SKU")]
    public string SKU { get; set; } = string.Empty;

    public string? Description { get; set; }
    public decimal Price { get; set; }

    [Display(Name = "Stock quantity")]
    public int StockQuantity { get; set; }

    public int CategoryId { get; set; }

    [Display(Name = "Category")]
    public string CategoryName { get; set; } = string.Empty;

    public int? SupplierId { get; set; }

    [Display(Name = "Supplier")]
    public string? SupplierName { get; set; }

    public bool IsActive { get; set; }

    [Display(Name = "Created at")]
    public DateTime CreatedAt { get; set; }

    [Display(Name = "Expiry date")]
    public DateTime? ExpiryDate { get; set; }

    /// <summary>Latest stock movements (only filled for the details page).</summary>
    public IReadOnlyList<StockMovementViewModel> RecentMovements { get; set; } = new List<StockMovementViewModel>();

    public bool IsLowStock => StockQuantity < ProductRules.LowStockThreshold;

    public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value.Date < DateTime.Today;

    public bool IsExpiringSoon =>
        ExpiryDate.HasValue
        && !IsExpired
        && ExpiryDate.Value.Date <= DateTime.Today.AddDays(ProductRules.ExpiringSoonDays);
}
