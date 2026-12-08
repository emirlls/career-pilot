using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.IndividualProfiles;

/// <summary>The structured profile sections and job preferences; every list replaces the stored one.</summary>
public record IndividualProfileDetailsUpdateDto(
    IReadOnlyList<ProfileExperienceDto> Experiences,
    IReadOnlyList<ProfileEducationDto> Education,
    IReadOnlyList<string> Skills,
    IReadOnlyList<ProfileLanguageDto> Languages,
    IReadOnlyList<ProfileCertificationDto> Certifications,
    IReadOnlyList<string> TargetPositions,
    IReadOnlyList<string> PreferredLocations,
    IReadOnlyList<JobWorkMode> WorkModes,
    IReadOnlyList<EmploymentType> EmploymentTypes
);
