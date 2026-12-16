using KitchenService.Domain;

namespace KitchenService.Application.Repositories;

public interface IQueueRepository
{
    Task EnqueueAsync(Order order);
}