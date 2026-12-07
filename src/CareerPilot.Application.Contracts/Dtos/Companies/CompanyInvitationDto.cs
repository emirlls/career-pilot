using System;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Companies;

/// <param name="Token">The secret of the invitation link; returned only once, when the invitation is created.</param>
public record CompanyInvitationDto(
    Guid Id,
    Guid TenantId,
    string Email,
    CompanyRole Role,
    DateTime ExpiresAt,
    bool IsAccepted,
    bool IsRevoked,
    string? Token
);
