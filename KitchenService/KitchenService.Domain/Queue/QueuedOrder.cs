namespace KitchenService.Domain.Queue;

public record QueuedOrder(
    Order Order,
    int QueuePosition
);