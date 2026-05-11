namespace Fmart.Domain.Entities;

public class Review
{
    public int ReviewID { get; set; }
    public int ProductID { get; set; }
    public int UserID { get; set; }
    public int? OrderID { get; set; }
    public int Rating { get; set; }
    public string? ReviewTitle { get; set; }
    public string? ReviewContent { get; set; }
    public bool IsVerifiedPurchase { get; set; }
    public bool IsApproved { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public int? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }

    // Navigation
    public Product Product { get; set; } = null!;
    public User User { get; set; } = null!;
    public User? Approver { get; set; }
}
