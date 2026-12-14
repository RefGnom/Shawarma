using Microsoft.EntityFrameworkCore;
using OrderService.Application;
using OrderService.Application.Repositories;
using OrderService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi()
   .AddScoped<IMenuService, MenuService>()
   .AddScoped<IOrderService, OrderService.Application.OrderService>()
   .AddScoped<IOrderRepository, OrderRepository>()
   .AddDbContext<OrdersDbContext>(options =>
        options.UseNpgsql("Host=localhost;Port=5433;Database=orders;Username=admin;Password=admin")
    )
   .AddSwaggerGen()
   .AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => { options.SwaggerEndpoint("/openapi/v1.json", "OrderService API v1"); });
}

app.MapControllers();

app.Run();