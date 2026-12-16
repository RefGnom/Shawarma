using KitchenService.Application.Repositories;
using KitchenService.Domain;
using KitchenService.Domain.Queue;

namespace KitchenService.Application;

public class QueueService(
    IQueueRepository queueRepository
) : IQueueService
{
    public async Task<OrdersQueue> GetQueueAsync()
    {
        var queue = await queueRepository.GetAsync();

        var orderedQueue = queue.QueuedOrders
           .OrderBy(qo => qo.Order.State switch
                {
                    OrderState.InQueue => 1,
                    OrderState.InProgress => 2,
                    OrderState.Done => 3,
                    OrderState.Received => 4,
                    _ => throw new ArgumentOutOfRangeException(),
                }
            )
           .ThenBy(qo => qo.QueuePosition)
           .ToArray();
        return new OrdersQueue(orderedQueue);
    }
}