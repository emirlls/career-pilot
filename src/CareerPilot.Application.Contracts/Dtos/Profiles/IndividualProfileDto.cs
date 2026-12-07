namespace CareerPilot.Dtos.Profiles;

public sealed record IndividualProfileDto(
    Guid UserId,
    string FirstName,
    string LastName,
    string? Headline,
    string? Location,
    string? Summary,
    string? CareerGoal,
    string? WorkPreference);
