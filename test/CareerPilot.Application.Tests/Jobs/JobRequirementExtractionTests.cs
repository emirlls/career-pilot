using System;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Enums;
using CareerPilot.Security;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Jobs;

public class JobRequirementExtractionTests : CareerPilotApplicationTestBase
{
    private static readonly JobSaveDto Job = new("Backend Developer", "Acme", "En az 3 yıl C# ve PostgreSQL. Docker artı.", null, null,
        null, null, null, null, JobWorkMode.OnSite, EmploymentType.FullTime, null, null);

    [Fact]
    public async Task Requirements_are_extracted_into_a_draft_the_user_applies()
    {
        await AcceptAllConsentsAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);

        var queued = await JobRequirementExtractionAppService.ExtractPersonalAsync(job.Id);
        queued.Kind.ShouldBe(AiTaskKind.JobRequirements);
        queued.JobId.ShouldBe(job.Id);
        queued.Status.ShouldBe(AiTaskStatus.Pending);

        (await AiTaskProcessor.ProcessNextAsync()).ShouldBeTrue();
        JobRequirementExtractionProvider.LastRequest!.Description.ShouldBe(Job.Description);

        var completed = await AiTaskAppService.GetAsync(queued.Id);
        completed.Status.ShouldBe(AiTaskStatus.Completed);
        var draft = completed.JobRequirements.ShouldNotBeNull();
        draft.RequiredSkills.ShouldBe(["C#", "PostgreSQL"]);
        draft.WorkMode.ShouldBe(JobWorkMode.Remote);

        var updated = await JobAppService.UpdatePersonalAsync(job.Id, Job with
        {
            RequiredSkills = draft.RequiredSkills,
            PreferredSkills = draft.PreferredSkills,
            MinimumExperienceYears = draft.MinimumExperienceYears
        });
        updated.RequiredSkills.ShouldBe(["C#", "PostgreSQL"]);
        updated.MinimumExperienceYears.ShouldBe(3);
    }

    [Fact]
    public async Task A_transient_runtime_error_is_retried_later()
    {
        await AcceptAllConsentsAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);
        var queued = await JobRequirementExtractionAppService.ExtractPersonalAsync(job.Id);
        JobRequirementExtractionProvider.Enqueue(JobRequirementExtractionResult.Failed(LocalAiResponseClassifier.Unavailable));

        await AiTaskProcessor.ProcessNextAsync();

        var retried = await AiTaskAppService.GetAsync(queued.Id);
        retried.Status.ShouldBe(AiTaskStatus.Pending);
        retried.FailureCode.ShouldBe(ExceptionCodes.LocalAiService.Unavailable);
        retried.JobRequirements.ShouldBeNull();
    }

    [Fact]
    public async Task Only_the_owner_can_extract_a_personal_job_and_consent_is_required()
    {
        await AcceptAllConsentsAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);

        await AsUserAsync(TestUsers.Mehmet, async () =>
        {
            await AcceptAllConsentsAsync();
            (await Should.ThrowAsync<BusinessException>(JobRequirementExtractionAppService.ExtractPersonalAsync(job.Id)))
                .Code.ShouldBe(ExceptionCodes.Job.NotFound);
        });

        await MyAccountAppService.WithdrawConsentAsync(ConsentType.AiProcessing);
        (await Should.ThrowAsync<BusinessException>(JobRequirementExtractionAppService.ExtractPersonalAsync(job.Id)))
            .Code.ShouldBe(ExceptionCodes.Consent.Required);
    }

    [Fact]
    public async Task Company_extraction_needs_a_company_context()
    {
        await AcceptAllConsentsAsync();
        (await Should.ThrowAsync<BusinessException>(JobRequirementExtractionAppService.ExtractCompanyAsync(Guid.NewGuid())))
            .Code.ShouldBe(ExceptionCodes.Job.TenantRequired);
    }
}
