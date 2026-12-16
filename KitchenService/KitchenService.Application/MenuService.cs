using KitchenService.Domain;

namespace KitchenService.Application;

public class MenuService : IMenuService
{
    private readonly MenuItem[] menuItems =
    [
        new()
        {
            NamedId = "shawarma-classic",
            Ingredients = [],
            Recipe = new Recipe
            {
                Description = "Возьми да приготовь",
            },
        },
    ];

    public Task<MenuItem[]> SelectAsync(string[] namedIds)
    {
        return Task.FromResult(menuItems.IntersectBy(namedIds, mi => mi.NamedId).ToArray());
    }
}