using CareerPilot.Dtos.Documents;

namespace CareerPilot.AI;

public interface ILocalAiResumeClient
{
    Task<LocalAiResumeResult> ParseAsync(
        string fileName,
        string contentType,
        Stream content,
        CancellationToken cancellationToken = default);
}

public sealed record LocalAiResumeResult(
    bool Succeeded,
    bool Retryable,
    string? ExtractedText,
    ParsedResumeDto? ParsedResume,
    string? ModelName,
    string? PromptVersion,
    string? FailureCode);
