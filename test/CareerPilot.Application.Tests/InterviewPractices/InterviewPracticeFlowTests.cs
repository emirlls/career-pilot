using System;
using System.Linq;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.InterviewPractices;
using CareerPilot.Enums;
using CareerPilot.Security;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.InterviewPractices;

public class InterviewPracticeFlowTests : CareerPilotApplicationTestBase
{
    private async Task<InterviewPracticeDto> ReadyPracticeAsync(string targetRole, params string[] requirements)
    {
        await AcceptAllConsentsAsync();
        var created = await InterviewPracticeAppService.CreateAsync(new InterviewPracticeCreateDto(targetRole, requirements, null, null));
        (await AiTaskProcessor.ProcessNextAsync()).ShouldBeTrue();
        return await InterviewPracticeAppService.GetAsync(created.Id);
    }

    [Fact]
    public async Task A_practice_for_a_typed_role_and_requirements_gets_the_requested_number_of_questions()
    {
        await AcceptAllConsentsAsync();

        var created = await InterviewPracticeAppService.CreateAsync(
            new InterviewPracticeCreateDto(" Backend Developer ", [" C# ", "PostgreSQL", "c#", " "], 3, InterviewLanguage.English));
        created.Status.ShouldBe(InterviewPracticeStatus.Preparing);
        created.TargetRole.ShouldBe("Backend Developer");
        created.Questions.ShouldBeEmpty();

        (await AiTaskProcessor.ProcessNextAsync()).ShouldBeTrue();
        var practice = await InterviewPracticeAppService.GetAsync(created.Id);

        practice.Status.ShouldBe(InterviewPracticeStatus.Ready);
        practice.Language.ShouldBe(InterviewLanguage.English);
        practice.Questions.Select(q => q.Order).ShouldBe([1, 2, 3]);
        practice.Questions.ShouldAllBe(q => q.FeedbackStatus == InterviewFeedbackStatus.NotRequested && q.Answer == null);

        var request = InterviewCoachProvider.LastQuestionsRequest!;
        request.TargetRole.ShouldBe("Backend Developer");
        request.JobDescription.ShouldBeNull();
        request.Requirements.ShouldBe(["C#", "PostgreSQL"]);
        request.QuestionCount.ShouldBe(3);
        request.Language.ShouldBe(InterviewPracticeConstants.EnglishCode);
    }

    [Fact]
    public async Task An_answer_gets_feedback_and_answering_again_replaces_it()
    {
        var practice = await ReadyPracticeAsync("Veri Analisti", "SQL", "Power BI");
        practice.Questions.Count.ShouldBe(InterviewPracticeConstants.DefaultQuestionCount);
        var question = practice.Questions[0];

        var answered = await InterviewPracticeAppService.AnswerAsync(practice.Id, question.Id, new InterviewAnswerDto(" İlk yanıt "));
        var pending = answered.Questions.Single(q => q.Id == question.Id);
        pending.Answer.ShouldBe("İlk yanıt");
        pending.FeedbackStatus.ShouldBe(InterviewFeedbackStatus.Pending);

        await InterviewPracticeAppService.AnswerAsync(practice.Id, question.Id, new InterviewAnswerDto("İkinci yanıt"));
        (await AiTaskProcessor.ProcessNextAsync()).ShouldBeTrue();
        (await AiTaskProcessor.ProcessNextAsync()).ShouldBeTrue();

        var result = (await InterviewPracticeAppService.GetAsync(practice.Id)).Questions.Single(q => q.Id == question.Id);
        result.Answer.ShouldBe("İkinci yanıt");
        result.FeedbackStatus.ShouldBe(InterviewFeedbackStatus.Completed);
        var feedback = result.Feedback.ShouldNotBeNull();
        feedback.Summary.ShouldBe("Yanıt: İkinci yanıt");
        feedback.Strengths.ShouldNotBeEmpty();
        feedback.Improvements.ShouldNotBeEmpty();

        var request = InterviewCoachProvider.LastFeedbackRequest!;
        request.TargetRole.ShouldBe("Veri Analisti");
        request.Question.ShouldBe(question.Text);
        request.JobContext.ShouldBe("SQL, Power BI");
        request.Language.ShouldBe(InterviewPracticeConstants.TurkishCode);
    }

