using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Assistant;
using CareerPilot.Constants;
using CareerPilot.Entities.AiTasks;
using CareerPilot.Enums;
using CareerPilot.Extensions;
using CareerPilot.Interviews;
using CareerPilot.Repositories.AiTasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Timing;
using Volo.Abp.Uow;

namespace CareerPilot.Processors;

/// <summary>
/// Runs one queued AI task: claims it in a short transaction, calls the model outside any transaction (inference
/// can take minutes on CPU) and stores the outcome. Transient runtime errors are retried with backoff.
/// </summary>
public class AiTaskProcessor : ITransientDependency
{
    private readonly IAiTaskRepository _iAiTaskRepository;
    private readonly IChatCompletionProvider _iChatCompletionProvider;
    private readonly IJobRequirementExtractionProvider _iJobRequirementExtractionProvider;
    private readonly IInterviewCoachProvider _iInterviewCoachProvider;
    private readonly CareerAssistantResponder _careerAssistantResponder;
    private readonly InterviewPracticeResultApplier _interviewPracticeResultApplier;
    private readonly IDataFilter _iDataFilter;
    private readonly IUnitOfWorkManager _iUnitOfWorkManager;
    private readonly IClock _iClock;

    public ILogger<AiTaskProcessor> Logger { get; set; } = NullLogger<AiTaskProcessor>.Instance;

    public AiTaskProcessor(
        IAiTaskRepository aiTaskRepository,
        IChatCompletionProvider chatCompletionProvider,
        IJobRequirementExtractionProvider jobRequirementExtractionProvider,
        IInterviewCoachProvider interviewCoachProvider,
        CareerAssistantResponder careerAssistantResponder,
        InterviewPracticeResultApplier interviewPracticeResultApplier,
        IDataFilter dataFilter,
        IUnitOfWorkManager unitOfWorkManager,
        IClock clock
    )
    {
        _iAiTaskRepository = aiTaskRepository;
        _iChatCompletionProvider = chatCompletionProvider;
        _iJobRequirementExtractionProvider = jobRequirementExtractionProvider;
        _iInterviewCoachProvider = interviewCoachProvider;
        _careerAssistantResponder = careerAssistantResponder;
        _interviewPracticeResultApplier = interviewPracticeResultApplier;
        _iDataFilter = dataFilter;
        _iUnitOfWorkManager = unitOfWorkManager;
        _iClock = clock;
    }

