using OrderService.Domain;

namespace OrderService.Application;

public interface IMenuService
{
    Task<MenuItem[]> GetAvailableAsync();
    Task<MenuItem?> FindAsync(string namedId);
}