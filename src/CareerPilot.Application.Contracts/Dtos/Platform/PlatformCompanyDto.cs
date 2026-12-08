using System;

namespace CareerPilot.Dtos.Platform;

public record PlatformCompanyDto(Guid Id, string Name, DateTime CreationTime, int ActiveMembers, long Jobs, long Candidates);
