using ChronosAtelier.Domain.Common;
using ChronosAtelier.Domain.Enums;

namespace ChronosAtelier.Domain.Entities;

public sealed class Order : Entity
{
    private readonly List<OrderItem> _items = [];

    private Order()
    {
    }

    public Order(
        string customerName,
        string email,
        string phone,
        string city,
        string address,
        PaymentMethod paymentMethod,
        string currency,
        decimal subtotal,
        decimal taxAmount,
        decimal shippingAmount,
        IEnumerable<OrderItem> items)
    {
        CustomerName = customerName;
        Email = email;
        Phone = phone;
        City = city;
        Address = address;
        PaymentMethod = paymentMethod;
        Currency = currency;
        Subtotal = subtotal;
        TaxAmount = taxAmount;
        ShippingAmount = shippingAmount;
        TotalAmount = subtotal + taxAmount + shippingAmount;
        Status = OrderStatus.Pending;
        PlacedAtUtc = DateTime.UtcNow;
        _items.AddRange(items);
    }

    public string CustomerName { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string Phone { get; private set; } = string.Empty;

    public string City { get; private set; } = string.Empty;

    public string Address { get; private set; } = string.Empty;

    public PaymentMethod PaymentMethod { get; private set; }

    public OrderStatus Status { get; private set; }

    public string Currency { get; private set; } = "USD";

    public decimal Subtotal { get; private set; }

    public decimal TaxAmount { get; private set; }

    public decimal ShippingAmount { get; private set; }

    public decimal TotalAmount { get; private set; }

    public DateTime PlacedAtUtc { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items;
}
