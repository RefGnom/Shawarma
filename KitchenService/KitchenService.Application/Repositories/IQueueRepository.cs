using KitchenService.Domain;

namespace KitchenService.Application.Repositories;

public interface IQueueRepository
{
    Task EnqueueAsync(Order order);
    Task DequeueAsync(Order order);
}