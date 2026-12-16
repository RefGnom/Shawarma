namespace KitchenService.Domain.Queue;

public record OrdersQueue(
    QueuedOrder[] QueuedOrders
);