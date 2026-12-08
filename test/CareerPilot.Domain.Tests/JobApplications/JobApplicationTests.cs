using System;
using System.Linq;
using CareerPilot.Constants;
using CareerPilot.Entities.JobApplications;
using CareerPilot.Enums;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.JobApplications;

public class JobApplicationTests
{
    private static readonly DateTime Now = new(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc);

    private static JobApplication NewApplication() => new(
        Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), null, "Backend Developer", "Acme", "LinkedIn", null, null, null, null, Now);

    [Fact]
    public void Every_stage_change_is_kept_in_the_history()
    {
        var application = NewApplication();

        application.ChangeStage(Guid.NewGuid(), ApplicationStage.Applied, Now.AddDays(1), " Başvuru gönderildi ");
        application.ChangeStage(Guid.NewGuid(), ApplicationStage.Interview, Now.AddDays(5), null);

        application.Stage.ShouldBe(ApplicationStage.Interview);
        application.AppliedAt.ShouldBe(Now.AddDays(1));
        application.StageHistory.Select(h => h.Stage)
            .ShouldBe([ApplicationStage.Saved, ApplicationStage.Applied, ApplicationStage.Interview]);
        application.StageHistory.Single(h => h.Stage == ApplicationStage.Applied).Note.ShouldBe("Başvuru gönderildi");
    }

    [Fact]
    public void The_same_or_an_unknown_stage_is_rejected()
    {
        var application = NewApplication();

        Should.Throw<BusinessException>(() => application.ChangeStage(Guid.NewGuid(), ApplicationStage.Saved, Now, null))
            .Code.ShouldBe(ExceptionCodes.JobApplication.InvalidStage);
        Should.Throw<BusinessException>(() => application.ChangeStage(Guid.NewGuid(), (ApplicationStage)42, Now, null))
            .Code.ShouldBe(ExceptionCodes.JobApplication.InvalidStage);
    }
}