    [Fact]
    public async Task Failed_generation_and_feedback_are_shown_with_their_code()
    {
        await AcceptAllConsentsAsync();
        InterviewCoachProvider.Enqueue(InterviewQuestionsResult.Failed(LocalAiResponseClassifier.InvalidResponse));
        var failed = await InterviewPracticeAppService.CreateAsync(new InterviewPracticeCreateDto("Tasarımcı", null, null, null));
        await AiTaskProcessor.ProcessNextAsync();

        var practice = await InterviewPracticeAppService.GetAsync(failed.Id);
        practice.Status.ShouldBe(InterviewPracticeStatus.Failed);
        practice.FailureCode.ShouldBe(ExceptionCodes.LocalAiService.InvalidResponse);
        (await Should.ThrowAsync<BusinessException>(InterviewPracticeAppService.AnswerAsync(practice.Id, Guid.NewGuid(), new InterviewAnswerDto("x"))))
            .Code.ShouldBe(ExceptionCodes.InterviewPractice.InvalidState);

        var ready = await ReadyPracticeAsync("Tasarımcı");
        InterviewCoachProvider.Enqueue(InterviewFeedbackResult.Failed(LocalAiResponseClassifier.InvalidResponse));
        await InterviewPracticeAppService.AnswerAsync(ready.Id, ready.Questions[0].Id, new InterviewAnswerDto("Yanıt"));
        await AiTaskProcessor.ProcessNextAsync();

        var question = (await InterviewPracticeAppService.GetAsync(ready.Id)).Questions[0];
        question.FeedbackStatus.ShouldBe(InterviewFeedbackStatus.Failed);
        question.FeedbackFailureCode.ShouldBe(ExceptionCodes.LocalAiService.InvalidResponse);
        question.Feedback.ShouldBeNull();
    }

    [Fact]
    public async Task Answers_to_unknown_questions_are_rejected()
    {
        var practice = await ReadyPracticeAsync("Tasarımcı");

        (await Should.ThrowAsync<BusinessException>(InterviewPracticeAppService.AnswerAsync(practice.Id, Guid.NewGuid(), new InterviewAnswerDto("x"))))
            .Code.ShouldBe(ExceptionCodes.InterviewPractice.QuestionNotFound);
    }

    [Fact]
    public async Task Practices_belong_to_one_user()
    {
        var practice = await ReadyPracticeAsync("Backend Developer", "C#");

        await AsUserAsync(TestUsers.Mehmet, async () =>
        {
            await AcceptAllConsentsAsync();
            (await Should.ThrowAsync<BusinessException>(InterviewPracticeAppService.GetAsync(practice.Id)))
                .Code.ShouldBe(ExceptionCodes.InterviewPractice.NotFound);
            (await Should.ThrowAsync<BusinessException>(InterviewPracticeAppService.AnswerAsync(practice.Id, practice.Questions[0].Id, new InterviewAnswerDto("x"))))
                .Code.ShouldBe(ExceptionCodes.InterviewPractice.NotFound);
            (await InterviewPracticeAppService.GetListAsync(new InterviewPracticeListInput())).TotalCount.ShouldBe(0);
        });

        await InterviewPracticeAppService.DeleteAsync(practice.Id);
        (await InterviewPracticeAppService.GetListAsync(new InterviewPracticeListInput())).TotalCount.ShouldBe(0);
    }

    [Fact]
    public async Task Starting_a_practice_needs_the_ai_processing_consent()
    {
        (await Should.ThrowAsync<BusinessException>(InterviewPracticeAppService.CreateAsync(new InterviewPracticeCreateDto("Rol", null, null, null))))
            .Code.ShouldBe(ExceptionCodes.Consent.Required);
    }
}
