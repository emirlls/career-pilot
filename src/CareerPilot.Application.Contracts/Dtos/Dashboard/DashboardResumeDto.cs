using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Dashboard;

/// <param name="DefaultParseStatus">Status of the default resume's latest analysis; <c>null</c> when it has none.</param>
/// <param name="DefaultHasApprovedParse">Whether matching and the assistant can use the default resume.</param>
public record DashboardResumeDto(
    long Count,
    Guid? DefaultResumeDocumentId,
    string? DefaultFileName,
    ResumeParseStatus? DefaultParseStatus,
    bool DefaultHasApprovedParse
);
