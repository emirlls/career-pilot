using CareerPilot.AI;

namespace CareerPilot.BackgroundWorkers;

public sealed class AiTaskPollingWorker(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<AiTaskPollingWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var serviceScope = serviceScopeFactory.CreateScope();
                var processor = serviceScope.ServiceProvider.GetRequiredService<IAiTaskProcessor>();
                var processedTask = await processor.ProcessNextAsync(stoppingToken);
                if (!processedTask)
                {
                    await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "AI task worker failed. It will retry after a short delay.");
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}
