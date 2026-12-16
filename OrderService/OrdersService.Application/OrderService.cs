using OrderService.Application.Clients;
using OrderService.Application.Repositories;
using OrderService.Domain;

namespace OrderService.Application;

public class OrderService(
    IOrderRepository repository,
    IKitchenClient kitchenClient
) : IOrderService
{
    public Task<MenuItem[]> GetAvailableMenuItemsAsync() => throw new NotImplementedException();

    public async Task<Guid> CreateOrderAsync(ClientInfo client)
    {
        var order = Order.CreateEmpty(client);
        await repository.SaveAsync(order);
        return order.Id;
    }

    public async Task AddMenuItemAsync(Guid orderId, MenuItem item)
    {
        var order = await repository.FindAsync(orderId);
        if (order == null)
        {
            throw new Exception("Order not found");
        }

        order.AddMenuItem(item);
        await repository.SaveAsync(order);
    }

    public async Task PayOrderAsync(Guid orderId, decimal paidAmount)
    {
        var order = await repository.FindAsync(orderId);
        if (order == null)
        {
            throw new Exception("Order not found");
        }

        order.Approve();
        var payResult = order.Pay(paidAmount);
        if (payResult.IsFailure)
        {
            throw new Exception($"Оплата не удалась: {payResult.Error}");
        }

        await repository.SaveAsync(order);
        await kitchenClient.CreateOrderAsync(order);
    }
}