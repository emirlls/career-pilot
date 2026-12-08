using System;

namespace CareerPilot.Dtos.JobApplications;

/// <summary>Details of an application record; used to create and to update one.</summary>
/// <param name="JobId">Optional personal saved job the application belongs to.</param>
public record JobApplicationSaveDto(
    Guid? JobId,
    string Position,
    string CompanyName,
    string? Source,
    string? JobUrl,
    string? Notes,
    DateTime? AppliedAt,
    DateTime? FollowUpAt
);
