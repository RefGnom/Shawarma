namespace KitchenService.Domain;

public class Order(
    Guid id,
    IReadOnlyCollection<MenuItem> menuItems
)
{
    public Guid Id { get; private init; } = id;
    public IReadOnlyCollection<MenuItem> MenuItems { get; private init; } = menuItems;
    public OrderState State { get; private init; } = OrderState.InQueue;

    public static Order Create(Guid id, MenuItem[] items) => new(id, items);
}