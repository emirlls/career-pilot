namespace CareerPilot.Enums;

/// <summary>How the free text of a search was compared with the resumes.</summary>
public enum TalentTextSearchMode
{
    /// <summary>The search had no free text.</summary>
    None = 0,
    Semantic = 1,

    /// <summary>The embedding model was unavailable; words were compared instead.</summary>
    Lexical = 2
}
