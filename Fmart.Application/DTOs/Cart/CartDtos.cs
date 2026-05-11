using System.ComponentModel.DataAnnotations;

namespace Fmart.Application.DTOs.Cart;

public class CartItemDto
{
    public int CartID { get; set; }
    public int ProductID { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal SellingPrice { get; set; }
    public string? ImageUrl { get; set; }
    public int Quantity { get; set; }
    public decimal SubTotal { get; set; }
}

public class AddToCartDto
{
    [Required]
    public int ProductID { get; set; }
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; } = 1;
}

public class UpdateCartDto
{
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}

public class CartSummaryDto
{
    public List<CartItemDto> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public int TotalItems { get; set; }
}
