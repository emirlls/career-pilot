using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using CareerPilot.Extensions;

namespace CareerPilot.AiServices;

/// <summary>Sends a resume to the local AI service, which extracts its text and structures it with the local model.</summary>
public class LocalAiResumeParsingProvider : IResumeParsingProvider
{
    private readonly HttpClient _httpClient;

    public LocalAiResumeParsingProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public Task<ResumeParsingResult> ParseAsync(
        string fileName,
        string contentType,
        Stream content,
        CancellationToken cancellationToken = default
    )
    {
        return SendFileAsync(LocalAiServiceConstants.ResumeParsePath, fileName, contentType, content, cancellationToken);
    }

    public Task<ResumeParsingResult> ParseOverviewAsync(
        string fileName,
        string contentType,
        Stream content,
        CancellationToken cancellationToken = default
    )
    {
        return SendFileAsync(LocalAiServiceConstants.ResumeOverviewPath, fileName, contentType, content, cancellationToken);
    }

    public Task<ResumeHistoryResult> ParseHistoryAsync(string extractedText, CancellationToken cancellationToken = default)
    {
        return SendAsync(
            token => _httpClient.PostAsJsonAsync(
                LocalAiServiceConstants.ResumeHistoryPath, new HistoryRequest(extractedText), JsonSerializerOptionsProvider.Web, token),
            async (response, token) =>
            {
                var answer = await response.Content.ReadFromJsonAsync<HistoryAnswer>(JsonSerializerOptionsProvider.Web, token);
                return answer is null || !IsKnownModel(answer.Model, answer.PromptVersion) || answer.Experiences is null || answer.Education is null
                    ? ResumeHistoryResult.Failed(LocalAiResponseClassifier.InvalidResponse)
                    : ResumeHistoryResult.Success(answer.Model!, answer.PromptVersion!, answer.Experiences, answer.Education);
            },
            ResumeHistoryResult.Failed,
            cancellationToken);
    }

    private Task<ResumeParsingResult> SendFileAsync(
        string path,
        string fileName,
        string contentType,
        Stream content,
        CancellationToken cancellationToken
    )
    {
        return SendAsync(
            async token =>
            {
                using var fileContent = new StreamContent(content);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                using var form = new MultipartFormDataContent();
                form.Add(fileContent, LocalAiServiceConstants.MultipartFileField, fileName);
                return await _httpClient.PostAsync(path, form, token);
            },
            async (response, token) =>
            {
                var answer = await response.Content.ReadFromJsonAsync<ResumeAnswer>(JsonSerializerOptionsProvider.Web, token);
                return answer is null
                       || !IsKnownModel(answer.Model, answer.PromptVersion)
                       || string.IsNullOrWhiteSpace(answer.ExtractedText)
                       || answer.ParsedResume is null
                    ? ResumeParsingResult.Failed(LocalAiResponseClassifier.InvalidResponse)
                    : ResumeParsingResult.Success(answer.Model!, answer.PromptVersion!, answer.ExtractedText, answer.ParsedResume);
            },
            ResumeParsingResult.Failed,
            cancellationToken);
    }

    /// <summary>Sends one request and turns a failed status, a timeout, a lost connection or unreadable JSON into a failure.</summary>
    private static async Task<TResult> SendAsync<TResult>(
        Func<CancellationToken, Task<HttpResponseMessage>> send,
        Func<HttpResponseMessage, CancellationToken, Task<TResult>> read,
        Func<AiServiceFailure, TResult> fail,
        CancellationToken cancellationToken
    )
    {
        try
        {
            using var response = await send(cancellationToken);
            return response.IsSuccessStatusCode
                ? await read(response, cancellationToken)
                : fail(LocalAiResponseClassifier.Classify(response.StatusCode));
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return fail(LocalAiResponseClassifier.Timeout);
        }
        catch (HttpRequestException)
        {
            return fail(LocalAiResponseClassifier.Unavailable);
        }
        catch (JsonException)
        {
            return fail(LocalAiResponseClassifier.InvalidResponse);
        }
    }

    private static bool IsKnownModel(string? model, string? promptVersion)
    {
        return !string.IsNullOrWhiteSpace(model)
               && model.Length <= ResumeParseConstants.ModelNameMaxLength
               && !string.IsNullOrWhiteSpace(promptVersion)
               && promptVersion.Length <= ResumeParseConstants.PromptVersionMaxLength;
    }

    private sealed record ResumeAnswer(string? Model, string? PromptVersion, string? ExtractedText, ParsedResumeDto? ParsedResume);

    private sealed record HistoryRequest(string ExtractedText);

    private sealed record HistoryAnswer(
        string? Model,
        string? PromptVersion,
        IReadOnlyList<ResumeExperienceDto>? Experiences,
        IReadOnlyList<ResumeEducationDto>? Education
    );
}
