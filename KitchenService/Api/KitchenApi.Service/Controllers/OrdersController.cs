using KitchenService.Api.Models.Order;
using KitchenService.Application;
using KitchenService.Domain;
using Microsoft.AspNetCore.Mvc;

namespace KitchenService.Api.Controllers;

[Route("api/orders")]
[ApiController]
public class OrdersController(
    IMenuService menuService,
    IOrderService orderService
) : ControllerBase
{
    [HttpPost]
    public async Task CreateOrderAsync([FromBody] CreateOrderRequest request)
    {
        var menuItems = await menuService.SelectAsync(request.Items.Select(i => i.NamedId).ToArray());
        await orderService.CreateAsync(Order.Create(request.OrderId, menuItems));
    }

    [HttpPost("take-on")]
    public async Task TakeOnAsync([FromBody] TakeOnOrderRequest request)
    {
        await orderService.TakeOnAsync(request.OrderId, request.CookInfo);
    }
}