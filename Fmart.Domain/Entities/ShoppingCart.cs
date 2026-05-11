namespace Fmart.Domain.Entities;

public class ShoppingCart
{
    public int CartID { get; set; }
    public int UserID { get; set; }
    public int ProductID { get; set; }
    public int Quantity { get; set; }
    public DateTime AddedDate { get; set; } = DateTime.UtcNow;

    // Navigation
    public User User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
