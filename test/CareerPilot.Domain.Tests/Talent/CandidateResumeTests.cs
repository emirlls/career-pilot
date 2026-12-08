using System;
using CareerPilot.Constants;
using CareerPilot.Entities.Talent;
using CareerPilot.Enums;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Talent;

public class CandidateResumeTests
{
    private static readonly DateTime Now = new(2026, 12, 8, 9, 0, 0, DateTimeKind.Utc);

    private static CandidateResume Create() =>
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 1, "cv.pdf", "application/pdf", "blob", new string('a', 64), 100, Guid.NewGuid(), Now);

    private static CandidateResume Parsed()
    {
        var resume = Create();
        resume.StartParse(Now, Now.AddMinutes(-30));
        resume.CompleteParse("extracted-x", "{}", "model", "prompt", Now);
        return resume;
    }

    [Fact]
    public void Only_an_approved_analysis_is_queued_for_indexing()
    {
        var resume = Parsed();
        resume.IndexStatus.ShouldBe(CandidateIndexStatus.NotIndexed);
        resume.CanStartIndex(Now, Now.AddMinutes(-30)).ShouldBeFalse();

        resume.Approve(Guid.NewGuid(), Now);

        resume.ParseStatus.ShouldBe(ResumeParseStatus.Approved);
        resume.IndexStatus.ShouldBe(CandidateIndexStatus.Pending);
        resume.StartIndex(Now, Now.AddMinutes(-30));
        resume.CompleteIndex("embedding-model", Now);
        resume.IndexStatus.ShouldBe(CandidateIndexStatus.Indexed);
        resume.EmbeddingModel.ShouldBe("embedding-model");
    }

    [Fact]
    public void Analysis_and_indexing_are_retried_with_backoff_then_fail()
    {
        var resume = Create();
        for (var attempt = 1; attempt <= TalentConstants.MaxAttemptCount; attempt++)
        {
            var now = resume.NextAttemptAt;
            resume.StartParse(now, now.AddMinutes(-30));
            resume.RetryOrFailParse("busy", now);
        }

        resume.ParseStatus.ShouldBe(ResumeParseStatus.Failed);
        resume.RequeueParse(Now);
        resume.ParseStatus.ShouldBe(ResumeParseStatus.Pending);
        resume.AttemptCount.ShouldBe(0);

        var approved = Parsed();
        approved.Approve(Guid.NewGuid(), Now);
        approved.StartIndex(Now, Now.AddMinutes(-30));
        approved.RetryOrFailIndex("busy", Now);
        approved.IndexStatus.ShouldBe(CandidateIndexStatus.Pending);
        approved.IndexNextAttemptAt.ShouldBe(Now.AddMinutes(1));
    }

    [Fact]
    public void Drafts_and_approval_need_a_completed_analysis()
    {
        var resume = Create();

        Should.Throw<BusinessException>(() => resume.Approve(Guid.NewGuid(), Now)).Code.ShouldBe(ExceptionCodes.CandidateResume.InvalidState);
        Should.Throw<BusinessException>(() => resume.UpdateDraft("{}")).Code.ShouldBe(ExceptionCodes.CandidateResume.InvalidState);
        Should.Throw<BusinessException>(() => resume.RequeueIndex(Now)).Code.ShouldBe(ExceptionCodes.CandidateResume.InvalidState);
        Should.Throw<BusinessException>(() => Parsed().UpdateDraft(" ")).Code.ShouldBe(ExceptionCodes.CandidateResume.InvalidDraft);
    }
}
