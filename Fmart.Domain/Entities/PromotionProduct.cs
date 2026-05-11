namespace Fmart.Domain.Entities;

public class PromotionProduct
{
    public int PromotionProductID { get; set; }
    public int PromotionID { get; set; }
    public int? ProductID { get; set; }
    public int? CategoryID { get; set; }

    // Navigation
    public Promotion Promotion { get; set; } = null!;
    public Product? Product { get; set; }
    public Category? Category { get; set; }
}
