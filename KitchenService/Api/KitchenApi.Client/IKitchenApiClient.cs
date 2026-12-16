using Core.CommonObjects.Results;
using KitchenService.Api.Models.Order;

namespace KitchenApi.Client;

public interface IKitchenApiClient
{
    Task<Result<OrderNumberResponse, HttpResponseMessage>> CreateOrderAsync(CreateOrderRequest createOrderRequest);
}