using System.Threading.Tasks;
using CareerPilot.Enums;
using CareerPilot.Talent;
using Shouldly;
using Xunit;

namespace CareerPilot.Notifications;

public class CompanyNotificationTests : TalentTestBase
{
    [Fact]
    public async Task A_company_task_is_listed_outside_the_company()
    {
        await AcceptAllConsentsAsync();
        using (InCompany(CompanyA))
        {
            var candidate = await CreateCandidateAsync();
            await AddIndexedResumeAsync(candidate.Id);
        }

        var notification = (await NotificationAppService.GetListAsync()).Items.ShouldHaveSingleItem();
        notification.Kind.ShouldBe(LiveEventKind.CandidateResume);
        notification.TenantId.ShouldBe(CompanyA);
        notification.Subject.ShouldBe("cv.pdf");
    }
}
