namespace CareerPilot.AiServices.Models;

/// <param name="JobContext">The beginning of the job posting, when the practice is for a saved job.</param>
/// <param name="Language"><c>tr</c> or <c>en</c>.</param>
public sealed record InterviewFeedbackRequest(
    string TargetRole,
    string Question,
    string Answer,
    string? JobContext,
    string Language
);
