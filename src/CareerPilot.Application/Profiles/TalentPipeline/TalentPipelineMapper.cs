using System.Linq;
using CareerPilot.Dtos.TalentPipeline;
using CareerPilot.Entities.Talent;
using CareerPilot.Models.Talent;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.TalentPipeline;

public class TalentPipelineMapper : ITransientDependency
{
    public PipelineEntryDto ToDto(PipelineEntry entry)
    {
        return new PipelineEntryDto(
            entry.Id,
            entry.CandidateId,
            entry.JobId,
            entry.Stage,
            entry.StageChanges
                .OrderBy(c => c.ChangedAt)
                .Select(c => new PipelineStageHistoryDto(c.Stage, c.ChangedAt, c.ChangedByUserId, c.Note))
                .ToList(),
            entry.CreationTime,
            entry.LastModificationTime
        );
    }

    public CandidateEvaluationDto ToDto(CandidateEvaluation evaluation)
    {
        return new CandidateEvaluationDto(
            evaluation.Id,
            evaluation.PipelineEntryId,
            evaluation.CandidateId,
            evaluation.JobId,
            evaluation.EvaluatorUserId,
            evaluation.Recommendation,
            evaluation.Summary,
            evaluation.GetCriteria().Select(c => new EvaluationCriterionDto(c.Name, c.Rating, c.Comment)).ToList(),
            evaluation.CreationTime,
            evaluation.LastModificationTime
        );
    }

    public EvaluationCriterion ToCriterion(EvaluationCriterionDto criterion) => new(criterion.Name, criterion.Rating, criterion.Comment);
}
