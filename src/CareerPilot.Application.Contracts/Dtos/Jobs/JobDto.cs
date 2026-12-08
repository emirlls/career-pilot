using System;
using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Jobs;

public record JobDto(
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
    DateTime CreationTime
);
