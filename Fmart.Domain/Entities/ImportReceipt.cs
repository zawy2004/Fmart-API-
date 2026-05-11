namespace Fmart.Domain.Entities;

public class ImportReceipt
{
    public int ImportID { get; set; }
    public int SupplierID { get; set; }
    public int WarehouseID { get; set; }
    public DateTime ImportDate { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }

    // Navigation
    public Supplier Supplier { get; set; } = null!;
    public Warehouse Warehouse { get; set; } = null!;
    public ICollection<ImportDetail> ImportDetails { get; set; } = new List<ImportDetail>();
}
