namespace OrderService.Api.Models.Menu;

public class AddMenuItemRequest
{
    public required Guid OrderId { get; init; }
    public required string NamedId { get; init; }
}