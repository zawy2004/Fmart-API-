using Fmart.Application.Common;
using Fmart.Application.DTOs.Order;
using Fmart.Application.Interfaces;
using Fmart.Domain.Entities;
using Fmart.Domain.Enums;

namespace Fmart.Application.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<OrderDto>> GetByIdAsync(int id)
    {
        var order = await _unitOfWork.Orders.GetWithDetailsAsync(id);
        if (order == null)
            return ApiResponse<OrderDto>.ErrorResponse("Order not found.");

        return ApiResponse<OrderDto>.SuccessResponse(MapToDto(order));
    }

    public async Task<ApiResponse<List<OrderDto>>> GetByCustomerAsync(int customerId)
    {
        var orders = await _unitOfWork.Orders.GetByCustomerIdAsync(customerId);
        return ApiResponse<List<OrderDto>>.SuccessResponse(orders.Select(MapToDto).ToList());
    }

    public async Task<ApiResponse<OrderDto>> CreateAsync(int customerId, CreateOrderDto dto)
    {
        if (dto.Items == null || dto.Items.Count == 0)
            return ApiResponse<OrderDto>.ErrorResponse("Order must have at least one item.");

        var orderNumber = await _unitOfWork.Orders.GenerateOrderNumberAsync();
        decimal totalAmount = 0;

        var orderDetails = new List<OrderDetail>();
        foreach (var item in dto.Items)
        {
            var product = await _unitOfWork.Products.GetWithDetailsAsync(item.ProductID);
            if (product == null)
                return ApiResponse<OrderDto>.ErrorResponse($"Product {item.ProductID} not found.");

            if (!product.IsActive)
                return ApiResponse<OrderDto>.ErrorResponse($"Product '{product.ProductName}' is not available.");

            var inventory = await _unitOfWork.Inventories.GetByProductIdAsync(item.ProductID);
            if (inventory == null || inventory.CurrentStock - inventory.ReservedStock < item.Quantity)
                return ApiResponse<OrderDto>.ErrorResponse($"Insufficient stock for '{product.ProductName}'.");

            var lineTotal = product.SellingPrice * item.Quantity;
            totalAmount += lineTotal;

            orderDetails.Add(new OrderDetail
            {
                ProductID = item.ProductID,
                Quantity = item.Quantity,
                UnitPrice = product.SellingPrice,
                DiscountPercent = 0,
                DiscountAmount = 0,
                TotalPrice = lineTotal
            });

            // Reserve stock
            inventory.ReservedStock += item.Quantity;
            _unitOfWork.Inventories.Update(inventory);
        }

        // Apply coupon
        decimal discountAmount = 0;
        if (!string.IsNullOrEmpty(dto.CouponCode))
        {
            var coupon = await _unitOfWork.Coupons.GetByCodeAsync(dto.CouponCode);
            if (coupon != null && coupon.IsActive && coupon.StartDate <= DateTime.UtcNow && coupon.EndDate >= DateTime.UtcNow)
            {
                if (coupon.MinOrderAmount == null || totalAmount >= coupon.MinOrderAmount)
                {
                    discountAmount = coupon.DiscountType == DiscountType.Percentage
                        ? totalAmount * coupon.DiscountValue / 100
                        : coupon.DiscountValue;

                    if (coupon.MaxDiscountAmount.HasValue && discountAmount > coupon.MaxDiscountAmount.Value)
                        discountAmount = coupon.MaxDiscountAmount.Value;

                    coupon.UsageCount++;
                    _unitOfWork.Coupons.Update(coupon);
                }
            }
        }

        var taxAmount = (totalAmount - discountAmount) * 0.10m; // 10% tax
        var finalAmount = totalAmount - discountAmount + taxAmount;

        var order = new Order
        {
            OrderNumber = orderNumber,
            CustomerID = customerId,
            OrderDate = DateTime.UtcNow,
            OrderType = dto.OrderType,
            Status = OrderStatus.Pending,
            TotalAmount = totalAmount,
            DiscountAmount = discountAmount,
            TaxAmount = taxAmount,
            FinalAmount = finalAmount,
            PaymentStatus = PaymentStatus.Pending,
            PaymentMethod = dto.PaymentMethod,
            DeliveryAddress = dto.DeliveryAddress,
            Notes = dto.Notes,
            OrderDetails = orderDetails
        };

        await _unitOfWork.Orders.AddAsync(order);

        // Create payment record
        var payment = new Payment
        {
            OrderID = order.OrderID,
            PaymentMethod = dto.PaymentMethod,
            Amount = finalAmount,
            Status = PaymentStatus.Pending,
            PaymentDate = DateTime.UtcNow
        };
        await _unitOfWork.Payments.AddAsync(payment);

        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<OrderDto>.SuccessResponse(MapToDto(order), "Order placed.");
    }

    public async Task<ApiResponse<OrderDto>> UpdateStatusAsync(int orderId, UpdateOrderStatusDto dto, int processedBy)
    {
        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId);
        if (order == null)
            return ApiResponse<OrderDto>.ErrorResponse("Order not found.");

        order.Status = dto.Status;
        order.ProcessedBy = processedBy;
        if (dto.Notes != null) order.Notes = dto.Notes;

        if (dto.Status == OrderStatus.Completed)
        {
            order.CompletedDate = DateTime.UtcNow;
            order.PaymentStatus = PaymentStatus.Paid;

            // Release reserved stock and deduct actual stock
            foreach (var detail in order.OrderDetails)
            {
                var inventory = await _unitOfWork.Inventories.GetByProductIdAsync(detail.ProductID);
                if (inventory != null)
                {
                    inventory.ReservedStock -= detail.Quantity;
                    inventory.CurrentStock -= detail.Quantity;
                    inventory.LastStockUpdate = DateTime.UtcNow;
                    _unitOfWork.Inventories.Update(inventory);
                }
            }
        }

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<OrderDto>.SuccessResponse(MapToDto(order), "Order status updated.");
    }

    public async Task<ApiResponse<string>> CancelOrderAsync(int orderId, int userId)
    {
        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId);
        if (order == null)
            return ApiResponse<string>.ErrorResponse("Order not found.");

        if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Confirmed)
            return ApiResponse<string>.ErrorResponse("Only pending or confirmed orders can be cancelled.");

        order.Status = OrderStatus.Cancelled;

        // Release reserved stock
        foreach (var detail in order.OrderDetails)
        {
            var inventory = await _unitOfWork.Inventories.GetByProductIdAsync(detail.ProductID);
            if (inventory != null)
            {
                inventory.ReservedStock -= detail.Quantity;
                _unitOfWork.Inventories.Update(inventory);
            }
        }

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.SuccessResponse("Order cancelled.");
    }

    public async Task<ApiResponse<List<OrderDto>>> GetAllOrdersAsync()
    {
        var orders = await _unitOfWork.Orders.GetAllAsync();
        return ApiResponse<List<OrderDto>>.SuccessResponse(orders.Select(MapToDto).ToList());
    }

    private static OrderDto MapToDto(Order o) => new()
    {
        OrderID = o.OrderID,
        OrderNumber = o.OrderNumber,
        CustomerID = o.CustomerID,
        CustomerName = o.Customer?.FullName ?? o.Customer?.Username,
        OrderDate = o.OrderDate,
        OrderType = o.OrderType.ToString(),
        Status = o.Status.ToString(),
        TotalAmount = o.TotalAmount,
        DiscountAmount = o.DiscountAmount,
        TaxAmount = o.TaxAmount,
        FinalAmount = o.FinalAmount,
        PaymentStatus = o.PaymentStatus.ToString(),
        PaymentMethod = o.PaymentMethod?.ToString(),
        DeliveryAddress = o.DeliveryAddress,
        DeliveryDate = o.DeliveryDate,
        Notes = o.Notes,
        OrderDetails = o.OrderDetails?.Select(d => new OrderDetailDto
        {
            OrderDetailID = d.OrderDetailID,
            ProductID = d.ProductID,
            ProductName = d.Product?.ProductName ?? string.Empty,
            Quantity = d.Quantity,
            UnitPrice = d.UnitPrice,
            DiscountPercent = d.DiscountPercent,
            DiscountAmount = d.DiscountAmount,
            TotalPrice = d.TotalPrice
        }).ToList() ?? new()
    };
}
