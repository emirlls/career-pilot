using System;
using System.Linq;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Dtos.Candidates;
using CareerPilot.Dtos.TalentPipeline;
using CareerPilot.Dtos.TalentSearch;
using CareerPilot.Enums;
using FluentValidation;
using Shouldly;
using Xunit;

namespace CareerPilot.Validations;

public class TalentValidatorTests : CareerPilotApplicationTestBase
{
    private async Task<bool> IsValidAsync<T>(T input)
    {
        return (await GetRequiredService<IValidator<T>>().ValidateAsync(input)).IsValid;
    }

    [Fact]
    public async Task Candidates_need_a_name_a_real_email_and_limited_tags()
    {
        CandidateSaveDto Candidate(string name, string? email, params string[] tags) =>
            new(name, email, null, null, null, CandidateSource.Sourced, null, tags);

        (await IsValidAsync(Candidate("Zeynep Kaya", "zeynep@example.com", "backend"))).ShouldBeTrue();
        (await IsValidAsync(Candidate(" ", null))).ShouldBeFalse();
        (await IsValidAsync(Candidate("Zeynep", "not-an-email"))).ShouldBeFalse();
        (await IsValidAsync(Candidate("Zeynep", null, Enumerable.Range(0, TalentConstants.MaxTags + 1).Select(i => $"t{i}").ToArray()))).ShouldBeFalse();
        (await IsValidAsync(new CandidateSaveDto("Zeynep", null, null, null, null, (CandidateSource)42, null, null))).ShouldBeFalse();
    }

    [Fact]
    public async Task A_search_needs_at_least_one_criterion_and_a_bounded_page()
    {
        (await IsValidAsync(new TalentSearchDto { Text = "backend" })).ShouldBeTrue();
        (await IsValidAsync(new TalentSearchDto { MinimumExperienceYears = 3 })).ShouldBeTrue();
        (await IsValidAsync(new TalentSearchDto { RequiredSkills = [" "] })).ShouldBeFalse();
        (await IsValidAsync(new TalentSearchDto())).ShouldBeFalse();
        (await IsValidAsync(new TalentSearchDto { Text = "x", MaxResultCount = TalentConstants.MaxSearchPageSize + 1 })).ShouldBeFalse();
        (await IsValidAsync(new TalentSearchDto { Text = new string('x', TalentConstants.SearchTextMaxLength + 1) })).ShouldBeFalse();
    }

    [Fact]
    public async Task Evaluations_need_a_summary_and_distinct_rated_criteria()
    {
        (await IsValidAsync(new CandidateEvaluationSaveDto(EvaluationRecommendation.Yes, "İyi", [new EvaluationCriterionDto("C#", 5, null)]))).ShouldBeTrue();
        (await IsValidAsync(new CandidateEvaluationSaveDto(EvaluationRecommendation.Yes, " ", null))).ShouldBeFalse();
        (await IsValidAsync(new CandidateEvaluationSaveDto(EvaluationRecommendation.Yes, "x", [new EvaluationCriterionDto("C#", 0, null)]))).ShouldBeFalse();
        (await IsValidAsync(new CandidateEvaluationSaveDto(
            EvaluationRecommendation.Yes, "x", [new EvaluationCriterionDto("C#", 3, null), new EvaluationCriterionDto("c#", 4, null)]))).ShouldBeFalse();
        (await IsValidAsync(new PipelineEntryCreateDto(Guid.NewGuid(), Guid.Empty))).ShouldBeFalse();
        (await IsValidAsync(new PipelineStageUpdateDto((PipelineStage)99, null))).ShouldBeFalse();
    }
}
