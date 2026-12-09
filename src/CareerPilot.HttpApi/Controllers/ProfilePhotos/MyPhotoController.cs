using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.ProfilePhotos;
using CareerPilot.Services.ProfilePhotos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.ProfilePhotos;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class MyPhotoController : CareerPilotController, IMyPhotoAppService
{
    private readonly IMyPhotoAppService _myPhotoAppService;

    public MyPhotoController(IMyPhotoAppService myPhotoAppService)
    {
        _myPhotoAppService = myPhotoAppService;
    }

    /// <summary>Sets the current user's photo (JPEG, PNG or WebP, max 512 KB) from multipart form field <c>file</c>.</summary>
    [HttpPost("my-account/photo")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ProfilePhotoConstants.RequestSizeLimitInBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = ProfilePhotoConstants.RequestSizeLimitInBytes)]
    public async Task SetAsync([FromForm] ProfilePhotoUploadDto input, CancellationToken cancellationToken = default)
        => await _myPhotoAppService.SetAsync(input, cancellationToken);

    /// <summary>Removes the current user's photo.</summary>
    [HttpDelete("my-account/photo")]
    public async Task DeleteAsync(CancellationToken cancellationToken = default)
        => await _myPhotoAppService.DeleteAsync(cancellationToken);
}
