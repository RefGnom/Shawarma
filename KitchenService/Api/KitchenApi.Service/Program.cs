var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi()
   .AddSwaggerGen()
   .AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => { options.SwaggerEndpoint("/openapi/v1.json", "KitchenService API v1"); });
}

app.MapControllers();

app.Run();