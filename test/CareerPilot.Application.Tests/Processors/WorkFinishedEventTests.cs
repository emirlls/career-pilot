using System.Linq;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.AiTasks;
using CareerPilot.Dtos.InterviewPractices;
using CareerPilot.Enums;
using CareerPilot.LiveUpdates;
using CareerPilot.Security;
using Shouldly;
using Xunit;

namespace CareerPilot.Processors;

public class WorkFinishedEventTests : CareerPilotApplicationTestBase
{
    private WorkFinishedRecorder Recorder => GetRequiredService<WorkFinishedRecorder>();

    [Fact]
    public async Task A_finished_resume_analysis_announces_its_document()
    {
        var document = await UploadResumeAsync("ozgecmis.pdf");
        await ResumeParseAppService.CreateAsync(document.Id);

        await ResumeParseProcessor.ProcessNextAsync();

        var finished = Recorder.Events.ShouldHaveSingleItem();
        finished.Kind.ShouldBe(LiveEventKind.ResumeAnalysis);
        finished.SubjectId.ShouldBe(document.Id);
        finished.Subject.ShouldBe("ozgecmis.pdf");
        finished.UserId.ShouldBe(TestUsers.Ayse.Id);
        finished.Succeeded.ShouldBeTrue();
        finished.FailureCode.ShouldBeNull();
    }

    [Fact]
    public async Task A_failed_interview_generation_announces_the_practice_with_its_code()
    {
        await AcceptAllConsentsAsync();
        InterviewCoachProvider.Enqueue(InterviewQuestionsResult.Failed(LocalAiResponseClassifier.InvalidResponse));
        var practice = await InterviewPracticeAppService.CreateAsync(new InterviewPracticeCreateDto("Tasarımcı", null, null, null));

        await AiTaskProcessor.ProcessNextAsync();

        var finished = Recorder.Events.ShouldHaveSingleItem();
        finished.Kind.ShouldBe(LiveEventKind.InterviewQuestions);
        finished.SubjectId.ShouldBe(practice.Id);
        finished.Subject.ShouldBe("Tasarımcı");
        finished.Succeeded.ShouldBeFalse();
        finished.FailureCode.ShouldBe(ExceptionCodes.LocalAiService.InvalidResponse);
    }

    [Fact]
    public async Task A_retried_task_announces_nothing()
    {
        await AcceptAllConsentsAsync();
        await AiTaskAppService.CreateChatAsync(new AiChatTaskCreateDto([new AiChatMessageDto(AiChatRole.User, "Merhaba")], null));
        ChatCompletionProvider.Enqueue(ChatCompletionResult.Failed(LocalAiResponseClassifier.Unavailable));

        await AiTaskProcessor.ProcessNextAsync();

        Recorder.Events.ShouldBeEmpty();
    }

    [Fact]
    public async Task An_answered_chat_announces_an_assistant_answer()
    {
        await AcceptAllConsentsAsync();
        var task = await AiTaskAppService.CreateChatAsync(new AiChatTaskCreateDto([new AiChatMessageDto(AiChatRole.User, "Merhaba")], null));

        await AiTaskProcessor.ProcessNextAsync();

        var finished = Recorder.Events.Single();
        finished.Kind.ShouldBe(LiveEventKind.AssistantAnswer);
        finished.SubjectId.ShouldBe(task.Id);
    }
}
