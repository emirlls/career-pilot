using System;
using System.Linq;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.Documents;
using CareerPilot.Dtos.JobMatches;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Dtos.MyAccount;
using CareerPilot.Enums;
using CareerPilot.Repositories.Matching;
using CareerPilot.Security;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Matching;

public class JobMatchFlowTests : CareerPilotApplicationTestBase
{
    /// <summary>Every word of it is in the education passage, but not as one phrase: only embeddings find it.</summary>
    private const string SemanticRequirement = "Lisans Bilgisayar Mühendisliği Boğaziçi";

    private static readonly JobSaveDto Job = new("Backend Developer", "Acme", "C#, PostgreSQL ve Kubernetes.",
        ["C#", "Kubernetes", SemanticRequirement], ["PostgreSQL"], ["İngilizce B1"], 3, 10, "İstanbul", JobWorkMode.Remote,
        EmploymentType.FullTime, null, null);

    private ITextEmbeddingRepository TextEmbeddingRepository => GetRequiredService<ITextEmbeddingRepository>();

    /// <summary>Uploads the fake resume, parses and approves it: what a match needs.</summary>
    private async Task<ResumeDocumentDto> ApprovedResumeAsync()
    {
        var document = await UploadResumeAsync();
        var parse = await ResumeParseAppService.CreateAsync(document.Id);
        (await ResumeParseProcessor.ProcessNextAsync()).ShouldBeTrue();
        await ResumeParseAppService.ApproveAsync(parse.Id, new ResumeParseApproveDto());
        return document;
    }

    private async Task<int> CountEmbeddingsAsync(EmbeddingSourceType sourceType, Guid sourceId)
    {
        var embeddings = await WithUnitOfWorkAsync(() => TextEmbeddingRepository.GetListAsync(e => e.SourceType == sourceType && e.SourceId == sourceId));
        return embeddings.Count;
    }

    [Fact]
    public async Task A_match_explains_every_requirement_with_evidence()
    {
        var document = await ApprovedResumeAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);

        var queued = await JobMatchAppService.CreatePersonalAsync(job.Id, new JobMatchCreateDto(null));
        queued.Status.ShouldBe(JobMatchStatus.Pending);
        queued.ResumeDocumentId.ShouldBe(document.Id);
        queued.Report.ShouldBeNull();

        (await JobMatchProcessor.ProcessNextAsync()).ShouldBeTrue();
        (await JobMatchProcessor.ProcessNextAsync()).ShouldBeFalse();

        var match = await JobMatchAppService.GetAsync(queued.Id);
        match.Status.ShouldBe(JobMatchStatus.Completed);
        match.SemanticMatchingUsed.ShouldBeTrue();
        match.EmbeddingModel.ShouldBe(FakeEmbeddingProvider.ModelName);
        match.ScoringVersion.ShouldBe(JobMatchConstants.ScoringVersion);

        var report = match.Report.ShouldNotBeNull();
        report.MatchedSkills.ShouldBe(["C#", "PostgreSQL"], ignoreOrder: true);
        report.SemanticSkills.ShouldBe([SemanticRequirement]);
        report.MissingSkills.ShouldBe(["Kubernetes"]);
        report.Requirements.Single(r => r.Criterion == MatchCriterion.Language).Outcome.ShouldBe(MatchOutcome.Matched);
        report.Requirements.Single(r => r.Criterion == MatchCriterion.Experience).Outcome.ShouldBe(MatchOutcome.Matched);
        report.Requirements.ShouldAllBe(r => r.Criterion != MatchCriterion.Experience || r.Requirement == "3");

        var semantic = report.Requirements.Single(r => r.Requirement == SemanticRequirement);
        semantic.EvidenceSource.ShouldBe(MatchEvidenceSource.Education);
        semantic.Confidence.ShouldNotBeNull().ShouldBeGreaterThanOrEqualTo(report.Scoring.SemanticThreshold);

