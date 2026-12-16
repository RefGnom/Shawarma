using KitchenService.Api.Models.Order;
using KitchenService.Api.Models.Queue;
using KitchenService.Domain;
using KitchenService.Domain.Queue;

namespace KitchenService.Api.Converters;

public static class QueueConverter
{
    public static OrdersQueueResponse MapToResponse(this OrdersQueue ordersQueue)
    {
        return new OrdersQueueResponse(
            ordersQueue.QueuedOrders
               .Select(qo => qo.MapToResponse())
               .ToArray()
        );
    }

    public static QueuedOrderResponse MapToResponse(this QueuedOrder queuedOrder)
    {
        return new QueuedOrderResponse(
            queuedOrder.Order.Number,
            queuedOrder.Order.State switch
            {
                OrderState.InQueue => OrderStateResponse.InQueue,
                OrderState.InProgress => OrderStateResponse.InProgress,
                OrderState.Done => OrderStateResponse.Done,
                OrderState.Received => OrderStateResponse.Received,
                _ => throw new Exception("Unknown order state"),
            },
            queuedOrder.QueuePosition
        );
    }
}