using System.Collections.Generic;

namespace CareerPilot.Dtos.MyAccount;

/// <summary>Where the user is on the first-use path: privacy notice, profile, first resume.</summary>
/// <param name="PendingSteps">Steps still open, in the order the client should ask for them.</param>
public record OnboardingDto(
    bool PrivacyNoticeAccepted,
    bool AiProcessingAccepted,
    bool HasProfile,
    long ResumeCount,
    IReadOnlyList<string> PendingSteps,
    bool IsCompleted
);
