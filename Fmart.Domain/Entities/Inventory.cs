namespace Fmart.Domain.Entities;

public class Inventory
{
    public int InventoryID { get; set; }
    public int ProductID { get; set; }
    public int CurrentStock { get; set; }
    public int ReservedStock { get; set; }
    public DateTime? LastStockUpdate { get; set; }
    public string? Location { get; set; }

    // Navigation
    public Product Product { get; set; } = null!;
}
