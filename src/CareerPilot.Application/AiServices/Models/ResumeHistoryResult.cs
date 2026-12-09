using System.Collections.Generic;
using CareerPilot.Dtos.Documents;

namespace CareerPilot.AiServices.Models;

/// <summary>The second stage of a resume analysis: the work history read from the text the first stage extracted.</summary>
public sealed record ResumeHistoryResult(
    string? ModelName,
    string? PromptVersion,
    IReadOnlyList<ResumeExperienceDto>? Experiences,
    IReadOnlyList<ResumeEducationDto>? Education,
    AiServiceFailure? Failure
)
{
    public bool Succeeded => Failure is null;

    public static ResumeHistoryResult Success(
        string modelName,
        string promptVersion,
        IReadOnlyList<ResumeExperienceDto> experiences,
        IReadOnlyList<ResumeEducationDto> education
    )
    {
        return new ResumeHistoryResult(modelName, promptVersion, experiences, education, null);
    }

    public static ResumeHistoryResult Failed(AiServiceFailure failure) => new(null, null, null, null, failure);
}
