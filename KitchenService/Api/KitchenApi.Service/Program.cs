using KitchenService.Application;
using KitchenService.Application.Repositories;
using KitchenService.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
   .AddOpenApi()
   .AddScoped<IMenuService, MenuService>()
   .AddScoped<IOrderService, OrderService>()
   .AddScoped<IQueueService, QueueService>()
   .AddScoped<IOrderRepository, OrderRepository>()
   .AddScoped<IQueueRepository, QueueRepository>()
   .AddDbContext<KitchenDbContext>(options =>
        options.UseNpgsql("Host=localhost;Port=5433;Database=orders;Username=admin;Password=admin")
    )
   .AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

app.Run();