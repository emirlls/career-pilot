namespace CareerPilot.Enums;

/// <summary>How the sources of an assistant answer were found.</summary>
public enum AssistantRetrievalMode
{
    /// <summary>By embedding similarity.</summary>
    Semantic = 0,

    /// <summary>By shared words, because the embedding model was not available.</summary>
    Lexical = 1,

    /// <summary>The user has no approved resume, saved job or note to search.</summary>
    NoSources = 2
}
