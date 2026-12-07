namespace CareerPilot.Dtos.IndividualProfiles;

public record IndividualProfileUpdateDto(
    string FirstName,
    string LastName,
    string? Headline,
    string? Location,
    string? Summary,
    string? CareerGoal,
    string? WorkPreference
);
