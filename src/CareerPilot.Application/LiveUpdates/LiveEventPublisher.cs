using System;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus;
using Volo.Abp.Uow;

namespace CareerPilot.LiveUpdates;

/// <summary>
/// Tells the user's open connections once the result is committed, so a browser reloading on the event never reads
/// the old state.
/// </summary>
public class LiveEventPublisher : ILocalEventHandler<WorkFinishedEto>, ILocalEventHandler<WorkProgressedEto>, ITransientDependency
{
    private readonly LiveEventHub _liveEventHub;
    private readonly IUnitOfWorkManager _unitOfWorkManager;

    public LiveEventPublisher(LiveEventHub liveEventHub, IUnitOfWorkManager unitOfWorkManager)
    {
        _liveEventHub = liveEventHub;
        _unitOfWorkManager = unitOfWorkManager;
    }

    public Task HandleEventAsync(WorkFinishedEto eventData)
    {
        return PublishAfterCommitAsync(eventData.UserId, new LiveEventDto(
            eventData.Kind, eventData.SubjectId, eventData.Subject, eventData.Succeeded, eventData.FailureCode, eventData.TenantId,
            InProgress: false));
    }

    public Task HandleEventAsync(WorkProgressedEto eventData)
    {
        return PublishAfterCommitAsync(eventData.UserId, new LiveEventDto(
            eventData.Kind, eventData.SubjectId, eventData.Subject, Succeeded: true, FailureCode: null, eventData.TenantId,
            InProgress: true));
    }

    private Task PublishAfterCommitAsync(Guid userId, LiveEventDto liveEvent)
    {
        var unitOfWork = _unitOfWorkManager.Current;
        if (unitOfWork is null)
        {
            _liveEventHub.Publish(userId, liveEvent);
            return Task.CompletedTask;
        }

        unitOfWork.OnCompleted(() =>
        {
            _liveEventHub.Publish(userId, liveEvent);
            return Task.CompletedTask;
        });
        return Task.CompletedTask;
    }
}
