using System.Net.Http.Json;
using Core.CommonObjects.Results;
using KitchenService.Api.Models.Order;

namespace KitchenApi.Client;

public class KitchenApiClient : IKitchenApiClient
{
    private const string host = "http://localhost:5081";

    public async Task<Result<OrderNumberResponse, HttpResponseMessage>> CreateOrderAsync(
        CreateOrderRequest createOrderRequest
    )
    {
        using var client = new HttpClient();
        client.BaseAddress = new Uri(host);

        var httpRequest = new HttpRequestMessage(HttpMethod.Post, "api/orders");
        httpRequest.Content = JsonContent.Create(createOrderRequest);

        using var response = await client.SendAsync(httpRequest);
        if (!response.IsSuccessStatusCode)
        {
            return response;
        }

        var orderNumber = await response.Content.ReadFromJsonAsync<OrderNumberResponse>();
        if (orderNumber != null)
        {
            return orderNumber;
        }

        return response;
    }
}