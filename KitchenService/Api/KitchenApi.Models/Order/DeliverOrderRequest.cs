namespace KitchenService.Api.Models.Order;

public class DeliverOrderRequest
{
    public required Guid OrderId { get; init; }
}