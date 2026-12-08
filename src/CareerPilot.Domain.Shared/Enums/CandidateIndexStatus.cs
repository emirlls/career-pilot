namespace CareerPilot.Enums;

/// <summary>Whether the approved resume's passages have vectors for semantic search.</summary>
public enum CandidateIndexStatus
{
    NotIndexed = 0,
    Pending = 1,
    Processing = 2,
    Indexed = 3,
    Failed = 4
}
