using KitchenApi.Client;
using KitchenService.Api.Models.Order;
using OrderService.Application.Clients;
using OrderService.Domain;
using MenuItem = KitchenService.Api.Models.Order.MenuItem;

namespace OrderService.Infrastructure;

public class KitchenClient(
    IKitchenApiClient kitchenApiClient
) : IKitchenClient
{
    public async Task CreateOrderAsync(Order order)
    {
        var createOrderRequest = new CreateOrderRequest
        {
            OrderId = order.Id,
            Items = order.Items.Select(i => new MenuItem(i.NamedId)).ToArray(),
        };
        var createResult = await kitchenApiClient.CreateOrderAsync(createOrderRequest);

        if (createResult.IsSuccessful)
        {
            return;
        }

        createResult.Error.EnsureSuccessStatusCode();
    }
}