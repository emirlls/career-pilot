namespace CareerPilot.Enums;

/// <summary>A candidate's stage for one company position. Only people move candidates; no search or score does.</summary>
public enum PipelineStage
{
    Sourced = 0,
    Screening = 1,
    Interview = 2,
    Assessment = 3,
    Offer = 4,
    Hired = 5,
    Rejected = 6,
    Withdrawn = 7
}
