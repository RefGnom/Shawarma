using System.Net.Http.Json;
using Core.CommonObjects.Results;
using KitchenService.Api.Models.Order;

namespace KitchenApi.Client;

public class KitchenApiClient : IKitchenApiClient
{
    private const string host = "http://localhost:5081";

    public async Task<Result<HttpResponseMessage>> CreateOrderAsync(CreateOrderRequest createOrderRequest)
    {
        using var client = new HttpClient();
        client.BaseAddress = new Uri(host);

        var httpRequest = new HttpRequestMessage(HttpMethod.Post, "api/orders");
        httpRequest.Content = JsonContent.Create(createOrderRequest);

        using var response = await client.SendAsync(httpRequest);
        return response.IsSuccessStatusCode
            ? Result<HttpResponseMessage>.Ok()
            : response;
    }
}