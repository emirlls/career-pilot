namespace CareerPilot.Constants;

public static class EmbeddingConstants
{
    /// <summary>Size of every stored vector (pgvector <c>vector(1024)</c>); changing it needs a migration and re-indexing.</summary>
    public const int Dimensions = 1024;

    public const int ModelNameMaxLength = 128;
    public const int InputVersionMaxLength = 64;

    /// <summary>SHA-256 of the embedded text as lowercase hex.</summary>
    public const int ContentHashLength = 64;

    public const int SourceTypeMaxLength = 16;

    /// <summary>Limits of one request to the AI service (same as its own validation).</summary>
    public const int MaxInputsPerRequest = 64;
    public const int MaxInputCharacters = 2_000;

    public const string QueryInputType = "query";

    /// <summary>A user's career question for the assistant; embedded to search, never stored.</summary>
    public const string QuestionInputType = "question";
    public const string DocumentInputType = "document";

    /// <summary>A recruiter's free-text candidate search; embedded to search, never stored.</summary>
    public const string SearchInputType = "search";
}
