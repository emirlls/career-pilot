using CareerPilot.Dtos.AiTasks;

namespace CareerPilot.AI;

public interface ILocalAiChatClient
{
    Task<LocalAiChatResult> ChatAsync(CreateAiChatTaskDto input, CancellationToken cancellationToken = default);
}

public sealed record LocalAiChatResult(bool Succeeded, bool InvalidResponse, string? ModelName, string? Content);
