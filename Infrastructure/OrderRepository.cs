using Microsoft.EntityFrameworkCore;
using OrderService.Application.Repositories;
using OrderService.Domain;
using OrderService.Infrastructure.Dbos;

namespace OrderService.Infrastructure;

public class OrderRepository(
    OrdersDbContext dbContext
) : IOrderRepository
{
    public async Task SaveAsync(Order order)
    {
        var orderItemDbos = order.Items
           .Select(i => new OrderItemDbo { Id = Guid.NewGuid(), OrderId = order.Id, NamedId = i.NamedId })
           .ToArray();

        var storedOrder = await dbContext.Orders.Where(o => o.Id == order.Id).SingleOrDefaultAsync();
        if (storedOrder is not null)
        {
            storedOrder.State = order.State;

            var storedOrderItems = await dbContext.OrderItems.Where(oi => oi.OrderId == order.Id).ToArrayAsync();
            var newOrderItems = orderItemDbos.ExceptBy(storedOrderItems.Select(oi => oi.NamedId), oi => oi.NamedId);
            dbContext.OrderItems.AddRange(newOrderItems);

            var deletedItems = storedOrderItems.ExceptBy(orderItemDbos.Select(oi => oi.NamedId), oi => oi.NamedId);
            dbContext.OrderItems.RemoveRange(deletedItems);
        }
        else
        {
            var newOrderDbo = new OrderDbo
            {
                Id = order.Id,
                State = order.State,
            };

            dbContext.OrderItems.AddRange(orderItemDbos);
            dbContext.Orders.Add(newOrderDbo);

            var clientInfoDbo = new ClientInfoDbo
            {
                Id = Guid.NewGuid(),
                ClientName = order.Client.ClientName,
            };
            var clientInfoToOrderLinkDbo = new ClientInfoToOrderLinkDbo
            {
                Id = Guid.NewGuid(),
                ClientInfoId = clientInfoDbo.Id,
                OrderId = order.Id,
            };
            dbContext.ClientInfos.Add(clientInfoDbo);
            dbContext.ClientInfoToOrderLinks.Add(clientInfoToOrderLinkDbo);
        }

        await dbContext.SaveChangesAsync();
    }

    public async Task<Order?> FindAsync(Guid orderId)
    {
        var storedOrder = await dbContext.Orders.Where(o => o.Id == orderId).SingleOrDefaultAsync();
        if (storedOrder is null)
        {
            return null;
        }

        var clientInfoLink = await dbContext.ClientInfoToOrderLinks.Where(l => l.OrderId == orderId).SingleAsync();
        var clientInfo = await dbContext.ClientInfos.Where(ci => ci.Id == clientInfoLink.ClientInfoId).SingleAsync();
        var orderItems = await dbContext.OrderItems.Where(oi => oi.OrderId == orderId).ToArrayAsync();
        var orderItemNamedIds = orderItems.Select(oi => oi.NamedId).ToArray();
        var menuItems = await dbContext.MenuItemDbos
           .Where(mi => ((IEnumerable<string>)orderItemNamedIds).Contains(mi.NamedId))
           .ToArrayAsync();

        return Order.Create(
            storedOrder.Id,
            storedOrder.State,
            new ClientInfo(clientInfo.ClientName),
            menuItems.Select(mi => new MenuItem(mi.NamedId, mi.Name, mi.Cost)).ToArray()
        );
    }
}