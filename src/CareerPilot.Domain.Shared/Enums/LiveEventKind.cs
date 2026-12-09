namespace CareerPilot.Enums;

/// <summary>What a finished piece of background AI work was; the client picks the page and the text by it.</summary>
public enum LiveEventKind
{
    ResumeAnalysis = 0,
    JobMatch = 1,
    RequirementExtraction = 2,
    InterviewQuestions = 3,
    InterviewFeedback = 4,
    AssistantAnswer = 5,
    CandidateResume = 6
}
