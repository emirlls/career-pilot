using System.Linq;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.CareerNotes;
using CareerPilot.Dtos.InterviewPractices;
using CareerPilot.Dtos.JobApplications;
using CareerPilot.Dtos.JobMatches;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Enums;
using CareerPilot.Security;
using Shouldly;
using Xunit;

namespace CareerPilot.Dashboard;

public class IndividualDashboardTests : CareerPilotApplicationTestBase
{
    private static readonly JobSaveDto Job = new("Backend Developer", "Acme", "C# ve PostgreSQL.", ["C#"], ["PostgreSQL"], [], null,
        null, null, JobWorkMode.Remote, EmploymentType.FullTime, null, null);

    [Fact]
    public async Task A_new_user_sees_an_empty_overview()
    {
        var dashboard = await IndividualDashboardAppService.GetMineAsync();

        dashboard.Resumes.Count.ShouldBe(0);
        dashboard.Resumes.DefaultResumeDocumentId.ShouldBeNull();
        dashboard.Applications.Total.ShouldBe(0);
        dashboard.Applications.ByStage.Count.ShouldBe(System.Enum.GetValues<ApplicationStage>().Length);
        dashboard.Applications.ByStage.ShouldAllBe(s => s.Count == 0);
        dashboard.RecentMatches.ShouldBeEmpty();
        dashboard.PendingAiTaskCount.ShouldBe(0);
        dashboard.Onboarding.ShouldNotBeNull();
    }

    [Fact]
    public async Task The_overview_summarizes_the_users_own_records()
    {
        var document = await UploadApprovedResumeAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);
        var applied = await JobApplicationAppService.CreateAsync(new JobApplicationSaveDto(job.Id, job.Title, job.CompanyName, null, null,
            null, Clock.Now, Clock.Now.AddDays(3)));
        await JobApplicationAppService.ChangeStageAsync(applied.Id, new JobApplicationStageChangeDto(ApplicationStage.Applied, null));
        await JobApplicationAppService.CreateAsync(new JobApplicationSaveDto(null, "Eski", "Beta", null, null, null, null, Clock.Now.AddDays(-1)));
        await JobApplicationAppService.CreateAsync(new JobApplicationSaveDto(null, "Uzak", "Gama", null, null, null, null, Clock.Now.AddDays(60)));
        await CareerNoteAppService.CreateAsync(new CareerNoteSaveDto("Not", "İçerik", job.Id));
        await JobMatchAppService.CreatePersonalAsync(job.Id, new JobMatchCreateDto(null));
        var practice = await InterviewPracticeAppService.CreateAsync(new InterviewPracticeCreateDto(job.Title, null, 3, null));
        await AiTaskProcessor.ProcessNextAsync();
        var ready = await InterviewPracticeAppService.GetAsync(practice.Id);
        await InterviewPracticeAppService.AnswerAsync(ready.Id, ready.Questions[0].Id, new InterviewAnswerDto("Yanıt"));
        await AsUserAsync(TestUsers.Mehmet, async () => await CareerNoteAppService.CreateAsync(new CareerNoteSaveDto("Başkası", "x", null)));

        var dashboard = await IndividualDashboardAppService.GetMineAsync();

        dashboard.Resumes.Count.ShouldBe(1);
        dashboard.Resumes.DefaultResumeDocumentId.ShouldBe(document.Id);
        dashboard.Resumes.DefaultParseStatus.ShouldBe(ResumeParseStatus.Approved);
        dashboard.Resumes.DefaultHasApprovedParse.ShouldBeTrue();
        dashboard.PersonalJobCount.ShouldBe(1);
        dashboard.CareerNoteCount.ShouldBe(1);

        dashboard.Applications.Total.ShouldBe(3);
        dashboard.Applications.Active.ShouldBe(1);
        dashboard.Applications.ByStage.Single(s => s.Stage == ApplicationStage.Applied).Count.ShouldBe(1);
        dashboard.Applications.ByStage.Single(s => s.Stage == ApplicationStage.Saved).Count.ShouldBe(2);
        dashboard.Applications.UpcomingFollowUps.Select(f => f.CompanyName).ShouldBe(["Beta", "Acme"]);
        dashboard.Applications.UpcomingFollowUps[0].IsOverdue.ShouldBeTrue();
        dashboard.Applications.UpcomingFollowUps[1].IsOverdue.ShouldBeFalse();
        dashboard.Applications.RecentStageChanges.Count.ShouldBe(4);
        dashboard.Applications.RecentStageChanges.Count.ShouldBeLessThanOrEqualTo(DashboardConstants.MaxRecentStageChanges);

        dashboard.RecentMatches.ShouldHaveSingleItem().JobTitle.ShouldBe(job.Title);
        dashboard.Interviews.ShouldBe(new Dtos.Dashboard.DashboardInterviewDto(1, 1, 3));

        // The match waits in its own queue; the feedback task is the one unfinished AI task.
        dashboard.PendingAiTaskCount.ShouldBe(1);
    }
}
