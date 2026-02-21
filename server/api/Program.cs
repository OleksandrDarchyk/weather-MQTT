using Microsoft.EntityFrameworkCore;
using Mqtt.Controllers;
using server;
using StateleSSE.AspNetCore;
using StateleSSE.AspNetCore.EfRealtime;
using StateleSSE.AspNetCore.GroupRealtime;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMqttControllers();
builder.Services.AddControllers();

// SSE + Live Queries
builder.Services.AddInMemorySseBackplane();
builder.Services.AddEfRealtime();
builder.Services.AddGroupRealtime();

// Swagger (NSwag)
builder.Services.AddOpenApiDocument();

builder.Services.AddDbContext<MyDbContext>((sp, options) =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("Db"));
    options.AddEfRealtimeInterceptor(sp);
});

var app = builder.Build();

// Swagger UI endpoints
app.UseOpenApi();
app.UseSwaggerUi();

app.MapControllers();

// MQTT connect (не даємо програмі впасти, якщо брокер недоступний)
var mqtt = app.Services.GetRequiredService<IMqttClientService>();
try
{
    await mqtt.ConnectAsync("broker.hivemq.com", 1883);
}
catch (Exception ex)
{
    app.Logger.LogWarning(ex, "MQTT connect failed. API is running without MQTT for now.");
}

app.Run();