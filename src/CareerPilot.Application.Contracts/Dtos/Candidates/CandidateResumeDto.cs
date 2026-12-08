using System;
using CareerPilot.Dtos.Documents;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Candidates;

/// <param name="Result">The AI draft (or the reviewed, approved version); only in the single-resume answer.</param>
/// <param name="ExtractedText">The text read from the file; only in the single-resume answer.</param>
/// <param name="IsCurrent">The approved version search uses.</param>
public record CandidateResumeDto(
    Guid Id,
    Guid CandidateId,
    int Version,
    string FileName,
    string ContentType,
    long SizeInBytes,
    string Sha256,
    DateTime UploadedAt,
    Guid UploadedByUserId,
    ResumeParseStatus ParseStatus,
    string? FailureCode,
    int AttemptCount,
    DateTime? ParsedAt,
    string? ModelName,
    string? PromptVersion,
    DateTime? ApprovedAt,
    Guid? ApprovedByUserId,
    CandidateIndexStatus IndexStatus,
    string? IndexFailureCode,
    DateTime? IndexedAt,
    bool IsCurrent,
    ParsedResumeDto? Result,
    string? ExtractedText
);
