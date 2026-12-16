using KitchenService.Domain;
using KitchenService.Infrastructure.Dbos;

namespace KitchenService.Infrastructure.Converters;

public static class OrderConverter
{
    public static Order ToDomain(this OrderDbo dbo)
        => new(dbo.Id, [], dbo.Number, dbo.State, null);
}