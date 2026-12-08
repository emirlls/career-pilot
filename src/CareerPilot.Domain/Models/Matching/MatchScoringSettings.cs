namespace CareerPilot.Models.Matching;

/// <summary>The weights and credits a result was computed with, stored with it so the score can be explained.</summary>
public record MatchScoringSettings(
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
