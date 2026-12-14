using Core.CommonObjects.Results;

namespace OrderService.Domain;

public class Order
{
    private readonly List<MenuItem> items = [];

    public required Guid Id { get; init; }
    public required ClientInfo Client { get; init; }
    public State State { get; private set; }
    public IReadOnlyCollection<MenuItem> Items => items;
    public decimal Cost => Items.Sum(i => i.Cost);

    private Order() { }

    public void AddMenuItem(MenuItem menuItem)
    {
        items.Add(menuItem);
    }

    public Result<string> Approve()
    {
        if (State != State.InProgress)
        {
            return "пошёл вон";
        }

        State = State.Approved;
        return Result<string>.Ok();
    }

    public Result<OrderPaidCommand, string> Pay(decimal paidAmount)
    {
        if (State != State.Approved)
        {
            return "деньги не приму";
        }

        if (paidAmount < Cost)
        {
            return "дай ещё деняк";
        }

        State = State.Paid;
        return new OrderPaidCommand(Id);
    }

    public static Order Create(Guid id, State state, ClientInfo client, MenuItem[] items)
    {
        var order = new Order
        {
            Id = id,
            State = state,
            Client = client,
        };
        order.items.AddRange(items);
        return order;
    }

    public static Order CreateEmpty(ClientInfo client)
        => new()
        {
            Id = Guid.NewGuid(),
            Client = client,
            State = State.InProgress,
        };
}