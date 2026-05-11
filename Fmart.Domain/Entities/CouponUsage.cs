namespace Fmart.Domain.Entities;

public class CouponUsage
{
    public int UsageID { get; set; }
    public int CouponID { get; set; }
    public int UserID { get; set; }
    public int OrderID { get; set; }
    public DateTime UsedDate { get; set; } = DateTime.UtcNow;
    public decimal DiscountAmount { get; set; }

    // Navigation
    public Coupon Coupon { get; set; } = null!;
    public User User { get; set; } = null!;
    public Order Order { get; set; } = null!;
}
