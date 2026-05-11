namespace Fmart.Application.DTOs.Inventory;

public class InventoryDto
{
    public int InventoryID { get; set; }
    public int ProductID { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int CurrentStock { get; set; }
    public int ReservedStock { get; set; }
    public int AvailableStock => CurrentStock - ReservedStock;
    public DateTime? LastStockUpdate { get; set; }
    public string? Location { get; set; }
}

public class UpdateInventoryDto
{
    public int Quantity { get; set; }
    public string? Reason { get; set; }
}
