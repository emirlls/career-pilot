using CareerPilot.Enums.Companies;
using CareerPilot.Constants;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Companies;

public sealed class CompanyInvitation : CreationAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string TokenHash { get; private set; } = string.Empty;
    public CompanyRole Role { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public Guid? AcceptedByUserId { get; private set; }
    public DateTime? AcceptedAt { get; private set; }
    public bool IsRevoked { get; private set; }

    private CompanyInvitation() { }

    public CompanyInvitation(Guid id, Guid tenantId, string email, string tokenHash,
        CompanyRole role, DateTime expiresAt, DateTime now) : base(id)
    {
        TenantId = Check.NotDefaultOrNull<Guid>(tenantId, nameof(tenantId));
        Email = NormalizeEmail(email);
        TokenHash = Check.NotNullOrWhiteSpace(tokenHash, nameof(tokenHash), 64);
        Role = CheckEnum(role);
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

    private static string NormalizeEmail(string email) =>
        Check.NotNullOrWhiteSpace(email, nameof(email), 256).Trim().ToUpperInvariant();

    private static CompanyRole CheckEnum(CompanyRole role)
    {
        if (!Enum.IsDefined(role))
        {
            throw new BusinessException(ExceptionCodes.CompanyMembership.InvalidRole);
        }

        return role;
    }
}
