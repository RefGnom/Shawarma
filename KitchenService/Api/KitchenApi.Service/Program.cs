using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
   .AddOpenApi()
   .AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

app.Run();