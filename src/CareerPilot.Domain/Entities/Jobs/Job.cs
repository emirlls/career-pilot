using CareerPilot.Constants;
using CareerPilot.Enums.Jobs;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Jobs;

public sealed class Job : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid? OwnerUserId { get; private set; }
    public bool IsPersonal => TenantId is null;
    public string Title { get; private set; } = string.Empty;
    public string CompanyName { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string RequiredSkillsJson { get; private set; } = "[]";
    public string PreferredSkillsJson { get; private set; } = "[]";
    public string LanguageRequirementsJson { get; private set; } = "[]";
    public int? MinimumExperienceYears { get; private set; }
    public int? MaximumExperienceYears { get; private set; }
    public string? Location { get; private set; }
    public JobWorkMode WorkMode { get; private set; }
    public EmploymentType EmploymentType { get; private set; }
    public DateTime? PublishedAt { get; private set; }
    public DateTime? ClosingAt { get; private set; }
    public string? SourceUrl { get; private set; }
    public JobStatus Status { get; private set; }

    private Job() { }

    public Job(Guid id, Guid? tenantId, Guid? ownerUserId, string title, string companyName,
        string description, string requiredSkillsJson, string preferredSkillsJson,
        string languageRequirementsJson, int? minimumExperienceYears, int? maximumExperienceYears,
        string? location, JobWorkMode workMode, EmploymentType employmentType, DateTime? closingAt,
        string? sourceUrl) : base(id)
    {
        TenantId = tenantId;
        OwnerUserId = tenantId is null ? Check.NotDefaultOrNull<Guid>(ownerUserId, nameof(ownerUserId)) : null;
        Status = tenantId is null ? JobStatus.Saved : JobStatus.Draft;
        Update(title, companyName, description, requiredSkillsJson, preferredSkillsJson,
            languageRequirementsJson, minimumExperienceYears, maximumExperienceYears,
            location, workMode, employmentType, closingAt, sourceUrl);
    }

    public void Update(string title, string companyName, string description, string requiredSkillsJson,
        string preferredSkillsJson, string languageRequirementsJson, int? minimumExperienceYears,
        int? maximumExperienceYears, string? location, JobWorkMode workMode,
        EmploymentType employmentType, DateTime? closingAt, string? sourceUrl)
    {
        if (Status is JobStatus.Published or JobStatus.Closed)
        {
            throw new BusinessException(ExceptionCodes.Job.InvalidState);
        }

        Title = Check.NotNullOrWhiteSpace(title, nameof(title), JobConstants.MaxTitleLength).Trim();
        CompanyName = Check.NotNullOrWhiteSpace(companyName, nameof(companyName), JobConstants.MaxCompanyNameLength).Trim();
        Description = Check.NotNullOrWhiteSpace(description, nameof(description), JobConstants.MaxDescriptionLength).Trim();
        RequiredSkillsJson = Check.Length(Check.NotNullOrWhiteSpace(requiredSkillsJson, nameof(requiredSkillsJson)), nameof(requiredSkillsJson), 12000)!;
        PreferredSkillsJson = Check.Length(Check.NotNullOrWhiteSpace(preferredSkillsJson, nameof(preferredSkillsJson)), nameof(preferredSkillsJson), 12000)!;
        LanguageRequirementsJson = Check.Length(Check.NotNullOrWhiteSpace(languageRequirementsJson, nameof(languageRequirementsJson)), nameof(languageRequirementsJson), 4000)!;
        if (minimumExperienceYears < 0 || maximumExperienceYears < 0 ||
            minimumExperienceYears > 80 || maximumExperienceYears > 80 ||
            (minimumExperienceYears.HasValue && maximumExperienceYears.HasValue && minimumExperienceYears > maximumExperienceYears))
        {
            throw new BusinessException(ExceptionCodes.Job.InvalidInput);
        }
        MinimumExperienceYears = minimumExperienceYears;
        MaximumExperienceYears = maximumExperienceYears;
        Location = Check.Length(location?.Trim(), nameof(location), JobConstants.MaxLocationLength);
        WorkMode = workMode;
        EmploymentType = employmentType;
        ClosingAt = closingAt?.ToUniversalTime();
        SourceUrl = Check.Length(sourceUrl?.Trim(), nameof(sourceUrl), JobConstants.MaxSourceUrlLength);
    }

    public void Publish(DateTime now)
    {
        if (TenantId is null || Status != JobStatus.Draft || (ClosingAt.HasValue && ClosingAt <= now))
            throw new BusinessException(ExceptionCodes.Job.InvalidState);
        Status = JobStatus.Published;
        PublishedAt = now.ToUniversalTime();
    }

    public void Close()
    {
        if (TenantId is null || Status != JobStatus.Published)
            throw new BusinessException(ExceptionCodes.Job.InvalidState);
        Status = JobStatus.Closed;
    }
}
