namespace CareerPilot.Enums;

/// <summary>How a requirement fares against the resume. Only <see cref="Matched"/> means "has it".</summary>
public enum MatchOutcome
{
    /// <summary>The resume names the requirement (or an alias of it) or meets the criterion.</summary>
    Matched = 0,

    /// <summary>A resume passage is semantically close to the requirement; similar, not verified as equivalent.</summary>
    Semantic = 1,

    /// <summary>The resume has a related skill (e.g. Docker for Kubernetes); related, never equivalent.</summary>
    Related = 2,

    /// <summary>Not found in the resume. This is not proof that the candidate lacks it.</summary>
    Missing = 3,

    /// <summary>The criterion was evaluated and is not met (e.g. fewer years than asked).</summary>
    NotMet = 4,

    /// <summary>The resume or the profile has no data to evaluate it; left out of the score.</summary>
    Unknown = 5
}
