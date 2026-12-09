using System;
using CareerPilot.Enums;

namespace CareerPilot.LiveUpdates;

/// <summary>What the browser is told when background AI work of the user finished, or saved a first part of its result.</summary>
/// <param name="Subject">A short title of the record (file name, job title, role), for the message shown to the user.</param>
/// <param name="InProgress">
/// <c>true</c> when the work saved a first part and goes on (the page reloads quietly); <c>false</c> when it finished.
/// </param>
public sealed record LiveEventDto(
    LiveEventKind Kind,
    Guid SubjectId,
    string? Subject,
    bool Succeeded,
    string? FailureCode,
    Guid? TenantId,
    bool InProgress
);
