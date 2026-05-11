using System.Security.Claims;
using Fmart.Application.DTOs.Inventory;
using Fmart.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fmart.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Staff,Management")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProduct(int productId)
    {
        var result = await _inventoryService.GetByProductAsync(productId);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock()
    {
        var result = await _inventoryService.GetLowStockAsync();
        return Ok(result);
    }

    [HttpPut("product/{productId}")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> UpdateStock(int productId, [FromBody] UpdateInventoryDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _inventoryService.UpdateStockAsync(productId, dto, userId);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
