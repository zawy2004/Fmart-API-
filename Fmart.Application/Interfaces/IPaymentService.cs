using Fmart.Application.Common;
using Fmart.Application.DTOs.Payment;

namespace Fmart.Application.Interfaces;

public interface IPaymentService
{
    Task<ApiResponse<List<PaymentDto>>> GetByOrderAsync(int orderId);
    Task<ApiResponse<PaymentDto>> UpdateStatusAsync(int paymentId, UpdatePaymentStatusDto dto, int processedBy);
    Task<ApiResponse<List<PaymentDto>>> GetAllPaymentsAsync();
}
