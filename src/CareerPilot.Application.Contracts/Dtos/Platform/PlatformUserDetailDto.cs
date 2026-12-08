using System.Collections.Generic;

namespace CareerPilot.Dtos.Platform;

/// <param name="Applications">The user's latest applications, newest first.</param>
public record PlatformUserDetailDto(
    PlatformUserDto User,
    IReadOnlyList<PlatformUserMembershipDto> Memberships,
    IReadOnlyList<PlatformResumeDocumentDto> Resumes,
    IReadOnlyList<PlatformJobApplicationDto> Applications,
    long PersonalJobs
);
