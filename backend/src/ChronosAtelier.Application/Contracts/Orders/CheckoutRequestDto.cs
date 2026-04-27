namespace ChronosAtelier.Application.Contracts.Orders;

public sealed class CheckoutRequestDto
{
    public string CustomerName { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string Phone { get; init; } = string.Empty;

    public string City { get; init; } = string.Empty;

    public string Address { get; init; } = string.Empty;

    public string PaymentMethod { get; init; } = "card";

    public List<CheckoutItemDto> Items { get; init; } = [];
}
