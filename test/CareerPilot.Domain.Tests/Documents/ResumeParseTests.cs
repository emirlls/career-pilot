using CareerPilot.Constants;
using CareerPilot.Entities.Documents;
using CareerPilot.Enums.Documents;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Domain.Tests.Documents;

public sealed class ResumeParseTests
{
    private static readonly DateTime Now = new(2026, 12, 7, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void NewParse_IsPendingAndStartsAtVersion()
    {
        var parse = CreateParse();

        Assert.Equal(ResumeParseStatus.Pending, parse.Status);
        Assert.Equal(1, parse.Version);
        Assert.Equal(0, parse.AttemptCount);
    }

    [Fact]
    public void Complete_StoresSeparateExtractionAndAwaitingReviewResult()
    {
        var parse = CreateProcessingParse();

        parse.Complete("extracted-resume-text", "{}", "local-model", "resume-parse-v1", Now.AddMinutes(1));

        Assert.Equal(ResumeParseStatus.Completed, parse.Status);
        Assert.Equal("extracted-resume-text", parse.ExtractedTextBlobName);
        Assert.NotNull(parse.ParsedResultJson);
        Assert.Null(parse.FailureCode);
    }

    [Fact]
    public void UserCanEditDraftBeforeApprovingIt()
    {
        var parse = CreateProcessingParse();
        parse.Complete("extracted-resume-text", "{\"fullName\":null}", "local-model", "resume-parse-v1", Now);
        parse.UpdateDraft("{\"fullName\":\"Ada Yılmaz\"}");
        parse.Approve(Now.AddMinutes(1), []);

        Assert.Equal(ResumeParseStatus.Approved, parse.Status);
        Assert.Contains("Ada Yılmaz", parse.ParsedResultJson);
    }

    [Fact]
    public void Approve_RequiresACompletedParse()
    {
        var parse = CreateParse();

        var exception = Assert.Throws<BusinessException>(() => parse.Approve(Now, []));

        Assert.Equal(ExceptionCodes.ResumeParse.InvalidState, exception.Code);
    }

    [Fact]
    public void RetryOrFail_SchedulesBoundedRetryThenFails()
    {
        var parse = CreateProcessingParse();
        parse.RetryOrFail(ExceptionCodes.LocalAiService.Unavailable, Now);

        Assert.Equal(ResumeParseStatus.Pending, parse.Status);
        Assert.Equal(Now.AddMinutes(1), parse.NextAttemptAt);

        parse.Start(Now.AddMinutes(1), Now.AddMinutes(-29));
        parse.RetryOrFail(ExceptionCodes.LocalAiService.Unavailable, Now.AddMinutes(1));
        parse.Start(Now.AddMinutes(3), Now.AddMinutes(-27));
        parse.RetryOrFail(ExceptionCodes.LocalAiService.Unavailable, Now.AddMinutes(3));

        Assert.Equal(ResumeParseStatus.Failed, parse.Status);
        Assert.Equal(3, parse.AttemptCount);
    }

    private static ResumeParse CreateParse() => new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 1, Now);

    private static ResumeParse CreateProcessingParse()
    {
        var parse = CreateParse();
        parse.Start(Now, Now.AddMinutes(-30));
        return parse;
    }
}
