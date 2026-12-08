namespace CareerPilot.Constants;

public static class CareerAssistantConstants
{
    public const string ConfigurationSection = "Assistant";

    public const int QuestionMaxLength = 2_000;
    public const int MaxHistoryMessages = 6;
    public const int HistoryMessageMaxLength = 4_000;

    /// <summary>Sources sent with one question; ids S1..S12 are accepted by the AI service.</summary>
    public const int DefaultMaxSources = 6;
    public const int MaxSourcesLimit = 12;

    /// <summary>Characters of one source passage; resume passages are already at most this long.</summary>
    public const int SourceMaxCharacters = 800;

    /// <summary>Lower bound of cosine similarity for a passage to be offered as a source; not yet calibrated.</summary>
    public const double DefaultMinSourceSimilarity = 0.35;

    /// <summary>Share of the question's words a passage must contain to be offered when only words are compared.</summary>
    public const double DefaultMinLexicalOverlap = 0.25;

    public const int MaxSearchedJobs = 100;
    public const int MaxSearchedResumes = 10;
    public const int MaxSearchedNotes = 200;
    public const int ExcerptMaxLength = 300;
    public const int LabelMaxLength = 200;
    public const string SourceIdPrefix = "S";
    public const int AnswerMaxLength = 6_000;
}
