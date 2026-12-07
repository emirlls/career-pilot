using System;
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

/// <summary>Sends chat requests to the local AI service, which runs the model through Ollama.</summary>
public class LocalAiChatCompletionProvider : IChatCompletionProvider
{
    private readonly HttpClient _httpClient;

    public LocalAiChatCompletionProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ChatCompletionResult> CompleteAsync(
        ChatCompletionRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var payload = new ChatPayload(
            request.Messages.Select(message => new ChatPayloadMessage(message.Role.ToString().ToLowerInvariant(), message.Content)).ToArray(),
            request.Temperature
        );

        try
        {
            using var response = await _httpClient.PostAsJsonAsync(
                LocalAiServiceConstants.ChatPath, payload, JsonSerializerOptionsProvider.Web, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return ChatCompletionResult.Failed(LocalAiResponseClassifier.Classify(response.StatusCode));
            }

            var answer = await response.Content.ReadFromJsonAsync<ChatAnswer>(JsonSerializerOptionsProvider.Web, cancellationToken);
            if (answer is null
                || string.IsNullOrWhiteSpace(answer.Model)
                || answer.Model.Length > AiTaskConstants.ModelNameMaxLength
                || string.IsNullOrWhiteSpace(answer.Content)
                || answer.Content.Length > LocalAiServiceConstants.MaxChatContentLength)
            {
                return ChatCompletionResult.Failed(LocalAiResponseClassifier.InvalidResponse);
            }

            return ChatCompletionResult.Success(answer.Model, answer.Content);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return ChatCompletionResult.Failed(LocalAiResponseClassifier.Timeout);
        }
        catch (HttpRequestException)
        {
            return ChatCompletionResult.Failed(LocalAiResponseClassifier.Unavailable);
        }
        catch (JsonException)
        {
            return ChatCompletionResult.Failed(LocalAiResponseClassifier.InvalidResponse);
        }
    }

    private sealed record ChatPayload(ChatPayloadMessage[] Messages, double Temperature);

    private sealed record ChatPayloadMessage(string Role, string Content);

    private sealed record ChatAnswer(string? Model, string? Content);
}
