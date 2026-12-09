using System;
using System.Linq;
using CareerPilot.Constants;
using CareerPilot.Entities.Interviews;
using CareerPilot.Enums;
using Shouldly;
using Volo.Abp;
using Xunit;

namespace CareerPilot.Interviews;

public class InterviewPracticeTests
{
    private static readonly DateTime Now = new(2026, 12, 8, 10, 0, 0, DateTimeKind.Utc);

    private static InterviewPractice NewPractice(int questionCount = 3) => new(
        Guid.NewGuid(), null, Guid.NewGuid(), null, " Backend Developer ", RequirementsJson, InterviewLanguage.Turkish, questionCount,
        Guid.NewGuid());

    private const string RequirementsJson = "[\"C#\"]";

    private static (Guid, string, InterviewQuestionCategory)[] Questions(int count) => Enumerable.Range(1, count)
        .Select(i => (Guid.NewGuid(), $"Soru {i}?", InterviewQuestionCategory.Technical))
        .ToArray();

    [Fact]
    public void Questions_are_kept_up_to_the_requested_number_in_order()
    {
        var practice = NewPractice();
        practice.TargetRole.ShouldBe("Backend Developer");
        practice.RequirementsJson.ShouldBe(RequirementsJson);
        practice.Status.ShouldBe(InterviewPracticeStatus.Preparing);

        practice.SetQuestions(Questions(5));

        practice.Status.ShouldBe(InterviewPracticeStatus.Ready);
        practice.Questions.Select(q => q.Order).ShouldBe([1, 2, 3]);
        practice.Questions.ShouldAllBe(q => q.FeedbackStatus == InterviewFeedbackStatus.NotRequested);
        Should.Throw<BusinessException>(() => practice.SetQuestions(Questions(3))).Code.ShouldBe(ExceptionCodes.InterviewPractice.InvalidState);
    }

    [Fact]
    public void A_practice_without_questions_cannot_be_answered()
    {
        var practice = NewPractice();
        practice.FailQuestions(ExceptionCodes.LocalAiService.InvalidResponse);

        practice.Status.ShouldBe(InterviewPracticeStatus.Failed);
        practice.FailureCode.ShouldBe(ExceptionCodes.LocalAiService.InvalidResponse);
        Should.Throw<BusinessException>(() => practice.Answer(Guid.NewGuid(), "Yanıt", Guid.NewGuid(), Now))
            .Code.ShouldBe(ExceptionCodes.InterviewPractice.InvalidState);
    }

    [Fact]
    public void Only_the_feedback_of_the_latest_answer_is_applied()
    {
        var practice = NewPractice();
        practice.SetQuestions(Questions(3));
        var question = practice.Questions.First();
        var firstTask = Guid.NewGuid();
        var secondTask = Guid.NewGuid();

        practice.Answer(question.Id, " İlk ", firstTask, Now);
        question.Answer.ShouldBe("İlk");
        question.FeedbackStatus.ShouldBe(InterviewFeedbackStatus.Pending);
        practice.Answer(question.Id, "İkinci", secondTask, Now.AddMinutes(1));

        practice.CompleteFeedback(firstTask, "{}").ShouldBeFalse();
        question.FeedbackStatus.ShouldBe(InterviewFeedbackStatus.Pending);
        practice.CompleteFeedback(secondTask, "{\"summary\":\"iyi\"}").ShouldBeTrue();
        question.FeedbackStatus.ShouldBe(InterviewFeedbackStatus.Completed);
        question.AnsweredAt.ShouldBe(Now.AddMinutes(1));

        practice.FailFeedback(firstTask, ExceptionCodes.LocalAiService.Timeout).ShouldBeFalse();
        question.FeedbackStatus.ShouldBe(InterviewFeedbackStatus.Completed);
    }

    [Fact]
    public void Invalid_answers_and_unknown_questions_are_rejected()
    {
        var practice = NewPractice();
        practice.SetQuestions(Questions(3));
        var questionId = practice.Questions.First().Id;

        Should.Throw<BusinessException>(() => practice.Answer(Guid.NewGuid(), "Yanıt", Guid.NewGuid(), Now))
            .Code.ShouldBe(ExceptionCodes.InterviewPractice.QuestionNotFound);
        Should.Throw<BusinessException>(() => practice.Answer(questionId, " ", Guid.NewGuid(), Now))
            .Code.ShouldBe(ExceptionCodes.InterviewPractice.InvalidInput);
        Should.Throw<BusinessException>(() => practice.Answer(questionId, new string('x', InterviewPracticeConstants.AnswerMaxLength + 1), Guid.NewGuid(), Now))
            .Code.ShouldBe(ExceptionCodes.InterviewPractice.InvalidInput);
    }

    [Theory]
    [InlineData(" ", 5)]
    [InlineData("Rol", InterviewPracticeConstants.MinQuestionCount - 1)]
    [InlineData("Rol", InterviewPracticeConstants.MaxQuestionCount + 1)]
    public void Invalid_practices_are_rejected(string role, int questionCount)
    {
        Should.Throw<BusinessException>(() => new InterviewPractice(
                Guid.NewGuid(), null, Guid.NewGuid(), null, role, RequirementsJson, InterviewLanguage.English, questionCount, Guid.NewGuid()))
            .Code.ShouldBe(ExceptionCodes.InterviewPractice.InvalidInput);
    }
}
