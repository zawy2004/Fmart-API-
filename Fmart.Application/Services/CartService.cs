using Fmart.Application.Common;
using Fmart.Application.DTOs.Cart;
using Fmart.Application.Interfaces;
using Fmart.Domain.Entities;

namespace Fmart.Application.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;

    public CartService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<CartSummaryDto>> GetCartAsync(int userId)
    {
        var cartItems = await _unitOfWork.Carts.GetByUserIdAsync(userId);
        var items = cartItems.Select(c => new CartItemDto
        {
            CartID = c.CartID,
            ProductID = c.ProductID,
            ProductName = c.Product?.ProductName ?? string.Empty,
            SellingPrice = c.Product?.SellingPrice ?? 0,
            ImageUrl = c.Product?.Images?.FirstOrDefault(i => i.IsMainImage)?.ImageUrl,
            Quantity = c.Quantity,
            SubTotal = (c.Product?.SellingPrice ?? 0) * c.Quantity
        }).ToList();

        return ApiResponse<CartSummaryDto>.SuccessResponse(new CartSummaryDto
        {
            Items = items,
            TotalAmount = items.Sum(i => i.SubTotal),
            TotalItems = items.Sum(i => i.Quantity)
        });
    }

    public async Task<ApiResponse<CartItemDto>> AddToCartAsync(int userId, AddToCartDto dto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductID);
        if (product == null || !product.IsActive)
            return ApiResponse<CartItemDto>.ErrorResponse("Product not found or unavailable.");

        var existing = await _unitOfWork.Carts.GetByUserAndProductAsync(userId, dto.ProductID);
        if (existing != null)
        {
            existing.Quantity += dto.Quantity;
            _unitOfWork.Carts.Update(existing);
        }
        else
        {
            existing = new ShoppingCart
            {
                UserID = userId,
                ProductID = dto.ProductID,
                Quantity = dto.Quantity,
                AddedDate = DateTime.UtcNow
            };
            await _unitOfWork.Carts.AddAsync(existing);
        }

        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<CartItemDto>.SuccessResponse(new CartItemDto
        {
            CartID = existing.CartID,
            ProductID = existing.ProductID,
            ProductName = product.ProductName,
            SellingPrice = product.SellingPrice,
            Quantity = existing.Quantity,
            SubTotal = product.SellingPrice * existing.Quantity
        }, "Added to cart.");
    }

    public async Task<ApiResponse<CartItemDto>> UpdateCartItemAsync(int userId, int cartId, UpdateCartDto dto)
    {
        var cart = await _unitOfWork.Carts.GetByIdAsync(cartId);
        if (cart == null || cart.UserID != userId)
            return ApiResponse<CartItemDto>.ErrorResponse("Cart item not found.");

        cart.Quantity = dto.Quantity;
        _unitOfWork.Carts.Update(cart);
        await _unitOfWork.SaveChangesAsync();

        var product = await _unitOfWork.Products.GetByIdAsync(cart.ProductID);
        return ApiResponse<CartItemDto>.SuccessResponse(new CartItemDto
        {
            CartID = cart.CartID,
            ProductID = cart.ProductID,
            ProductName = product?.ProductName ?? string.Empty,
            SellingPrice = product?.SellingPrice ?? 0,
            Quantity = cart.Quantity,
            SubTotal = (product?.SellingPrice ?? 0) * cart.Quantity
        }, "Cart updated.");
    }

    public async Task<ApiResponse<string>> RemoveFromCartAsync(int userId, int cartId)
    {
        var cart = await _unitOfWork.Carts.GetByIdAsync(cartId);
        if (cart == null || cart.UserID != userId)
            return ApiResponse<string>.ErrorResponse("Cart item not found.");

        _unitOfWork.Carts.Remove(cart);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.SuccessResponse("Item removed from cart.");
    }

    public async Task<ApiResponse<string>> ClearCartAsync(int userId)
    {
        await _unitOfWork.Carts.ClearCartAsync(userId);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.SuccessResponse("Cart cleared.");
    }
}
