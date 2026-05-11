using Fmart.Application.Common;
using Fmart.Application.DTOs.Inventory;

namespace Fmart.Application.Interfaces;

public interface IInventoryService
{
    Task<ApiResponse<InventoryDto>> GetByProductAsync(int productId);
    Task<ApiResponse<List<InventoryDto>>> GetLowStockAsync();
    Task<ApiResponse<InventoryDto>> UpdateStockAsync(int productId, UpdateInventoryDto dto, int userId);
}
