using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using CareerPilot.Constants;
using CareerPilot.Enums;
using CareerPilot.Models.Talent;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Talent;

/// <summary>
/// One person's evaluation of a candidate for a position. It is that person's recorded opinion: one per evaluator
/// and pipeline entry, changed only by them, and never turned into a decision automatically.
/// </summary>
public class CandidateEvaluation : AuditedAggregateRoot<Guid>, IMultiTenant
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public Guid? TenantId { get; private set; }
    public Guid PipelineEntryId { get; private set; }
    public Guid CandidateId { get; private set; }
    public Guid JobId { get; private set; }
    public Guid EvaluatorUserId { get; private set; }
    public EvaluationRecommendation Recommendation { get; private set; }
    public string Summary { get; private set; } = default!;
    public string CriteriaJson { get; private set; } = JobConstants.EmptyJsonArray;

    protected CandidateEvaluation()
    {
    }

    public CandidateEvaluation(
        Guid id,
        Guid tenantId,
        PipelineEntry entry,
        Guid evaluatorUserId,
        EvaluationRecommendation recommendation,
        string summary,
        IReadOnlyList<EvaluationCriterion>? criteria
    ) : base(id)
    {
        TenantId = Check.NotDefaultOrNull<Guid>(tenantId, nameof(tenantId));
        PipelineEntryId = entry.Id;
        CandidateId = entry.CandidateId;
        JobId = entry.JobId;
        EvaluatorUserId = Check.NotDefaultOrNull<Guid>(evaluatorUserId, nameof(evaluatorUserId));
        Set(recommendation, summary, criteria);
    }

    public void Update(Guid actorUserId, EvaluationRecommendation recommendation, string summary, IReadOnlyList<EvaluationCriterion>? criteria)
    {
        if (actorUserId != EvaluatorUserId)
        {
            throw new BusinessException(ExceptionCodes.Evaluation.EvaluatorRequired);
        }

        Set(recommendation, summary, criteria);
    }

    public IReadOnlyList<EvaluationCriterion> GetCriteria()
    {
        return JsonSerializer.Deserialize<List<EvaluationCriterion>>(CriteriaJson, JsonOptions) ?? [];
    }

    private void Set(EvaluationRecommendation recommendation, string summary, IReadOnlyList<EvaluationCriterion>? criteria)
    {
        criteria ??= [];
        var valid = Enum.IsDefined(recommendation)
                    && !string.IsNullOrWhiteSpace(summary)
                    && summary.Trim().Length <= TalentConstants.EvaluationSummaryMaxLength
                    && criteria.Count <= TalentConstants.MaxEvaluationCriteria
                    && criteria.All(IsValid)
                    && criteria.Select(c => c.Name.Trim().ToUpperInvariant()).Distinct().Count() == criteria.Count;
        if (!valid)
        {
            throw new BusinessException(ExceptionCodes.Evaluation.InvalidInput);
        }

        Recommendation = recommendation;
        Summary = summary.Trim();
        CriteriaJson = JsonSerializer.Serialize(
            criteria.Select(c => new EvaluationCriterion(c.Name.Trim(), c.Rating, string.IsNullOrWhiteSpace(c.Comment) ? null : c.Comment.Trim())).ToList(),
            JsonOptions);
    }

    private static bool IsValid(EvaluationCriterion criterion)
    {
        return criterion is not null
               && !string.IsNullOrWhiteSpace(criterion.Name)
               && criterion.Name.Trim().Length <= TalentConstants.CriterionNameMaxLength
               && criterion.Rating is >= TalentConstants.MinRating and <= TalentConstants.MaxRating
               && (criterion.Comment is null || criterion.Comment.Trim().Length <= TalentConstants.CriterionCommentMaxLength);
    }
}
