using CareerPilot.Dtos.InterviewPractices;

namespace CareerPilot.AiServices.Models;

public sealed record InterviewFeedbackResult(string? ModelName, InterviewFeedbackDto? Feedback, AiServiceFailure? Failure)
{
    public bool Succeeded => Failure is null;

    public static InterviewFeedbackResult Success(string modelName, InterviewFeedbackDto feedback) => new(modelName, feedback, null);

    public static InterviewFeedbackResult Failed(AiServiceFailure failure) => new(null, null, failure);
}
