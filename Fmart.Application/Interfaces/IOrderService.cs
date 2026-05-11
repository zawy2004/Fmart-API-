using Fmart.Application.Common;
using Fmart.Application.DTOs.Order;

namespace Fmart.Application.Interfaces;

public interface IOrderService
{
    Task<ApiResponse<OrderDto>> GetByIdAsync(int id);
    Task<ApiResponse<List<OrderDto>>> GetByCustomerAsync(int customerId);
    Task<ApiResponse<OrderDto>> CreateAsync(int customerId, CreateOrderDto dto);
    Task<ApiResponse<OrderDto>> UpdateStatusAsync(int orderId, UpdateOrderStatusDto dto, int processedBy);
    Task<ApiResponse<string>> CancelOrderAsync(int orderId, int userId);
    Task<ApiResponse<List<OrderDto>>> GetAllOrdersAsync();
}
