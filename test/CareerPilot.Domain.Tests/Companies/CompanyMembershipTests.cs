using System;
using CareerPilot.Constants;
using CareerPilot.Entities.Companies;
using CareerPilot.Enums;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Companies;

public class CompanyMembershipTests
{
    [Fact]
    public void A_deactivated_member_can_rejoin_with_a_new_role()
    {
        var membership = new CompanyMembership(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), CompanyRole.Recruiter, DateTime.UtcNow);

        membership.Deactivate();
        membership.Reactivate(CompanyRole.HiringManager);

        membership.IsActive.ShouldBeTrue();
        membership.Role.ShouldBe(CompanyRole.HiringManager);
    }

    [Fact]
    public void An_active_member_cannot_join_again()
    {
        var membership = new CompanyMembership(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), CompanyRole.Recruiter, DateTime.UtcNow);

        Should.Throw<BusinessException>(() => membership.Reactivate(CompanyRole.Owner))
            .Code.ShouldBe(ExceptionCodes.CompanyMembership.AlreadyActive);
    }

    [Fact]
    public void Unknown_roles_are_rejected()
    {
        Should.Throw<BusinessException>(() =>
                new CompanyMembership(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), (CompanyRole)99, DateTime.UtcNow))
            .Code.ShouldBe(ExceptionCodes.CompanyMembership.InvalidRole);
    }
}
