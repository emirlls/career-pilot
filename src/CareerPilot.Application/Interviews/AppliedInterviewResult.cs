using CareerPilot.Entities.Interviews;

namespace CareerPilot.Interviews;

/// <summary>The practice an interview task changed, and whether it got what it asked for.</summary>
public sealed record AppliedInterviewResult(InterviewPractice Practice, bool Succeeded, string? FailureCode);
