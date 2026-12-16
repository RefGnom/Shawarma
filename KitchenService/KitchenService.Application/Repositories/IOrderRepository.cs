using KitchenService.Domain;

namespace KitchenService.Application.Repositories;

public interface IOrderRepository
{
    Task<string> GetNextNumberAsync();
    Task SaveAsync(Order order);
    Task<Order?> FindAsync(Guid orderId);
}