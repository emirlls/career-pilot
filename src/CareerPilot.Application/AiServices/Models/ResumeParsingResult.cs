using CareerPilot.Dtos.Documents;

namespace CareerPilot.AiServices.Models;

public sealed record ResumeParsingResult(
    string? ModelName,
    string? PromptVersion,
    string? ExtractedText,
    ParsedResumeDto? ParsedResume,
    AiServiceFailure? Failure
)
{
    public bool Succeeded => Failure is null;

    public static ResumeParsingResult Success(string modelName, string promptVersion, string extractedText, ParsedResumeDto parsedResume)
    {
        return new ResumeParsingResult(modelName, promptVersion, extractedText, parsedResume, null);
    }

    public static ResumeParsingResult Failed(AiServiceFailure failure) => new(null, null, null, null, failure);
}
