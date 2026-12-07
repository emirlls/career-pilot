using CareerPilot.Enums.Companies;
using CareerPilot.Constants;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Companies;

public sealed class CompanyMembership : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public CompanyRole Role { get; private set; }
    public DateTime JoinedAt { get; private set; }
    public bool IsActive { get; private set; }

    private CompanyMembership() { }

    public CompanyMembership(Guid id, Guid tenantId, Guid userId, CompanyRole role, DateTime joinedAt) : base(id)
    {
        TenantId = Check.NotDefaultOrNull<Guid>(tenantId, nameof(tenantId));
        UserId = Check.NotDefaultOrNull<Guid>(userId, nameof(userId));
        Role = CheckEnum(role, nameof(role));
        JoinedAt = joinedAt;
        IsActive = true;
    }

    public void ChangeRole(CompanyRole role) => Role = CheckEnum(role, nameof(role));

    public void Deactivate() => IsActive = false;

    public void Reactivate() => IsActive = true;

    private static CompanyRole CheckEnum(CompanyRole value, string parameterName)
    {
        if (!Enum.IsDefined(value))
        {
            throw new BusinessException(ExceptionCodes.CompanyMembership.InvalidRole)
                .WithData(ExceptionDataKeys.Parameter, parameterName);
        }

        return value;
    }
}
