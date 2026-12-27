using System;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.JobApplications;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Dtos.TalentPipeline;
using CareerPilot.Dtos.TalentSearch;
using CareerPilot.Entities.Companies;
using CareerPilot.Enums;
using CareerPilot.Managers.MyAccount;
using CareerPilot.Processors;
using CareerPilot.Repositories.Companies;
using CareerPilot.Repositories.Talent;
using CareerPilot.Security;
using CareerPilot.Services.Candidates;
using CareerPilot.Services.TalentPipeline;
using CareerPilot.Services.TalentSearch;
using Shouldly;
using Volo.Abp;
using Volo.Abp.MultiTenancy;
using Xunit;

namespace CareerPilot.Jobs;

/// <summary>
/// Ayşe and Mehmet own company A. Can, an individual user, applies to its published posting with his approved resume;
/// both owners then find him in the posting's pipeline with his match score.
/// </summary>
public class JobApplyTests : CareerPilotApplicationTestBase
{
    private static readonly Guid CompanyA = Guid.Parse("c0000000-0000-0000-0000-00000000000a");

    private static readonly JobSaveDto BackendJob = new(".NET Developer", "Acme", "ABP ve PostgreSQL", ["C#", "Kubernetes"], null, null,
        null, null, "İzmir", JobWorkMode.Hybrid, EmploymentType.FullTime, null, null);

    private ICandidateAppService CandidateAppService => GetRequiredService<ICandidateAppService>();
    private ICandidateResumeAppService CandidateResumeAppService => GetRequiredService<ICandidateResumeAppService>();
    private ITalentPipelineAppService TalentPipelineAppService => GetRequiredService<ITalentPipelineAppService>();
    private ITalentSearchAppService TalentSearchAppService => GetRequiredService<ITalentSearchAppService>();

    [Fact]
    public async Task An_applicant_reaches_both_owners_with_a_copy_of_the_resume_and_a_match_score()
    {
        var job = await PublishAsync();
        var document = await AsUserAsync(TestUsers.Can, () => UploadApprovedResumeAsync());

        var application = await AsUserAsync(TestUsers.Can, async () =>
        {
            (await JobAppService.GetPublishedListAsync(new JobListInput())).Items.ShouldHaveSingleItem().Id.ShouldBe(job.Id);
            (await JobApplicationAppService.FindByJobAsync(job.Id)).ShouldBeNull();

            var applied = await JobApplicationAppService.ApplyAsync(job.Id, new JobApplyDto(document.Id, ShareResume: true));
            (await JobApplicationAppService.FindByJobAsync(job.Id)).ShouldNotBeNull().Id.ShouldBe(applied.Id);
            (await JobApplicationAppService.GetListAsync(new JobApplicationListInput())).Items.ShouldHaveSingleItem().Id.ShouldBe(applied.Id);
            (await Should.ThrowAsync<BusinessException>(
                    JobApplicationAppService.ApplyAsync(job.Id, new JobApplyDto(document.Id, ShareResume: true))))
                .Code.ShouldBe(ExceptionCodes.JobApplication.AlreadyApplied);
            return applied;
        });

        application.JobId.ShouldBe(job.Id);
        application.Position.ShouldBe(job.Title);
        application.Stage.ShouldBe(ApplicationStage.Applied);

        var entry = await AsUserAsync(TestUsers.Ayse, async () =>
        {
            using var company = InCompany(CompanyA);
            var applicant = (await TalentPipelineAppService.GetListByJobAsync(job.Id, new PipelineEntryListInput())).ShouldHaveSingleItem();
            var candidate = await CandidateAppService.GetAsync(applicant.CandidateId);
            candidate.Source.ShouldBe(CandidateSource.Applied);
            candidate.FullName.ShouldBe("Can Aydın");

            var resume = (await CandidateResumeAppService.GetListAsync(candidate.Id)).ShouldHaveSingleItem();
            (await GetRequiredService<CandidateResumeProcessor>().ProcessNextAsync()).ShouldBeTrue();
            await CandidateResumeAppService.ApproveAsync(candidate.Id, resume.Id);
            (await GetRequiredService<CandidateIndexProcessor>().ProcessNextAsync()).ShouldBeTrue();
            return applicant;
        });

        foreach (var owner in new[] { TestUsers.Ayse, TestUsers.Mehmet })
        {
            await AsUserAsync(owner, async () =>
            {
                using var company = InCompany(CompanyA);
                var item = (await TalentSearchAppService.SearchForJobAsync(job.Id, new TalentJobSearchDto { PipelineOnly = true }))
                    .Items.ShouldHaveSingleItem();
                item.CandidateId.ShouldBe(entry.CandidateId);
                item.Match.ShouldNotBeNull().MatchedSkills.ShouldContain("C#");
            });
        }
    }

