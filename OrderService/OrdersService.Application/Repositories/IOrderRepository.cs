using OrderService.Domain;

namespace OrderService.Application.Repositories;

public interface IOrderRepository
{
    Task SaveAsync(Order order);
    Task<Order?> FindAsync(Guid orderId);
}