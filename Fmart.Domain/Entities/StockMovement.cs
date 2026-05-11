using Fmart.Domain.Enums;

namespace Fmart.Domain.Entities;

public class StockMovement
{
    public int MovementID { get; set; }
    public int ProductID { get; set; }
    public MovementType MovementType { get; set; }
    public int Quantity { get; set; }
    public string? Reason { get; set; }
    public int? ReferenceID { get; set; }
    public string? ReferenceType { get; set; }
    public DateTime MovementDate { get; set; } = DateTime.UtcNow;
    public int? CreatedBy { get; set; }
    public string? Notes { get; set; }
    public decimal? UnitCost { get; set; }

    // Navigation
    public Product Product { get; set; } = null!;
    public User? Creator { get; set; }
}
