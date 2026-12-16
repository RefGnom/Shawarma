using System.Transactions;
using KitchenService.Application.Repositories;
using KitchenService.Domain;

namespace KitchenService.Application;

public class OrderService(
    IOrderRepository orderRepository,
    IQueueRepository queueRepository
) : IOrderService
{
    public async Task<Order> CreateAsync(Guid orderId, MenuItem[] menuItems)
    {
        var lastOrderNumber = await orderRepository.GetLastNumberAsync();
        var orderNumber = lastOrderNumber is null ? 1 : int.Parse(lastOrderNumber.TakeLast(3).ToArray());
        var order = Order.Create(orderId, menuItems, orderNumber.ToString());

        using var transaction = new TransactionScope();
        await orderRepository.SaveAsync(order);
        await queueRepository.EnqueueAsync(order);
        transaction.Complete();

        return order;
    }

    public async Task TakeOnAsync(Guid orderId, string requestCookInfo)
    {
        var order = await orderRepository.FindAsync(orderId);
        if (order is null)
        {
            throw new InvalidOperationException($"Order {orderId} not found");
        }

        order.TakeOn(requestCookInfo);

        await orderRepository.SaveAsync(order);
    }

    public async Task CookAsync(Guid orderId)
    {
        var order = await orderRepository.FindAsync(orderId);
        if (order is null)
        {
            throw new InvalidOperationException($"Order {orderId} not found");
        }

        order.Cook();

        await orderRepository.SaveAsync(order);
    }

    public async Task DeliverAsync(Guid orderId)
    {
        var order = await orderRepository.FindAsync(orderId);
        if (order is null)
        {
            throw new InvalidOperationException($"Order {orderId} not found");
        }

        order.Deliver();

        using var transaction = new TransactionScope();
        await orderRepository.SaveAsync(order);
        await queueRepository.DequeueAsync(order);
        transaction.Complete();
    }
}