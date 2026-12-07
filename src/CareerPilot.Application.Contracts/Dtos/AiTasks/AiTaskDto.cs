using CareerPilot.Enums.AiTasks;

namespace CareerPilot.Dtos.AiTasks;

public sealed record AiTaskDto(
    Guid Id,
    AiTaskStatus Status,
    string? Result,
    string? ModelName,
    string? FailureCode,
    DateTime CreationTime,
    DateTime? StartedAt,
    DateTime? CompletedAt);
