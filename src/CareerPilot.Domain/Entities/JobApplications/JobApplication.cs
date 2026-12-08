using System;
using System.Collections.Generic;
using CareerPilot.Constants;
using CareerPilot.Enums;
using CareerPilot.Extensions;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.JobApplications;

/// <summary>A user's application tracking record; every stage change is kept in <see cref="StageHistory"/>.</summary>
public class JobApplication : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public Guid? JobId { get; private set; }
    public string Position { get; private set; } = default!;
    public string CompanyName { get; private set; } = default!;
    public string? Source { get; private set; }
    public string? JobUrl { get; private set; }
    public string? Notes { get; private set; }
    public DateTime? AppliedAt { get; private set; }
    public DateTime? FollowUpAt { get; private set; }
    public ApplicationStage Stage { get; private set; }
    public virtual ICollection<JobApplicationStageHistory> StageHistory { get; protected set; } = new List<JobApplicationStageHistory>();

    protected JobApplication()
    {
    }

    public JobApplication(
        Guid id,
        Guid initialHistoryEntryId,
        Guid userId,
        Guid? jobId,
        string position,
        string companyName,
        string? source,
        string? jobUrl,
        string? notes,
        DateTime? appliedAt,
        DateTime? followUpAt,
        DateTime now
    ) : base(id)
    {
        UserId = Check.NotDefaultOrNull<Guid>(userId, nameof(userId));
        JobId = jobId;
        UpdateDetails(position, companyName, source, jobUrl, notes, appliedAt, followUpAt);
        Stage = ApplicationStage.Saved;
        StageHistory.Add(new JobApplicationStageHistory(initialHistoryEntryId, id, Stage, now, null));
    }

    public void UpdateDetails(
        string position,
        string companyName,
        string? source,
        string? jobUrl,
        string? notes,
        DateTime? appliedAt,
        DateTime? followUpAt
    )
    {
        Position = Check.NotNullOrWhiteSpace(position, nameof(position), JobApplicationConstants.PositionMaxLength).Trim();
        CompanyName = Check.NotNullOrWhiteSpace(companyName, nameof(companyName), JobApplicationConstants.CompanyNameMaxLength).Trim();
        Source = Check.Length(source.TrimToNull(), nameof(source), JobApplicationConstants.SourceMaxLength);
        JobUrl = Check.Length(jobUrl.TrimToNull(), nameof(jobUrl), JobApplicationConstants.JobUrlMaxLength);
        Notes = Check.Length(notes.TrimToNull(), nameof(notes), JobApplicationConstants.NotesMaxLength);
        AppliedAt = appliedAt;
        FollowUpAt = followUpAt;
    }

    public void ChangeStage(Guid historyEntryId, ApplicationStage stage, DateTime changedAt, string? note)
    {
        var normalizedNote = note.TrimToNull();
        if (!Enum.IsDefined(stage) || stage == Stage || normalizedNote?.Length > JobApplicationConstants.NotesMaxLength)
        {
            throw new BusinessException(ExceptionCodes.JobApplication.InvalidStage);
        }

        Stage = stage;
        if (stage == ApplicationStage.Applied && AppliedAt is null)
        {
            AppliedAt = changedAt;
        }

        StageHistory.Add(new JobApplicationStageHistory(historyEntryId, Id, stage, changedAt, normalizedNote));
    }
}
