using System.Collections.Generic;
using CareerPilot.Dtos.Common;

namespace CareerPilot.Dtos.TalentSearch;

/// <summary>
/// A structured and/or free-text search over the company's candidates. At least one criterion is needed. Results are
/// ordered to help a person review them; nothing is filtered out or rejected because of a score.
/// </summary>
public class TalentSearchDto : PagedListInput
{
    public List<string>? RequiredSkills { get; set; }
    public List<string>? PreferredSkills { get; set; }

    /// <summary>"English", "English B2" ...</summary>
    public List<string>? LanguageRequirements { get; set; }

    public int? MinimumExperienceYears { get; set; }

    /// <summary>Free text compared with resume passages by meaning, or by words when the embedding model is unavailable.</summary>
    public string? Text { get; set; }

    public string? Tag { get; set; }
    public bool IncludeArchived { get; set; }
}
