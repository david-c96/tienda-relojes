using ChronosAtelier.Application.Contracts.Common;
using ChronosAtelier.Application.Contracts.Orders;

namespace ChronosAtelier.Application.Abstractions.Services;

public interface IOrderService
{
    Task<Result<OrderSummaryDto>> CheckoutAsync(CheckoutRequestDto request, CancellationToken cancellationToken);

    Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
