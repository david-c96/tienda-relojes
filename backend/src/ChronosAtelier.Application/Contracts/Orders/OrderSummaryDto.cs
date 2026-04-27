namespace ChronosAtelier.Application.Contracts.Orders;

public sealed record OrderSummaryDto(
    Guid OrderId,
    decimal Subtotal,
    decimal TaxAmount,
    decimal ShippingAmount,
    decimal TotalAmount,
    string Currency,
    string Status);
