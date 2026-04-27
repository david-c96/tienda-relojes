using ChronosAtelier.Application.Abstractions.Persistence;
using ChronosAtelier.Application.Abstractions.Services;
using ChronosAtelier.Application.Contracts.Common;
using ChronosAtelier.Application.Contracts.Orders;
using ChronosAtelier.Domain.Entities;
using ChronosAtelier.Domain.Enums;

namespace ChronosAtelier.Application.Services;

public sealed class OrderService(IWatchRepository watchRepository, IOrderRepository orderRepository) : IOrderService
{
    private const decimal ShippingAmount = 120m;
    private const decimal TaxRate = 0.08m;

    public async Task<Result<OrderSummaryDto>> CheckoutAsync(CheckoutRequestDto request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerName) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Phone) ||
            string.IsNullOrWhiteSpace(request.City) ||
            string.IsNullOrWhiteSpace(request.Address))
        {
            return Result<OrderSummaryDto>.Failure("All customer fields are required.");
        }

        if (!request.Email.Contains('@'))
        {
            return Result<OrderSummaryDto>.Failure("Email must be valid.");
        }

        if (request.Items.Count == 0)
        {
            return Result<OrderSummaryDto>.Failure("At least one item is required.");
        }

        var watchIds = request.Items.Select(item => item.WatchId).Distinct().ToList();
        var watches = await watchRepository.GetByIdsAsync(watchIds, cancellationToken);
        var watchById = watches.ToDictionary(watch => watch.Id);

        if (watchById.Count != watchIds.Count)
        {
            return Result<OrderSummaryDto>.Failure("One or more watches do not exist.");
        }

        var orderItems = new List<OrderItem>();

        foreach (var item in request.Items)
        {
            if (item.Quantity <= 0)
            {
                return Result<OrderSummaryDto>.Failure("Each quantity must be greater than zero.");
            }

            var watch = watchById[item.WatchId];

            if (item.Quantity > watch.StockQuantity)
            {
                return Result<OrderSummaryDto>.Failure($"Requested quantity exceeds stock for {watch.Name}.");
            }

            orderItems.Add(new OrderItem(watch.Id, watch.Name, watch.Price, item.Quantity));
        }

        var subtotal = orderItems.Sum(item => item.LineTotal);
        var taxAmount = subtotal * TaxRate;
        var order = new Order(
            request.CustomerName.Trim(),
            request.Email.Trim(),
            request.Phone.Trim(),
            request.City.Trim(),
            request.Address.Trim(),
            MapPaymentMethod(request.PaymentMethod),
            "USD",
            subtotal,
            taxAmount,
            ShippingAmount,
            orderItems);

        await orderRepository.AddAsync(order, cancellationToken);
        await orderRepository.SaveChangesAsync(cancellationToken);

        return Result<OrderSummaryDto>.Success(
            new OrderSummaryDto(
                order.Id,
                order.Subtotal,
                order.TaxAmount,
                order.ShippingAmount,
                order.TotalAmount,
                order.Currency,
                order.Status.ToString()));
    }

    public async Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken);

        if (order is null)
        {
            return null;
        }

        return new OrderDto(
            order.Id,
            order.CustomerName,
            order.Email,
            order.Phone,
            order.City,
            order.Address,
            order.PaymentMethod.ToString(),
            order.Status.ToString(),
            order.Currency,
            order.Subtotal,
            order.TaxAmount,
            order.ShippingAmount,
            order.TotalAmount,
            order.PlacedAtUtc,
            order.Items.Select(item => new OrderItemDto(item.WatchId, item.WatchName, item.UnitPrice, item.Quantity, item.LineTotal)).ToList());
    }

    private static PaymentMethod MapPaymentMethod(string paymentMethod) =>
        paymentMethod.Trim().ToLowerInvariant() switch
        {
            "wire" or "wiretransfer" => PaymentMethod.WireTransfer,
            "advisor" => PaymentMethod.Advisor,
            _ => PaymentMethod.Card
        };
}
