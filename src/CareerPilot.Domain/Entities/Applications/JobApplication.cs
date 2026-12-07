using CareerPilot.Constants;
using CareerPilot.Enums.Applications;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Applications;

public sealed class JobApplication : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    private readonly List<ApplicationStageHistory> stageHistory = [];

    public Guid? TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public Guid? JobId { get; private set; }
    public string Position { get; private set; } = string.Empty;
    public string CompanyName { get; private set; } = string.Empty;
    public string? Source { get; private set; }
    public string? JobUrl { get; private set; }
    public string? Notes { get; private set; }
    public DateTime? AppliedAt { get; private set; }
    public DateTime? FollowUpAt { get; private set; }
    public ApplicationStage Stage { get; private set; }
    public IReadOnlyCollection<ApplicationStageHistory> StageHistory => stageHistory;

    private JobApplication() { }

    public JobApplication(Guid id, Guid initialHistoryEntryId, Guid userId, Guid? jobId, string position, string companyName,
        string? source, string? jobUrl, string? notes, DateTime? appliedAt, DateTime? followUpAt, DateTime now)
        : base(id)
    {
        UserId = Check.NotDefaultOrNull<Guid>(userId, nameof(userId));
        JobId = jobId;
        UpdateDetails(position, companyName, source, jobUrl, notes, appliedAt, followUpAt);
        Stage = ApplicationStage.Saved;
        stageHistory.Add(new ApplicationStageHistory(initialHistoryEntryId, id, Stage, now, null));
    }

    public void UpdateDetails(string position, string companyName, string? source,
        string? jobUrl, string? notes, DateTime? appliedAt, DateTime? followUpAt)
    {
        Position = Check.NotNullOrWhiteSpace(position, nameof(position), ApplicationConstants.MaxPositionLength).Trim();
        CompanyName = Check.NotNullOrWhiteSpace(companyName, nameof(companyName), ApplicationConstants.MaxCompanyLength).Trim();
        Source = Check.Length(source?.Trim(), nameof(source), ApplicationConstants.MaxSourceLength);
        JobUrl = Check.Length(jobUrl?.Trim(), nameof(jobUrl), ApplicationConstants.MaxUrlLength);
        Notes = Check.Length(notes?.Trim(), nameof(notes), ApplicationConstants.MaxNotesLength);
        AppliedAt = appliedAt?.ToUniversalTime();
        FollowUpAt = followUpAt?.ToUniversalTime();
    }

    public void ChangeStage(Guid historyEntryId, ApplicationStage stage, DateTime changedAt, string? note)
    {
        if (!Enum.IsDefined(stage) || stage == Stage || note?.Length > ApplicationConstants.MaxNotesLength)
            throw new BusinessException(ExceptionCodes.JobApplication.InvalidStage);

        Stage = stage;
        if (stage == ApplicationStage.Applied && AppliedAt is null)
            AppliedAt = changedAt.ToUniversalTime();
        stageHistory.Add(new ApplicationStageHistory(historyEntryId, Id, stage, changedAt, note?.Trim()));
    }
}
