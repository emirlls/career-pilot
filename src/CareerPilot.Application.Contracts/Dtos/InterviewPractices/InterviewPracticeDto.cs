using System;
using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.InterviewPractices;

public record InterviewPracticeDto(
    Guid Id,
    Guid? JobId,
    string TargetRole,
    InterviewLanguage Language,
    InterviewPracticeStatus Status,
    string? FailureCode,
    IReadOnlyList<InterviewQuestionDto> Questions,
    DateTime CreationTime
);
