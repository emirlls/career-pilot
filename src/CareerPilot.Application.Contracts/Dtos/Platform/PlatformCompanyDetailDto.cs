using System.Collections.Generic;

namespace CareerPilot.Dtos.Platform;

/// <param name="Jobs">The company's latest jobs, newest first.</param>
public record PlatformCompanyDetailDto(
    PlatformCompanyDto Company,
    IReadOnlyList<PlatformCompanyMemberDto> Members,
    IReadOnlyList<PlatformJobDto> Jobs
);
