namespace CareerPilot.Enums;

/// <summary>Where a passage cited by the career assistant comes from.</summary>
public enum AssistantSourceType
{
    /// <summary>The approved parse of one of the user's resumes; source id is the resume document.</summary>
    Resume = 0,

    /// <summary>One of the user's saved personal jobs.</summary>
    Job = 1,

    /// <summary>One of the user's career notes.</summary>
    Note = 2
}
