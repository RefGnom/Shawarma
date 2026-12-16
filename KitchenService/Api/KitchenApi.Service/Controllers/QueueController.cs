using KitchenService.Api.Converters;
using KitchenService.Application;
using Microsoft.AspNetCore.Mvc;

namespace KitchenService.Api.Controllers;

[Route("api/queue")]
[ApiController]
public class QueueController(
    IQueueService queueService
) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetQueueAsync()
    {
        var ordersQueue = await queueService.GetQueueAsync();
        return Ok(ordersQueue.MapToResponse());
    }
}