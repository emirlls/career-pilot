using System;
using System.Linq;
using CareerPilot.Constants;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using CareerPilot.Models.Talent;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Talent;

public class PipelineAndEvaluationTests
{
    private static readonly DateTime Now = new(2026, 12, 8, 9, 0, 0, DateTimeKind.Utc);
    private static readonly Guid Recruiter = Guid.NewGuid();
    private static readonly Guid Manager = Guid.NewGuid();

    private static PipelineEntry CreateEntry() =>
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), PipelineStage.Sourced, Recruiter, Now, " İlk temas ");

    [Fact]
    public void Every_stage_is_kept_with_its_actor_time_and_note()
    {
        var entry = CreateEntry();

        entry.ChangeStage(Guid.NewGuid(), PipelineStage.Screening, Manager, Now.AddDays(1), null);
        entry.ChangeStage(Guid.NewGuid(), PipelineStage.Rejected, Recruiter, Now.AddDays(2), "Pozisyon için deneyim yetersiz");

        entry.Stage.ShouldBe(PipelineStage.Rejected);
        entry.StageChanges.Select(c => (c.Stage, c.ChangedByUserId)).ShouldBe(
            [(PipelineStage.Sourced, Recruiter), (PipelineStage.Screening, Manager), (PipelineStage.Rejected, Recruiter)]);
        entry.StageChanges.First().Note.ShouldBe("İlk temas");
    }

    [Fact]
    public void Staying_in_the_same_stage_and_unknown_stages_are_rejected()
    {
        var entry = CreateEntry();

        Should.Throw<BusinessException>(() => entry.ChangeStage(Guid.NewGuid(), PipelineStage.Sourced, Recruiter, Now, null))
            .Code.ShouldBe(ExceptionCodes.Pipeline.InvalidStage);
        Should.Throw<BusinessException>(() => entry.ChangeStage(Guid.NewGuid(), (PipelineStage)99, Recruiter, Now, null))
            .Code.ShouldBe(ExceptionCodes.Pipeline.InvalidInput);
    }

    [Fact]
    public void An_evaluation_is_changed_only_by_its_evaluator()
    {
        var entry = CreateEntry();
        var evaluation = new CandidateEvaluation(
            Guid.NewGuid(), Guid.NewGuid(), entry, Manager, EvaluationRecommendation.Yes, " İyi iletişim ",
            [new EvaluationCriterion(" İletişim ", 4, " ")]);

        evaluation.Summary.ShouldBe("İyi iletişim");
        evaluation.GetCriteria().ShouldBe([new EvaluationCriterion("İletişim", 4, null)]);
        evaluation.CandidateId.ShouldBe(entry.CandidateId);

        Should.Throw<BusinessException>(() => evaluation.Update(Recruiter, EvaluationRecommendation.No, "x", null))
            .Code.ShouldBe(ExceptionCodes.Evaluation.EvaluatorRequired);
        evaluation.Update(Manager, EvaluationRecommendation.StrongYes, "Güçlü", null);
        evaluation.Recommendation.ShouldBe(EvaluationRecommendation.StrongYes);
    }

    [Fact]
    public void Ratings_out_of_range_and_duplicate_criteria_are_rejected()
    {
        var entry = CreateEntry();

        Should.Throw<BusinessException>(() => new CandidateEvaluation(
                Guid.NewGuid(), Guid.NewGuid(), entry, Manager, EvaluationRecommendation.Yes, "x", [new EvaluationCriterion("A", 6, null)]))
            .Code.ShouldBe(ExceptionCodes.Evaluation.InvalidInput);
        Should.Throw<BusinessException>(() => new CandidateEvaluation(
                Guid.NewGuid(), Guid.NewGuid(), entry, Manager, EvaluationRecommendation.Yes, "x",
                [new EvaluationCriterion("A", 3, null), new EvaluationCriterion(" a ", 4, null)]))
            .Code.ShouldBe(ExceptionCodes.Evaluation.InvalidInput);
    }

    [Fact]
    public void Only_the_author_changes_a_note()
    {
        var note = new CandidateNote(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Recruiter, " Maaş beklentisi soruldu ");

        note.Content.ShouldBe("Maaş beklentisi soruldu");
        Should.Throw<BusinessException>(() => note.Update(Manager, "x")).Code.ShouldBe(ExceptionCodes.CandidateNote.AuthorRequired);
        note.Update(Recruiter, "Güncel");
        note.Content.ShouldBe("Güncel");
    }

    [Fact]
    public void Audit_entries_hold_only_short_codes()
    {
        Should.Throw<ArgumentException>(() => new TalentAuditEntry(
            Guid.NewGuid(), Guid.NewGuid(), null, Recruiter, TalentAuditAction.Searched, Now, null,
            new string('x', TalentConstants.AuditDetailsMaxLength + 1)));
    }
}
