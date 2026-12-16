using KitchenService.Api.Models.Order;

namespace KitchenService.Api.Models.Queue;

public record QueuedOrderResponse(
    string OrderNumber,
    OrderStateResponse OrderStateResponse,
    int QueuePosition
);