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
    public void A_personal_job_becomes_a_company_draft_with_the_same_content()
    {
        var personal = NewJob(tenantId: null);
        var tenantId = Guid.NewGuid();

        var draft = personal.CopyToCompany(Guid.NewGuid(), tenantId, "Leylek Teknoloji");

        draft.Id.ShouldNotBe(personal.Id);
        draft.TenantId.ShouldBe(tenantId);
        draft.OwnerUserId.ShouldBeNull();
        draft.Status.ShouldBe(JobStatus.Draft);
        draft.CompanyName.ShouldBe("Leylek Teknoloji");
        draft.Title.ShouldBe(personal.Title);
        draft.Description.ShouldBe(personal.Description);
        draft.RequiredSkillsJson.ShouldBe(personal.RequiredSkillsJson);
        draft.MinimumExperienceYears.ShouldBe(personal.MinimumExperienceYears);
        draft.MaximumExperienceYears.ShouldBe(personal.MaximumExperienceYears);
        draft.Location.ShouldBe(personal.Location);
        draft.WorkMode.ShouldBe(personal.WorkMode);
        draft.EmploymentType.ShouldBe(personal.EmploymentType);
        personal.TenantId.ShouldBeNull();
    }

    [Fact]
    public void A_copy_without_a_company_name_keeps_the_posting_company()
    {
        var draft = NewJob(tenantId: null).CopyToCompany(Guid.NewGuid(), Guid.NewGuid(), companyName: null);

        draft.CompanyName.ShouldBe("Acme");
    }

    [Fact]
    public void Only_a_personal_job_can_be_copied_to_a_company()
    {
        Should.Throw<BusinessException>(() => NewJob(Guid.NewGuid()).CopyToCompany(Guid.NewGuid(), Guid.NewGuid(), "Leylek"))
            .Code.ShouldBe(ExceptionCodes.Job.InvalidState);
    }

    [Fact]
    public void A_personal_job_is_saved_and_cannot_be_published()
    {
        var job = NewJob(tenantId: null);

        job.Status.ShouldBe(JobStatus.Saved);
        Should.Throw<BusinessException>(() => job.Publish(Now)).Code.ShouldBe(ExceptionCodes.Job.InvalidState);
    }

    [Fact]
    public void A_published_job_can_be_corrected_and_stays_published()
    {
        var job = NewJob(Guid.NewGuid());
        job.Publish(Now);

        UpdateTitle(job, "Kıdemli .NET Developer", closingAt: Now.AddDays(10));

        job.Title.ShouldBe("Kıdemli .NET Developer");
        job.ClosingAt.ShouldBe(Now.AddDays(10));
        job.Status.ShouldBe(JobStatus.Published);
        job.PublishedAt.ShouldBe(Now);
    }

    [Fact]
    public void A_published_job_cannot_be_given_a_closing_date_that_has_passed()
    {
        var job = NewJob(Guid.NewGuid());
        job.Publish(Now);

        Should.Throw<BusinessException>(() => UpdateTitle(job, "x", closingAt: Now))
            .Code.ShouldBe(ExceptionCodes.Job.ClosingDatePassed);
        job.Title.ShouldBe(".NET Developer");
    }

    [Fact]
    public void A_job_whose_closing_date_has_passed_cannot_be_published()
    {
        var job = NewJob(Guid.NewGuid());
        UpdateTitle(job, "x", closingAt: Now.AddDays(-1));

        Should.Throw<BusinessException>(() => job.Publish(Now)).Code.ShouldBe(ExceptionCodes.Job.ClosingDatePassed);
        job.Status.ShouldBe(JobStatus.Draft);
    }

    [Fact]
    public void A_draft_can_keep_a_closing_date_that_has_passed_until_it_is_published()
    {
        var job = NewJob(Guid.NewGuid());

        UpdateTitle(job, "x", closingAt: Now.AddDays(-1));

        job.ClosingAt.ShouldBe(Now.AddDays(-1));
    }

    [Fact]
    public void A_closed_job_cannot_be_edited()
    {
        var job = NewJob(Guid.NewGuid());
        job.Publish(Now);
        job.Close();

        Should.Throw<BusinessException>(() => UpdateTitle(job, "x"))
            .Code.ShouldBe(ExceptionCodes.Job.InvalidState);
    }

    private static void UpdateTitle(Job job, string title, DateTime? closingAt = null) => job.Update(
        title, "Acme", "ABP ve PostgreSQL", "[]", "[]", "[]", null, null, null, JobWorkMode.Remote, EmploymentType.Contract,
        closingAt, null, Now);

    [Theory]
    [InlineData(5, 2)]
    [InlineData(-1, null)]
    [InlineData(null, JobConstants.MaxExperienceYears + 1)]
    public void Invalid_experience_ranges_are_rejected(int? minimumYears, int? maximumYears)
    {
        Should.Throw<BusinessException>(() => NewJob(null, minimumYears, maximumYears)).Code.ShouldBe(ExceptionCodes.Job.InvalidInput);
    }
}
