namespace KitchenService.Api.Models.Queue;

public record OrdersQueueResponse(
    QueuedOrderResponse[] QueuedOrders
);