using System;
using CareerPilot.Enums;

namespace CareerPilot.LiveUpdates;

/// <summary>
/// Background AI work saved a first part of its result and goes on (a resume overview before its work history).
/// Published in the unit of work that stores that part; it is shown on the page but not kept as a notification.
/// </summary>
public sealed record WorkProgressedEto(Guid UserId, Guid? TenantId, LiveEventKind Kind, Guid SubjectId, string? Subject);
