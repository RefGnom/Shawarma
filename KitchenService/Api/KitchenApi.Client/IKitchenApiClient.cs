using Core.CommonObjects.Results;
using KitchenService.Api.Models.Order;

namespace KitchenApi.Client;

public interface IKitchenApiClient
{
    Task<Result<HttpResponseMessage>> CreateOrderAsync(CreateOrderRequest createOrderRequest);
}