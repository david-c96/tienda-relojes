namespace ChronosAtelier.Application.Contracts.Orders;

public sealed record OrderItemDto(Guid WatchId, string WatchName, decimal UnitPrice, int Quantity, decimal LineTotal);
