using System;

namespace CareerPilot.Dtos.IndividualProfiles;

public record IndividualProfileDto(
    Guid UserId,
    string FirstName,
    string LastName,
    string? Headline,
    string? Location,
    string? Summary,
    string? CareerGoal,
    string? WorkPreference
);
