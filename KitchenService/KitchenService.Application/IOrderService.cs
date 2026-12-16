using KitchenService.Domain;

namespace KitchenService.Application;

public interface IOrderService
{
    Task<Order> CreateAsync(Guid orderId, MenuItem[] menuItems);
    Task TakeOnAsync(Guid orderId, string requestCookInfo);
    Task CookAsync(Guid orderId);
    Task DeliverAsync(Guid orderId);
}