using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.InterviewPractices;
using CareerPilot.Entities.AiTasks;
using CareerPilot.Entities.Interviews;
using CareerPilot.Entities.Jobs;
using CareerPilot.Enums;
using CareerPilot.Extensions;
using CareerPilot.Managers.Consents;
using CareerPilot.Permissions.InterviewPractices;
using CareerPilot.Profiles.InterviewPractices;
using CareerPilot.Repositories.AiTasks;
using CareerPilot.Repositories.Interviews;
using CareerPilot.Repositories.Jobs;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Users;

namespace CareerPilot.Services.InterviewPractices;

[Authorize]
public class InterviewPracticeAppService : CareerPilotAppService, IInterviewPracticeAppService
{
    private readonly IInterviewPracticeRepository _iInterviewPracticeRepository;
    private readonly IAiTaskRepository _iAiTaskRepository;
    private readonly IJobRepository _iJobRepository;
    private readonly ConsentManager _consentManager;
    private readonly InterviewPracticeMapper _interviewPracticeMapper;

    public InterviewPracticeAppService(
        IInterviewPracticeRepository interviewPracticeRepository,
        IAiTaskRepository aiTaskRepository,
        IJobRepository jobRepository,
        ConsentManager consentManager,
        InterviewPracticeMapper interviewPracticeMapper
    )
    {
        _iInterviewPracticeRepository = interviewPracticeRepository;
        _iAiTaskRepository = aiTaskRepository;
        _iJobRepository = jobRepository;
        _consentManager = consentManager;
        _interviewPracticeMapper = interviewPracticeMapper;
    }

    [Authorize(InterviewPracticePermissions.Manage)]
    public async Task<InterviewPracticeDto> CreateAsync(InterviewPracticeCreateDto input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        await _consentManager.EnsureGrantedAsync(userId, ConsentType.AiProcessing, cancellationToken);

        var job = await FindJobAsync(input.JobId, userId, cancellationToken);
        if (input.JobId.HasValue && job is null)
        {
            throw new BusinessException(ExceptionCodes.Job.NotFound);
        }

        var targetRole = Truncate(string.IsNullOrWhiteSpace(input.TargetRole) ? job?.Title : input.TargetRole, InterviewPracticeConstants.TargetRoleMaxLength)
                         ?? throw new BusinessException(ExceptionCodes.InterviewPractice.TargetRoleRequired);
        var language = input.Language ?? InterviewLanguage.Turkish;
        var questionCount = input.QuestionCount ?? InterviewPracticeConstants.DefaultQuestionCount;

        // The posting is copied into the task: later edits or deletion of the job do not change this practice.
        var request = new InterviewQuestionsRequest(
            targetRole,
            Truncate(job?.Description, InterviewPracticeConstants.JobDescriptionMaxLength),
            Requirements(job),
            questionCount,
            LanguageCode(language));
        var aiTask = new AiTask(
            GuidGenerator.Create(), userId, CurrentTenant.Id, AiTaskKind.InterviewQuestions, SerializeFitting(request), Clock.Now);
        var practice = new InterviewPractice(
            GuidGenerator.Create(), CurrentTenant.Id, userId, job?.Id, targetRole, language, questionCount, aiTask.Id);

        await _iAiTaskRepository.InsertAsync(aiTask, autoSave: true, cancellationToken);
        await _iInterviewPracticeRepository.InsertAsync(practice, autoSave: true, cancellationToken);

        return _interviewPracticeMapper.ToDto(practice);
    }

