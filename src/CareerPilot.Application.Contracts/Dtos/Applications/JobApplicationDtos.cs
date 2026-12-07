using CareerPilot.Enums.Applications;
using System.ComponentModel.DataAnnotations;

namespace CareerPilot.Dtos.Applications;

public sealed class UpsertJobApplicationDto
{
    public Guid? JobId { get; set; }
    [Required, StringLength(200)] public string Position { get; set; } = string.Empty;
    [Required, StringLength(200)] public string CompanyName { get; set; } = string.Empty;
    [StringLength(120)] public string? Source { get; set; }
    [Url, StringLength(2048)] public string? JobUrl { get; set; }
    [StringLength(5000)] public string? Notes { get; set; }
    public DateTime? AppliedAt { get; set; }
    public DateTime? FollowUpAt { get; set; }
}

public sealed record ChangeApplicationStageDto(ApplicationStage Stage, string? Note);

public sealed record ApplicationStageHistoryDto(ApplicationStage Stage, DateTime ChangedAt, string? Note);

public sealed record JobApplicationDto(
    Guid Id,
    Guid? JobId,
    string Position,
    string CompanyName,
    string? Source,
    string? JobUrl,
    string? Notes,
    DateTime? AppliedAt,
    DateTime? FollowUpAt,
    ApplicationStage Stage,
    IReadOnlyList<ApplicationStageHistoryDto> StageHistory,
    DateTime CreationTime);
