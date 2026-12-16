using KitchenApi.Client;
using Microsoft.EntityFrameworkCore;
using OrderService.Application;
using OrderService.Application.Clients;
using OrderService.Application.Repositories;
using OrderService.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi()
   .AddScoped<IMenuService, MenuService>()
   .AddScoped<IOrderService, OrderService.Application.OrderService>()
   .AddScoped<IOrderRepository, OrderRepository>()
   .AddScoped<IKitchenApiClient, KitchenApiClient>()
   .AddScoped<IKitchenClient, KitchenClient>()
   .AddDbContext<OrdersDbContext>(options =>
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