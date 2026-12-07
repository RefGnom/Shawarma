namespace OrderService.Api.Models.Order;

public class PayOrderRequest
{
    public required Guid OrderId { get; init; }
    public required decimal PayAmount { get; init; }
}