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
public class CompanyPhotoController : CareerPilotController, ICompanyPhotoAppService
{
    private readonly ICompanyPhotoAppService _companyPhotoAppService;

    public CompanyPhotoController(ICompanyPhotoAppService companyPhotoAppService)
    {
        _companyPhotoAppService = companyPhotoAppService;
    }

    /// <summary>Sets the selected company's logo (owners only) from multipart form field <c>file</c>.</summary>
    [HttpPost("company/photo")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ProfilePhotoConstants.RequestSizeLimitInBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = ProfilePhotoConstants.RequestSizeLimitInBytes)]
    public async Task SetAsync([FromForm] ProfilePhotoUploadDto input, CancellationToken cancellationToken = default)
        => await _companyPhotoAppService.SetAsync(input, cancellationToken);

    /// <summary>Removes the selected company's logo (owners only).</summary>
    [HttpDelete("company/photo")]
    public async Task DeleteAsync(CancellationToken cancellationToken = default)
        => await _companyPhotoAppService.DeleteAsync(cancellationToken);
}
