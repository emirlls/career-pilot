using System;
using System.Linq;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Dtos.TalentPipeline;
using CareerPilot.Enums;
using CareerPilot.Services.TalentPipeline;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Talent;

/// <summary>
/// A company scores the candidates in a posting's pipeline once: the score is stored per candidate and posting, and
/// is computed again only when the approved resume or the posting's requirements change.
/// </summary>
public class CandidateFitScoreTests : TalentTestBase
{
    private static readonly JobSaveDto BackendJob = new(".NET Developer", "Acme", "ABP ve PostgreSQL", ["C#", "Kubernetes"], null, null,
        2, null, "İzmir", JobWorkMode.Hybrid, EmploymentType.FullTime, null, null);

    private ICandidateFitScoreAppService FitScoreAppService => GetRequiredService<ICandidateFitScoreAppService>();

    [Fact]
    public async Task Scores_are_computed_once_and_then_read_from_storage()
    {
        using var company = InCompany(CompanyA);
        var (job, candidateId) = await CreateApplicantAsync();

        (await FitScoreAppService.GetListAsync(job.Id)).ShouldBeEmpty();

        var first = (await FitScoreAppService.ScoreAsync(job.Id)).ShouldHaveSingleItem();
        first.CandidateId.ShouldBe(candidateId);
        first.IsCurrent.ShouldBeTrue();
        first.OverallScore.ShouldNotBeNull();
        first.Match.MatchedSkills.ShouldContain("C#");

        var embedCalls = EmbeddingProvider.EmbedCallCount;
        Clock.Advance(TimeSpan.FromHours(1));
        var again = (await FitScoreAppService.ScoreAsync(job.Id)).ShouldHaveSingleItem();
        again.ScoredAt.ShouldBe(first.ScoredAt);
        EmbeddingProvider.EmbedCallCount.ShouldBe(embedCalls);

        var stored = (await FitScoreAppService.GetListAsync(job.Id)).ShouldHaveSingleItem();
        stored.OverallScore.ShouldBe(first.OverallScore);
    }

    [Fact]
    public async Task A_new_approved_resume_marks_the_score_outdated_until_it_is_scored_again()
    {
        using var company = InCompany(CompanyA);
        var (job, candidateId) = await CreateApplicantAsync();
        var first = (await FitScoreAppService.ScoreAsync(job.Id)).ShouldHaveSingleItem();

        var newer = await AddIndexedResumeAsync(candidateId);
        (await FitScoreAppService.GetListAsync(job.Id)).ShouldHaveSingleItem().IsCurrent.ShouldBeFalse();

        Clock.Advance(TimeSpan.FromHours(1));
        var rescored = (await FitScoreAppService.ScoreAsync(job.Id)).ShouldHaveSingleItem();
        rescored.IsCurrent.ShouldBeTrue();
        rescored.CandidateResumeId.ShouldBe(newer.Id);
        rescored.ScoredAt.ShouldBeGreaterThan(first.ScoredAt);
    }

    [Fact]
    public async Task Changed_requirements_are_scored_again()
    {
        using var company = InCompany(CompanyA);
        var (job, _) = await CreateApplicantAsync();
        (await FitScoreAppService.ScoreAsync(job.Id)).ShouldHaveSingleItem().Match.MissingSkills.ShouldNotContain("Go");

        await JobAppService.UpdateCompanyAsync(job.Id, BackendJob with { RequiredSkills = ["C#", "Go"] });
        (await FitScoreAppService.GetListAsync(job.Id)).ShouldHaveSingleItem().IsCurrent.ShouldBeFalse();

        var rescored = (await FitScoreAppService.ScoreAsync(job.Id)).ShouldHaveSingleItem();
        rescored.IsCurrent.ShouldBeTrue();
        rescored.Match.MissingSkills.ShouldContain("Go");
    }

    [Fact]
    public async Task Candidates_without_an_approved_resume_are_not_scored()
    {
        using var company = InCompany(CompanyA);
        var job = await JobAppService.CreateCompanyAsync(BackendJob);
        var candidate = await CreateCandidateAsync();
        await TalentPipelineAppService.AddAsync(new PipelineEntryCreateDto(candidate.Id, job.Id));

        (await FitScoreAppService.ScoreAsync(job.Id)).ShouldBeEmpty();
    }

    [Fact]
    public async Task A_posting_without_requirements_cannot_be_scored()
    {
        using var company = InCompany(CompanyA);
        var job = await JobAppService.CreateCompanyAsync(BackendJob with { RequiredSkills = [], MinimumExperienceYears = null });

        (await Should.ThrowAsync<BusinessException>(FitScoreAppService.ScoreAsync(job.Id)))
            .Code.ShouldBe(ExceptionCodes.TalentSearch.JobHasNoCriteria);
    }

    [Fact]
    public async Task Removing_a_candidate_from_the_pipeline_removes_the_score()
    {
        using var company = InCompany(CompanyA);
        var (job, candidateId) = await CreateApplicantAsync();
        await FitScoreAppService.ScoreAsync(job.Id);

        var entry = (await TalentPipelineAppService.GetListByJobAsync(job.Id, new PipelineEntryListInput())).Single(e => e.CandidateId == candidateId);
        await TalentPipelineAppService.RemoveAsync(entry.Id);

        (await FitScoreAppService.GetListAsync(job.Id)).ShouldBeEmpty();
    }

    private async Task<(JobDto Job, Guid CandidateId)> CreateApplicantAsync()
    {
        var job = await JobAppService.CreateCompanyAsync(BackendJob);
        var candidate = await CreateCandidateAsync();
        await AddIndexedResumeAsync(candidate.Id);
        await TalentPipelineAppService.AddAsync(new PipelineEntryCreateDto(candidate.Id, job.Id));
        return (job, candidate.Id);
    }
}
