namespace ProductInventory.DAL.Entities;

public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>When true, every product in this category must have an expiry date (e.g. Grocery).</summary>
    public bool RequiresExpiryDate { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
