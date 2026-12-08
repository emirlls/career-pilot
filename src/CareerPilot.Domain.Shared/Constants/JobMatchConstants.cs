namespace CareerPilot.Constants;

public static class JobMatchConstants
{
    /// <summary>Changes whenever the matching rules change; stored with every result.</summary>
    public const string ScoringVersion = "match-v1";

    public const string ConfigurationSection = "Matching";

    public const int InputJsonMaxLength = 262_144;
    public const int ResultJsonMaxLength = 262_144;
    public const int StatusMaxLength = 24;
    public const int FailureCodeMaxLength = 128;
    public const int ScoringVersionMaxLength = 64;
    public const int ModelNameMaxLength = EmbeddingConstants.ModelNameMaxLength;
    public const int MinScore = 0;
    public const int MaxScore = 100;

    public const int MaxAttemptCount = 3;
    public const int StaleProcessingMinutes = 30;
    public const int WorkerPeriodMilliseconds = 5_000;
    public const int WorkerBatchSize = 3;
    public const string WorkerLockName = "CareerPilot:JobMatchProcessingWorker";

    /// <summary>Resume passages are split to at most this many characters, so evidence stays short and specific.</summary>
    public const int MaxPassageCharacters = 800;
    public const int MaxPassageCount = 150;
    public const int MaxEvidenceCharacters = MaxPassageCharacters;

    /// <summary>Default weights and credits; overridable in the <c>Matching</c> configuration section.</summary>
    public const double DefaultRequiredSkillWeight = 3;
    public const double DefaultPreferredSkillWeight = 1;
    public const double DefaultLanguageWeight = 1;
    public const double DefaultExperienceWeight = 2;

    /// <summary>Location, work mode and employment type are shown next to the score, not in it, unless configured.</summary>
    public const double DefaultPreferenceWeight = 0;

    public const double DefaultSemanticCredit = 0.5;
    public const double DefaultRelatedCredit = 0.25;
    public const double DefaultLanguageLevelBelowCredit = 0.5;

    /// <summary>
    /// Cosine similarity from which a resume passage counts as semantic evidence. Calibrate it with the AI service's
    /// embedding evaluation (<c>python -m app.embedding_evaluation</c>) on the deployed model.
    /// </summary>
    public const double DefaultSemanticThreshold = 0.75;

    public const double MinWeight = 0;
    public const double MaxWeight = 10;
    public const double MinCredit = 0;
    public const double MaxCredit = 1;
    public const int CreditDecimals = 4;
}
