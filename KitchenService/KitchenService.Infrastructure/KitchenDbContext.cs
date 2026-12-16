using KitchenService.Infrastructure.Dbos;
using Microsoft.EntityFrameworkCore;

namespace KitchenService.Infrastructure;

public class KitchenDbContext(
    DbContextOptions<KitchenDbContext> options
) : DbContext(options)
{
    public DbSet<OrderDbo> Orders { get; init; }

    public DbSet<QueuedOrderDbo> QueuedOrders { get; init; }
}