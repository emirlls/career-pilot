using System;
using System.Linq;
using System.Threading.Tasks;
using CareerPilot.AiServices;
using CareerPilot.AiServices.Models;
using CareerPilot.Constants;
using CareerPilot.Dtos.InterviewPractices;
using CareerPilot.Dtos.Jobs;
using CareerPilot.Enums;
using CareerPilot.Security;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.InterviewPractices;

public class InterviewPracticeFlowTests : CareerPilotApplicationTestBase
{
    private static readonly JobSaveDto Job = new("Backend Developer", "Acme", "C# ve PostgreSQL ile API geliştirme.", ["C#"],
        ["PostgreSQL"], [], null, null, null, JobWorkMode.Remote, EmploymentType.FullTime, null, null);

    private async Task<InterviewPracticeDto> ReadyPracticeAsync(Guid? jobId = null, string? targetRole = null)
    {
        await AcceptAllConsentsAsync();
        var created = await InterviewPracticeAppService.CreateAsync(new InterviewPracticeCreateDto(jobId, targetRole, null, null));
        (await AiTaskProcessor.ProcessNextAsync()).ShouldBeTrue();
        return await InterviewPracticeAppService.GetAsync(created.Id);
    }

    [Fact]
    public async Task A_practice_for_a_saved_job_gets_the_requested_number_of_questions()
    {
        await AcceptAllConsentsAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);

        var created = await InterviewPracticeAppService.CreateAsync(new InterviewPracticeCreateDto(job.Id, null, 3, InterviewLanguage.English));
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
        request.JobDescription.ShouldBe(Job.Description);
        request.Requirements.ShouldBe(["C#", "PostgreSQL"]);
        request.QuestionCount.ShouldBe(3);
        request.Language.ShouldBe(InterviewPracticeConstants.EnglishCode);
    }

    [Fact]
    public async Task An_answer_gets_feedback_and_answering_again_replaces_it()
    {
        var practice = await ReadyPracticeAsync(targetRole: "Veri Analisti");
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
        request.Language.ShouldBe(InterviewPracticeConstants.TurkishCode);
    }

    [Fact]
    public async Task Failed_generation_and_feedback_are_shown_with_their_code()
    {
        await AcceptAllConsentsAsync();
        InterviewCoachProvider.Enqueue(InterviewQuestionsResult.Failed(LocalAiResponseClassifier.InvalidResponse));
        var failed = await InterviewPracticeAppService.CreateAsync(new InterviewPracticeCreateDto(null, "Tasarımcı", null, null));
        await AiTaskProcessor.ProcessNextAsync();

        var practice = await InterviewPracticeAppService.GetAsync(failed.Id);
        practice.Status.ShouldBe(InterviewPracticeStatus.Failed);
        practice.FailureCode.ShouldBe(ExceptionCodes.LocalAiService.InvalidResponse);
        (await Should.ThrowAsync<BusinessException>(InterviewPracticeAppService.AnswerAsync(practice.Id, Guid.NewGuid(), new InterviewAnswerDto("x"))))
            .Code.ShouldBe(ExceptionCodes.InterviewPractice.InvalidState);

        var ready = await ReadyPracticeAsync(targetRole: "Tasarımcı");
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
        var practice = await ReadyPracticeAsync(targetRole: "Tasarımcı");

        (await Should.ThrowAsync<BusinessException>(InterviewPracticeAppService.AnswerAsync(practice.Id, Guid.NewGuid(), new InterviewAnswerDto("x"))))
            .Code.ShouldBe(ExceptionCodes.InterviewPractice.QuestionNotFound);
    }

    [Fact]
    public async Task Practices_belong_to_one_user_and_outlive_their_job()
    {
        await AcceptAllConsentsAsync();
        var job = await JobAppService.CreatePersonalAsync(Job);
        var practice = await ReadyPracticeAsync(job.Id);

        await AsUserAsync(TestUsers.Mehmet, async () =>
        {
            await AcceptAllConsentsAsync();
            (await Should.ThrowAsync<BusinessException>(InterviewPracticeAppService.GetAsync(practice.Id)))
                .Code.ShouldBe(ExceptionCodes.InterviewPractice.NotFound);
            (await Should.ThrowAsync<BusinessException>(InterviewPracticeAppService.AnswerAsync(practice.Id, practice.Questions[0].Id, new InterviewAnswerDto("x"))))
                .Code.ShouldBe(ExceptionCodes.InterviewPractice.NotFound);
            (await Should.ThrowAsync<BusinessException>(InterviewPracticeAppService.CreateAsync(new InterviewPracticeCreateDto(job.Id, null, null, null))))
                .Code.ShouldBe(ExceptionCodes.Job.NotFound);
            (await InterviewPracticeAppService.GetListAsync(new InterviewPracticeListInput())).TotalCount.ShouldBe(0);
        });

        await JobAppService.DeletePersonalAsync(job.Id);
        var detached = await InterviewPracticeAppService.GetAsync(practice.Id);
        detached.JobId.ShouldBeNull();
        detached.Questions.Count.ShouldBe(practice.Questions.Count);

        await InterviewPracticeAppService.DeleteAsync(practice.Id);
        (await InterviewPracticeAppService.GetListAsync(new InterviewPracticeListInput())).TotalCount.ShouldBe(0);
    }

    [Fact]
    public async Task Starting_a_practice_needs_the_ai_processing_consent()
    {
        (await Should.ThrowAsync<BusinessException>(InterviewPracticeAppService.CreateAsync(new InterviewPracticeCreateDto(null, "Rol", null, null))))
            .Code.ShouldBe(ExceptionCodes.Consent.Required);
    }
}
