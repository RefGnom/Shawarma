namespace KitchenService.Api.Models.Order;

public class CreateOrderRequest
{
    public required Guid OrderId { get; init; }
    public required MenuItem[] Items { get; init; }
}