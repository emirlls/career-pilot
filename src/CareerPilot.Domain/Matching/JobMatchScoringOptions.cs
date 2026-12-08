using System;
using CareerPilot.Constants;
using CareerPilot.Models.Matching;

namespace CareerPilot.Matching;

/// <summary>
/// Weights and credits of the match score (configuration section <c>Matching</c>). They are product choices, not
/// facts: every result stores the values it was computed with, and out-of-range values are clamped.
/// </summary>
public class JobMatchScoringOptions
{
    public double RequiredSkillWeight { get; set; } = JobMatchConstants.DefaultRequiredSkillWeight;
    public double PreferredSkillWeight { get; set; } = JobMatchConstants.DefaultPreferredSkillWeight;
    public double LanguageWeight { get; set; } = JobMatchConstants.DefaultLanguageWeight;
    public double ExperienceWeight { get; set; } = JobMatchConstants.DefaultExperienceWeight;

    /// <summary>Location, work mode and employment type compared with the user's own preferences.</summary>
    public double PreferenceWeight { get; set; } = JobMatchConstants.DefaultPreferenceWeight;

    public double SemanticCredit { get; set; } = JobMatchConstants.DefaultSemanticCredit;
    public double RelatedCredit { get; set; } = JobMatchConstants.DefaultRelatedCredit;
    public double LanguageLevelBelowCredit { get; set; } = JobMatchConstants.DefaultLanguageLevelBelowCredit;
    public double SemanticThreshold { get; set; } = JobMatchConstants.DefaultSemanticThreshold;

    public MatchScoringSettings ToSettings()
    {
        return new MatchScoringSettings(
            Weight(RequiredSkillWeight),
            Weight(PreferredSkillWeight),
            Weight(LanguageWeight),
            Weight(ExperienceWeight),
            Weight(PreferenceWeight),
            Credit(SemanticCredit),
            Credit(RelatedCredit),
            Credit(LanguageLevelBelowCredit),
            Credit(SemanticThreshold)
        );
    }

    private static double Weight(double value) => Clamp(value, JobMatchConstants.MinWeight, JobMatchConstants.MaxWeight);

    private static double Credit(double value) => Clamp(value, JobMatchConstants.MinCredit, JobMatchConstants.MaxCredit);

    private static double Clamp(double value, double minimum, double maximum) => double.IsFinite(value) ? Math.Clamp(value, minimum, maximum) : minimum;
}
