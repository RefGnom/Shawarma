using KitchenService.Application.Repositories;
using KitchenService.Domain;
using KitchenService.Domain.Queue;
using KitchenService.Infrastructure.Converters;
using KitchenService.Infrastructure.Dbos;
using Microsoft.EntityFrameworkCore;

namespace KitchenService.Infrastructure;

public class QueueRepository(
    KitchenDbContext kitchenDbContext
) : IQueueRepository
{
    public async Task EnqueueAsync(Order order)
    {
        var lastQueuedOrder = await kitchenDbContext.QueuedOrders
           .OrderByDescending(qo => qo.Position)
           .FirstOrDefaultAsync();

        await kitchenDbContext.QueuedOrders.AddAsync(
            new QueuedOrderDbo
            {
                Id = order.Id,
                Position = (lastQueuedOrder?.Position ?? 0) + 1,
            }
        );
        await kitchenDbContext.SaveChangesAsync();
    }

    public async Task DequeueAsync(Order order)
    {
        await kitchenDbContext.QueuedOrders.Where(o => o.Id == order.Id).ExecuteDeleteAsync();
    }

    public async Task<OrdersQueue> GetAsync()
    {
        var queuedOrders = await kitchenDbContext.QueuedOrders.ToArrayAsync();

        var orderIds = queuedOrders.Select(qo => qo.Id).ToArray();

        var orders = await kitchenDbContext.Orders
           .Where(o => ((IEnumerable<Guid>)orderIds).Contains(o.Id))
           .ToArrayAsync();

        var orderPositionById = queuedOrders.ToDictionary(qo => qo.Id, qo => qo.Position);
        return new OrdersQueue(
            orders.Select(o => new QueuedOrder(o.ToDomain(), orderPositionById[o.Id])).ToArray()
        );
    }
}