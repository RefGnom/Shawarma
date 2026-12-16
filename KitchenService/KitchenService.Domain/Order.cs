namespace KitchenService.Domain;

public class Order(
    Guid id,
    IReadOnlyCollection<MenuItem> menuItems,
    string number,
    OrderState state,
    string? cookInfo
)
{
    public Guid Id { get; private init; } = id;
    public string Number { get; private init; } = number;
    public IReadOnlyCollection<MenuItem> MenuItems { get; private init; } = menuItems;
    public OrderState State { get; private set; } = state;
    public string? CookInfo { get; private set; } = cookInfo;

    public static Order Create(Guid id, MenuItem[] items, string number) => new(
        id,
        items,
        number,
        OrderState.InQueue,
        null
    );

    public void TakeOn(string cookInfo)
    {
        if (State != OrderState.InQueue)
        {
            throw new InvalidOperationException($"Статус заказа не {OrderState.InQueue}");
        }

        CookInfo = cookInfo;
        State = OrderState.InProgress;
    }

    public void Cook()
    {
        if (State != OrderState.InProgress)
        {
            throw new InvalidOperationException($"Статус заказа не {OrderState.InProgress}");
        }

        State = OrderState.Done;
    }

    public void Deliver()
    {
        if (State != OrderState.Done)
        {
            throw new InvalidOperationException($"Статус заказа не {OrderState.Done}");
        }

        State = OrderState.Received;
    }
}