using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Services.ProfilePhotos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Content;

namespace CareerPilot.Controllers.ProfilePhotos;

/// <summary>
/// Public photo reads for image tags, which send no token. A missing photo answers 404 so the client shows initials;
/// both answers are cached briefly so lists with many faces do not ask again on every render.
/// The bytes are user supplied, so the type is never left for the browser to guess.
/// </summary>
[AllowAnonymous]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class PhotoController : CareerPilotController
{
    private static readonly string CacheControl = $"public, max-age={ProfilePhotoConstants.CacheMaxAgeSeconds}";

    private readonly IPhotoAppService _photoAppService;

    public PhotoController(IPhotoAppService photoAppService)
    {
        _photoAppService = photoAppService;
    }

    [HttpGet("photos/users/{userId:guid}")]
    public async Task<IActionResult> GetUserAsync(Guid userId, CancellationToken cancellationToken = default)
        => ToResult(await _photoAppService.GetUserAsync(userId, cancellationToken));

    [HttpGet("photos/companies/{tenantId:guid}")]
    public async Task<IActionResult> GetCompanyAsync(Guid tenantId, CancellationToken cancellationToken = default)
        => ToResult(await _photoAppService.GetCompanyAsync(tenantId, cancellationToken));

    private IActionResult ToResult(IRemoteStreamContent? photo)
    {
        Response.Headers.CacheControl = CacheControl;
        // The bytes come from users: never let a browser read them as anything but the image type set here.
        Response.Headers.XContentTypeOptions = "nosniff";
        return photo is null ? NotFound() : File(photo.GetStream(), photo.ContentType);
    }
}
