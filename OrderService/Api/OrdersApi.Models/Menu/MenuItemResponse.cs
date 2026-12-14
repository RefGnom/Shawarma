namespace OrderService.Api.Models.Menu;

public class MenuItemResponse
{
    public required string NamedId { get; set; }
    public required string Name { get; init; }
    public required decimal Cost { get; init; }
}