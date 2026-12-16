using KitchenService.Domain.Queue;

namespace KitchenService.Application;

public interface IQueueService
{
    Task<OrdersQueue> GetQueueAsync();
}