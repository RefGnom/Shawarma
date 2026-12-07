using OrderService.Domain;

namespace OrderService.Application;

public class MenuService : IMenuService
{
    private readonly MenuItem[] menuItems =
    [
        new("shawarma-classic", "Классическая шаурма", 250),
    ];

    public Task<MenuItem[]> GetAvailableAsync() => Task.FromResult(menuItems);

    public Task<MenuItem?> FindAsync(string namedId)
    {
        return Task.FromResult(menuItems.SingleOrDefault(mi => mi.NamedId == namedId));
    }
}