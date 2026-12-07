using CareerPilot.Entities.Companies;
using CareerPilot.Enums.Companies;
using CareerPilot.Repositories.Companies;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Testing;
using Volo.Abp.Uow;
using Xunit;

namespace CareerPilot.Companies;

public sealed class CompanyTenantIsolationTests : AbpIntegratedTest<CareerPilotApplicationTestModule>
{
    protected override void SetAbpApplicationCreationOptions(AbpApplicationCreationOptions options)
    {
        options.UseAutofac();
    }

    [Fact]
    public async Task Membership_queries_stay_in_current_tenant_except_mine_list()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var membershipA = new CompanyMembership(Guid.NewGuid(), tenantA, userId, CompanyRole.Owner, DateTime.UtcNow);
        var membershipB = new CompanyMembership(Guid.NewGuid(), tenantB, userId, CompanyRole.Recruiter, DateTime.UtcNow);

        await InsertMembershipAsync(tenantA, membershipA);
        await InsertMembershipAsync(tenantB, membershipB);

        using (GetRequiredService<ICurrentTenant>().Change(tenantA))
        using (var unitOfWork = GetRequiredService<IUnitOfWorkManager>().Begin(requiresNew: true))
        {
            var repository = GetRequiredService<ICompanyMembershipRepository>();
            var ownMembership = await repository.FindByTenantAndUserIdAsync(tenantA, userId);
            var foreignMembership = await repository.FindByTenantAndUserIdAsync(tenantB, userId);
            var allActiveMemberships = await repository.GetActiveListByUserIdAsync(userId);

            Assert.Equal(tenantA, ownMembership?.TenantId);
            Assert.Null(foreignMembership);
            Assert.Equal(2, allActiveMemberships.Count);
            Assert.Contains(allActiveMemberships, membership => membership.TenantId == tenantA);
            Assert.Contains(allActiveMemberships, membership => membership.TenantId == tenantB);
            await unitOfWork.CompleteAsync();
        }
    }

    [Fact]
    public async Task Invitation_lookup_is_cross_tenant_only_for_token_acceptance()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var invitationB = new CompanyInvitation(
            Guid.NewGuid(), tenantB, "member@example.test", new string('A', 64),
            CompanyRole.Recruiter, DateTime.UtcNow.AddHours(24), DateTime.UtcNow);
        await InsertInvitationAsync(tenantB, invitationB);

        using (GetRequiredService<ICurrentTenant>().Change(tenantA))
        using (var unitOfWork = GetRequiredService<IUnitOfWorkManager>().Begin(requiresNew: true))
        {
            var repository = GetRequiredService<ICompanyInvitationRepository>();
            var crossTenantTokenLookup = await repository.FindByTokenHashAcrossTenantsAsync(invitationB.TokenHash);
            var tenantFilteredList = await repository.GetListAsync();

            Assert.Equal(invitationB.Id, crossTenantTokenLookup?.Id);
            Assert.DoesNotContain(tenantFilteredList, invitation => invitation.Id == invitationB.Id);
            await unitOfWork.CompleteAsync();
        }
    }

    private async Task InsertMembershipAsync(Guid tenantId, CompanyMembership membership)
    {
        using (GetRequiredService<ICurrentTenant>().Change(tenantId))
        using (var unitOfWork = GetRequiredService<IUnitOfWorkManager>().Begin(requiresNew: true))
        {
            await GetRequiredService<ICompanyMembershipRepository>().InsertAsync(membership, autoSave: true);
            await unitOfWork.CompleteAsync();
        }
    }

    private async Task InsertInvitationAsync(Guid tenantId, CompanyInvitation invitation)
    {
        using (GetRequiredService<ICurrentTenant>().Change(tenantId))
        using (var unitOfWork = GetRequiredService<IUnitOfWorkManager>().Begin(requiresNew: true))
        {
            await GetRequiredService<ICompanyInvitationRepository>().InsertAsync(invitation, autoSave: true);
            await unitOfWork.CompleteAsync();
        }
    }
}
