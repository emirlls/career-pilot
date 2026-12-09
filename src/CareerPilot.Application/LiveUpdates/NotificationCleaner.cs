using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Repositories.Notifications;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Timing;

namespace CareerPilot.LiveUpdates;

/// <summary>Removes notifications older than <see cref="NotificationConstants.RetentionDays"/>.</summary>
public class NotificationCleaner : ITransientDependency
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IClock _clock;

    public NotificationCleaner(INotificationRepository notificationRepository, IClock clock)
    {
        _notificationRepository = notificationRepository;
        _clock = clock;
    }

    public async Task<int> DeleteExpiredAsync(CancellationToken cancellationToken = default)
    {
        return await _notificationRepository.DeleteOlderThanAsync(_clock.Now.AddDays(-NotificationConstants.RetentionDays), cancellationToken);
    }
}
