using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;

namespace CareerPilot.AI;

public sealed class LocalAiResumeClient(HttpClient httpClient) : ILocalAiResumeClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<LocalAiResumeResult> ParseAsync(
        string fileName,
        string contentType,
        Stream content,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/v1/resumes/parse");
        using var multipartContent = new MultipartFormDataContent();
        using var fileContent = new StreamContent(content);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);
        multipartContent.Add(fileContent, "file", fileName);
        request.Content = multipartContent;

        using var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var retryable = response.StatusCode is HttpStatusCode.BadGateway
                or HttpStatusCode.ServiceUnavailable
                or HttpStatusCode.GatewayTimeout
                or HttpStatusCode.TooManyRequests;
            return new LocalAiResumeResult(
                false, retryable, null, null, null, null,
                retryable ? ExceptionCodes.LocalAiService.Unavailable : ExceptionCodes.LocalAiService.InvalidResponse);
        }

        LocalAiResumeResponse? result;
        try
        {
            result = await response.Content.ReadFromJsonAsync<LocalAiResumeResponse>(JsonOptions, cancellationToken);
        }
        catch (JsonException)
        {
            return new LocalAiResumeResult(false, true, null, null, null, null,
                ExceptionCodes.LocalAiService.InvalidResponse);
        }
        if (result is null || string.IsNullOrWhiteSpace(result.ExtractedText) || result.ParsedResume is null ||
            string.IsNullOrWhiteSpace(result.Model) || string.IsNullOrWhiteSpace(result.PromptVersion))
        {
            return new LocalAiResumeResult(false, true, null, null, null, null,
                ExceptionCodes.LocalAiService.InvalidResponse);
        }

        return new LocalAiResumeResult(
            true, false, result.ExtractedText, result.ParsedResume,
            result.Model, result.PromptVersion, null);
    }

    private sealed record LocalAiResumeResponse(
        string Model,
        string PromptVersion,
        string ExtractedText,
        ParsedResumeDto ParsedResume);
}
