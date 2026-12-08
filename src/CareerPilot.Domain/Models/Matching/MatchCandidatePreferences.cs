using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Models.Matching;

/// <summary>Job preferences the user entered on the profile; empty lists mean "not set", not "none".</summary>
public record MatchCandidatePreferences(
    IReadOnlyList<string> PreferredLocations,
    IReadOnlyList<JobWorkMode> WorkModes,
    IReadOnlyList<EmploymentType> EmploymentTypes
)
{
    public static MatchCandidatePreferences None { get; } = new([], [], []);
}
