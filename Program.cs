using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddSingleton<EventBus>();
services.AddScoped<ChannelProducer<HelloMessage>>();
services.AddScoped<ChannelConsumer<HelloMessage>>();
services.AddHostedService<ChannelReaderBackgroundService<HelloMessage>>();
services.AddLogging(builder =>
{
    builder.AddSimpleConsole();
});
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapPost("/produce", async (
    [FromServices] ChannelProducer<HelloMessage> channelProducer,
    [FromBody] HelloMessage message) =>
    await channelProducer.WriteAsync(message));

await app.RunAsync();