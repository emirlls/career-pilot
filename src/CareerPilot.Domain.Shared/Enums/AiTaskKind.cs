namespace CareerPilot.Enums;

public enum AiTaskKind
{
    /// <summary>A conversation with the career assistant; the result is the answer text.</summary>
    Chat = 0,

    /// <summary>Requirements extracted from a job posting; the result is a JSON draft the user reviews before saving.</summary>
    JobRequirements = 1
}
