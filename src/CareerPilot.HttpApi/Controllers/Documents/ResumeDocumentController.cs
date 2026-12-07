using CareerPilot.Dtos.Documents;
using CareerPilot.HttpApi;
using CareerPilot.Permissions;
using CareerPilot.Services.Documents;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.Documents;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix + "/resume-documents")]
public sealed class ResumeDocumentController(
    IResumeDocumentAppService resumeDocumentAppService,
    IResumeParseAppService resumeParseAppService) : CareerPilotController
{
    [HttpPost]
    [Authorize(CareerPilotPermissions.ResumeDocuments.Upload)]
    [RequestSizeLimit(11 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 11 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    public async Task<ResumeDocumentDto> UploadAsync(
        [FromForm] IFormFile file,
        CancellationToken cancellationToken = default)
    {
        await using var stream = file.OpenReadStream();
        return await resumeDocumentAppService.UploadAsync(file.FileName, stream, cancellationToken);
    }

    [HttpGet("mine")]
    [Authorize(CareerPilotPermissions.ResumeDocuments.Read)]
    public Task<IReadOnlyList<ResumeDocumentDto>> GetMineAsync(CancellationToken cancellationToken = default) =>
        resumeDocumentAppService.GetMineAsync(cancellationToken);

    [HttpGet("{id:guid}/download")]
    [Authorize(CareerPilotPermissions.ResumeDocuments.Read)]
    public async Task<IActionResult> DownloadMineAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var document = await resumeDocumentAppService.DownloadMineAsync(id, cancellationToken);
        return File(document.Content, document.ContentType, document.FileName);
    }

    [HttpPost("{documentId:guid}/parse")]
    [Authorize(CareerPilotPermissions.ResumeDocuments.Parse)]
    public Task<ResumeParseDto> RequestParseAsync(Guid documentId, CancellationToken cancellationToken = default) =>
        resumeParseAppService.RequestAsync(documentId, cancellationToken);

    [HttpGet("parses/{parseId:guid}")]
    [Authorize(CareerPilotPermissions.ResumeDocuments.Read)]
    public Task<ResumeParseDto> GetParseAsync(Guid parseId, CancellationToken cancellationToken = default) =>
        resumeParseAppService.GetAsync(parseId, cancellationToken);

    [HttpPut("parses/{parseId:guid}/draft")]
    [Authorize(CareerPilotPermissions.ResumeDocuments.Parse)]
    [RequestSizeLimit(1_048_576)]
    public Task<ResumeParseDto> UpdateParseDraftAsync(
        Guid parseId,
        UpdateResumeParseDraftDto input,
        CancellationToken cancellationToken = default) =>
        resumeParseAppService.UpdateDraftAsync(parseId, input, cancellationToken);

    [HttpPost("parses/{parseId:guid}/approve")]
    [Authorize(CareerPilotPermissions.ResumeDocuments.Parse)]
    public Task<ResumeParseDto> ApproveParseAsync(Guid parseId, CancellationToken cancellationToken = default) =>
        resumeParseAppService.ApproveAsync(parseId, cancellationToken);

    [HttpDelete("{id:guid}")]
    [Authorize(CareerPilotPermissions.ResumeDocuments.Delete)]
    public Task DeleteMineAsync(Guid id, CancellationToken cancellationToken = default) =>
        resumeDocumentAppService.DeleteMineAsync(id, cancellationToken);
}
