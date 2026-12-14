using KitchenService.Domain;

namespace KitchenService.Application;

public interface IMenuService
{
    Task<MenuItem[]> SelectAsync(string[] namedIds);
}