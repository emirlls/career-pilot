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
    private readonly IInterviewPracticeRepository _interviewPracticeRepository;
    private readonly IAiTaskRepository _aiTaskRepository;
    private readonly IJobRepository _jobRepository;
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
        _interviewPracticeRepository = interviewPracticeRepository;
        _aiTaskRepository = aiTaskRepository;
        _jobRepository = jobRepository;
        _consentManager = consentManager;
        _interviewPracticeMapper = interviewPracticeMapper;
    }

    [Authorize(InterviewPracticePermissions.Manage)]
    public async Task<InterviewPracticeDto> CreateAsync(InterviewPracticeCreateDto input, CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        await _consentManager.EnsureGrantedAsync(userId, ConsentType.AiProcessing, cancellationToken);

        var targetRole = Truncate(input.TargetRole, InterviewPracticeConstants.TargetRoleMaxLength)
                         ?? throw new BusinessException(ExceptionCodes.InterviewPractice.TargetRoleRequired);
        var requirements = NormalizeRequirements(input.Requirements);
        var language = input.Language ?? InterviewLanguage.Turkish;
        var questionCount = input.QuestionCount ?? InterviewPracticeConstants.DefaultQuestionCount;

        var request = new InterviewQuestionsRequest(targetRole, null, requirements, questionCount, LanguageCode(language));
        var aiTask = new AiTask(
            GuidGenerator.Create(), userId, CurrentTenant.Id, AiTaskKind.InterviewQuestions, SerializeFitting(request), Clock.Now);
        var practice = new InterviewPractice(
            GuidGenerator.Create(), CurrentTenant.Id, userId, null, targetRole, JsonListSerializer.SerializeTexts(requirements), language,
            questionCount, aiTask.Id);

        await _aiTaskRepository.InsertAsync(aiTask, autoSave: true, cancellationToken);
        await _interviewPracticeRepository.InsertAsync(practice, autoSave: true, cancellationToken);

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
        var totalCount = await _interviewPracticeRepository.GetOwnedCountAsync(userId, input.JobId, cancellationToken);
        var practices = await _interviewPracticeRepository.GetOwnedListAsync(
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
        var request = new InterviewFeedbackRequest(
            practice.TargetRole,
            question.Text,
            input.Answer.Trim(),
            await FeedbackContextAsync(practice, userId, cancellationToken),
            LanguageCode(practice.Language));
        var aiTask = new AiTask(
            GuidGenerator.Create(), userId, CurrentTenant.Id, AiTaskKind.InterviewFeedback, SerializeFitting(request), Clock.Now);

        // A pending feedback task of an earlier answer still runs, but its result is no longer applied.
        practice.Answer(questionId, input.Answer, aiTask.Id, Clock.Now);
        await _aiTaskRepository.InsertAsync(aiTask, autoSave: true, cancellationToken);
        await _interviewPracticeRepository.UpdateAsync(practice, autoSave: true, cancellationToken);

        return _interviewPracticeMapper.ToDto(practice);
    }

    [Authorize(InterviewPracticePermissions.Manage)]
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var practice = await GetOwnedAsync(id, CurrentUser.GetId(), cancellationToken);
        await _interviewPracticeRepository.DeleteAsync(practice, autoSave: true, cancellationToken);
    }

    private async Task<InterviewPractice> GetOwnedAsync(Guid id, Guid userId, CancellationToken cancellationToken)
    {
        return await _interviewPracticeRepository.FindOwnedAsync(id, userId, includeDetails: true, cancellationToken)
               ?? throw new BusinessException(ExceptionCodes.InterviewPractice.NotFound);
    }

    /// <summary>
    /// The typed requirements give the feedback its context; a practice made for a saved job before requirements were
    /// typed keeps using that job's description.
    /// </summary>
    private async Task<string?> FeedbackContextAsync(InterviewPractice practice, Guid userId, CancellationToken cancellationToken)
    {
        var requirements = JsonListSerializer.Deserialize<string>(practice.RequirementsJson);
        if (requirements.Count > 0)
        {
            return Truncate(string.Join(", ", requirements), InterviewPracticeConstants.JobContextMaxLength);
        }

        var job = practice.JobId.HasValue ? await _jobRepository.FindPersonalAsync(practice.JobId.Value, userId, cancellationToken) : null;
        return Truncate(job?.Description, InterviewPracticeConstants.JobContextMaxLength);
    }

    private static IReadOnlyList<string> NormalizeRequirements(IEnumerable<string>? requirements)
    {
        return (requirements ?? [])
            .Select(requirement => requirement.TrimToNull())
            .OfType<string>()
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

    /// <summary>Escaped JSON can be longer than the text: the last requirements are left out until the input fits.</summary>
    private static string SerializeFitting(InterviewQuestionsRequest request)
    {
        var json = JsonSerializer.Serialize(request, JsonSerializerOptionsProvider.Web);
        while (json.Length > AiTaskConstants.InputJsonMaxLength && request.Requirements.Count > 0)
        {
            request = request with { Requirements = request.Requirements.Take(request.Requirements.Count / 2).ToList() };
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
