using System;
using CareerPilot.Constants;
using CareerPilot.Entities.Jobs;
using CareerPilot.Enums;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Jobs;

public class JobTests
{
    private static readonly DateTime Now = new(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc);

    private static Job NewJob(Guid? tenantId, int? minimumYears = 2, int? maximumYears = 5) => new(
        Guid.NewGuid(), tenantId, tenantId is null ? Guid.NewGuid() : null, ".NET Developer", "Acme", "ABP ve PostgreSQL",
        "[]", "[]", "[]", minimumYears, maximumYears, "İstanbul", JobWorkMode.Hybrid, EmploymentType.FullTime, null, null);

    [Fact]
    public void A_company_job_goes_from_draft_to_published_to_closed()
    {
        var job = NewJob(Guid.NewGuid());

        job.Status.ShouldBe(JobStatus.Draft);
        job.Publish(Now);
        job.Status.ShouldBe(JobStatus.Published);
        job.PublishedAt.ShouldBe(Now);
        job.Close();
        job.Status.ShouldBe(JobStatus.Closed);
    }

    [Fact]
    public void A_personal_job_is_saved_and_cannot_be_published()
    {
        var job = NewJob(tenantId: null);

        job.Status.ShouldBe(JobStatus.Saved);
        Should.Throw<BusinessException>(() => job.Publish(Now)).Code.ShouldBe(ExceptionCodes.Job.InvalidState);
    }

    [Fact]
    public void A_published_job_cannot_be_edited()
    {
        var job = NewJob(Guid.NewGuid());
        job.Publish(Now);

        Should.Throw<BusinessException>(() => job.Update(
                "x", "y", "z", "[]", "[]", "[]", null, null, null, JobWorkMode.Remote, EmploymentType.Contract, null, null))
            .Code.ShouldBe(ExceptionCodes.Job.InvalidState);
    }

    [Theory]
    [InlineData(5, 2)]
    [InlineData(-1, null)]
    [InlineData(null, JobConstants.MaxExperienceYears + 1)]
    public void Invalid_experience_ranges_are_rejected(int? minimumYears, int? maximumYears)
    {
        Should.Throw<BusinessException>(() => NewJob(null, minimumYears, maximumYears)).Code.ShouldBe(ExceptionCodes.Job.InvalidInput);
    }
}
