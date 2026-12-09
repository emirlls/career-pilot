using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Models.Matching;

/// <summary>
/// The reviewed requirements of the job. The maximum experience is left out on purpose: penalising "too much
/// experience" works as an age proxy.
/// </summary>
public record MatchJob(
    string Title,
    IReadOnlyList<string> RequiredSkills,
    IReadOnlyList<string> PreferredSkills,
    IReadOnlyList<string> LanguageRequirements,
    int? MinimumExperienceYears,
    string? Location,
    JobWorkMode WorkMode,
    EmploymentType EmploymentType
)
{
    /// <summary>Whether there is anything to compare a resume with: skills, languages or a minimum experience.</summary>
    public bool HasRequirements =>
        RequiredSkills.Count + PreferredSkills.Count + LanguageRequirements.Count > 0 || MinimumExperienceYears is not null;
}
