using System.Collections.Generic;

namespace CareerPilot.Models.IndividualProfiles;

/// <summary>The structured sections of a profile: written as a whole by the user, merged from an approved resume.</summary>
public record ProfileDetailsData(
    IReadOnlyList<ProfileExperienceData> Experiences,
    IReadOnlyList<ProfileEducationData> Education,
    IReadOnlyList<string> Skills,
    IReadOnlyList<ProfileLanguageData> Languages,
    IReadOnlyList<ProfileCertificationData> Certifications
)
{
    public static ProfileDetailsData Empty { get; } = new([], [], [], [], []);
}
