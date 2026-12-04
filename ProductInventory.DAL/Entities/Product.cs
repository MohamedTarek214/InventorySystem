namespace ProductInventory.DAL.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public bool IsActive { get; set; } = true;

    // Filled by the database (default value) when the row is inserted.
    public DateTime CreatedAt { get; set; }

    public DateTime? ExpiryDate { get; set; }

    /// <summary>Concurrency token: stops two people from overwriting each other's stock changes.</summary>
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}
