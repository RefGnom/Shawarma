namespace KitchenService.Api.Models.Order;

public class TakeOnOrderRequest
{
    public required Guid OrderId { get; init; }
    public required string CookInfo { get; init; }
}