namespace ChronosAtelier.Application.Contracts.Orders;

public sealed record OrderDto(
    Guid Id,
    string CustomerName,
    string Email,
    string Phone,
    string City,
    string Address,
    string PaymentMethod,
    string Status,
    string Currency,
    decimal Subtotal,
    decimal TaxAmount,
    decimal ShippingAmount,
    decimal TotalAmount,
    DateTime PlacedAtUtc,
    IReadOnlyList<OrderItemDto> Items);
