using Fmart.Application.Common;
using Fmart.Application.DTOs.Payment;
using Fmart.Application.Interfaces;

namespace Fmart.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IUnitOfWork _unitOfWork;

    public PaymentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<List<PaymentDto>>> GetByOrderAsync(int orderId)
    {
        var payments = await _unitOfWork.Payments.GetByOrderIdAsync(orderId);
        return ApiResponse<List<PaymentDto>>.SuccessResponse(payments.Select(MapToDto).ToList());
    }

    public async Task<ApiResponse<PaymentDto>> UpdateStatusAsync(int paymentId, UpdatePaymentStatusDto dto, int processedBy)
    {
        var payment = await _unitOfWork.Payments.GetByIdAsync(paymentId);
        if (payment == null)
            return ApiResponse<PaymentDto>.ErrorResponse("Payment not found.");

        payment.Status = dto.Status;
        payment.ProcessedBy = processedBy;
        if (dto.Notes != null) payment.Notes = dto.Notes;

        _unitOfWork.Payments.Update(payment);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<PaymentDto>.SuccessResponse(MapToDto(payment), "Payment status updated.");
    }

    public async Task<ApiResponse<List<PaymentDto>>> GetAllPaymentsAsync()
    {
        var payments = await _unitOfWork.Payments.GetAllAsync();
        return ApiResponse<List<PaymentDto>>.SuccessResponse(payments.Select(MapToDto).ToList());
    }

    private static PaymentDto MapToDto(Domain.Entities.Payment p) => new()
    {
        PaymentID = p.PaymentID,
        OrderID = p.OrderID,
        OrderNumber = p.Order?.OrderNumber ?? string.Empty,
        PaymentMethod = p.PaymentMethod.ToString(),
        PaymentProvider = p.PaymentProvider,
        Amount = p.Amount,
        TransactionID = p.TransactionID,
        Status = p.Status.ToString(),
        PaymentDate = p.PaymentDate
    };
}
