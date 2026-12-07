using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Processors;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.DistributedLocking;
using Volo.Abp.Threading;

namespace CareerPilot.Workers;

/// <summary>
/// Drains the ResumeParse queue one item at a time, so the CPU-bound local model is never asked for more than it can run.
/// A distributed lock makes sure only one instance does the work when the API is scaled out.
/// </summary>
public class ResumeParseProcessingWorker : AsyncPeriodicBackgroundWorkerBase
{
    public ResumeParseProcessingWorker(AbpAsyncTimer timer, IServiceScopeFactory serviceScopeFactory)
        : base(timer, serviceScopeFactory)
    {
        Timer.Period = ResumeParseConstants.WorkerPeriodMilliseconds;
    }

    protected override async Task DoWorkAsync(PeriodicBackgroundWorkerContext workerContext)
    {
        var services = workerContext.ServiceProvider;

        await using var handle = await services.GetRequiredService<IAbpDistributedLock>().TryAcquireAsync(ResumeParseConstants.WorkerLockName);
        if (handle is null)
        {
            return;
        }

        var processor = services.GetRequiredService<ResumeParseProcessor>();
        for (var processed = 0; processed < ResumeParseConstants.WorkerBatchSize; processed++)
        {
            if (!await processor.ProcessNextAsync(workerContext.CancellationToken))
            {
                return;
            }
        }
    }
}
