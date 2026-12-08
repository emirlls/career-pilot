using System;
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

/// <summary>Sends a resume file to the local AI service, which extracts its text and structures it with the local model.</summary>
public class LocalAiResumeParsingProvider : IResumeParsingProvider
{
    private readonly HttpClient _httpClient;

    public LocalAiResumeParsingProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ResumeParsingResult> ParseAsync(
        string fileName,
        string contentType,
        Stream content,
        CancellationToken cancellationToken = default
    )
    {
        using var fileContent = new StreamContent(content);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        using var form = new MultipartFormDataContent();
        form.Add(fileContent, LocalAiServiceConstants.MultipartFileField, fileName);

        try
        {
            using var response = await _httpClient.PostAsync(LocalAiServiceConstants.ResumeParsePath, form, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return ResumeParsingResult.Failed(LocalAiResponseClassifier.Classify(response.StatusCode));
            }

            var answer = await response.Content.ReadFromJsonAsync<ResumeAnswer>(JsonSerializerOptionsProvider.Web, cancellationToken);
            if (answer is null
                || string.IsNullOrWhiteSpace(answer.Model)
                || answer.Model.Length > ResumeParseConstants.ModelNameMaxLength
                || string.IsNullOrWhiteSpace(answer.PromptVersion)
                || answer.PromptVersion.Length > ResumeParseConstants.PromptVersionMaxLength
                || string.IsNullOrWhiteSpace(answer.ExtractedText)
                || answer.ParsedResume is null)
            {
                return ResumeParsingResult.Failed(LocalAiResponseClassifier.InvalidResponse);
            }

            return ResumeParsingResult.Success(answer.Model, answer.PromptVersion, answer.ExtractedText, answer.ParsedResume);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return ResumeParsingResult.Failed(LocalAiResponseClassifier.Timeout);
        }
        catch (HttpRequestException)
        {
            return ResumeParsingResult.Failed(LocalAiResponseClassifier.Unavailable);
        }
        catch (JsonException)
        {
            return ResumeParsingResult.Failed(LocalAiResponseClassifier.InvalidResponse);
        }
    }

    private sealed record ResumeAnswer(string? Model, string? PromptVersion, string? ExtractedText, ParsedResumeDto? ParsedResume);
}
