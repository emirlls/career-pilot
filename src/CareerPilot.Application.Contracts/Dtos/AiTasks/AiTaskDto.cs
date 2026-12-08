using System;
using CareerPilot.Dtos.CareerAssistant;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.AiTasks;

/// <param name="Result">The answer text of a chat; the JSON draft of a job requirement extraction.</param>
/// <param name="JobRequirements">The completed draft of a <see cref="AiTaskKind.JobRequirements"/> task.</param>
/// <param name="AttemptCount">How many times the worker has tried the task; transient AI runtime errors are retried.</param>
public record AiTaskDto(
    Guid Id,
    AiTaskKind Kind,
    Guid? JobId,
    AiTaskStatus Status,
    string? Result,
    JobRequirementsDto? JobRequirements,
    CareerAssistantAnswerDto? AssistantAnswer,
    string? ModelName,
    string? FailureCode,
    int AttemptCount,
    DateTime CreationTime,
    DateTime? StartedAt,
    DateTime? CompletedAt
);
