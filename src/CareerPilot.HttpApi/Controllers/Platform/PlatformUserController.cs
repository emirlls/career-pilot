using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.Platform;
using CareerPilot.Permissions.Platform;
using CareerPilot.Services.Platform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Content;

namespace CareerPilot.Controllers.Platform;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class PlatformUserController : CareerPilotController, IPlatformUserAppService
{
    private readonly IPlatformUserAppService _platformUserAppService;

    public PlatformUserController(IPlatformUserAppService platformUserAppService)
    {
        _platformUserAppService = platformUserAppService;
    }

    /// <summary>Every registered user, newest first.</summary>
    [HttpGet("platform/users")]
    [Authorize(PlatformPermissions.Default)]
    public async Task<PagedResultDto<PlatformUserDto>> GetListAsync(
        [FromQuery] PlatformUserListInput input,
        CancellationToken cancellationToken = default)
        => await _platformUserAppService.GetListAsync(input, cancellationToken);

    /// <summary>The user with their companies, resumes and latest applications.</summary>
    [HttpGet("platform/users/{id:guid}")]
    [Authorize(PlatformPermissions.Default)]
    public async Task<PlatformUserDetailDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => await _platformUserAppService.GetAsync(id, cancellationToken);

    /// <summary>Allows or blocks the user's sign-in; blocking also ends their sessions.</summary>
    [HttpPut("platform/users/{id:guid}/activation")]
    [Authorize(PlatformPermissions.Manage)]
    public async Task<PlatformUserDto> SetActivationAsync(
        Guid id,
        PlatformUserActivationDto input,
        CancellationToken cancellationToken = default)
        => await _platformUserAppService.SetActivationAsync(id, input, cancellationToken);

    /// <summary>Erases the user's personal data and closes the account.</summary>
    [HttpDelete("platform/users/{id:guid}")]
    [Authorize(PlatformPermissions.Delete)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => await _platformUserAppService.DeleteAsync(id, cancellationToken);

    /// <summary>Removes the user's profile photo.</summary>
    [HttpDelete("platform/users/{id:guid}/photo")]
    [Authorize(PlatformPermissions.Manage)]
    public async Task RemovePhotoAsync(Guid id, CancellationToken cancellationToken = default)
        => await _platformUserAppService.RemovePhotoAsync(id, cancellationToken);

    /// <summary>Downloads one of a user's resume files.</summary>
    [HttpGet("platform/resume-documents/{resumeId:guid}/file")]
    [Authorize(PlatformPermissions.Default)]
    public async Task<IRemoteStreamContent> GetResumeFileAsync(Guid resumeId, CancellationToken cancellationToken = default)
        => await _platformUserAppService.GetResumeFileAsync(resumeId, cancellationToken);
}
