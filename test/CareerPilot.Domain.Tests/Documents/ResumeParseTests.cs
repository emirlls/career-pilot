using System;
using CareerPilot.Constants;
using CareerPilot.Entities.Documents;
using CareerPilot.Enums;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Documents;

public class ResumeParseTests
{
    private static readonly DateTime Now = new(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime StaleBefore = Now.AddMinutes(-ResumeParseConstants.StaleProcessingMinutes);

    private static ResumeParse NewCompletedParse()
    {
        var parse = new ResumeParse(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 1, Now);
        parse.Start(Now, StaleBefore);
        parse.Complete("extracted-1", "{}", "qwen3:4b", "resume-parse-v2", Now);
        return parse;
    }

    [Fact]
    public void A_completed_parse_can_be_edited_and_approved_once()
    {
        var parse = NewCompletedParse();

        parse.UpdateDraft("{\"fullName\":\"Ayşe Yılmaz\"}");
        parse.Approve(Now, ["headline"]);

        parse.Status.ShouldBe(ResumeParseStatus.Approved);
        parse.ProfileAppliedAt.ShouldBe(Now);
        parse.ProfileAppliedFieldsJson.ShouldBe("[\"headline\"]");
        Should.Throw<BusinessException>(() => parse.UpdateDraft("{}")).Code.ShouldBe(ExceptionCodes.ResumeParse.InvalidState);
    }

    [Fact]
    public void Approving_without_profile_changes_records_no_application_time()
    {
        var parse = NewCompletedParse();

        parse.Approve(Now, []);

        parse.ProfileAppliedAt.ShouldBeNull();
        parse.ProfileAppliedFieldsJson.ShouldBe(ResumeParseConstants.EmptyJsonArray);
    }

    [Fact]
    public void A_parse_that_is_not_completed_cannot_be_approved()
    {
        var parse = new ResumeParse(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 1, Now);

        Should.Throw<BusinessException>(() => parse.Approve(Now, [])).Code.ShouldBe(ExceptionCodes.ResumeParse.InvalidState);
    }

    [Fact]
    public void A_failed_attempt_is_retried_until_the_limit()
    {
        var parse = new ResumeParse(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 1, Now);

        for (var attempt = 1; attempt <= ResumeParseConstants.MaxAttemptCount; attempt++)
        {
            parse.Start(parse.NextAttemptAt, StaleBefore);
            parse.RetryOrFail(ExceptionCodes.LocalAiService.Timeout, parse.StartedAt!.Value);
        }

        parse.Status.ShouldBe(ResumeParseStatus.Failed);
        parse.FailureCode.ShouldBe(ExceptionCodes.LocalAiService.Timeout);
    }

    [Fact]
    public void The_overview_is_kept_while_the_history_is_still_being_read()
    {
        var parse = new ResumeParse(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 1, Now);
        parse.Start(Now, StaleBefore);

        parse.SaveOverview("extracted-1", "{\"fullName\":\"Ayşe\"}", "qwen3:4b", "resume-parse-v8");

        parse.Status.ShouldBe(ResumeParseStatus.Processing);
        parse.HasOverview.ShouldBeTrue();
        parse.ExtractedTextBlobName.ShouldBe("extracted-1");
        parse.ParsedResultJson.ShouldBe("{\"fullName\":\"Ayşe\"}");
        Should.Throw<BusinessException>(() => parse.Approve(Now, [])).Code.ShouldBe(ExceptionCodes.ResumeParse.InvalidState);
    }

    [Fact]
    public void A_retried_parse_keeps_its_overview()
    {
        var parse = new ResumeParse(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 1, Now);
        parse.Start(Now, StaleBefore);
        parse.SaveOverview("extracted-1", "{}", "qwen3:4b", "resume-parse-v8");

        parse.RetryOrFail(ExceptionCodes.LocalAiService.Timeout, Now);

        parse.Status.ShouldBe(ResumeParseStatus.Pending);
        parse.HasOverview.ShouldBeTrue();
    }

    [Fact]
    public void An_overview_is_saved_only_while_processing()
    {
        var parse = new ResumeParse(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 1, Now);

        Should.Throw<BusinessException>(() => parse.SaveOverview("extracted-1", "{}", "qwen3:4b", "resume-parse-v8"))
            .Code.ShouldBe(ExceptionCodes.ResumeParse.InvalidState);
        parse.HasOverview.ShouldBeFalse();
    }
}
