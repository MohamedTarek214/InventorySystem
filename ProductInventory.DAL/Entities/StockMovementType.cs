namespace ProductInventory.DAL.Entities;

public enum StockMovementType
{
    /// <summary>Stock the product was created with.</summary>
    Initial,

    /// <summary>Stock added (goods received).</summary>
    Restock,

    /// <summary>Stock removed because items were sold / issued.</summary>
    Sale,

    /// <summary>Stock corrected by editing the product.</summary>
    Adjustment
}
