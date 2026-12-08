using System;
using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.JobApplications;

public record JobApplicationDto(
    Guid Id,
    Guid? JobId,
    string Position,
    string CompanyName,
    string? Source,
    string? JobUrl,
    string? Notes,
    DateTime? AppliedAt,
    DateTime? FollowUpAt,
    ApplicationStage Stage,
    IReadOnlyList<JobApplicationStageHistoryDto> StageHistory,
    DateTime CreationTime
);
