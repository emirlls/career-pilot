using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Jobs;

/// <summary>
/// Requirements the local model read from a job posting. Skills, experience years and the location are kept only
/// when they appear in the posting; the user reviews the draft and saves it with the job update.
/// </summary>
public record JobRequirementsDto(
    IReadOnlyList<string> RequiredSkills,
    IReadOnlyList<string> PreferredSkills,
    IReadOnlyList<string> LanguageRequirements,
    int? MinimumExperienceYears,
    int? MaximumExperienceYears,
    JobWorkMode? WorkMode,
    EmploymentType? EmploymentType,
    string? Location
);
