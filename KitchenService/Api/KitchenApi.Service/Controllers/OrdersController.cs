using KitchenService.Api.Models.Order;
using KitchenService.Application;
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
    public async Task<IActionResult> CreateOrderAsync([FromBody] CreateOrderRequest request)
    {
        var menuItems = await menuService.SelectAsync(request.Items.Select(i => i.NamedId).ToArray());
        var order = await orderService.CreateAsync(request.OrderId, menuItems);

        return Ok(new OrderNumberResponse { Value = order.Number });
    }

    [HttpPost("take-on")]
    public async Task TakeOnAsync([FromBody] TakeOnOrderRequest request)
    {
        await orderService.TakeOnAsync(request.OrderId, request.CookInfo);
    }

    [HttpPost("cook")]
    public async Task CookAsync([FromBody] CookOrderRequest request)
    {
        await orderService.CookAsync(request.OrderId);
    }

    [HttpPost("deliver")]
    public async Task DeliverAsync([FromBody] DeliverOrderRequest request)
    {
        await orderService.DeliverAsync(request.OrderId);
    }
}