namespace Fmart.Domain.Entities;

public class ProductRecommendation
{
    public int RecommendationID { get; set; }
    public int UserID { get; set; }
    public int ProductID { get; set; }
    public string? RecommendationType { get; set; }
    public decimal Score { get; set; }
    public DateTime GeneratedDate { get; set; } = DateTime.UtcNow;
    public bool IsViewed { get; set; }
    public bool IsClicked { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
