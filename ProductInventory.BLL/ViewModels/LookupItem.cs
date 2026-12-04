namespace ProductInventory.BLL.ViewModels;

/// <summary>An id + name pair for drop-down lists. <see cref="RequiresExpiryDate"/> is only used for categories.</summary>
public record LookupItem(int Id, string Name, bool RequiresExpiryDate = false);
