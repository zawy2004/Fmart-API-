using Fmart.Domain.Enums;

namespace Fmart.Application.DTOs.Payment;

public class PaymentDto
{
    public int PaymentID { get; set; }
    public int OrderID { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public string? PaymentProvider { get; set; }
    public decimal Amount { get; set; }
    public string? TransactionID { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
}

public class UpdatePaymentStatusDto
{
    public PaymentStatus Status { get; set; }
    public string? Notes { get; set; }
}
