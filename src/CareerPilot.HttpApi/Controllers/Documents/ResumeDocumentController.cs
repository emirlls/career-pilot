using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using CareerPilot.Permissions.Documents;
using CareerPilot.Services.Documents;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Content;

namespace CareerPilot.Controllers.Documents;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class ResumeDocumentController : CareerPilotController, IResumeDocumentAppService
{
    private readonly IResumeDocumentAppService _iResumeDocumentAppService;

    public ResumeDocumentController(IResumeDocumentAppService resumeDocumentAppService)
    {
        _iResumeDocumentAppService = resumeDocumentAppService;
    }

    /// <summary>Uploads a resume (PDF or DOCX, max 10 MB) as multipart form field <c>file</c>.</summary>
    [HttpPost("resume-documents")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ResumeDocumentConstants.RequestSizeLimitInBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = ResumeDocumentConstants.RequestSizeLimitInBytes)]
    [Authorize(ResumeDocumentPermissions.Upload)]
    public async Task<ResumeDocumentDto> UploadAsync([FromForm] ResumeDocumentUploadDto input, CancellationToken cancellationToken = default)
        => await _iResumeDocumentAppService.UploadAsync(input, cancellationToken);

    /// <summary>The current user's resumes, newest first.</summary>
    [HttpGet("resume-documents")]
    [Authorize(ResumeDocumentPermissions.Default)]
    public async Task<PagedResultDto<ResumeDocumentDto>> GetListAsync(
        [FromQuery] ResumeDocumentListInput input,
        CancellationToken cancellationToken = default)
        => await _iResumeDocumentAppService.GetListAsync(input, cancellationToken);

    [HttpGet("resume-documents/{id:guid}")]
    [Authorize(ResumeDocumentPermissions.Default)]
    public async Task<ResumeDocumentDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => await _iResumeDocumentAppService.GetAsync(id, cancellationToken);

    /// <summary>Downloads the original file.</summary>
    [HttpGet("resume-documents/{id:guid}/file")]
    [Authorize(ResumeDocumentPermissions.Default)]
    public async Task<IRemoteStreamContent> GetFileAsync(Guid id, CancellationToken cancellationToken = default)
        => await _iResumeDocumentAppService.GetFileAsync(id, cancellationToken);

    /// <summary>Makes the resume the default one; the first upload is the default until another is chosen.</summary>
    [HttpPost("resume-documents/{id:guid}/default")]
    [Authorize(ResumeDocumentPermissions.Upload)]
    public async Task<ResumeDocumentDto> SetDefaultAsync(Guid id, CancellationToken cancellationToken = default)
        => await _iResumeDocumentAppService.SetDefaultAsync(id, cancellationToken);

    /// <summary>Deletes the resume together with its parses and stored files.</summary>
    [HttpDelete("resume-documents/{id:guid}")]
    [Authorize(ResumeDocumentPermissions.Delete)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => await _iResumeDocumentAppService.DeleteAsync(id, cancellationToken);
}
