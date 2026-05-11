namespace Fmart.Domain.Entities;

public class ImportDetail
{
    public int ImportDetailID { get; set; }
    public int ImportID { get; set; }
    public int ProductID { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    // Navigation
    public ImportReceipt ImportReceipt { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
