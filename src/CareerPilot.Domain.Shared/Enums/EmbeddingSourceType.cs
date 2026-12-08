namespace CareerPilot.Enums;

/// <summary>What a stored embedding was computed from; the source id points at that record.</summary>
public enum EmbeddingSourceType
{
    /// <summary>A passage of a resume (experience, education, certification ...); source id is the resume document.</summary>
    Resume = 0,

    /// <summary>A requirement of a job; source id is the job.</summary>
    Job = 1
}
