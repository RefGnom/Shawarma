using OrderService.Domain;

namespace Application;

public interface IOrderService
{
    Task<MenuItem[]> GetAvailableMenuItemsAsync();
    Task<Guid> CreateOrder(ClientInfo client);
    Task AddMenuItem(Guid orderId, MenuItem item);
    Task PayOrder(Guid orderId, decimal paidAmount);
}