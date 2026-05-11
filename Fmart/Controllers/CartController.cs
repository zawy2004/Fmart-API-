using System.Security.Claims;
using Fmart.Application.DTOs.Cart;
using Fmart.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fmart.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Customer")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var result = await _cartService.GetCartAsync(GetUserId());
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
    {
        var result = await _cartService.AddToCartAsync(GetUserId(), dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{cartId}")]
    public async Task<IActionResult> UpdateCartItem(int cartId, [FromBody] UpdateCartDto dto)
    {
        var result = await _cartService.UpdateCartItemAsync(GetUserId(), cartId, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{cartId}")]
    public async Task<IActionResult> RemoveFromCart(int cartId)
    {
        var result = await _cartService.RemoveFromCartAsync(GetUserId(), cartId);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpDelete]
    public async Task<IActionResult> ClearCart()
    {
        var result = await _cartService.ClearCartAsync(GetUserId());
        return Ok(result);
    }
}
