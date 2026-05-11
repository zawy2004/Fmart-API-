using Fmart.Application.Common;
using Fmart.Application.DTOs.Cart;

namespace Fmart.Application.Interfaces;

public interface ICartService
{
    Task<ApiResponse<CartSummaryDto>> GetCartAsync(int userId);
    Task<ApiResponse<CartItemDto>> AddToCartAsync(int userId, AddToCartDto dto);
    Task<ApiResponse<CartItemDto>> UpdateCartItemAsync(int userId, int cartId, UpdateCartDto dto);
    Task<ApiResponse<string>> RemoveFromCartAsync(int userId, int cartId);
    Task<ApiResponse<string>> ClearCartAsync(int userId);
}
