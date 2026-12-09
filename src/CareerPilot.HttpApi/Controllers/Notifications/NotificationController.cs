using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Notifications;
using CareerPilot.Services.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace CareerPilot.Controllers.Notifications;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class NotificationController : CareerPilotController, INotificationAppService
{
    private readonly INotificationAppService _notificationAppService;

    public NotificationController(INotificationAppService notificationAppService)
    {
        _notificationAppService = notificationAppService;
    }

    /// <summary>The current user's notifications about finished AI work, newest first.</summary>
    [HttpGet("notifications")]
    public async Task<ListResultDto<NotificationDto>> GetListAsync(CancellationToken cancellationToken = default)
        => await _notificationAppService.GetListAsync(cancellationToken);

    [HttpGet("notifications/unread-count")]
    public async Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default)
        => await _notificationAppService.GetUnreadCountAsync(cancellationToken);

    [HttpPost("notifications/{id:guid}/read")]
    public async Task MarkReadAsync(Guid id, CancellationToken cancellationToken = default)
        => await _notificationAppService.MarkReadAsync(id, cancellationToken);

    [HttpPost("notifications/read-all")]
    public async Task MarkAllReadAsync(CancellationToken cancellationToken = default)
        => await _notificationAppService.MarkAllReadAsync(cancellationToken);
}
