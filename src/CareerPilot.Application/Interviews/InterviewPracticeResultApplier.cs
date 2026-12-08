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
    private readonly IInterviewPracticeRepository _iInterviewPracticeRepository;
    private readonly IGuidGenerator _iGuidGenerator;

    public InterviewPracticeResultApplier(IInterviewPracticeRepository interviewPracticeRepository, IGuidGenerator guidGenerator)
    {
        _iInterviewPracticeRepository = interviewPracticeRepository;
        _iGuidGenerator = guidGenerator;
    }

    public async Task ApplyAsync(AiTask aiTask, CancellationToken cancellationToken = default)
    {
        if (aiTask.Status is not (AiTaskStatus.Completed or AiTaskStatus.Failed))
        {
            return;
        }

        switch (aiTask.Kind)
        {
            case AiTaskKind.InterviewQuestions:
                await ApplyQuestionsAsync(aiTask, cancellationToken);
                break;
            case AiTaskKind.InterviewFeedback:
                await ApplyFeedbackAsync(aiTask, cancellationToken);
                break;
        }
    }

    private async Task ApplyQuestionsAsync(AiTask aiTask, CancellationToken cancellationToken)
    {
        var practice = await _iInterviewPracticeRepository.FindByQuestionsTaskAsync(aiTask.Id, cancellationToken);
        if (practice is null || practice.Status != InterviewPracticeStatus.Preparing)
        {
            return;
        }

        var questions = aiTask.Status == AiTaskStatus.Completed ? ReadQuestions(aiTask.Result) : null;
        if (questions is null)
        {
            practice.FailQuestions(aiTask.FailureCode ?? LocalAiResponseClassifier.InvalidResponse.Code);
        }
        else
        {
            practice.SetQuestions(questions.Select(q => (_iGuidGenerator.Create(), q.Text, q.Category)).ToList());
        }

        await _iInterviewPracticeRepository.UpdateAsync(practice, autoSave: true, cancellationToken);
    }

    private async Task ApplyFeedbackAsync(AiTask aiTask, CancellationToken cancellationToken)
    {
        var practice = await _iInterviewPracticeRepository.FindByFeedbackTaskAsync(aiTask.Id, cancellationToken);
        if (practice is null)
        {
            return;
        }

        var feedbackJson = aiTask.Status == AiTaskStatus.Completed
                           && !string.IsNullOrWhiteSpace(aiTask.Result)
                           && aiTask.Result.Length <= InterviewPracticeConstants.FeedbackJsonMaxLength
            ? aiTask.Result
            : null;
        var applied = feedbackJson is null
            ? practice.FailFeedback(aiTask.Id, aiTask.FailureCode ?? LocalAiResponseClassifier.InvalidResponse.Code)
            : practice.CompleteFeedback(aiTask.Id, feedbackJson);
        if (applied)
        {
            await _iInterviewPracticeRepository.UpdateAsync(practice, autoSave: true, cancellationToken);
        }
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
