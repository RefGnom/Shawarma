using Core.CommonObjects.Results;
using KitchenService.Api.Models.Order;

namespace KitchenApi.Client;

public interface IKitchenApiClient
{
    Task<Result<OrderNumber, HttpResponseMessage>> CreateOrderAsync(CreateOrderRequest createOrderRequest);
}