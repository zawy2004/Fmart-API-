namespace Fmart.Domain.Entities;

public class Product
{
    public int ProductID { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? SKU { get; set; }
    public string? Barcode { get; set; }
    public int CategoryID { get; set; }
    public int? SupplierID { get; set; }
    public string? Description { get; set; }
    public string? Unit { get; set; }
    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public int MinStockLevel { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? LastUpdated { get; set; }
    public decimal? Weight { get; set; }
    public string? Dimensions { get; set; }
    public int? ExpiryDays { get; set; }
    public string? Brand { get; set; }
    public string? Origin { get; set; }

    // Navigation
    public Category Category { get; set; } = null!;
    public Supplier? Supplier { get; set; }
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public Inventory? Inventory { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    public ICollection<ShoppingCart> ShoppingCarts { get; set; } = new List<ShoppingCart>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
}
