using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.JobMatches;

/// <summary>
/// A resume–job match. <see cref="OverallScore"/> supports the user's own judgement; it is not a hiring decision
/// and is shown together with its reasons and evidence in <see cref="Report"/>.
/// </summary>
public record JobMatchDto(
    Guid Id,
    Guid JobId,
    Guid ResumeDocumentId,
    Guid ResumeParseId,
    JobMatchStatus Status,
    int? OverallScore,
    string ScoringVersion,
    string? EmbeddingModel,
    bool SemanticMatchingUsed,
    JobMatchReportDto? Report,
    string? FailureCode,
    int AttemptCount,
    DateTime CreationTime,
    DateTime? CompletedAt
);
