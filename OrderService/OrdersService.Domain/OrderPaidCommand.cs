using Core.CommonObjects;

namespace OrderService.Domain;

public class OrderPaidCommand(
    Guid orderId
) : Command
{
    public Guid OrderId { get; } = orderId;
}