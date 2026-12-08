using CareerPilot.Enums;

namespace CareerPilot.Dtos.JobApplications;

public record JobApplicationStageChangeDto(ApplicationStage Stage, string? Note);
