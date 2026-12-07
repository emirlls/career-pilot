using CareerPilot.Enums.Jobs;

namespace CareerPilot.Dtos.Jobs;

public sealed record JobDto(
    Guid Id,
    Guid? TenantId,
    string Title,
    string CompanyName,
    string Description,
    IReadOnlyList<string> RequiredSkills,
    IReadOnlyList<string> PreferredSkills,
    IReadOnlyList<string> LanguageRequirements,
    int? MinimumExperienceYears,
    int? MaximumExperienceYears,
    string? Location,
    JobWorkMode WorkMode,
    EmploymentType EmploymentType,
    DateTime? PublishedAt,
    DateTime? ClosingAt,
    string? SourceUrl,
    JobStatus Status,
    DateTime CreationTime);
