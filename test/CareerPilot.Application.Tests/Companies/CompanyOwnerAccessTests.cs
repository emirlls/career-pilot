using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Candidates;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Dtos.TalentPipeline;
using CareerPilot.Dtos.TalentSearch;
using CareerPilot.Entities.Companies;
using CareerPilot.Enums;
using CareerPilot.Managers.Companies;
using CareerPilot.MultiTenancy;
using CareerPilot.Repositories.Companies;
using CareerPilot.Security;
using CareerPilot.Services.Candidates;
using CareerPilot.Services.Companies;
using CareerPilot.Services.TalentPipeline;
using CareerPilot.Services.TalentSearch;
using Microsoft.Extensions.Options;
using Shouldly;
using Volo.Abp;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Security.Claims;
using Xunit;

namespace CareerPilot.Companies;

/// <summary>
/// Accounts are global; a request picks its company with the <c>__tenant</c> header. Ayşe owns company A and invites
/// Mehmet as a second owner, who then manages the same jobs, candidates and evaluations.
/// </summary>
public class CompanyOwnerAccessTests : CareerPilotApplicationTestBase
{
    private static readonly Guid CompanyA = Guid.Parse("c0000000-0000-0000-0000-00000000000a");
    private static readonly Guid CompanyB = Guid.Parse("c0000000-0000-0000-0000-00000000000b");
    private const string MehmetEmail = "mehmet@example.com";

    private static readonly JobSaveDto BackendJob = new(".NET Developer", "Acme", "ABP ve PostgreSQL", ["C#", "Kubernetes"], null, null,
        null, null, "İzmir", JobWorkMode.Hybrid, EmploymentType.FullTime, null, null);

    private readonly RequestedTenantResolveContributor _requestedTenant = new();

    private ICandidateAppService CandidateAppService => GetRequiredService<ICandidateAppService>();
    private ITalentPipelineAppService TalentPipelineAppService => GetRequiredService<ITalentPipelineAppService>();
    private ITalentSearchAppService TalentSearchAppService => GetRequiredService<ITalentSearchAppService>();

    public CompanyOwnerAccessTests()
    {
        GetRequiredService<IOptions<AbpTenantResolveOptions>>().Value.TenantResolvers.Add(_requestedTenant);
    }

    [Fact]
    public async Task A_global_account_acts_in_the_company_its_request_selects()
    {
        using (LoginAs(TestUsers.Ayse))
        {
            (await ResolveAsync(CompanyA)).ShouldBe(CompanyA);
            (await ResolveAsync(null)).ShouldBeNull();
        }

        var tenantUser = TestUsers.Ayse.ToPrincipal();
        tenantUser.Identities.Single().AddClaim(new Claim(AbpClaimTypes.TenantId, CompanyB.ToString()));
        using (GetRequiredService<ICurrentPrincipalAccessor>().Change(tenantUser))
        {
            (await ResolveAsync(CompanyA)).ShouldBe(CompanyB);
        }
    }

    [Fact]
    public async Task An_invited_owner_sees_and_manages_everything_the_inviting_owner_does()
    {
        await JoinAsync(CompanyA, TestUsers.Ayse, CompanyRole.Owner);

        var (job, entry, token) = await AsUserAsync(TestUsers.Ayse, async () =>
        {
            using var company = InCompany(await ResolveAsync(CompanyA));
            var created = await JobAppService.CreateCompanyAsync(BackendJob);

            var candidate = await CandidateAppService.CreateAsync(new CandidateSaveDto(
                "Zeynep Kaya", "zeynep@example.com", null, "İzmir", "Backend Developer", CandidateSource.Referral, null, []));
            var added = await TalentPipelineAppService.AddAsync(new PipelineEntryCreateDto(candidate.Id, created.Id));
            await TalentPipelineAppService.SaveEvaluationAsync(added.Id,
                new CandidateEvaluationSaveDto(EvaluationRecommendation.Yes, "Güçlü", [new EvaluationCriterionDto("C#", 4, null)]));

            var token = await InviteAsync(CompanyA, MehmetEmail, CompanyRole.Owner);
            return (created, added, token);
        });

        await AcceptAsync(TestUsers.Mehmet, token, MehmetEmail);

        await AsUserAsync(TestUsers.Mehmet, async () =>
        {
            using var company = InCompany(await ResolveAsync(CompanyA));

            var jobs = await JobAppService.GetCompanyListAsync(new JobListInput());
            jobs.Items.ShouldHaveSingleItem().Id.ShouldBe(job.Id);
            (await JobAppService.UpdateCompanyAsync(job.Id, BackendJob with { Title = "Kıdemli .NET Developer" }))
                .Title.ShouldBe("Kıdemli .NET Developer");
            (await JobAppService.PublishCompanyAsync(job.Id)).Status.ShouldBe(JobStatus.Published);

            (await TalentPipelineAppService.GetListByJobAsync(job.Id, new PipelineEntryListInput())).ShouldHaveSingleItem().Id.ShouldBe(entry.Id);
            (await TalentPipelineAppService.GetEvaluationsAsync(entry.Id)).ShouldHaveSingleItem().Criteria.Single().Rating.ShouldBe(4);
            (await TalentSearchAppService.SearchForJobAsync(job.Id, new TalentJobSearchDto { PipelineOnly = true }))
                .Items.ShouldHaveSingleItem().CandidateId.ShouldBe(entry.CandidateId);

            await TalentPipelineAppService.ChangeStageAsync(entry.Id, new PipelineStageUpdateDto(PipelineStage.Screening, null));
            (await JobAppService.CloseCompanyAsync(job.Id)).Status.ShouldBe(JobStatus.Closed);
        });
    }

