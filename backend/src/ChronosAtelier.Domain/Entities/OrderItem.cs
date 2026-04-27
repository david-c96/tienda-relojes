using ChronosAtelier.Domain.Common;

namespace ChronosAtelier.Domain.Entities;

public sealed class OrderItem : Entity
{
    private OrderItem()
    {
    }

    public OrderItem(Guid watchId, string watchName, decimal unitPrice, int quantity)
    {
        WatchId = watchId;
        WatchName = watchName;
        UnitPrice = unitPrice;
        Quantity = quantity;
        LineTotal = unitPrice * quantity;
    }

    public Guid WatchId { get; private set; }

    public string WatchName { get; private set; } = string.Empty;

    public decimal UnitPrice { get; private set; }

    public int Quantity { get; private set; }

    public decimal LineTotal { get; private set; }

    public Guid OrderId { get; private set; }

    public Order Order { get; private set; } = null!;
}
