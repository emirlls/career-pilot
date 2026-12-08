using CareerPilot.Dtos.Common;
using CareerPilot.Enums;

namespace CareerPilot.Dtos.Candidates;

public class CandidateListInput : PagedListInput
{
    /// <summary>Text searched in the name, e-mail, headline and location.</summary>
    public string? Filter { get; set; }

    /// <summary>Only candidates with this tag (whole tag, case-insensitive).</summary>
    public string? Tag { get; set; }

    public CandidateStatus? Status { get; set; }
}
