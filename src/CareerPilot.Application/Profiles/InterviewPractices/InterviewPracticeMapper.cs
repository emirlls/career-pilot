using System.Linq;
using System.Text.Json;
using CareerPilot.Dtos.InterviewPractices;
using CareerPilot.Entities.Interviews;
using CareerPilot.Enums;
using CareerPilot.Extensions;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.InterviewPractices;

public class InterviewPracticeMapper : ITransientDependency
{
    public InterviewPracticeDto ToDto(InterviewPractice practice)
    {
        return new InterviewPracticeDto(
            practice.Id,
            practice.JobId,
            practice.TargetRole,
            practice.Language,
            practice.Status,
            practice.FailureCode,
            practice.Questions.OrderBy(q => q.Order).Select(ToDto).ToList(),
            practice.CreationTime
        );
    }

    private static InterviewQuestionDto ToDto(InterviewQuestion question)
    {
        return new InterviewQuestionDto(
            question.Id,
            question.Order,
            question.Text,
            question.Category,
            question.Answer,
            question.AnsweredAt,
            question.FeedbackStatus,
            question.FeedbackStatus == InterviewFeedbackStatus.Completed ? ReadFeedback(question.FeedbackJson) : null,
            question.FeedbackFailureCode
        );
    }

    private static InterviewFeedbackDto? ReadFeedback(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<InterviewFeedbackDto>(json, JsonSerializerOptionsProvider.Web);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
