namespace Fmart.Domain.Enums;

public enum OrderStatus
{
    Pending = 0,
    Confirmed = 1,
    Processing = 2,
    Shipped = 3,
    Delivered = 4,
    Completed = 5,
    Cancelled = 6,
    Refunded = 7
}

public enum OrderType
{
    Online = 0,
    InStore = 1
}

public enum PaymentStatus
{
    Pending = 0,
    Paid = 1,
    Failed = 2,
    Refunded = 3
}

public enum PaymentMethod
{
    Cash = 0,
    QRCode = 1,
    BankTransfer = 2,
    CreditCard = 3
}

public enum MovementType
{
    Import = 0,
    Export = 1,
    Adjustment = 2,
    Return = 3
}

public enum DiscountType
{
    Percentage = 0,
    FixedAmount = 1
}

public enum PromotionType
{
    Percentage = 0,
    FixedAmount = 1,
    BuyXGetY = 2
}

public enum Gender
{
    Male = 0,
    Female = 1,
    Other = 2
}
