using System.Collections.Generic;
using System.Text.Json;
using CareerPilot.Dtos.JobMatches;
using CareerPilot.Dtos.TalentPipeline;
using CareerPilot.Entities.Talent;
using CareerPilot.Extensions;
using CareerPilot.Matching;
using CareerPilot.Models.Matching;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.TalentPipeline;

public class CandidateFitScoreMapper : ITransientDependency
{
    /// <summary>The fingerprint of the requirements a score was computed from.</summary>
    public string HashCriteria(MatchJob criteria)
    {
        return ContentHasher.Hash(JsonSerializer.Serialize(criteria, JsonSerializerOptionsProvider.Web));
    }

    public string SerializeResult(JobMatchReportDto match, IReadOnlyList<string> uncertainties)
    {
        return JsonSerializer.Serialize(new StoredResult(match, uncertainties), JsonSerializerOptionsProvider.Web);
    }

    public CandidateFitScoreDto ToDto(CandidateFitScore score, bool isCurrent)
    {
        var result = JsonSerializer.Deserialize<StoredResult>(score.ResultJson, JsonSerializerOptionsProvider.Web)!;
        return new CandidateFitScoreDto(
            score.PipelineEntryId,
            score.CandidateId,
            score.JobId,
            score.CandidateResumeId,
            score.OverallScore,
            score.SemanticMatchingUsed,
            score.ScoredAt,
            isCurrent,
            result.Match,
            result.Uncertainties
        );
    }

    private sealed record StoredResult(JobMatchReportDto Match, IReadOnlyList<string> Uncertainties);
}
