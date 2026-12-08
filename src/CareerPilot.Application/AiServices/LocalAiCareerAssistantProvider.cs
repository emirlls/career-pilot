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
using CareerPilot.Extensions;

namespace CareerPilot.AiServices;

/// <summary>Asks the local AI service to answer a career question from the given passages, citing them by id.</summary>
public class LocalAiCareerAssistantProvider : ICareerAssistantProvider
{
    private readonly HttpClient _httpClient;

    public LocalAiCareerAssistantProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CareerAssistantResult> AnswerAsync(CareerAssistantRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.PostAsJsonAsync(
                LocalAiServiceConstants.AssistantAnswerPath, request, JsonSerializerOptionsProvider.Web, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return CareerAssistantResult.Failed(LocalAiResponseClassifier.Classify(response.StatusCode));
            }

            var answer = await response.Content.ReadFromJsonAsync<AssistantAnswer>(JsonSerializerOptionsProvider.Web, cancellationToken);
            if (answer is null
                || string.IsNullOrWhiteSpace(answer.Model)
                || answer.Model.Length > AiTaskConstants.ModelNameMaxLength
                || string.IsNullOrWhiteSpace(answer.Answer)
                || answer.Answer.Length > CareerAssistantConstants.AnswerMaxLength
                || answer.Citations is null)
            {
                return CareerAssistantResult.Failed(LocalAiResponseClassifier.InvalidResponse);
            }

            // Only ids of the sources that were sent count; the service filters them too, this does not trust it.
            var sourceIds = request.Sources.Select(s => s.Id).ToHashSet(StringComparer.Ordinal);
            var citations = answer.Citations.OfType<string>().Where(sourceIds.Contains).Distinct(StringComparer.Ordinal).ToList();
            return CareerAssistantResult.Success(answer.Model, answer.Answer.Trim(), citations, citations.Count > 0);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return CareerAssistantResult.Failed(LocalAiResponseClassifier.Timeout);
        }
        catch (HttpRequestException)
        {
            return CareerAssistantResult.Failed(LocalAiResponseClassifier.Unavailable);
        }
        catch (JsonException)
        {
            return CareerAssistantResult.Failed(LocalAiResponseClassifier.InvalidResponse);
        }
    }

    private sealed record AssistantAnswer(string? Model, string? PromptVersion, string? Answer, List<string?>? Citations, bool Grounded);
}
