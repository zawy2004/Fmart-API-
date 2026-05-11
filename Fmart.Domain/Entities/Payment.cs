using Fmart.Domain.Enums;

namespace Fmart.Domain.Entities;

public class Payment
{
    public int PaymentID { get; set; }
    public int OrderID { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? PaymentProvider { get; set; }
    public decimal Amount { get; set; }
    public string? TransactionID { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public int? ProcessedBy { get; set; }
    public string? Notes { get; set; }

    // Navigation
    public Order Order { get; set; } = null!;
    public User? Processor { get; set; }
}
