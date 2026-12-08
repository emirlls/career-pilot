using CareerPilot.Enums;

namespace CareerPilot.Models.Matching;

/// <summary>The outcome of one requirement, with the evidence behind it and what it contributed to the score.</summary>
/// <param name="CandidateValue">What the resume has: the matching or related skill, the language level, the years.</param>
/// <param name="Explanation">A <see cref="Constants.MatchExplanationCodes"/> value.</param>
/// <param name="Confidence">1 for a listed match, the cosine similarity for a semantic one.</param>
/// <param name="Weight">Weight in the score; 0 when the requirement is shown but not scored, or unknown.</param>
/// <param name="Credit">Share of the weight earned, between 0 and 1.</param>
public record RequirementMatch(
    MatchCriterion Criterion,
    string Requirement,
    MatchOutcome Outcome,
    string Explanation,
    string? CandidateValue,
    string? Evidence,
    MatchEvidenceSource? EvidenceSource,
    string? EvidenceLabel,
    double? Confidence,
    double Weight,
    double Credit
);
