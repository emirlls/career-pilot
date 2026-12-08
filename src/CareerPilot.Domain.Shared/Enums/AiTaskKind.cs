namespace CareerPilot.Enums;

public enum AiTaskKind
{
    /// <summary>A conversation with the career assistant; the result is the answer text.</summary>
    Chat = 0,

    /// <summary>Requirements extracted from a job posting; the result is a JSON draft the user reviews before saving.</summary>
    JobRequirements = 1,

    /// <summary>A question answered from the user's own resume, jobs and notes; the result cites its sources.</summary>
    CareerAssistant = 2,

    /// <summary>Practice questions for an <c>InterviewPractice</c>; applied to the practice when completed.</summary>
    InterviewQuestions = 3,

    /// <summary>Feedback on one practice answer; applied to the question when completed.</summary>
    InterviewFeedback = 4
}
