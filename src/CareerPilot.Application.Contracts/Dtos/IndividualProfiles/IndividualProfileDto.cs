using System;
using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.IndividualProfiles;

public record IndividualProfileDto(
    Guid UserId,
    string FirstName,
    string LastName,
    string? Headline,
    string? Location,
    string? Summary,
    string? CareerGoal,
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
