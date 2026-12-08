using System.Collections.Generic;
using CareerPilot.Enums;

namespace CareerPilot.AiServices.Models;

public sealed record GeneratedInterviewQuestion(string Text, InterviewQuestionCategory Category);

public sealed record InterviewQuestionsResult(string? ModelName, IReadOnlyList<GeneratedInterviewQuestion>? Questions, AiServiceFailure? Failure)
{
    public bool Succeeded => Failure is null;

    public static InterviewQuestionsResult Success(string modelName, IReadOnlyList<GeneratedInterviewQuestion> questions) =>
        new(modelName, questions, null);

    public static InterviewQuestionsResult Failed(AiServiceFailure failure) => new(null, null, failure);
}
