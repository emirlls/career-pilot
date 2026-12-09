namespace CareerPilot.Enums;

public enum TalentAuditAction
{
    CandidateCreated = 0,
    CandidateUpdated = 1,
    CandidateArchived = 2,
    CandidateRestored = 3,
    CandidateDeleted = 4,
    ResumeUploaded = 5,
    ResumeDraftUpdated = 6,
    ResumeApproved = 7,
    ResumeDownloaded = 8,
    NoteAdded = 9,
    NoteUpdated = 10,
    NoteDeleted = 11,
    AddedToPipeline = 12,
    StageChanged = 13,
    RemovedFromPipeline = 14,
    EvaluationSaved = 15,
    Searched = 16,

    /// <summary>A user applied to a published posting; the actor is the applicant.</summary>
    Applied = 17,

    /// <summary>The candidates of a posting's pipeline were scored against its requirements.</summary>
    Scored = 18
}