    [Authorize(InterviewPracticePermissions.Default)]
    public async Task<InterviewPracticeDto> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _interviewPracticeMapper.ToDto(await GetOwnedAsync(id, CurrentUser.GetId(), cancellationToken));
    }

    [Authorize(InterviewPracticePermissions.Default)]
    public async Task<PagedResultDto<InterviewPracticeDto>> GetListAsync(
        InterviewPracticeListInput input,
        CancellationToken cancellationToken = default
    )
    {
        var userId = CurrentUser.GetId();
        var totalCount = await _iInterviewPracticeRepository.GetOwnedCountAsync(userId, input.JobId, cancellationToken);
        var practices = await _iInterviewPracticeRepository.GetOwnedListAsync(
            userId, input.JobId, input.SkipCount, input.MaxResultCount, includeDetails: true, cancellationToken);

        return new PagedResultDto<InterviewPracticeDto>(totalCount, practices.Select(_interviewPracticeMapper.ToDto).ToList());
    }

    [Authorize(InterviewPracticePermissions.Manage)]
    public async Task<InterviewPracticeDto> AnswerAsync(
        Guid id,
        Guid questionId,
        InterviewAnswerDto input,
        CancellationToken cancellationToken = default
    )
    {
        var userId = CurrentUser.GetId();
        await _consentManager.EnsureGrantedAsync(userId, ConsentType.AiProcessing, cancellationToken);

        var practice = await GetOwnedAsync(id, userId, cancellationToken);
        if (practice.Status != InterviewPracticeStatus.Ready)
        {
            throw new BusinessException(ExceptionCodes.InterviewPractice.InvalidState);
        }

        var question = practice.GetQuestion(questionId);
        var job = await FindJobAsync(practice.JobId, userId, cancellationToken);
        var request = new InterviewFeedbackRequest(
            practice.TargetRole,
            question.Text,
            input.Answer.Trim(),
            Truncate(job?.Description, InterviewPracticeConstants.JobContextMaxLength),
            LanguageCode(practice.Language));
        var aiTask = new AiTask(
            GuidGenerator.Create(), userId, CurrentTenant.Id, AiTaskKind.InterviewFeedback, SerializeFitting(request), Clock.Now);

        // A pending feedback task of an earlier answer still runs, but its result is no longer applied.
        practice.Answer(questionId, input.Answer, aiTask.Id, Clock.Now);
        await _iAiTaskRepository.InsertAsync(aiTask, autoSave: true, cancellationToken);
        await _iInterviewPracticeRepository.UpdateAsync(practice, autoSave: true, cancellationToken);

        return _interviewPracticeMapper.ToDto(practice);
    }

    [Authorize(InterviewPracticePermissions.Manage)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var practice = await GetOwnedAsync(id, CurrentUser.GetId(), cancellationToken);
        await _iInterviewPracticeRepository.DeleteAsync(practice, autoSave: true, cancellationToken);
    }

    private async Task<InterviewPractice> GetOwnedAsync(Guid id, Guid userId, CancellationToken cancellationToken)
    {
        return await _iInterviewPracticeRepository.FindOwnedAsync(id, userId, includeDetails: true, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.InterviewPractice.NotFound);
    }

    private async Task<Job?> FindJobAsync(Guid? jobId, Guid userId, CancellationToken cancellationToken)
    {
        return jobId.HasValue ? await _iJobRepository.FindPersonalAsync(jobId.Value, userId, cancellationToken) : null;
    }

    private static IReadOnlyList<string> Requirements(Job? job)
    {
        if (job is null)
        {
            return [];
        }

        return JsonListSerializer.Deserialize<string>(job.RequiredSkillsJson)
            .Concat(JsonListSerializer.Deserialize<string>(job.PreferredSkillsJson))
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(InterviewPracticeConstants.MaxRequirements)
            .ToList();
    }

    private static string LanguageCode(InterviewLanguage language) =>
        language == InterviewLanguage.English ? InterviewPracticeConstants.EnglishCode : InterviewPracticeConstants.TurkishCode;

    private static string? Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        return trimmed.Length <= maxLength ? trimmed : trimmed[..maxLength].TrimEnd();
    }

    /// <summary>Escaped JSON can be longer than the text: the job text is shortened until the input fits.</summary>
    private static string SerializeFitting(InterviewQuestionsRequest request)
    {
        var json = JsonSerializer.Serialize(request, JsonSerializerOptionsProvider.Web);
        while (json.Length > AiTaskConstants.InputJsonMaxLength && request.JobDescription is { Length: > 0 } description)
        {
            request = request with { JobDescription = Truncate(description[..(description.Length / 2)], InterviewPracticeConstants.JobDescriptionMaxLength) };
            json = JsonSerializer.Serialize(request, JsonSerializerOptionsProvider.Web);
        }

        return json;
    }

    private static string SerializeFitting(InterviewFeedbackRequest request)
    {
        var json = JsonSerializer.Serialize(request, JsonSerializerOptionsProvider.Web);
        while (json.Length > AiTaskConstants.InputJsonMaxLength && request.JobContext is { Length: > 0 } context)
        {
            request = request with { JobContext = Truncate(context[..(context.Length / 2)], InterviewPracticeConstants.JobContextMaxLength) };
            json = JsonSerializer.Serialize(request, JsonSerializerOptionsProvider.Web);
        }

        return json;
    }
}
