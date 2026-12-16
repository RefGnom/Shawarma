using OrderService.Domain;

namespace OrderService.Application.Clients;

public interface IKitchenClient
{
    Task CreateOrderAsync(Order order);
}