using System;
using System.Linq;
using CareerPilot.Constants;
using CareerPilot.Entities.Matching;
using CareerPilot.Enums;
using CareerPilot.Matching;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Matching;

public class MatchingEntityTests
{
    private static readonly DateTime Now = new(2026, 12, 8, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime StaleBefore = Now.AddMinutes(-JobMatchConstants.StaleProcessingMinutes);

    private static JobMatch NewMatch() =>
        new(Guid.NewGuid(), null, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "{}", Now);

    private static float[] UnitVector() => Enumerable.Range(0, EmbeddingConstants.Dimensions).Select(i => i == 0 ? 1f : 0f).ToArray();

    [Fact]
    public void A_match_completes_with_its_score_and_records_whether_embeddings_were_used()
    {
        var match = NewMatch();
        match.Status.ShouldBe(JobMatchStatus.Pending);
        match.ScoringVersion.ShouldBe(JobMatchConstants.ScoringVersion);

        match.Start(Now, StaleBefore);
        match.Complete("{\"overallScore\":80}", 80, "qwen3-embedding:0.6b", Now.AddMinutes(1));

        match.Status.ShouldBe(JobMatchStatus.Completed);
        match.OverallScore.ShouldBe(80);
        match.SemanticMatchingUsed.ShouldBeTrue();

        var ruleBased = NewMatch();
        ruleBased.Start(Now, StaleBefore);
        ruleBased.Complete("{}", null, null, Now);
        ruleBased.SemanticMatchingUsed.ShouldBeFalse();
        ruleBased.OverallScore.ShouldBeNull();
    }

    [Fact]
    public void A_transient_failure_is_retried_with_backoff_until_the_attempts_are_used_up()
    {
        var match = NewMatch();

        match.Start(Now, StaleBefore);
        match.RetryOrFail(ExceptionCodes.LocalAiService.Unavailable, Now);
        match.Status.ShouldBe(JobMatchStatus.Pending);
        match.NextAttemptAt.ShouldBe(Now.AddMinutes(1));
        match.CanStart(Now, StaleBefore).ShouldBeFalse();

        match.Start(Now.AddMinutes(1), StaleBefore);
        match.RetryOrFail(ExceptionCodes.LocalAiService.Unavailable, Now.AddMinutes(1));
        match.NextAttemptAt.ShouldBe(Now.AddMinutes(3));

        match.Start(Now.AddMinutes(3), StaleBefore);
        match.IsLastAttempt.ShouldBeTrue();
        match.RetryOrFail(ExceptionCodes.LocalAiService.Unavailable, Now.AddMinutes(3));
        match.Status.ShouldBe(JobMatchStatus.Failed);
        match.FailureCode.ShouldBe(ExceptionCodes.LocalAiService.Unavailable);
    }

    [Fact]
    public void A_stuck_match_can_be_reclaimed_and_a_finished_one_cannot_change()
    {
        var match = NewMatch();
        match.Start(Now, StaleBefore);

        match.CanStart(Now.AddMinutes(1), StaleBefore).ShouldBeFalse();
        match.CanStart(Now.AddHours(1), Now.AddMinutes(1)).ShouldBeTrue();

        match.Complete("{}", 50, null, Now);
        Should.Throw<BusinessException>(() => match.Start(Now.AddHours(1), Now.AddHours(1)))
            .Code.ShouldBe(ExceptionCodes.JobMatch.InvalidState);
        Should.Throw<BusinessException>(() => match.Fail("x", Now)).Code.ShouldBe(ExceptionCodes.JobMatch.InvalidState);
    }

    [Fact]
    public void Invalid_input_or_score_is_rejected()
    {
        Should.Throw<BusinessException>(() =>
                new JobMatch(Guid.NewGuid(), null, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), " ", Now))
            .Code.ShouldBe(ExceptionCodes.JobMatch.InvalidInput);

        var match = NewMatch();
        match.Start(Now, StaleBefore);
        Should.Throw<BusinessException>(() => match.Complete("{}", 101, null, Now)).Code.ShouldBe(ExceptionCodes.JobMatch.InvalidInput);
    }

    [Fact]
    public void An_embedding_needs_a_finite_vector_of_the_model_dimension_and_a_sha256_hash()
    {
        var hash = ContentHasher.Hash("C# ile API geliştirdim");
        hash.Length.ShouldBe(EmbeddingConstants.ContentHashLength);

        var embedding = new TextEmbedding(Guid.NewGuid(), null, Guid.NewGuid(), EmbeddingSourceType.Resume, Guid.NewGuid(), hash,
            "qwen3-embedding:0.6b", "requirement-query-v1", UnitVector());
        embedding.Vector.Length.ShouldBe(EmbeddingConstants.Dimensions);

        var nan = UnitVector();
        nan[1] = float.NaN;
        Should.Throw<BusinessException>(() => new TextEmbedding(Guid.NewGuid(), null, Guid.NewGuid(), EmbeddingSourceType.Job,
            Guid.NewGuid(), hash, "m", "v", nan)).Code.ShouldBe(ExceptionCodes.JobMatch.InvalidInput);
        Should.Throw<BusinessException>(() => new TextEmbedding(Guid.NewGuid(), null, Guid.NewGuid(), EmbeddingSourceType.Job,
            Guid.NewGuid(), hash, "m", "v", [1f, 0f])).Code.ShouldBe(ExceptionCodes.JobMatch.InvalidInput);
        Should.Throw<ArgumentException>(() => new TextEmbedding(Guid.NewGuid(), null, Guid.NewGuid(), EmbeddingSourceType.Job,
            Guid.NewGuid(), "short", "m", "v", UnitVector()));
    }
}
