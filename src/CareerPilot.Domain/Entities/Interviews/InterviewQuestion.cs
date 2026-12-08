using System;
using CareerPilot.Constants;
using CareerPilot.Enums;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace CareerPilot.Entities.Interviews;

/// <summary>One practice question, the user's latest answer and the feedback on it.</summary>
public class InterviewQuestion : Entity<Guid>
{
    public Guid InterviewPracticeId { get; private set; }
    public int Order { get; private set; }
    public string Text { get; private set; } = default!;
    public InterviewQuestionCategory Category { get; private set; }
    public string? Answer { get; private set; }
    public DateTime? AnsweredAt { get; private set; }
    public InterviewFeedbackStatus FeedbackStatus { get; private set; }

    /// <summary>The AI task that writes <see cref="FeedbackJson"/>; replaced when the user answers again.</summary>
    public Guid? FeedbackTaskId { get; private set; }

    public string? FeedbackJson { get; private set; }
    public string? FeedbackFailureCode { get; private set; }

    protected InterviewQuestion()
    {
    }

    internal InterviewQuestion(Guid id, Guid interviewPracticeId, int order, string text, InterviewQuestionCategory category) : base(id)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Trim().Length > InterviewPracticeConstants.QuestionMaxLength || !Enum.IsDefined(category))
        {
            throw new BusinessException(ExceptionCodes.InterviewPractice.InvalidInput);
        }

        InterviewPracticeId = interviewPracticeId;
        Order = order;
        Text = text.Trim();
        Category = category;
        FeedbackStatus = InterviewFeedbackStatus.NotRequested;
    }

    internal void SetAnswer(string answer, Guid feedbackTaskId, DateTime now)
    {
        if (string.IsNullOrWhiteSpace(answer) || answer.Trim().Length > InterviewPracticeConstants.AnswerMaxLength)
        {
            throw new BusinessException(ExceptionCodes.InterviewPractice.InvalidInput);
        }

        Answer = answer.Trim();
        AnsweredAt = now;
        FeedbackTaskId = Check.NotDefaultOrNull<Guid>(feedbackTaskId, nameof(feedbackTaskId));
        FeedbackStatus = InterviewFeedbackStatus.Pending;
        FeedbackJson = null;
        FeedbackFailureCode = null;
    }

    internal void CompleteFeedback(string feedbackJson)
    {
        FeedbackJson = Check.NotNullOrWhiteSpace(feedbackJson, nameof(feedbackJson), InterviewPracticeConstants.FeedbackJsonMaxLength);
        FeedbackStatus = InterviewFeedbackStatus.Completed;
        FeedbackFailureCode = null;
    }

    internal void FailFeedback(string failureCode)
    {
        FeedbackFailureCode = Check.NotNullOrWhiteSpace(failureCode, nameof(failureCode), InterviewPracticeConstants.FailureCodeMaxLength);
        FeedbackStatus = InterviewFeedbackStatus.Failed;
    }
}
