using System.ComponentModel.DataAnnotations;

namespace CareerPilot.Dtos.Profiles;

public sealed class UpdateIndividualProfileDto
{
    [Required, StringLength(100)] public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(100)] public string LastName { get; set; } = string.Empty;
    [StringLength(300)] public string? Headline { get; set; }
    [StringLength(120)] public string? Location { get; set; }
    [StringLength(2000)] public string? Summary { get; set; }
    [StringLength(500)] public string? CareerGoal { get; set; }
    [StringLength(80)] public string? WorkPreference { get; set; }
}
