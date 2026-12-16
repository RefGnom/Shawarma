using KitchenService.Domain;

namespace KitchenService.Application.Repositories;

public interface IOrderRepository
{
    Task<string?> GetLastNumberAsync();
    Task SaveAsync(Order order);
    Task<Order?> FindAsync(Guid orderId);
}