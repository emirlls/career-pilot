using CareerPilot.Constants;
using CareerPilot.Enums.Jobs;
using System.ComponentModel.DataAnnotations;

namespace CareerPilot.Dtos.Jobs;

public sealed class UpsertJobDto
{
    [Required, StringLength(JobConstants.MaxTitleLength)] public string Title { get; set; } = string.Empty;
    [Required, StringLength(JobConstants.MaxCompanyNameLength)] public string CompanyName { get; set; } = string.Empty;
    [Required, StringLength(JobConstants.MaxDescriptionLength)] public string Description { get; set; } = string.Empty;
    public List<string> RequiredSkills { get; set; } = [];
    public List<string> PreferredSkills { get; set; } = [];
    public List<string> LanguageRequirements { get; set; } = [];
    [Range(0, 80)] public int? MinimumExperienceYears { get; set; }
    [Range(0, 80)] public int? MaximumExperienceYears { get; set; }
    [StringLength(JobConstants.MaxLocationLength)] public string? Location { get; set; }
    public JobWorkMode WorkMode { get; set; }
    public EmploymentType EmploymentType { get; set; }
    public DateTime? ClosingAt { get; set; }
    [Url, StringLength(JobConstants.MaxSourceUrlLength)] public string? SourceUrl { get; set; }
}
