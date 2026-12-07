using CareerPilot.Enums.Companies;

namespace CareerPilot.Dtos.Companies;

public sealed record CompanyInvitationDto(
    Guid Id,
    Guid TenantId,
    string Email,
    CompanyRole Role,
    DateTime ExpiresAt,
    bool IsAccepted,
    bool IsRevoked,
    string? Token);
