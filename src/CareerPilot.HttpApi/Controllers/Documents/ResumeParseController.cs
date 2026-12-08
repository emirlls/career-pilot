using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using CareerPilot.Permissions.Documents;
using CareerPilot.Services.Documents;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace CareerPilot.Controllers.Documents;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class ResumeParseController : CareerPilotController, IResumeParseAppService
{
    private readonly IResumeParseAppService _iResumeParseAppService;

    public ResumeParseController(IResumeParseAppService resumeParseAppService)
    {
        _iResumeParseAppService = resumeParseAppService;
    }

    /// <summary>Queues a new AI parse of the resume; poll the parse for its result.</summary>
    [HttpPost("resume-documents/{resumeDocumentId:guid}/parses")]
    [Authorize(ResumeDocumentPermissions.Parse)]
    public async Task<ResumeParseDto> CreateAsync(Guid resumeDocumentId, CancellationToken cancellationToken = default)
        => await _iResumeParseAppService.CreateAsync(resumeDocumentId, cancellationToken);

    [HttpGet("resume-parses/{id:guid}")]
    [Authorize(ResumeDocumentPermissions.Default)]
    public async Task<ResumeParseDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => await _iResumeParseAppService.GetAsync(id, cancellationToken);

    /// <summary>Every parse version of the resume, newest first.</summary>
    [HttpGet("resume-documents/{resumeDocumentId:guid}/parses")]
    [Authorize(ResumeDocumentPermissions.Default)]
    public async Task<List<ResumeParseSummaryDto>> GetListAsync(Guid resumeDocumentId, CancellationToken cancellationToken = default)
        => await _iResumeParseAppService.GetListAsync(resumeDocumentId, cancellationToken);

    /// <summary>Saves the user's corrections to a completed parse.</summary>
    [HttpPut("resume-parses/{id:guid}/draft")]
    [RequestSizeLimit(ResumeParseConstants.DraftRequestSizeLimitInBytes)]
    [Authorize(ResumeDocumentPermissions.Parse)]
    public async Task<ResumeParseDto> UpdateDraftAsync(
        Guid id,
        ResumeParseDraftUpdateDto input,
        CancellationToken cancellationToken = default)
        => await _iResumeParseAppService.UpdateDraftAsync(id, input, cancellationToken);

    /// <summary>Approves the draft and merges the chosen sections into the profile.</summary>
    [HttpPost("resume-parses/{id:guid}/approve")]
    [Authorize(ResumeDocumentPermissions.Parse)]
    public async Task<ResumeParseDto> ApproveAsync(Guid id, ResumeParseApproveDto input, CancellationToken cancellationToken = default)
        => await _iResumeParseAppService.ApproveAsync(id, input, cancellationToken);
}
