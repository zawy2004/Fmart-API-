using Fmart.Domain.Enums;

namespace Fmart.Domain.Entities;

public class Order
{
    public int OrderID { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int CustomerID { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public OrderType OrderType { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public PaymentMethod? PaymentMethod { get; set; }
    public string? DeliveryAddress { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public int? ProcessedBy { get; set; }
    public string? Notes { get; set; }

    // Navigation
    public User Customer { get; set; } = null!;
    public User? Processor { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
