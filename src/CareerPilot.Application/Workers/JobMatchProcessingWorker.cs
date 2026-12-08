using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Processors;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.DistributedLocking;
using Volo.Abp.Threading;

namespace CareerPilot.Workers;

/// <summary>
/// Drains the JobMatch queue one item at a time; embedding calls share the single local runtime with the other
/// AI work. A distributed lock makes sure only one instance does the work when the API is scaled out.
/// </summary>
public class JobMatchProcessingWorker : AsyncPeriodicBackgroundWorkerBase
{
    public JobMatchProcessingWorker(AbpAsyncTimer timer, IServiceScopeFactory serviceScopeFactory)
        : base(timer, serviceScopeFactory)
    {
        Timer.Period = JobMatchConstants.WorkerPeriodMilliseconds;
    }

    protected override async Task DoWorkAsync(PeriodicBackgroundWorkerContext workerContext)
    {
        var services = workerContext.ServiceProvider;

        await using var handle = await services.GetRequiredService<IAbpDistributedLock>().TryAcquireAsync(JobMatchConstants.WorkerLockName);
        if (handle is null)
        {
            return;
        }

        var processor = services.GetRequiredService<JobMatchProcessor>();
        for (var processed = 0; processed < JobMatchConstants.WorkerBatchSize; processed++)
        {
            if (!await processor.ProcessNextAsync(workerContext.CancellationToken))
            {
                return;
            }
        }
    }
}
