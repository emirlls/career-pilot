using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Extensions;
using FluentValidation;

namespace CareerPilot.AiServices;

/// <summary>Sends a job posting to the local AI service, which extracts its requirements with the local model.</summary>
public class LocalAiJobRequirementExtractionProvider : IJobRequirementExtractionProvider
{
    private readonly HttpClient _httpClient;
    private readonly IValidator<JobRequirementsDto> _iJobRequirementsValidator;

    public LocalAiJobRequirementExtractionProvider(HttpClient httpClient, IValidator<JobRequirementsDto> jobRequirementsValidator)
    {
        _httpClient = httpClient;
        _iJobRequirementsValidator = jobRequirementsValidator;
    }

    public async Task<JobRequirementExtractionResult> ExtractAsync(
        JobRequirementExtractionRequest request,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            using var response = await _httpClient.PostAsJsonAsync(
                LocalAiServiceConstants.JobRequirementsPath, request, JsonSerializerOptionsProvider.Web, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return JobRequirementExtractionResult.Failed(LocalAiResponseClassifier.Classify(response.StatusCode));
            }

            var answer = await response.Content.ReadFromJsonAsync<RequirementsAnswer>(JsonSerializerOptionsProvider.Web, cancellationToken);
            if (answer is null
                || string.IsNullOrWhiteSpace(answer.Model)
                || answer.Model.Length > AiTaskConstants.ModelNameMaxLength
                || answer.Requirements is null
                || !(await _iJobRequirementsValidator.ValidateAsync(answer.Requirements, cancellationToken)).IsValid)
            {
                return JobRequirementExtractionResult.Failed(LocalAiResponseClassifier.InvalidResponse);
            }

            return JobRequirementExtractionResult.Success(answer.Model, answer.Requirements);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return JobRequirementExtractionResult.Failed(LocalAiResponseClassifier.Timeout);
        }
        catch (HttpRequestException)
        {
            return JobRequirementExtractionResult.Failed(LocalAiResponseClassifier.Unavailable);
        }
        catch (JsonException)
        {
            return JobRequirementExtractionResult.Failed(LocalAiResponseClassifier.InvalidResponse);
        }
    }

    private sealed record RequirementsAnswer(string? Model, string? PromptVersion, JobRequirementsDto? Requirements);
}
