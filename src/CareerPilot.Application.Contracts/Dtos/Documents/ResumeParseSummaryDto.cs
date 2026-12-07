using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Documents;

public record ResumeParseSummaryDto(
    Guid Id,
    Guid ResumeDocumentId,
    int Version,
    ResumeParseStatus Status,
    string? FailureCode,
    int AttemptCount,
    DateTime CreationTime,
    DateTime? CompletedAt
);
