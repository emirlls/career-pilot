using System;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.JobMatches;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Entities.Companies;
using CareerPilot.Enums;
using CareerPilot.Repositories.Companies;
using CareerPilot.Security;
using Shouldly;
using Volo.Abp;
using Volo.Abp.MultiTenancy;
using Xunit;

namespace CareerPilot.Matching;

/// <summary>
/// Ayşe publishes a posting for company A; Can scores his fit with it before applying. The score belongs to Can and
/// is computed once for the same resume and requirements.
/// </summary>
public class PublishedJobMatchTests : CareerPilotApplicationTestBase
{
    private static readonly Guid CompanyA = Guid.Parse("c0000000-0000-0000-0000-00000000000a");

    private static readonly JobSaveDto BackendJob = new(".NET Developer", "Acme", "ABP ve PostgreSQL", ["C#", "Kubernetes"], ["PostgreSQL"],
        null, null, null, "İzmir", JobWorkMode.Hybrid, EmploymentType.FullTime, null, null);

    [Fact]
    public async Task A_user_scores_an_opening_once_and_sees_the_result_on_it()
    {
        var job = await PublishAsync(BackendJob);

        await AsUserAsync(TestUsers.Can, async () =>
        {
            var document = await UploadApprovedResumeAsync();

            var queued = await JobMatchAppService.CreatePublishedAsync(job.Id, new JobMatchCreateDto(null));
            queued.JobId.ShouldBe(job.Id);
            queued.ResumeDocumentId.ShouldBe(document.Id);
            (await JobMatchProcessor.ProcessNextAsync()).ShouldBeTrue();

            var again = await JobMatchAppService.CreatePublishedAsync(job.Id, new JobMatchCreateDto(document.Id));
            again.Id.ShouldBe(queued.Id);
            again.Status.ShouldBe(JobMatchStatus.Completed);
            again.OverallScore.ShouldNotBeNull();
            (await JobMatchProcessor.ProcessNextAsync()).ShouldBeFalse();

            var listed = await JobMatchAppService.GetListAsync(new JobMatchListInput { JobId = job.Id });
            listed.Items.ShouldHaveSingleItem().Id.ShouldBe(queued.Id);
        });
    }

    [Fact]
    public async Task Another_resume_is_scored_again()
    {
        var job = await PublishAsync(BackendJob);

        await AsUserAsync(TestUsers.Can, async () =>
        {
            await UploadApprovedResumeAsync();
            var first = await JobMatchAppService.CreatePublishedAsync(job.Id, new JobMatchCreateDto(null));
            await JobMatchProcessor.ProcessNextAsync();

            var other = await UploadApprovedResumeAsync();
            var second = await JobMatchAppService.CreatePublishedAsync(job.Id, new JobMatchCreateDto(other.Id));

            second.Id.ShouldNotBe(first.Id);
            second.Status.ShouldBe(JobMatchStatus.Pending);
        });
    }

    [Fact]
    public async Task An_opening_without_requirements_or_not_published_is_not_scored()
    {
        var bare = await PublishAsync(BackendJob with { RequiredSkills = [], PreferredSkills = [] });
        var draft = await AsUserAsync(TestUsers.Ayse, async () =>
        {
            using var company = InCompany(CompanyA);
            return await JobAppService.CreateCompanyAsync(BackendJob);
        });

        await AsUserAsync(TestUsers.Can, async () =>
        {
            await UploadApprovedResumeAsync();
            (await Should.ThrowAsync<BusinessException>(JobMatchAppService.CreatePublishedAsync(bare.Id, new JobMatchCreateDto(null))))
                .Code.ShouldBe(ExceptionCodes.JobMatch.JobHasNoRequirements);
            (await Should.ThrowAsync<BusinessException>(JobMatchAppService.CreatePublishedAsync(draft.Id, new JobMatchCreateDto(null))))
                .Code.ShouldBe(ExceptionCodes.Job.NotFound);
        });
    }

    private async Task<JobDto> PublishAsync(JobSaveDto job)
    {
        await WithUnitOfWorkAsync(() => GetRequiredService<ICompanyMembershipRepository>().InsertAsync(
            new CompanyMembership(Guid.NewGuid(), CompanyA, TestUsers.Ayse.Id, CompanyRole.Owner, DateTime.UtcNow), autoSave: true));
        return await AsUserAsync(TestUsers.Ayse, async () =>
        {
            using var company = InCompany(CompanyA);
            var created = await JobAppService.CreateCompanyAsync(job);
            return await JobAppService.PublishCompanyAsync(created.Id);
        });
    }

    private IDisposable InCompany(Guid tenantId) => GetRequiredService<ICurrentTenant>().Change(tenantId);
}
