namespace KitchenService.Domain;

public class MenuItem
{
    public required string NamedId { get; init; }
    public required Ingredient[] Ingredients { get; init; }
    public required Recipe Recipe { get; init; }
}