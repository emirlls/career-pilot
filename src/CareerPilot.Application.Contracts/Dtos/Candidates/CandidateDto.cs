using System;
using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Candidates;

/// <param name="CurrentResumeId">The latest approved resume version, the one search uses.</param>
/// <remarks>Who created and changed the candidate is in the audit trail.</remarks>
public record CandidateDto(
    Guid Id,
    string FullName,
    string? Email,
    string? Phone,
    string? Location,
    string? Headline,
    CandidateSource Source,
    string? SourceDetail,
    IReadOnlyList<string> Tags,
    CandidateStatus Status,
    Guid? CurrentResumeId,
    DateTime CreationTime,
    DateTime? LastModificationTime
);
