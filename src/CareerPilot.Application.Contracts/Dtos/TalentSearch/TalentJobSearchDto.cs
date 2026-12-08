using CareerPilot.Dtos.Common;

namespace CareerPilot.Dtos.TalentSearch;

/// <summary>Compares candidates with a company position's requirements.</summary>
public class TalentJobSearchDto : PagedListInput
{
    /// <summary>Only candidates already in this position's pipeline.</summary>
    public bool PipelineOnly { get; set; }

    public string? Tag { get; set; }
    public bool IncludeArchived { get; set; }
}
