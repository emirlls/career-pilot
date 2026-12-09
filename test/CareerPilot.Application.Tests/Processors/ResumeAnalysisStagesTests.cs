using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Enums;
using CareerPilot.LiveUpdates;
using CareerPilot.Repositories.Notifications;
using CareerPilot.Security;
using Shouldly;
using Xunit;

namespace CareerPilot.Processors;

/// <summary>A resume is read in two stages: the overview is saved and shown before the work history is read.</summary>
public class ResumeAnalysisStagesTests : CareerPilotApplicationTestBase
{
    private WorkFinishedRecorder Recorder => GetRequiredService<WorkFinishedRecorder>();

    [Fact]
    public async Task The_overview_is_saved_and_announced_while_the_history_is_still_unread()
    {
        var document = await UploadResumeAsync();
        var parse = await ResumeParseAppService.CreateAsync(document.Id);
        using var subscription = GetRequiredService<ILiveEventSource>().Subscribe(TestUsers.Ayse.Id);
        ResumeParsingProvider.EnqueueHistory(ResumeHistoryResult.Failed(LocalAiResponseClassifier.Timeout));

        await ResumeParseProcessor.ProcessNextAsync();

        var waiting = await ResumeParseAppService.GetAsync(parse.Id);
        waiting.Status.ShouldBe(ResumeParseStatus.Pending);
        waiting.ExtractedText.ShouldBe(FakeResumeParsingProvider.ExtractedText);
        waiting.Result!.Skills.Select(s => s.Name).ShouldBe(["C#", "PostgreSQL"]);
        waiting.Result.Experiences.ShouldBeEmpty();
        waiting.Result.Education.ShouldBeEmpty();
        var progressed = Drain(subscription).ShouldHaveSingleItem();
        progressed.InProgress.ShouldBeTrue();
        progressed.Kind.ShouldBe(LiveEventKind.ResumeAnalysis);
        progressed.SubjectId.ShouldBe(document.Id);
        Recorder.Events.ShouldBeEmpty();
        (await WithUnitOfWorkAsync(() => GetRequiredService<INotificationRepository>().GetCountAsync())).ShouldBe(0);
    }

    [Fact]
    public async Task A_retry_reads_only_the_history_from_the_saved_text()
    {
        var document = await UploadResumeAsync();
        var parse = await ResumeParseAppService.CreateAsync(document.Id);
        ResumeParsingProvider.EnqueueHistory(ResumeHistoryResult.Failed(LocalAiResponseClassifier.Timeout));
        await ResumeParseProcessor.ProcessNextAsync();

        Clock.Advance(TimeSpan.FromMinutes(2));
        await ResumeParseProcessor.ProcessNextAsync();

        var completed = await ResumeParseAppService.GetAsync(parse.Id);
        completed.Status.ShouldBe(ResumeParseStatus.Completed);
        completed.Result!.Skills.Select(s => s.Name).ShouldBe(["C#", "PostgreSQL"]);
        completed.Result.Experiences.Single().Company.ShouldBe("Acme");
        completed.Result.Education.Single().Institution.ShouldBe("Boğaziçi Üniversitesi");
        ResumeParsingProvider.OverviewCount.ShouldBe(1);
        ResumeParsingProvider.LastHistoryText.ShouldBe(FakeResumeParsingProvider.ExtractedText);
        Recorder.Events.ShouldHaveSingleItem().Succeeded.ShouldBeTrue();
    }

    [Fact]
    public async Task A_finished_analysis_announces_progress_then_the_finish()
    {
        var document = await UploadResumeAsync();
        await ResumeParseAppService.CreateAsync(document.Id);
        using var subscription = GetRequiredService<ILiveEventSource>().Subscribe(TestUsers.Ayse.Id);

        await ResumeParseProcessor.ProcessNextAsync();

        Drain(subscription).Select(e => e.InProgress).ShouldBe([true, false]);
    }

    private static LiveEventDto[] Drain(LiveSubscription subscription)
    {
        var events = new List<LiveEventDto>();
        while (subscription.Reader.TryRead(out var liveEvent))
        {
            events.Add(liveEvent);
        }

        return events.ToArray();
    }
}
