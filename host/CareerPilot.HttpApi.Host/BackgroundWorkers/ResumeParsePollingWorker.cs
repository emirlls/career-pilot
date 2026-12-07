using CareerPilot.AI;

namespace CareerPilot.BackgroundWorkers;

public sealed class ResumeParsePollingWorker(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<ResumeParsePollingWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var serviceScope = serviceScopeFactory.CreateScope();
                var processor = serviceScope.ServiceProvider.GetRequiredService<IResumeParseProcessor>();
                var processedParse = await processor.ProcessNextAsync(stoppingToken);
                if (!processedParse)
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
                logger.LogError(exception, "Resume parsing worker failed. It will retry after a short delay.");
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}