        // Required: C# 3×1, Kubernetes 3×0, semantic 3×0.5; preferred PostgreSQL 1×1; language 1×1; experience 2×1.
        match.OverallScore.ShouldBe((int)Math.Round(100 * (3 + 0 + 1.5 + 1 + 1 + 2) / 13d, MidpointRounding.AwayFromZero));
        report.OverallMatch.ShouldBe(match.OverallScore);

        // Resume passages are embedded as documents, skill requirements as queries, and both are stored.
        EmbeddingProvider.Requests.Select(r => r.InputType)
            .ShouldBe([EmbeddingConstants.DocumentInputType, EmbeddingConstants.QueryInputType]);
        (await CountEmbeddingsAsync(EmbeddingSourceType.Resume, document.Id)).ShouldBeGreaterThan(0);
        (await CountEmbeddingsAsync(EmbeddingSourceType.Job, job.Id)).ShouldBe(4);
    }

    [Fact]
    public async Task A_rerun_reuses_the_stored_vectors_and_gives_the_same_result()
    {
        await ApprovedResumeAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);

        var first = await JobMatchAppService.CreatePersonalAsync(job.Id, new JobMatchCreateDto(null));
        await JobMatchProcessor.ProcessNextAsync();
        var embeddedTexts = EmbeddingProvider.EmbeddedTextCount;
        var calls = EmbeddingProvider.EmbedCallCount;

        var second = await JobMatchAppService.CreatePersonalAsync(job.Id, new JobMatchCreateDto(null));
        await JobMatchProcessor.ProcessNextAsync();

        EmbeddingProvider.EmbeddedTextCount.ShouldBe(embeddedTexts);
        EmbeddingProvider.EmbedCallCount.ShouldBe(calls);
        var firstResult = await JobMatchAppService.GetAsync(first.Id);
        var secondResult = await JobMatchAppService.GetAsync(second.Id);
        secondResult.OverallScore.ShouldBe(firstResult.OverallScore);
        secondResult.Report!.Requirements.ShouldBe(firstResult.Report!.Requirements);
        (await JobMatchAppService.GetListAsync(new JobMatchListInput { JobId = job.Id })).TotalCount.ShouldBe(2);
    }

    [Fact]
    public async Task Changed_requirements_replace_the_stale_vectors_of_the_job()
    {
        await ApprovedResumeAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);
        await JobMatchAppService.CreatePersonalAsync(job.Id, new JobMatchCreateDto(null));
        await JobMatchProcessor.ProcessNextAsync();

        await JobAppService.UpdatePersonalAsync(job.Id, Job with { RequiredSkills = ["C#"], PreferredSkills = [] });
        await JobMatchAppService.CreatePersonalAsync(job.Id, new JobMatchCreateDto(null));
        await JobMatchProcessor.ProcessNextAsync();

        (await CountEmbeddingsAsync(EmbeddingSourceType.Job, job.Id)).ShouldBe(1);
    }

    [Fact]
    public async Task A_busy_embedding_model_is_retried_and_the_last_attempt_falls_back_to_the_rules()
    {
        await ApprovedResumeAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);
        var queued = await JobMatchAppService.CreatePersonalAsync(job.Id, new JobMatchCreateDto(null));
        for (var i = 0; i < JobMatchConstants.MaxAttemptCount; i++)
        {
            EmbeddingProvider.Enqueue(EmbeddingResult.Failed(LocalAiResponseClassifier.Unavailable));
        }

        await JobMatchProcessor.ProcessNextAsync();
        var waiting = await JobMatchAppService.GetAsync(queued.Id);
        waiting.Status.ShouldBe(JobMatchStatus.Pending);
        waiting.FailureCode.ShouldBe(ExceptionCodes.LocalAiService.Unavailable);
        (await JobMatchProcessor.ProcessNextAsync()).ShouldBeFalse("the retry waits for its backoff");

        Clock.Advance(TimeSpan.FromMinutes(1));
        (await JobMatchProcessor.ProcessNextAsync()).ShouldBeTrue();
        (await JobMatchAppService.GetAsync(queued.Id)).Status.ShouldBe(JobMatchStatus.Pending);
        Clock.Advance(TimeSpan.FromMinutes(2));
        (await JobMatchProcessor.ProcessNextAsync()).ShouldBeTrue();

        var completed = await JobMatchAppService.GetAsync(queued.Id);
        completed.Status.ShouldBe(JobMatchStatus.Completed);
        completed.AttemptCount.ShouldBe(JobMatchConstants.MaxAttemptCount);
        completed.SemanticMatchingUsed.ShouldBeFalse();
        completed.EmbeddingModel.ShouldBeNull();
        completed.Report!.SemanticSkills.ShouldBeEmpty();
        completed.Report.MissingSkills.ShouldContain(SemanticRequirement);
        completed.OverallScore.ShouldNotBeNull();
    }

    [Fact]
    public async Task An_invalid_embedding_answer_completes_with_the_rules_at_once()
    {
        await ApprovedResumeAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);
        var queued = await JobMatchAppService.CreatePersonalAsync(job.Id, new JobMatchCreateDto(null));
        EmbeddingProvider.Enqueue(EmbeddingResult.Failed(LocalAiResponseClassifier.InvalidResponse));

        await JobMatchProcessor.ProcessNextAsync();

        var completed = await JobMatchAppService.GetAsync(queued.Id);
        completed.Status.ShouldBe(JobMatchStatus.Completed);
        completed.AttemptCount.ShouldBe(1);
        completed.SemanticMatchingUsed.ShouldBeFalse();
    }

    [Fact]
    public async Task A_match_needs_consent_requirements_and_an_approved_resume()
    {
        var document = await UploadResumeAsync();
        await ResumeParseAppService.CreateAsync(document.Id);
        await ResumeParseProcessor.ProcessNextAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);

        (await Should.ThrowAsync<BusinessException>(JobMatchAppService.CreatePersonalAsync(job.Id, new JobMatchCreateDto(null))))
            .Code.ShouldBe(ExceptionCodes.JobMatch.ResumeNotApproved);

        var empty = await JobAppService.CreatePersonalAsync(Job with
        {
            RequiredSkills = null, PreferredSkills = null, LanguageRequirements = null, MinimumExperienceYears = null,
            MaximumExperienceYears = null
        });
        (await Should.ThrowAsync<BusinessException>(JobMatchAppService.CreatePersonalAsync(empty.Id, new JobMatchCreateDto(null))))
            .Code.ShouldBe(ExceptionCodes.JobMatch.JobHasNoRequirements);

        (await Should.ThrowAsync<BusinessException>(JobMatchAppService.CreatePersonalAsync(job.Id, new JobMatchCreateDto(Guid.NewGuid()))))
            .Code.ShouldBe(ExceptionCodes.ResumeDocument.NotFound);

        await MyAccountAppService.WithdrawConsentAsync(ConsentType.AiProcessing);
        (await Should.ThrowAsync<BusinessException>(JobMatchAppService.CreatePersonalAsync(job.Id, new JobMatchCreateDto(null))))
            .Code.ShouldBe(ExceptionCodes.Consent.Required);
    }

    [Fact]
    public async Task Matches_and_vectors_are_visible_only_to_their_owner()
    {
        var document = await ApprovedResumeAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);
        var match = await JobMatchAppService.CreatePersonalAsync(job.Id, new JobMatchCreateDto(null));
        await JobMatchProcessor.ProcessNextAsync();

        await AsUserAsync(TestUsers.Mehmet, async () =>
        {
            await AcceptAllConsentsAsync();
            (await Should.ThrowAsync<BusinessException>(JobMatchAppService.GetAsync(match.Id))).Code.ShouldBe(ExceptionCodes.JobMatch.NotFound);
            (await Should.ThrowAsync<BusinessException>(JobMatchAppService.DeleteAsync(match.Id))).Code.ShouldBe(ExceptionCodes.JobMatch.NotFound);
            (await JobMatchAppService.GetListAsync(new JobMatchListInput())).TotalCount.ShouldBe(0);
            (await Should.ThrowAsync<BusinessException>(JobMatchAppService.CreatePersonalAsync(job.Id, new JobMatchCreateDto(document.Id))))
                .Code.ShouldBe(ExceptionCodes.Job.NotFound);
        });

        // Vector lookups are scoped to the owner, the source, the model and the input version.
        var stored = await WithUnitOfWorkAsync(() => TextEmbeddingRepository.GetListAsync(e => e.SourceType == EmbeddingSourceType.Resume));
        var hashes = stored.Select(e => e.ContentHash).ToList();
        (await WithUnitOfWorkAsync(() => TextEmbeddingRepository.GetScopedListAsync(TestUsers.Ayse.Id, EmbeddingSourceType.Resume,
            document.Id, FakeEmbeddingProvider.ModelName, FakeEmbeddingProvider.InputVersion, hashes))).Count.ShouldBe(hashes.Count);
        (await WithUnitOfWorkAsync(() => TextEmbeddingRepository.GetScopedListAsync(TestUsers.Mehmet.Id, EmbeddingSourceType.Resume,
            document.Id, FakeEmbeddingProvider.ModelName, FakeEmbeddingProvider.InputVersion, hashes))).ShouldBeEmpty();
        (await WithUnitOfWorkAsync(() => TextEmbeddingRepository.GetScopedListAsync(TestUsers.Ayse.Id, EmbeddingSourceType.Resume,
            document.Id, "other-model", FakeEmbeddingProvider.InputVersion, hashes))).ShouldBeEmpty();
        (await WithUnitOfWorkAsync(() => TextEmbeddingRepository.GetScopedListAsync(TestUsers.Ayse.Id, EmbeddingSourceType.Job,
            document.Id, FakeEmbeddingProvider.ModelName, FakeEmbeddingProvider.InputVersion, hashes))).ShouldBeEmpty();
    }

    [Fact]
    public async Task Deleting_the_resume_or_the_job_removes_their_matches_and_vectors()
    {
        var document = await ApprovedResumeAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);
        var byResume = await JobMatchAppService.CreatePersonalAsync(job.Id, new JobMatchCreateDto(null));
        await JobMatchProcessor.ProcessNextAsync();

        await ResumeDocumentAppService.DeleteAsync(document.Id);

        (await Should.ThrowAsync<BusinessException>(JobMatchAppService.GetAsync(byResume.Id))).Code.ShouldBe(ExceptionCodes.JobMatch.NotFound);
        (await CountEmbeddingsAsync(EmbeddingSourceType.Resume, document.Id)).ShouldBe(0);

        var other = await ApprovedResumeAsync();
        var byJob = await JobMatchAppService.CreatePersonalAsync(job.Id, new JobMatchCreateDto(other.Id));
        await JobMatchProcessor.ProcessNextAsync();
        (await CountEmbeddingsAsync(EmbeddingSourceType.Job, job.Id)).ShouldBeGreaterThan(0);

        await JobAppService.DeletePersonalAsync(job.Id);

        (await Should.ThrowAsync<BusinessException>(JobMatchAppService.GetAsync(byJob.Id))).Code.ShouldBe(ExceptionCodes.JobMatch.NotFound);
        (await CountEmbeddingsAsync(EmbeddingSourceType.Job, job.Id)).ShouldBe(0);
    }

    [Fact]
    public async Task Deleting_personal_data_removes_matches_and_vectors()
    {
        await ApprovedResumeAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);
        await JobMatchAppService.CreatePersonalAsync(job.Id, new JobMatchCreateDto(null));
        await JobMatchProcessor.ProcessNextAsync();

        var summary = await MyAccountAppService.DeletePersonalDataAsync(new PersonalDataDeletionRequestDto(MyAccountConstants.DeletionConfirmation));

        summary.JobMatches.ShouldBe(1);
        (await WithUnitOfWorkAsync(() => TextEmbeddingRepository.GetCountAsync())).ShouldBe(0);
    }
}
