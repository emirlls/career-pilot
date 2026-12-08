using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Candidates;
using CareerPilot.Dtos.Documents;
using CareerPilot.Permissions.Candidates;
using CareerPilot.Services.Candidates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Content;

namespace CareerPilot.Controllers.Candidates;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class CandidateResumeController : CareerPilotController, ICandidateResumeAppService
{
    private readonly ICandidateResumeAppService _candidateResumeAppService;

    public CandidateResumeController(ICandidateResumeAppService candidateResumeAppService)
    {
        _candidateResumeAppService = candidateResumeAppService;
    }

    /// <summary>Uploads a new resume version (PDF or DOCX, max 10 MB) as multipart form field <c>file</c>; its analysis is queued.</summary>
    [HttpPost("candidates/{candidateId:guid}/resumes")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ResumeDocumentConstants.RequestSizeLimitInBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = ResumeDocumentConstants.RequestSizeLimitInBytes)]
    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateResumeDto> UploadAsync(
        Guid candidateId,
        [FromForm] ResumeDocumentUploadDto input,
        CancellationToken cancellationToken = default)
        => await _candidateResumeAppService.UploadAsync(candidateId, input, cancellationToken);

    /// <summary>All versions, newest first.</summary>
    [HttpGet("candidates/{candidateId:guid}/resumes")]
    [Authorize(CandidatePermissions.Default)]
    public async Task<List<CandidateResumeDto>> GetListAsync(Guid candidateId, CancellationToken cancellationToken = default)
        => await _candidateResumeAppService.GetListAsync(candidateId, cancellationToken);

    /// <summary>One version with its draft and extracted text.</summary>
    [HttpGet("candidates/{candidateId:guid}/resumes/{id:guid}")]
    [Authorize(CandidatePermissions.Default)]
    public async Task<CandidateResumeDto> GetAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default)
        => await _candidateResumeAppService.GetAsync(candidateId, id, cancellationToken);

    /// <summary>Downloads the original file; the download is recorded in the audit trail.</summary>
    [HttpGet("candidates/{candidateId:guid}/resumes/{id:guid}/file")]
    [Authorize(CandidatePermissions.Default)]
    public async Task<IRemoteStreamContent> GetFileAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default)
        => await _candidateResumeAppService.GetFileAsync(candidateId, id, cancellationToken);

    [HttpPut("candidates/{candidateId:guid}/resumes/{id:guid}/draft")]
    [RequestSizeLimit(ResumeParseConstants.DraftRequestSizeLimitInBytes)]
    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateResumeDto> UpdateDraftAsync(
        Guid candidateId,
        Guid id,
        ResumeParseDraftUpdateDto input,
        CancellationToken cancellationToken = default)
        => await _candidateResumeAppService.UpdateDraftAsync(candidateId, id, input, cancellationToken);

    /// <summary>Approves the reviewed draft; the newest approved version is the one search uses.</summary>
    [HttpPost("candidates/{candidateId:guid}/resumes/{id:guid}/approve")]
    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateResumeDto> ApproveAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default)
        => await _candidateResumeAppService.ApproveAsync(candidateId, id, cancellationToken);

    [HttpPost("candidates/{candidateId:guid}/resumes/{id:guid}/retry-analysis")]
    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateResumeDto> RetryAnalysisAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default)
        => await _candidateResumeAppService.RetryAnalysisAsync(candidateId, id, cancellationToken);

    [HttpPost("candidates/{candidateId:guid}/resumes/{id:guid}/reindex")]
    [Authorize(CandidatePermissions.Manage)]
    public async Task<CandidateResumeDto> ReindexAsync(Guid candidateId, Guid id, CancellationToken cancellationToken = default)
        => await _candidateResumeAppService.ReindexAsync(candidateId, id, cancellationToken);
}
