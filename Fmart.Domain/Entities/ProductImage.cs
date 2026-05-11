namespace Fmart.Domain.Entities;

public class ProductImage
{
    public int ImageID { get; set; }
    public int ProductID { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public bool IsMainImage { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    // Navigation
    public Product Product { get; set; } = null!;
}
