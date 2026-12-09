using System;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.AiServices;

/// <summary>
/// The local chat model answers one request at a time. Jobs that use it enter this gate first, so a job waits here
/// (still pending) instead of waiting inside the model's queue, where the wait would count against its timeout.
/// Assumes one API instance; embedding calls do not pass through it.
/// </summary>
public sealed class LocalModelGate : ISingletonDependency
{
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public async Task<IAsyncDisposable> EnterAsync(CancellationToken cancellationToken = default)
    {
        await _semaphore.WaitAsync(cancellationToken);
        return new Slot(_semaphore);
    }

    private sealed class Slot : IAsyncDisposable
    {
        private SemaphoreSlim? _semaphore;

        public Slot(SemaphoreSlim semaphore)
        {
            _semaphore = semaphore;
        }

        public ValueTask DisposeAsync()
        {
            Interlocked.Exchange(ref _semaphore, null)?.Release();
            return ValueTask.CompletedTask;
        }
    }
}
