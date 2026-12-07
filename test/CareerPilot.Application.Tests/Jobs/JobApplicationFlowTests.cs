using System.Linq;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.JobApplications;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Enums;
using CareerPilot.Security;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Jobs;

public class JobApplicationFlowTests : CareerPilotApplicationTestBase
{
    private static readonly JobSaveDto Job = new(".NET Developer", "Acme", "ABP ve PostgreSQL", ["C#", "c#", " PostgreSQL "], null, null,
        2, 5, "İstanbul", JobWorkMode.Hybrid, EmploymentType.FullTime, null, null);

    [Fact]
    public async Task A_saved_job_is_tracked_through_its_application_stages()
    {
        var job = await JobAppService.CreatePersonalAsync(Job);
        job.Status.ShouldBe(JobStatus.Saved);
        job.RequiredSkills.ShouldBe(["C#", "PostgreSQL"]);

        var application = await JobApplicationAppService.CreateAsync(
            new JobApplicationSaveDto(job.Id, job.Title, job.CompanyName, "LinkedIn", null, null, null, null));
        await JobApplicationAppService.ChangeStageAsync(application.Id, new JobApplicationStageChangeDto(ApplicationStage.Applied, "Gönderildi"));
        var interview = await JobApplicationAppService.ChangeStageAsync(application.Id, new JobApplicationStageChangeDto(ApplicationStage.Interview, null));

        interview.Stage.ShouldBe(ApplicationStage.Interview);
        interview.StageHistory.Select(h => h.Stage).ShouldBe([ApplicationStage.Saved, ApplicationStage.Applied, ApplicationStage.Interview]);
    }

    [Fact]
    public async Task Another_users_job_cannot_be_linked_or_read()
    {
        var job = await JobAppService.CreatePersonalAsync(Job);

        await AsUserAsync(TestUsers.Mehmet, async () =>
        {
            (await Should.ThrowAsync<BusinessException>(JobAppService.GetPersonalAsync(job.Id))).Code.ShouldBe(ExceptionCodes.Job.NotFound);
            (await Should.ThrowAsync<BusinessException>(JobApplicationAppService.CreateAsync(
                    new JobApplicationSaveDto(job.Id, "x", "y", null, null, null, null, null))))
                .Code.ShouldBe(ExceptionCodes.JobApplication.JobNotFound);
        });
    }

    [Fact]
    public async Task Company_jobs_need_a_company_context()
    {
        var exception = await Should.ThrowAsync<BusinessException>(JobAppService.CreateCompanyAsync(Job));

        exception.Code.ShouldBe(ExceptionCodes.Job.TenantRequired);
    }
}
