using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Candidates;

/// <param name="TargetId">The resume, note, pipeline entry or evaluation acted on.</param>
/// <param name="Details">A short code such as a stage name; never candidate content.</param>
public record TalentAuditEntryDto(
    Guid Id,
    Guid? CandidateId,
    Guid ActorUserId,
    TalentAuditAction Action,
    DateTime OccurredAt,
    Guid? TargetId,
    string? Details
);
