namespace CareerPilot.Enums;

/// <summary>What a stored embedding was computed from; the source id points at that record.</summary>
public enum EmbeddingSourceType
{
    /// <summary>A passage of a resume (experience, education, certification ...); source id is the resume document.</summary>
    Resume = 0,

    /// <summary>A requirement of a job, embedded as a query; source id is the job.</summary>
    Job = 1,

    /// <summary>A passage of a saved job posting, embedded as a document for the career assistant; source id is the job.</summary>
    JobPosting = 2,

    /// <summary>A passage of the user's career note; source id is the note.</summary>
    CareerNote = 3,

    /// <summary>
    /// A passage of a company candidate's approved resume; source id is the candidate resume and the owner is the
    /// candidate record (company data has no user owner).
    /// </summary>
    CandidateResume = 4
}
