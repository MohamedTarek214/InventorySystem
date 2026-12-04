using System.ComponentModel.DataAnnotations;

namespace ProductInventory.BLL.ViewModels;

public class CategoryViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool RequiresExpiryDate { get; set; }

    /// <summary>Active products in this category.</summary>
    public int ProductCount { get; set; }
}

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Products in this category must have an expiry date")]
    public bool RequiresExpiryDate { get; set; }
}
