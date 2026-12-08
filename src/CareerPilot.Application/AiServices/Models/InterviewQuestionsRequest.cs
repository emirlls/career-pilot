using System.Collections.Generic;

namespace CareerPilot.AiServices.Models;

/// <summary>The role and, when a saved job was chosen, its posting as it was when the practice started.</summary>
/// <param name="Language"><c>tr</c> or <c>en</c>.</param>
public sealed record InterviewQuestionsRequest(
    string TargetRole,
    string? JobDescription,
    IReadOnlyList<string> Requirements,
    int QuestionCount,
    string Language
);
