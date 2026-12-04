namespace ProductInventory.PL.ViewModels;

public class UserListItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Roles { get; set; } = string.Empty;
    public bool IsAdmin { get; set; }
    public bool IsLockedOut { get; set; }

    /// <summary>The signed-in admin cannot change their own role or lock their own account.</summary>
    public bool IsCurrentUser { get; set; }
}
