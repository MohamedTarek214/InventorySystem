using ProductInventory.DAL.Entities;

namespace ProductInventory.BLL.ViewModels;

public class StockMovementViewModel
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;

    public StockMovementType Type { get; set; }

    /// <summary>Signed: positive = stock added, negative = stock removed.</summary>
    public int Quantity { get; set; }

    public int StockAfter { get; set; }
    public decimal? UnitPrice { get; set; }
    public string? Note { get; set; }
    public string PerformedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
