using System;
using CareerPilot.Constants;
using CareerPilot.Enums;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Companies;

/// <summary>A global user's membership in one company tenant; a user can belong to several companies.</summary>
public class CompanyMembership : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public CompanyRole Role { get; private set; }
    public DateTime JoinedAt { get; private set; }
    public bool IsActive { get; private set; }

    protected CompanyMembership()
    {
    }

    public CompanyMembership(Guid id, Guid tenantId, Guid userId, CompanyRole role, DateTime joinedAt) : base(id)
    {
        TenantId = Check.NotDefaultOrNull<Guid>(tenantId, nameof(tenantId));
        UserId = Check.NotDefaultOrNull<Guid>(userId, nameof(userId));
        Role = EnsureValidRole(role);
        JoinedAt = joinedAt;
        IsActive = true;
    }

    public void ChangeRole(CompanyRole role)
    {
        Role = EnsureValidRole(role);
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Reactivate(CompanyRole role)
    {
        if (IsActive)
        {
            throw new BusinessException(ExceptionCodes.CompanyMembership.AlreadyActive);
        }

        Role = EnsureValidRole(role);
        IsActive = true;
    }

    internal static CompanyRole EnsureValidRole(CompanyRole role)
    {
        if (!Enum.IsDefined(role))
        {
            throw new BusinessException(ExceptionCodes.CompanyMembership.InvalidRole)
                .WithData(ExceptionDataKeys.Parameter, nameof(role));
        }

        return role;
    }
}
