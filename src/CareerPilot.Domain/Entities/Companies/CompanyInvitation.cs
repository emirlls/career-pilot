using System;
using CareerPilot.Constants;
using CareerPilot.Enums;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Companies;

/// <summary>
/// A single-use, e-mail bound invitation into a company tenant. Only the hash of the token is stored.
/// Created through <see cref="Managers.Companies.CompanyInvitationManager"/>.
/// </summary>
public class CompanyInvitation : CreationAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public string Email { get; private set; } = default!;
    public string TokenHash { get; private set; } = default!;
    public CompanyRole Role { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public Guid? AcceptedByUserId { get; private set; }
    public DateTime? AcceptedAt { get; private set; }
    public bool IsRevoked { get; private set; }

    protected CompanyInvitation()
    {
    }

    internal CompanyInvitation(
        Guid id,
        Guid tenantId,
        string email,
        string tokenHash,
        CompanyRole role,
        DateTime expiresAt,
        DateTime now
    ) : base(id)
    {
        TenantId = Check.NotDefaultOrNull<Guid>(tenantId, nameof(tenantId));
        Email = NormalizeEmail(email);
        TokenHash = Check.NotNullOrWhiteSpace(tokenHash, nameof(tokenHash), CompanyInvitationConstants.TokenHashLength);
        Role = CompanyMembership.EnsureValidRole(role);
        if (expiresAt <= now)
        {
            throw new BusinessException(ExceptionCodes.CompanyInvitation.InvalidExpiry);
        }

        ExpiresAt = expiresAt;
    }

    public bool IsUsableAt(DateTime now) => !IsRevoked && AcceptedAt is null && now < ExpiresAt;

    public void Accept(Guid userId, string email, DateTime now)
    {
        EnsureUsableAt(now);
        if (!string.Equals(Email, NormalizeEmail(email), StringComparison.Ordinal))
        {
            throw new BusinessException(ExceptionCodes.CompanyInvitation.EmailMismatch);
        }

        AcceptedByUserId = Check.NotDefaultOrNull<Guid>(userId, nameof(userId));
        AcceptedAt = now;
    }

    public void Revoke()
    {
        if (AcceptedAt is not null)
        {
            throw new BusinessException(ExceptionCodes.CompanyInvitation.AlreadyAccepted);
        }

        IsRevoked = true;
    }

    public void EnsureUsableAt(DateTime now)
    {
        if (IsRevoked)
        {
            throw new BusinessException(ExceptionCodes.CompanyInvitation.Revoked);
        }

        if (AcceptedAt is not null)
        {
            throw new BusinessException(ExceptionCodes.CompanyInvitation.AlreadyAccepted);
        }

        if (now >= ExpiresAt)
        {
            throw new BusinessException(ExceptionCodes.CompanyInvitation.Expired);
        }
    }

    private static string NormalizeEmail(string email)
    {
        return Check.NotNullOrWhiteSpace(email, nameof(email), CompanyInvitationConstants.EmailMaxLength)
            .Trim()
            .ToUpperInvariant();
    }
}
