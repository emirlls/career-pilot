using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CareerPilot.Dtos.AiTasks;

namespace CareerPilot.AI;

public sealed class LocalAiChatClient(HttpClient httpClient) : ILocalAiChatClient
{
    public async Task<LocalAiChatResult> ChatAsync(
        CreateAiChatTaskDto input,
        CancellationToken cancellationToken = default)
    {
        var messages = input.Messages.Select(message => new LocalAiChatMessage(
            message.Role.ToString().ToLowerInvariant(), message.Content)).ToArray();

        try
        {
            using var response = await httpClient.PostAsJsonAsync(
                "v1/chat",
                new LocalAiChatRequest(messages, input.Temperature),
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return new LocalAiChatResult(
                    false,
                    response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.UnprocessableEntity,
                    null,
                    null);
            }

            var payload = await response.Content.ReadFromJsonAsync<LocalAiChatResponse>(
                cancellationToken: cancellationToken);
            if (payload is null || string.IsNullOrWhiteSpace(payload.Model) ||
                string.IsNullOrWhiteSpace(payload.Content) || payload.Content.Length > 32000)
            {
                return new LocalAiChatResult(false, true, null, null);
            }

            return new LocalAiChatResult(true, false, payload.Model, payload.Content);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new LocalAiChatResult(false, false, null, null);
        }
        catch (HttpRequestException)
        {
            return new LocalAiChatResult(false, false, null, null);
        }
        catch (JsonException)
        {
            return new LocalAiChatResult(false, true, null, null);
        }
    }

    private sealed record LocalAiChatRequest(LocalAiChatMessage[] Messages, double Temperature);
    private sealed record LocalAiChatMessage(string Role, string Content);
    private sealed record LocalAiChatResponse(string Model, string Content);
}
