using KitchenService.Domain;

namespace KitchenService.Application;

public interface IOrderService
{
    Task CreateAsync(Order order);
    Task TakeOnAsync(Guid requestId, string requestCookInfo);
}