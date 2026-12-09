using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Enums;
using CareerPilot.Security;
using CareerPilot.Talent;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Jobs;

/// <summary>A member turns a job saved in their personal workspace into a draft of their company.</summary>
public class JobCopyToCompanyTests : TalentTestBase
{
    private static readonly JobSaveDto SavedJob = new(".NET Developer", "Globex", "ABP ve PostgreSQL", ["C#", "PostgreSQL"], ["Docker"],
        ["İngilizce"], 2, 5, "İzmir", JobWorkMode.Hybrid, EmploymentType.FullTime, null, "https://example.com/ilan");

    [Fact]
    public async Task A_saved_job_becomes_a_company_draft_that_can_be_published()
    {
        var personal = await JobAppService.CreatePersonalAsync(SavedJob);

        using (InCompany(CompanyA))
        {
            var draft = await JobAppService.CopyPersonalToCompanyAsync(personal.Id);

            draft.Id.ShouldNotBe(personal.Id);
            draft.Status.ShouldBe(JobStatus.Draft);
            draft.Title.ShouldBe(SavedJob.Title);
            draft.RequiredSkills.ShouldBe(SavedJob.RequiredSkills);
            draft.PreferredSkills.ShouldBe(SavedJob.PreferredSkills!);
            draft.MinimumExperienceYears.ShouldBe(2);

            (await JobAppService.PublishCompanyAsync(draft.Id)).Status.ShouldBe(JobStatus.Published);
        }

        (await JobAppService.GetPersonalAsync(personal.Id)).Status.ShouldBe(JobStatus.Saved);
    }

    [Fact]
    public async Task Someone_elses_saved_job_cannot_be_copied()
    {
        var personal = await AsUserAsync(TestUsers.Mehmet, () => JobAppService.CreatePersonalAsync(SavedJob));

        using (InCompany(CompanyA))
        {
            (await Should.ThrowAsync<BusinessException>(JobAppService.CopyPersonalToCompanyAsync(personal.Id)))
                .Code.ShouldBe(ExceptionCodes.Job.NotFound);
        }
    }

    [Fact]
    public async Task Copying_needs_a_company_the_user_is_a_member_of()
    {
        var personal = await JobAppService.CreatePersonalAsync(SavedJob);

        (await Should.ThrowAsync<BusinessException>(JobAppService.CopyPersonalToCompanyAsync(personal.Id)))
            .Code.ShouldBe(ExceptionCodes.Job.TenantRequired);

        using (InCompany(CompanyB))
        {
            (await Should.ThrowAsync<BusinessException>(JobAppService.CopyPersonalToCompanyAsync(personal.Id)))
                .Code.ShouldBe(ExceptionCodes.CompanyMembership.MembershipRequired);
        }
    }
}
