using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Processors;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.BackgroundWorkers;
using Volo.Abp.DistributedLocking;
using Volo.Abp.Threading;

namespace CareerPilot.Workers;

/// <summary>
/// Drains the company resume queues one item at a time: analysis first (a recruiter waits for the draft), then
/// search indexing. A distributed lock keeps the work on one instance.
/// </summary>
public class CandidateProcessingWorker : AsyncPeriodicBackgroundWorkerBase
{
    public CandidateProcessingWorker(AbpAsyncTimer timer, IServiceScopeFactory serviceScopeFactory)
        : base(timer, serviceScopeFactory)
    {
        Timer.Period = TalentConstants.WorkerPeriodMilliseconds;
    }

    protected override async Task DoWorkAsync(PeriodicBackgroundWorkerContext workerContext)
    {
        var services = workerContext.ServiceProvider;

        await using var handle = await services.GetRequiredService<IAbpDistributedLock>().TryAcquireAsync(TalentConstants.WorkerLockName);
        if (handle is null)
        {
            return;
        }

        var parser = services.GetRequiredService<CandidateResumeProcessor>();
        var indexer = services.GetRequiredService<CandidateIndexProcessor>();
        for (var processed = 0; processed < TalentConstants.WorkerBatchSize; processed++)
        {
            if (!await parser.ProcessNextAsync(workerContext.CancellationToken)
                && !await indexer.ProcessNextAsync(workerContext.CancellationToken))
            {
                return;
            }
        }
    }
}
