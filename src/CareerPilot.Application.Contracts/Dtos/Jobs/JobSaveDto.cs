using System;
using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Jobs;

/// <summary>Content of a personal or company job posting; used to create and to update one.</summary>
/// <param name="SourceUrl">Absolute http(s) address the posting was taken from.</param>
public record JobSaveDto(
    string Title,
    string CompanyName,
    string Description,
    IReadOnlyList<string>? RequiredSkills,
    IReadOnlyList<string>? PreferredSkills,
    IReadOnlyList<string>? LanguageRequirements,
    int? MinimumExperienceYears,
    int? MaximumExperienceYears,
    string? Location,
    JobWorkMode WorkMode,
    EmploymentType EmploymentType,
    DateTime? ClosingAt,
    string? SourceUrl
);
