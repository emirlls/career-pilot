using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.JobApplications;

public record JobApplicationStageHistoryDto(ApplicationStage Stage, DateTime ChangedAt, string? Note);
