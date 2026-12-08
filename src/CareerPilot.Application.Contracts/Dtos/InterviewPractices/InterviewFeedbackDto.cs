using System.Collections.Generic;

namespace CareerPilot.Dtos.InterviewPractices;

/// <summary>Coaching on the content and structure of an answer; deliberately without a score.</summary>
public record InterviewFeedbackDto(
    string Summary,
    IReadOnlyList<string> Strengths,
    IReadOnlyList<string> Improvements,
    string? SuggestedStructure
);
