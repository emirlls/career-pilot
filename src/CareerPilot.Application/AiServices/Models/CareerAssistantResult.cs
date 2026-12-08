using System.Collections.Generic;

namespace CareerPilot.AiServices.Models;

/// <param name="Citations">Ids of the given sources the answer cites; unknown ids are already removed.</param>
/// <param name="Grounded">Whether the answer cites at least one source.</param>
public sealed record CareerAssistantResult(
    string? ModelName,
    string? Answer,
    IReadOnlyList<string>? Citations,
    bool Grounded,
    AiServiceFailure? Failure
)
{
    public bool Succeeded => Failure is null;

    public static CareerAssistantResult Success(string modelName, string answer, IReadOnlyList<string> citations, bool grounded) =>
        new(modelName, answer, citations, grounded, null);

    public static CareerAssistantResult Failed(AiServiceFailure failure) => new(null, null, null, false, failure);
}
