using System;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Dtos.InterviewPractices;
using CareerPilot.Permissions.InterviewPractices;
using CareerPilot.Services.InterviewPractices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace CareerPilot.Controllers.InterviewPractices;

[Authorize]
[RemoteService(Name = CareerPilotRemoteServiceConsts.RemoteServiceName)]
[Area(CareerPilotRemoteServiceConsts.ModuleName)]
[Route(CareerPilotRemoteServiceConsts.RoutePrefix)]
public class InterviewPracticeController : CareerPilotController, IInterviewPracticeAppService
{
    private readonly IInterviewPracticeAppService _iInterviewPracticeAppService;

    public InterviewPracticeController(IInterviewPracticeAppService interviewPracticeAppService)
    {
        _iInterviewPracticeAppService = interviewPracticeAppService;
    }

    /// <summary>Starts a practice; poll it until its status is <c>Ready</c> (or <c>Failed</c>).</summary>
    [HttpPost("interview-practices")]
    [Authorize(InterviewPracticePermissions.Manage)]
    public async Task<InterviewPracticeDto> CreateAsync(InterviewPracticeCreateDto input, CancellationToken cancellationToken = default)
        => await _iInterviewPracticeAppService.CreateAsync(input, cancellationToken);

    [HttpGet("interview-practices/{id:guid}")]
    [Authorize(InterviewPracticePermissions.Default)]
    public async Task<InterviewPracticeDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => await _iInterviewPracticeAppService.GetAsync(id, cancellationToken);

    [HttpGet("interview-practices")]
    [Authorize(InterviewPracticePermissions.Default)]
    public async Task<PagedResultDto<InterviewPracticeDto>> GetListAsync(
        [FromQuery] InterviewPracticeListInput input,
        CancellationToken cancellationToken = default)
        => await _iInterviewPracticeAppService.GetListAsync(input, cancellationToken);

    /// <summary>Saves the answer and queues feedback; the question's feedback status moves to <c>Completed</c> or <c>Failed</c>.</summary>
    [HttpPost("interview-practices/{id:guid}/questions/{questionId:guid}/answer")]
    [Authorize(InterviewPracticePermissions.Manage)]
    public async Task<InterviewPracticeDto> AnswerAsync(
        Guid id,
        Guid questionId,
        InterviewAnswerDto input,
        CancellationToken cancellationToken = default)
        => await _iInterviewPracticeAppService.AnswerAsync(id, questionId, input, cancellationToken);

    [HttpDelete("interview-practices/{id:guid}")]
    [Authorize(InterviewPracticePermissions.Manage)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        => await _iInterviewPracticeAppService.DeleteAsync(id, cancellationToken);
}
