using CareerPilot.Enums;

namespace CareerPilot.Dtos.JobMatches;

/// <param name="Explanation">A stable code (<c>SkillListed</c>, <c>RelatedSkill</c>, <c>ExperienceDatesIncomplete</c> ...) for the UI to localize.</param>
/// <param name="CandidateValue">What the resume has: the matching or related skill, the language level, the years.</param>
/// <param name="Evidence">The resume passage or skill evidence behind the outcome; contact details are masked.</param>
/// <param name="Confidence">1 for a listed match, the cosine similarity for a semantic one.</param>
public record RequirementMatchDto(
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
