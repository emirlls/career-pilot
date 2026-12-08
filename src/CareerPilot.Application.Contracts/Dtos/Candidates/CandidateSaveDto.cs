using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Candidates;

/// <param name="Tags">Free labels of the company (e.g. "backend", "2026-campus"); duplicates are merged.</param>
public record CandidateSaveDto(
    string FullName,
    string? Email,
    string? Phone,
    string? Location,
    string? Headline,
    CandidateSource Source,
    string? SourceDetail,
    IReadOnlyList<string>? Tags
);
