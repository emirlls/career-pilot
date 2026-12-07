using CareerPilot.Entities.Companies;
using CareerPilot.Enums.Companies;
using Xunit;

namespace CareerPilot.Domain.Tests.Companies;

public sealed class CompanyMembershipTests
{
    [Fact]
    public void Same_user_can_hold_memberships_in_multiple_companies()
    {
        var userId = Guid.NewGuid();
        var first = new CompanyMembership(Guid.NewGuid(), Guid.NewGuid(), userId, CompanyRole.Owner, DateTime.UtcNow);
        var second = new CompanyMembership(Guid.NewGuid(), Guid.NewGuid(), userId, CompanyRole.Recruiter, DateTime.UtcNow);

        Assert.Equal(userId, first.UserId);
        Assert.Equal(userId, second.UserId);
        Assert.NotEqual(first.TenantId, second.TenantId);
    }

    [Fact]
    public void Deactivated_membership_can_be_reactivated()
    {
        var membership = new CompanyMembership(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), CompanyRole.Recruiter, DateTime.UtcNow);

        membership.Deactivate();
        Assert.False(membership.IsActive);

        membership.Reactivate();
        Assert.True(membership.IsActive);
    }
}
