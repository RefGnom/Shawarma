using Microsoft.EntityFrameworkCore;
using OrderService.Infrastructure.Dbos;

namespace OrderService.Infrastructure;

public class OrdersDbContext(
    DbContextOptions<OrdersDbContext> options
) : DbContext(options)
{
    public DbSet<OrderDbo> Orders { get; init; }
    public DbSet<OrderItemDbo> OrderItems { get; init; }
    public DbSet<ClientInfoToOrderLinkDbo> ClientInfoToOrderLinks { get; init; }

    public DbSet<ClientInfoDbo> ClientInfos { get; init; }
    public DbSet<MenuItemDbo> MenuItemDbos { get; init; }
}