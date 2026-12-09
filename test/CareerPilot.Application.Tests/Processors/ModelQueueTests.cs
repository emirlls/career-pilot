using System;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.Enums;
using Shouldly;
using Xunit;

namespace CareerPilot.Processors;

public class ModelQueueTests : CareerPilotApplicationTestBase
{
    [Fact]
    public async Task A_queued_resume_analysis_stays_pending_until_the_model_is_free()
    {
        var document = await UploadResumeAsync();
        var parse = await ResumeParseAppService.CreateAsync(document.Id);
        var slot = await GetRequiredService<LocalModelGate>().EnterAsync(LocalModelPriority.Interactive);

        var processing = Task.Run(() => ResumeParseProcessor.ProcessNextAsync());
        await Task.Delay(200);

        processing.IsCompleted.ShouldBeFalse();
        (await ResumeParseAppService.GetAsync(parse.Id)).Status.ShouldBe(ResumeParseStatus.Pending);

        await slot.DisposeAsync();
        (await processing.WaitAsync(TimeSpan.FromSeconds(10))).ShouldBeTrue();
        (await ResumeParseAppService.GetAsync(parse.Id)).Status.ShouldBe(ResumeParseStatus.Completed);
    }
}
