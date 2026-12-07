using Microsoft.AspNetCore.Mvc;
using OrderService.Api.Models.Menu;
using OrderService.Application;

namespace OrderService.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MenuController(
    IMenuService menuService
) : ControllerBase
{
    [HttpGet]
    public async Task<MenuItemResponse[]> GetAvailableMenuItemsAsync()
    {
        var menuItems = await menuService.GetAvailableAsync();
        return menuItems.Select(mi => new MenuItemResponse { NamedId = mi.NamedId, Name = mi.Name, Cost = mi.Cost })
           .ToArray();
    }
}