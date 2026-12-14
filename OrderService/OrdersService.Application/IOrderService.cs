using OrderService.Domain;

namespace OrderService.Application;

public interface IOrderService
{
    Task<Guid> CreateOrderAsync(ClientInfo client);
    Task AddMenuItemAsync(Guid orderId, MenuItem item);
    Task PayOrderAsync(Guid orderId, decimal payAmount);
}