using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.AiTasks;

/// <param name="AttemptCount">How many times the worker has tried the task; transient AI runtime errors are retried.</param>
public record AiTaskDto(
    Guid Id,
    AiTaskStatus Status,
    string? Result,
    string? ModelName,
    string? FailureCode,
    int AttemptCount,
    DateTime CreationTime,
    DateTime? StartedAt,
    DateTime? CompletedAt
);
