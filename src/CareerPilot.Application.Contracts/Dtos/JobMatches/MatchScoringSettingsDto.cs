namespace CareerPilot.Dtos.JobMatches;

/// <summary>The weights and credits the score was computed with: score = 100 × Σ(weight × credit) / Σ(weight).</summary>
public record MatchScoringSettingsDto(
    double RequiredSkillWeight,
    double PreferredSkillWeight,
    double LanguageWeight,
    double ExperienceWeight,
    double PreferenceWeight,
    double SemanticCredit,
    double RelatedCredit,
    double LanguageLevelBelowCredit,
    double SemanticThreshold
);