    /// <returns><c>false</c> when no task was due.</returns>
    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default)
    {
        var aiTask = await ClaimNextAsync(cancellationToken);
        if (aiTask is null)
        {
            return false;
        }

        var result = await CompleteAsync(aiTask, cancellationToken);
        if (result.Succeeded && result.Content!.Length > AiTaskConstants.ResultMaxLength)
        {
            // Escaped JSON can outgrow the stored result: keep the task consistent instead of failing to save it.
            result = ChatCompletionResult.Failed(LocalAiResponseClassifier.InvalidResponse);
        }

        if (result.Succeeded)
        {
            aiTask.Complete(result.Content!, result.ModelName!, _iClock.Now);
        }
        else if (result.Failure!.IsTransient)
        {
            aiTask.RetryOrFail(result.Failure.Code, _iClock.Now);
        }
        else
        {
            aiTask.Fail(result.Failure.Code, _iClock.Now);
        }

        await SaveAsync(aiTask, cancellationToken);
        return true;
    }

    private async Task<AiTask?> ClaimNextAsync(CancellationToken cancellationToken)
    {
        using (_iDataFilter.Disable<IMultiTenant>())
        {
            using var unitOfWork = _iUnitOfWorkManager.Begin(requiresNew: true, isTransactional: true);
            var now = _iClock.Now;
            var staleBefore = now.AddMinutes(-AiTaskConstants.StaleProcessingMinutes);
            var aiTask = await _iAiTaskRepository.FindNextDueAsync(now, staleBefore, cancellationToken);
            if (aiTask is not null)
            {
                aiTask.Start(now, staleBefore);
                await _iAiTaskRepository.UpdateAsync(aiTask, autoSave: true, cancellationToken);
            }

            await unitOfWork.CompleteAsync(cancellationToken);
            return aiTask;
        }
    }

    /// <returns>The model's answer as the text stored in <see cref="AiTask.Result"/>.</returns>
    private async Task<ChatCompletionResult> CompleteAsync(AiTask aiTask, CancellationToken cancellationToken)
    {
        try
        {
            return aiTask.Kind switch
            {
                AiTaskKind.Chat => await CompleteChatAsync(aiTask, cancellationToken),
                AiTaskKind.JobRequirements => await ExtractJobRequirementsAsync(aiTask, cancellationToken),
                AiTaskKind.CareerAssistant => await AnswerCareerQuestionAsync(aiTask, cancellationToken),
                AiTaskKind.InterviewQuestions => await GenerateInterviewQuestionsAsync(aiTask, cancellationToken),
                AiTaskKind.InterviewFeedback => await GiveInterviewFeedbackAsync(aiTask, cancellationToken),
                _ => InvalidInput()
            };
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            Logger.LogWarning(exception, "AI task {AiTaskId} could not be processed.", aiTask.Id);
            return ChatCompletionResult.Failed(LocalAiResponseClassifier.Unavailable);
        }
    }

    private async Task<ChatCompletionResult> CompleteChatAsync(AiTask aiTask, CancellationToken cancellationToken)
    {
        var request = Deserialize<ChatCompletionRequest>(aiTask.InputJson);
        if (request?.Messages is null || request.Messages.Count == 0)
        {
            return InvalidInput();
        }

        return await _iChatCompletionProvider.CompleteAsync(request, cancellationToken);
    }

    private async Task<ChatCompletionResult> ExtractJobRequirementsAsync(AiTask aiTask, CancellationToken cancellationToken)
    {
        var request = Deserialize<JobRequirementExtractionRequest>(aiTask.InputJson);
        if (string.IsNullOrWhiteSpace(request?.Title) || string.IsNullOrWhiteSpace(request.Description))
        {
            return InvalidInput();
        }

        var result = await _iJobRequirementExtractionProvider.ExtractAsync(request, cancellationToken);
        return result.Succeeded
            ? ChatCompletionResult.Success(result.ModelName!, JsonSerializer.Serialize(result.Requirements, JsonSerializerOptionsProvider.Web))
            : ChatCompletionResult.Failed(result.Failure!);
    }

    private async Task<ChatCompletionResult> AnswerCareerQuestionAsync(AiTask aiTask, CancellationToken cancellationToken)
    {
        var input = Deserialize<CareerAssistantTaskInput>(aiTask.InputJson);
        if (string.IsNullOrWhiteSpace(input?.Question))
        {
            return InvalidInput();
        }

        return await _careerAssistantResponder.AnswerAsync(aiTask, input, cancellationToken);
    }

    private async Task<ChatCompletionResult> GenerateInterviewQuestionsAsync(AiTask aiTask, CancellationToken cancellationToken)
    {
        var request = Deserialize<InterviewQuestionsRequest>(aiTask.InputJson);
        if (string.IsNullOrWhiteSpace(request?.TargetRole) || string.IsNullOrWhiteSpace(request.Language))
        {
            return InvalidInput();
        }

        var result = await _iInterviewCoachProvider.GenerateQuestionsAsync(request, cancellationToken);
        return result.Succeeded
            ? ChatCompletionResult.Success(result.ModelName!, JsonSerializer.Serialize(result.Questions, JsonSerializerOptionsProvider.Web))
            : ChatCompletionResult.Failed(result.Failure!);
    }

    private async Task<ChatCompletionResult> GiveInterviewFeedbackAsync(AiTask aiTask, CancellationToken cancellationToken)
    {
        var request = Deserialize<InterviewFeedbackRequest>(aiTask.InputJson);
        if (string.IsNullOrWhiteSpace(request?.Question) || string.IsNullOrWhiteSpace(request.Answer) || string.IsNullOrWhiteSpace(request.TargetRole))
        {
            return InvalidInput();
        }

        var result = await _iInterviewCoachProvider.GiveFeedbackAsync(request, cancellationToken);
        return result.Succeeded
            ? ChatCompletionResult.Success(result.ModelName!, JsonSerializer.Serialize(result.Feedback, JsonSerializerOptionsProvider.Web))
            : ChatCompletionResult.Failed(result.Failure!);
    }

    private static T? Deserialize<T>(string json) where T : class
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json, JsonSerializerOptionsProvider.Web);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static ChatCompletionResult InvalidInput()
    {
        return ChatCompletionResult.Failed(new AiServiceFailure(ExceptionCodes.AiTask.InvalidInput, IsTransient: false));
    }

    private async Task SaveAsync(AiTask aiTask, CancellationToken cancellationToken)
    {
        using (_iDataFilter.Disable<IMultiTenant>())
        {
            using var unitOfWork = _iUnitOfWorkManager.Begin(requiresNew: true, isTransactional: true);
            await _iAiTaskRepository.UpdateAsync(aiTask, autoSave: true, cancellationToken);
            await _interviewPracticeResultApplier.ApplyAsync(aiTask, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
        }
    }
}
