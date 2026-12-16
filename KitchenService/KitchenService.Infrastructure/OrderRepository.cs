using KitchenService.Application.Repositories;
using KitchenService.Domain;
using KitchenService.Infrastructure.Converters;
using KitchenService.Infrastructure.Dbos;
using Microsoft.EntityFrameworkCore;

namespace KitchenService.Infrastructure;

public class OrderRepository(
    KitchenDbContext dbContext
) : IOrderRepository
{
    public async Task<string?> GetLastNumberAsync()
    {
        var lastOrder = await dbContext.Orders.OrderByDescending(o => o.Number).FirstOrDefaultAsync();
        return lastOrder?.Number;
    }

    public async Task SaveAsync(Order order)
    {
        var existedOrder = await dbContext.Orders.FirstOrDefaultAsync(o => o.Id == order.Id);
        if (existedOrder is not null)
        {
            existedOrder.State = order.State;
            await dbContext.SaveChangesAsync();
            return;
        }

        await dbContext.Orders.AddAsync(
            new OrderDbo
            {
                Id = order.Id,
                Number = order.Number,
                State = order.State,
            }
        );
        await dbContext.SaveChangesAsync();
    }

    public async Task<Order?> FindAsync(Guid orderId)
    {
        var existedOrder = await dbContext.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
        return existedOrder?.ToDomain();
    }
}