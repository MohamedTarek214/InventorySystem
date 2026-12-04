using System.ComponentModel.DataAnnotations;

namespace ProductInventory.BLL.ViewModels;

/// <summary>Used by both the Restock and the Sell forms.</summary>
public class StockChangeViewModel
{
    public int Id { get; set; }

    // Display-only values, filled from the database.
    public string ProductName { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public int CurrentStock { get; set; }
    public decimal UnitPrice { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(1, 100_000, ErrorMessage = "Quantity must be greater than 0 (maximum 100000).")]
    public int? Quantity { get; set; }

    [StringLength(200, ErrorMessage = "Note cannot exceed 200 characters.")]
    public string? Note { get; set; }
}
