using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Companies;

/// <param name="Token">The secret of the invitation link; returned only once, when the invitation is created.</param>
/// <param name="EmailSent">Whether the link was mailed to the invited address; set only when the invitation is created.</param>
public record CompanyInvitationDto(
    Guid Id,
    Guid TenantId,
    string Email,
    CompanyRole Role,
    DateTime ExpiresAt,
    bool IsAccepted,
    bool IsRevoked,
    string? Token,
    bool? EmailSent = null
);
