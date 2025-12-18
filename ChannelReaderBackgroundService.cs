using Microsoft.AspNetCore.Mvc;

public class ChannelReaderBackgroundService<T>(IServiceProvider sp,
    ILogger<ChannelReaderBackgroundService<T>> logger) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Task.Factory.StartNew(async () =>
        {
            await using var scope = sp.CreateAsyncScope();
            var consumer = scope.ServiceProvider.GetRequiredService<ChannelConsumer<T>>();
            var message = await consumer.ConsumeAsync();
            logger.LogInformation("{Message}", message);
        }, TaskCreationOptions.LongRunning);

        return Task.CompletedTask;
    }
}