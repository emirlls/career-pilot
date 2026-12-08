using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.InterviewPractices;
using CareerPilot.Enums;
using CareerPilot.Extensions;

namespace CareerPilot.AiServices;

/// <summary>Generates practice questions and gives feedback on answers through the local AI service.</summary>
public class LocalAiInterviewCoachProvider : IInterviewCoachProvider
{
    private readonly HttpClient _httpClient;

    public LocalAiInterviewCoachProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<InterviewQuestionsResult> GenerateQuestionsAsync(
        InterviewQuestionsRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var (answer, failure) = await PostAsync<QuestionsAnswer>(LocalAiServiceConstants.InterviewQuestionsPath, request, cancellationToken);
        if (failure is not null)
        {
            return InterviewQuestionsResult.Failed(failure);
        }

        if (!IsValidModel(answer!.Model) || answer.Questions is null || answer.Questions.Count == 0 || !answer.Questions.All(IsValid))
        {
            return InterviewQuestionsResult.Failed(LocalAiResponseClassifier.InvalidResponse);
        }

        return InterviewQuestionsResult.Success(
            answer.Model!,
            answer.Questions.Select(q => new GeneratedInterviewQuestion(q!.Text!.Trim(), q.Category!.Value)).ToList());
    }

    public async Task<InterviewFeedbackResult> GiveFeedbackAsync(
        InterviewFeedbackRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var (answer, failure) = await PostAsync<FeedbackAnswer>(LocalAiServiceConstants.InterviewFeedbackPath, request, cancellationToken);
        if (failure is not null)
        {
            return InterviewFeedbackResult.Failed(failure);
        }

        var feedback = answer!.Feedback;
        if (!IsValidModel(answer.Model)
            || feedback is null
            || string.IsNullOrWhiteSpace(feedback.Summary)
            || feedback.Summary.Length > InterviewPracticeConstants.FeedbackSummaryMaxLength
            || !AreValidItems(feedback.Strengths)
            || !AreValidItems(feedback.Improvements)
            || feedback.SuggestedStructure?.Length > InterviewPracticeConstants.SuggestedStructureMaxLength)
        {
            return InterviewFeedbackResult.Failed(LocalAiResponseClassifier.InvalidResponse);
        }

        return InterviewFeedbackResult.Success(answer.Model!, new InterviewFeedbackDto(
            feedback.Summary.Trim(),
            feedback.Strengths?.Select(s => s!.Trim()).ToList() ?? [],
            feedback.Improvements?.Select(s => s!.Trim()).ToList() ?? [],
            string.IsNullOrWhiteSpace(feedback.SuggestedStructure) ? null : feedback.SuggestedStructure.Trim()));
    }

    private async Task<(TAnswer? Answer, AiServiceFailure? Failure)> PostAsync<TAnswer>(
        string path,
        object request,
        CancellationToken cancellationToken
    ) where TAnswer : class
    {
        try
        {
            using var response = await _httpClient.PostAsJsonAsync(path, request, JsonSerializerOptionsProvider.Web, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return (null, LocalAiResponseClassifier.Classify(response.StatusCode));
            }

            var answer = await response.Content.ReadFromJsonAsync<TAnswer>(JsonSerializerOptionsProvider.Web, cancellationToken);
            return answer is null ? (null, LocalAiResponseClassifier.InvalidResponse) : (answer, null);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return (null, LocalAiResponseClassifier.Timeout);
        }
        catch (HttpRequestException)
        {
            return (null, LocalAiResponseClassifier.Unavailable);
        }
        catch (JsonException)
        {
            return (null, LocalAiResponseClassifier.InvalidResponse);
        }
    }

    private static bool IsValidModel(string? model) =>
        !string.IsNullOrWhiteSpace(model) && model.Length <= AiTaskConstants.ModelNameMaxLength;

    private static bool IsValid(QuestionAnswer? question) =>
        question is { Category: not null }
        && Enum.IsDefined(question.Category.Value)
        && !string.IsNullOrWhiteSpace(question.Text)
        && question.Text.Trim().Length <= InterviewPracticeConstants.QuestionMaxLength;

    private static bool AreValidItems(List<string?>? items) =>
        items is null
        || (items.Count <= InterviewPracticeConstants.MaxFeedbackItems
            && items.All(i => !string.IsNullOrWhiteSpace(i) && i.Trim().Length <= InterviewPracticeConstants.FeedbackItemMaxLength));

    private sealed record QuestionAnswer(string? Text, InterviewQuestionCategory? Category);

    private sealed record QuestionsAnswer(string? Model, string? PromptVersion, List<QuestionAnswer?>? Questions);

    private sealed record FeedbackContent(string? Summary, List<string?>? Strengths, List<string?>? Improvements, string? SuggestedStructure);

    private sealed record FeedbackAnswer(string? Model, string? PromptVersion, FeedbackContent? Feedback);
}
