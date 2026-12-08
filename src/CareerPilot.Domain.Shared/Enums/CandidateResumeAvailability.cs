namespace CareerPilot.Enums;

/// <summary>Whether a candidate can be compared: without an approved resume every requirement is unknown.</summary>
public enum CandidateResumeAvailability
{
    NoResume = 0,
    NotApproved = 1,
    Approved = 2
}
