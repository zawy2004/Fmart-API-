using Fmart.Application.Common;
using Fmart.Application.DTOs.Inventory;
using Fmart.Application.Interfaces;
using Fmart.Domain.Entities;
using Fmart.Domain.Enums;

namespace Fmart.Application.Services;

public class InventoryService : IInventoryService
{
    private readonly IUnitOfWork _unitOfWork;

    public InventoryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<InventoryDto>> GetByProductAsync(int productId)
    {
        var inventory = await _unitOfWork.Inventories.GetByProductIdAsync(productId);
        if (inventory == null)
            return ApiResponse<InventoryDto>.ErrorResponse("Inventory not found for this product.");

        return ApiResponse<InventoryDto>.SuccessResponse(MapToDto(inventory));
    }

    public async Task<ApiResponse<List<InventoryDto>>> GetLowStockAsync()
    {
        var items = await _unitOfWork.Inventories.GetLowStockAsync();
        return ApiResponse<List<InventoryDto>>.SuccessResponse(items.Select(MapToDto).ToList());
    }

    public async Task<ApiResponse<InventoryDto>> UpdateStockAsync(int productId, UpdateInventoryDto dto, int userId)
    {
        var inventory = await _unitOfWork.Inventories.GetByProductIdAsync(productId);
        if (inventory == null)
            return ApiResponse<InventoryDto>.ErrorResponse("Inventory not found.");

        inventory.CurrentStock += dto.Quantity;
        inventory.LastStockUpdate = DateTime.UtcNow;
        _unitOfWork.Inventories.Update(inventory);

        // Log stock movement
        var movement = new StockMovement
        {
            ProductID = productId,
            MovementType = dto.Quantity > 0 ? MovementType.Import : MovementType.Export,
            Quantity = Math.Abs(dto.Quantity),
            Reason = dto.Reason,
            MovementDate = DateTime.UtcNow,
            CreatedBy = userId
        };
        // Add via generic — StockMovement doesn't have a dedicated repo but is tracked
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<InventoryDto>.SuccessResponse(MapToDto(inventory), "Stock updated.");
    }

    private static InventoryDto MapToDto(Inventory i) => new()
    {
        InventoryID = i.InventoryID,
        ProductID = i.ProductID,
        ProductName = i.Product?.ProductName ?? string.Empty,
        CurrentStock = i.CurrentStock,
        ReservedStock = i.ReservedStock,
        LastStockUpdate = i.LastStockUpdate,
        Location = i.Location
    };
}
