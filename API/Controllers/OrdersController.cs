using Microsoft.AspNetCore.Mvc;
using OrderService.Api.Models.Menu;
using OrderService.Api.Models.Order;
using OrderService.Application;
using OrderService.Domain;

namespace OrderService.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdersController(
    IOrderService orderService,
    IMenuService menuService
) : ControllerBase
{
    [HttpPost]
    public async Task<Guid> CreateOrderAsync([FromBody] ClientInfoRequest clientInfo)
    {
        var orderId = await orderService.CreateOrderAsync(new ClientInfo(clientInfo.ClientName));
        return orderId;
    }

    [HttpPatch("items")]
    public async Task<IActionResult> AddMenuItemAsync([FromBody] AddMenuItemRequest request)
    {
        var menuItem = await menuService.FindAsync(request.NamedId);
        if (menuItem is null)
        {
            return BadRequest($"Позиция меню {request.NamedId} не существует");
        }

        await orderService.AddMenuItemAsync(request.OrderId, menuItem);
        return Ok();
    }

    [HttpPatch("pay")]
    public async Task PayOrderAsync([FromBody] PayOrderRequest request)
    {
        await orderService.PayOrderAsync(request.OrderId, request.PayAmount);
    }
}