    [Fact]
    public async Task Selecting_a_company_without_an_active_membership_gives_no_access_to_its_jobs()
    {
        await JoinAsync(CompanyA, TestUsers.Ayse, CompanyRole.Owner);
        var job = await AsUserAsync(TestUsers.Ayse, async () =>
        {
            using var company = InCompany(await ResolveAsync(CompanyA));
            return await JobAppService.CreateCompanyAsync(BackendJob);
        });

        await AsUserAsync(TestUsers.Mehmet, async () =>
        {
            using var company = InCompany(await ResolveAsync(CompanyA));
            (await Should.ThrowAsync<BusinessException>(JobAppService.GetCompanyListAsync(new JobListInput())))
                .Code.ShouldBe(ExceptionCodes.CompanyMembership.MembershipRequired);
            (await Should.ThrowAsync<BusinessException>(JobAppService.GetCompanyAsync(job.Id)))
                .Code.ShouldBe(ExceptionCodes.CompanyMembership.MembershipRequired);
            (await Should.ThrowAsync<BusinessException>(JobAppService.CreateCompanyAsync(BackendJob)))
                .Code.ShouldBe(ExceptionCodes.CompanyMembership.MembershipRequired);
            (await Should.ThrowAsync<BusinessException>(JobRequirementExtractionAppService.ExtractCompanyAsync(job.Id)))
                .Code.ShouldBe(ExceptionCodes.CompanyMembership.MembershipRequired);
        });

        await AsUserAsync(TestUsers.Ayse, async () =>
        {
            using var company = InCompany(await ResolveAsync(CompanyB));
            (await Should.ThrowAsync<BusinessException>(JobAppService.GetCompanyListAsync(new JobListInput())))
                .Code.ShouldBe(ExceptionCodes.CompanyMembership.MembershipRequired);
        });
    }

    /// <summary>What the multi-tenancy middleware does with a request: act in the tenant it resolves.</summary>
    private IDisposable InCompany(Guid? tenantId) => GetRequiredService<ICurrentTenant>().Change(tenantId);

    /// <summary>Resolves the tenant of a request that selects the given company, as the multi-tenancy middleware does.</summary>
    private async Task<Guid?> ResolveAsync(Guid? requestedTenantId)
    {
        _requestedTenant.RequestedTenantId = requestedTenantId;
        var result = await GetRequiredService<ITenantResolver>().ResolveTenantIdOrNameAsync();
        return result.TenantIdOrName is null ? null : Guid.Parse(result.TenantIdOrName);
    }

    private async Task JoinAsync(Guid tenantId, TestUser user, CompanyRole role)
    {
        await WithUnitOfWorkAsync(() => GetRequiredService<ICompanyMembershipRepository>().InsertAsync(
            new CompanyMembership(Guid.NewGuid(), tenantId, user.Id, role, DateTime.UtcNow), autoSave: true));
    }

    /// <summary>
    /// The invitation part of <see cref="ICompanyInvitationAppService.CreateAsync"/>, which also checks the inviting owner
    /// against the identity tables of the host database that these tests do not create.
    /// </summary>
    /// <returns>The secret of the invitation link.</returns>
    private async Task<string> InviteAsync(Guid tenantId, string email, CompanyRole role)
    {
        await GetRequiredService<CompanyMembershipManager>().EnsureOwnerAsync(TestUsers.Ayse.Id);
        var created = await GetRequiredService<CompanyInvitationManager>().CreateAsync(
            tenantId, email, role, CompanyInvitationConstants.DefaultValidityHours);
        return created.Token;
    }

    /// <summary>
    /// The membership part of <see cref="ICompanyInvitationAppService.AcceptAsync"/>; the identity, tenant and permission
    /// tables it also reads live in the host database, which these tests do not create.
    /// </summary>
    private async Task AcceptAsync(TestUser user, string token, string verifiedEmail)
    {
        await WithUnitOfWorkAsync(async () =>
        {
            var invitation = await GetRequiredService<CompanyInvitationManager>().GetByTokenAsync(token);
            using (GetRequiredService<ICurrentTenant>().Change(invitation.TenantId))
            {
                return await GetRequiredService<CompanyMembershipManager>().JoinAsync(invitation, user.Id, verifiedEmail);
            }
        });
    }
}
