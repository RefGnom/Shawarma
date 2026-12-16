using KitchenService.Domain;
using KitchenService.Domain.Queue;

namespace KitchenService.Application.Repositories;

public interface IQueueRepository
{
    Task EnqueueAsync(Order order);
    Task DequeueAsync(Order order);
    Task<OrdersQueue> GetAsync();
}