    [Fact]
    public async Task Applying_needs_consent_to_share_an_approved_resume_and_an_open_posting()
    {
        var job = await PublishAsync();
        var draft = await AsUserAsync(TestUsers.Ayse, async () =>
        {
            using var company = InCompany(CompanyA);
            return await JobAppService.CreateCompanyAsync(BackendJob with { Title = "Taslak" });
        });

        await AsUserAsync(TestUsers.Can, async () =>
        {
            var approved = await UploadApprovedResumeAsync();
            var unparsed = await UploadResumeAsync("ikinci.pdf");

            (await Should.ThrowAsync<BusinessException>(JobApplicationAppService.ApplyAsync(job.Id, new JobApplyDto(approved.Id, ShareResume: false))))
                .Code.ShouldBe(ExceptionCodes.JobApplication.ResumeSharingConsentRequired);
            (await Should.ThrowAsync<BusinessException>(JobApplicationAppService.ApplyAsync(job.Id, new JobApplyDto(unparsed.Id, ShareResume: true))))
                .Code.ShouldBe(ExceptionCodes.JobApplication.ApprovedResumeRequired);
            (await Should.ThrowAsync<BusinessException>(JobApplicationAppService.ApplyAsync(draft.Id, new JobApplyDto(approved.Id, ShareResume: true))))
                .Code.ShouldBe(ExceptionCodes.Job.NotFound);
        });

        var mehmetsResume = await AsUserAsync(TestUsers.Mehmet, () => UploadApprovedResumeAsync());
        await AsUserAsync(TestUsers.Can, async () =>
        {
            (await Should.ThrowAsync<BusinessException>(
                    JobApplicationAppService.ApplyAsync(job.Id, new JobApplyDto(mehmetsResume.Id, ShareResume: true))))
                .Code.ShouldBe(ExceptionCodes.ResumeDocument.NotFound);
        });
    }

    [Fact]
    public async Task Deleting_the_personal_data_keeps_the_company_copy_without_the_link_to_the_account()
    {
        var job = await PublishAsync();
        await AsUserAsync(TestUsers.Can, async () =>
        {
            var document = await UploadApprovedResumeAsync();
            await JobApplicationAppService.ApplyAsync(job.Id, new JobApplyDto(document.Id, ShareResume: true));
        });

        await WithUnitOfWorkAsync(() => GetRequiredService<PersonalDataManager>().DeleteAsync(TestUsers.Can.Id));

        await AsUserAsync(TestUsers.Ayse, async () =>
        {
            using var company = InCompany(CompanyA);
            var applicant = (await TalentPipelineAppService.GetListByJobAsync(job.Id, new PipelineEntryListInput())).ShouldHaveSingleItem();
            (await CandidateResumeAppService.GetListAsync(applicant.CandidateId)).ShouldHaveSingleItem();
            var candidate = await GetRequiredService<ICandidateRepository>().FindAcrossTenantsAsync(applicant.CandidateId);
            candidate.ShouldNotBeNull().ApplicantUserId.ShouldBeNull();
        });
    }

    private async Task<JobDto> PublishAsync()
    {
        await JoinAsync(TestUsers.Ayse, CompanyRole.Owner);
        await JoinAsync(TestUsers.Mehmet, CompanyRole.Owner);
        return await AsUserAsync(TestUsers.Ayse, async () =>
        {
            using var company = InCompany(CompanyA);
            var created = await JobAppService.CreateCompanyAsync(BackendJob);
            return await JobAppService.PublishCompanyAsync(created.Id);
        });
    }

    private IDisposable InCompany(Guid tenantId) => GetRequiredService<ICurrentTenant>().Change(tenantId);

    private async Task JoinAsync(TestUser user, CompanyRole role)
    {
        await WithUnitOfWorkAsync(() => GetRequiredService<ICompanyMembershipRepository>().InsertAsync(
            new CompanyMembership(Guid.NewGuid(), CompanyA, user.Id, role, DateTime.UtcNow), autoSave: true));
    }
}
