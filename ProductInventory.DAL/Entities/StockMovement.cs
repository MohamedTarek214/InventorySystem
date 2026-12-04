namespace ProductInventory.DAL.Entities;

/// <summary>One line in the stock ledger: every change of a product's stock creates one row.</summary>
public class StockMovement
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public StockMovementType Type { get; set; }

    /// <summary>Signed change: positive adds stock, negative removes stock. Never 0.</summary>
    public int Quantity { get; set; }

    /// <summary>The product's stock right after this movement.</summary>
    public int StockAfter { get; set; }

    /// <summary>Price per item at the time of a sale (null for other movement types).</summary>
    public decimal? UnitPrice { get; set; }

    public string? Note { get; set; }

    /// <summary>User name (email) of the person who did it. Stored as text so the history survives account changes.</summary>
    public string PerformedBy { get; set; } = string.Empty;

    // Filled by the database (default value) when the row is inserted.
    public DateTime CreatedAt { get; set; }
}
