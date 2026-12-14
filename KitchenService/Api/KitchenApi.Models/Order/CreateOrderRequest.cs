namespace KitchenService.Api.Models.Order;

public class CreateOrderRequest
{
    public required Guid OrderId { get; init; }
    public required MenuItem[] Items { get; init; }
}

public class TakeOnOrderRequest
{
    public required Guid OrderId { get; init; }
    public required string CookInfo { get; init; }
}