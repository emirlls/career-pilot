using CareerPilot.Enums.Documents;

namespace CareerPilot.Dtos.Documents;

public sealed record ResumeExperienceDto(
    string? Company,
    string? Title,
    string? StartDate,
    string? EndDate,
    bool IsCurrent,
    string Description,
    IReadOnlyList<string> Skills,
    string? Evidence);

public sealed record ResumeEducationDto(
    string? Institution,
    string? Degree,
    string? Field,
    string? StartDate,
    string? EndDate,
    string? Evidence);

public sealed record ResumeSkillDto(string Name, string Category, string? Evidence, float Confidence);

public sealed record ResumeLanguageDto(string Name, string? Level, string? Evidence);

public sealed record ParsedResumeDto(
    string? FullName,
    string? Headline,
    string? Summary,
    string? Location,
    IReadOnlyList<ResumeExperienceDto> Experiences,
    IReadOnlyList<ResumeEducationDto> Education,
    IReadOnlyList<ResumeSkillDto> Skills,
    IReadOnlyList<ResumeLanguageDto> Languages,
    IReadOnlyList<string> Certifications);

public sealed record ResumeParseDto(
    Guid Id,
    Guid ResumeDocumentId,
    int Version,
    ResumeParseStatus Status,
    string? ExtractedText,
    ParsedResumeDto? Result,
    string? ModelName,
    string? PromptVersion,
    string? FailureCode,
    int AttemptCount,
    DateTime CreationTime,
    DateTime? CompletedAt,
    DateTime? ProfileAppliedAt,
    IReadOnlyList<string> ProfileAppliedFields);

public sealed record UpdateResumeParseDraftDto(ParsedResumeDto Result);
