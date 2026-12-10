using System;
using System.Linq;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Enums;
using CareerPilot.Managers.Jobs;
using CareerPilot.Security;
using CareerPilot.Talent;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Jobs;

/// <summary>Published company jobs are open to every signed-in user, whatever company they select.</summary>
public class PublishedJobTests : TalentTestBase
{
    private static JobSaveDto Posting(string title, DateTime? closingAt = null) => new(title, "Acme", "ABP ve PostgreSQL", ["C#"], null, null,
        null, null, "İzmir", JobWorkMode.Hybrid, EmploymentType.FullTime, closingAt, null);

    [Fact]
    public async Task Everyone_sees_the_open_postings_of_every_company_and_nothing_else()
    {
        await JoinAsync(CompanyB, TestUsers.Mehmet, CompanyRole.Owner);

        var (published, draft) = await WithinCompanyAsync(CompanyA, TestUsers.Ayse, async () =>
        {
            var open = await JobAppService.CreateCompanyAsync(Posting("Backend Developer"));
            await JobAppService.PublishCompanyAsync(open.Id);
            return (open, await JobAppService.CreateCompanyAsync(Posting("Taslak ilan")));
        });

        var (otherCompany, expiring) = await WithinCompanyAsync(CompanyB, TestUsers.Mehmet, async () =>
        {
            var open = await JobAppService.CreateCompanyAsync(Posting("Data Engineer"));
            await JobAppService.PublishCompanyAsync(open.Id);

            var closed = await JobAppService.CreateCompanyAsync(Posting("Kapanan ilan"));
            await JobAppService.PublishCompanyAsync(closed.Id);
            await JobAppService.CloseCompanyAsync(closed.Id);

            var soon = await JobAppService.CreateCompanyAsync(Posting("Süresi dolan ilan", Clock.Now.AddDays(1)));
            await JobAppService.PublishCompanyAsync(soon.Id);
            return (open, soon);
        });

        var personal = await AsUserAsync(TestUsers.Ayse, () => JobAppService.CreatePersonalAsync(Posting("Kişisel kayıt")));

        await AsUserAsync(TestUsers.Can, async () =>
        {
            (await JobAppService.GetPublishedListAsync(new JobListInput())).Items.Select(j => j.Id)
                .ShouldBe([expiring.Id, otherCompany.Id, published.Id], ignoreOrder: true);

            using (InCompany(CompanyB))
            {
                (await JobAppService.GetPublishedListAsync(new JobListInput())).TotalCount.ShouldBe(3);
            }

            Clock.Advance(TimeSpan.FromDays(2));
            var afterClosingDate = await JobAppService.GetPublishedListAsync(new JobListInput());
            afterClosingDate.TotalCount.ShouldBe(2);
            afterClosingDate.Items.ShouldNotContain(j => j.Id == expiring.Id);

            var detail = await JobAppService.GetPublishedAsync(published.Id);
            detail.TenantId.ShouldBe(CompanyA);
            detail.Title.ShouldBe("Backend Developer");

            foreach (var hidden in new[] { draft.Id, expiring.Id, personal.Id })
            {
                (await Should.ThrowAsync<BusinessException>(JobAppService.GetPublishedAsync(hidden)))
                    .Code.ShouldBe(ExceptionCodes.Job.NotFound);
            }
        });
    }

    [Fact]
    public async Task A_published_posting_is_corrected_in_place_and_stays_open()
    {
        var job = await WithinCompanyAsync(CompanyA, TestUsers.Ayse, async () =>
        {
            var created = await JobAppService.CreateCompanyAsync(Posting("Backend Developr"));
            await JobAppService.PublishCompanyAsync(created.Id);

            var corrected = await JobAppService.UpdateCompanyAsync(created.Id, Posting("Backend Developer"));
            corrected.Status.ShouldBe(JobStatus.Published);
            return corrected;
        });

        await AsUserAsync(TestUsers.Can, async () =>
            (await JobAppService.GetPublishedAsync(job.Id)).Title.ShouldBe("Backend Developer"));
    }

    [Fact]
    public async Task A_deleted_company_takes_its_postings_off_the_list()
    {
        var job = await WithinCompanyAsync(CompanyA, TestUsers.Ayse, async () =>
        {
            var created = await JobAppService.CreateCompanyAsync(Posting("Backend Developer"));
            return await JobAppService.PublishCompanyAsync(created.Id);
        });

        await WithUnitOfWorkAsync(async () =>
        {
            using (InCompany(CompanyA))
            {
                await GetRequiredService<JobManager>().CloseCompanyJobsAsync();
            }

            return true;
        });

        await AsUserAsync(TestUsers.Can, async () =>
        {
            (await JobAppService.GetPublishedListAsync(new JobListInput())).TotalCount.ShouldBe(0);
            (await Should.ThrowAsync<BusinessException>(JobAppService.GetPublishedAsync(job.Id)))
                .Code.ShouldBe(ExceptionCodes.Job.NotFound);
        });
    }

    private async Task<T> WithinCompanyAsync<T>(Guid tenantId, TestUser user, Func<Task<T>> action)
    {
        return await AsUserAsync(user, async () =>
        {
            using (InCompany(tenantId))
            {
                return await action();
            }
        });
    }
}
