namespace Fmart.Domain.Entities;

public class Warehouse
{
    public int WarehouseID { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string? Location { get; set; }

    // Navigation
    public ICollection<ImportReceipt> ImportReceipts { get; set; } = new List<ImportReceipt>();
}
