using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Entities.AiTasks;
using CareerPilot.Enums;
using CareerPilot.Extensions;
using CareerPilot.Repositories.Interviews;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;

namespace CareerPilot.Interviews;

/// <summary>
/// Copies the outcome of a finished interview task to its practice: the generated questions, or the feedback of the
/// question it was requested for. Runs in the unit of work that stores the task, so both change together. A task
/// whose practice was deleted, or whose question was answered again since, is left as it is.
/// </summary>
public class InterviewPracticeResultApplier : ITransientDependency
{
    private readonly IInterviewPracticeRepository _interviewPracticeRepository;
    private readonly IGuidGenerator _guidGenerator;

    public InterviewPracticeResultApplier(IInterviewPracticeRepository interviewPracticeRepository, IGuidGenerator guidGenerator)
    {
        _interviewPracticeRepository = interviewPracticeRepository;
        _guidGenerator = guidGenerator;
    }

    /// <returns>The practice it changed, or <c>null</c> when nothing was applied.</returns>
    public async Task<AppliedInterviewResult?> ApplyAsync(AiTask aiTask, CancellationToken cancellationToken = default)
    {
        if (aiTask.Status is not (AiTaskStatus.Completed or AiTaskStatus.Failed))
        {
            return null;
        }

        return aiTask.Kind switch
        {
            AiTaskKind.InterviewQuestions => await ApplyQuestionsAsync(aiTask, cancellationToken),
            AiTaskKind.InterviewFeedback => await ApplyFeedbackAsync(aiTask, cancellationToken),
            _ => null
        };
    }

    private async Task<AppliedInterviewResult?> ApplyQuestionsAsync(AiTask aiTask, CancellationToken cancellationToken)
    {
        var practice = await _interviewPracticeRepository.FindByQuestionsTaskAsync(aiTask.Id, cancellationToken);
        if (practice is null || practice.Status != InterviewPracticeStatus.Preparing)
        {
            return null;
        }

        var questions = aiTask.Status == AiTaskStatus.Completed ? ReadQuestions(aiTask.Result) : null;
        if (questions is null)
        {
            practice.FailQuestions(aiTask.FailureCode ?? LocalAiResponseClassifier.InvalidResponse.Code);
        }
        else
        {
            practice.SetQuestions(questions.Select(q => (_guidGenerator.Create(), q.Text, q.Category)).ToList());
        }

        await _interviewPracticeRepository.UpdateAsync(practice, autoSave: true, cancellationToken);
        return new AppliedInterviewResult(practice, questions is not null, practice.FailureCode);
    }

    private async Task<AppliedInterviewResult?> ApplyFeedbackAsync(AiTask aiTask, CancellationToken cancellationToken)
    {
        var practice = await _interviewPracticeRepository.FindByFeedbackTaskAsync(aiTask.Id, cancellationToken);
        if (practice is null)
        {
            return null;
        }

        var feedbackJson = aiTask.Status == AiTaskStatus.Completed
                           && !string.IsNullOrWhiteSpace(aiTask.Result)
                           && aiTask.Result.Length <= InterviewPracticeConstants.FeedbackJsonMaxLength
            ? aiTask.Result
            : null;
        var failureCode = feedbackJson is null ? aiTask.FailureCode ?? LocalAiResponseClassifier.InvalidResponse.Code : null;
        var applied = failureCode is not null
            ? practice.FailFeedback(aiTask.Id, failureCode)
            : practice.CompleteFeedback(aiTask.Id, feedbackJson!);
        if (!applied)
        {
            return null;
        }

        await _interviewPracticeRepository.UpdateAsync(practice, autoSave: true, cancellationToken);
        return new AppliedInterviewResult(practice, failureCode is null, failureCode);
    }

    /// <returns><c>null</c> unless every question is one the practice can store.</returns>
    private static IReadOnlyList<GeneratedInterviewQuestion>? ReadQuestions(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            var questions = JsonSerializer.Deserialize<List<GeneratedInterviewQuestion>>(json, JsonSerializerOptionsProvider.Web);
            var valid = questions is { Count: > 0 } && questions.All(q =>
                q is not null
                && !string.IsNullOrWhiteSpace(q.Text)
                && q.Text.Trim().Length <= InterviewPracticeConstants.QuestionMaxLength
                && Enum.IsDefined(q.Category));
            return valid ? questions : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
