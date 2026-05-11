using System.ComponentModel.DataAnnotations;

namespace Fmart.Application.DTOs.Product;

public class ProductDto
{
    public int ProductID { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? SKU { get; set; }
    public string? Barcode { get; set; }
    public int CategoryID { get; set; }
    public string? CategoryName { get; set; }
    public int? SupplierID { get; set; }
    public string? SupplierName { get; set; }
    public string? Description { get; set; }
    public string? Unit { get; set; }
    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public int MinStockLevel { get; set; }
    public bool IsActive { get; set; }
    public decimal? Weight { get; set; }
    public string? Dimensions { get; set; }
    public int? ExpiryDays { get; set; }
    public string? Brand { get; set; }
    public string? Origin { get; set; }
    public int CurrentStock { get; set; }
    public List<ProductImageDto> Images { get; set; } = new();
}

public class CreateProductDto
{
    [Required, MaxLength(200)]
    public string ProductName { get; set; } = string.Empty;
    public string? SKU { get; set; }
    public string? Barcode { get; set; }
    [Required]
    public int CategoryID { get; set; }
    public int? SupplierID { get; set; }
    public string? Description { get; set; }
    public string? Unit { get; set; }
    [Range(0, double.MaxValue)]
    public decimal CostPrice { get; set; }
    [Range(0, double.MaxValue)]
    public decimal SellingPrice { get; set; }
    public int MinStockLevel { get; set; }
    public decimal? Weight { get; set; }
    public string? Dimensions { get; set; }
    public int? ExpiryDays { get; set; }
    public string? Brand { get; set; }
    public string? Origin { get; set; }
}

public class UpdateProductDto
{
    [MaxLength(200)]
    public string? ProductName { get; set; }
    public string? SKU { get; set; }
    public string? Barcode { get; set; }
    public int? CategoryID { get; set; }
    public int? SupplierID { get; set; }
    public string? Description { get; set; }
    public string? Unit { get; set; }
    public decimal? CostPrice { get; set; }
    public decimal? SellingPrice { get; set; }
    public int? MinStockLevel { get; set; }
    public bool? IsActive { get; set; }
    public decimal? Weight { get; set; }
    public string? Dimensions { get; set; }
    public int? ExpiryDays { get; set; }
    public string? Brand { get; set; }
    public string? Origin { get; set; }
}

public class ProductImageDto
{
    public int ImageID { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public bool IsMainImage { get; set; }
    public int DisplayOrder { get; set; }
}

public class ProductSearchDto
{
    public string? Keyword { get; set; }
    public int? CategoryID { get; set; }
    public string? Brand { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
