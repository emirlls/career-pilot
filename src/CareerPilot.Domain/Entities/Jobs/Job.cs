using System;
using CareerPilot.Constants;
using CareerPilot.Enums;
using CareerPilot.Extensions;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace CareerPilot.Entities.Jobs;

/// <summary>
/// A job posting. Without a tenant it is a personal posting saved by a user; with a tenant it is a company posting
/// that goes through draft → published → closed.
/// </summary>
public class Job : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid? OwnerUserId { get; private set; }
    public bool IsPersonal => TenantId is null;
    public string Title { get; private set; } = default!;
    public string CompanyName { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public string RequiredSkillsJson { get; private set; } = JobConstants.EmptyJsonArray;
    public string PreferredSkillsJson { get; private set; } = JobConstants.EmptyJsonArray;
    public string LanguageRequirementsJson { get; private set; } = JobConstants.EmptyJsonArray;
    public int? MinimumExperienceYears { get; private set; }
    public int? MaximumExperienceYears { get; private set; }
    public string? Location { get; private set; }
    public JobWorkMode WorkMode { get; private set; }
    public EmploymentType EmploymentType { get; private set; }
    public DateTime? PublishedAt { get; private set; }
    public DateTime? ClosingAt { get; private set; }
    public string? SourceUrl { get; private set; }
    public JobStatus Status { get; private set; }

    protected Job()
    {
    }

    public Job(
        Guid id,
        Guid? tenantId,
        Guid? ownerUserId,
        string title,
        string companyName,
        string description,
        string requiredSkillsJson,
        string preferredSkillsJson,
        string languageRequirementsJson,
        int? minimumExperienceYears,
        int? maximumExperienceYears,
        string? location,
        JobWorkMode workMode,
        EmploymentType employmentType,
        DateTime? closingAt,
        string? sourceUrl
    ) : base(id)
    {
        TenantId = tenantId;
        OwnerUserId = tenantId is null ? Check.NotDefaultOrNull<Guid>(ownerUserId, nameof(ownerUserId)) : null;
        Status = tenantId is null ? JobStatus.Saved : JobStatus.Draft;
        SetContent(title, companyName, description, requiredSkillsJson, preferredSkillsJson, languageRequirementsJson,
            minimumExperienceYears, maximumExperienceYears, location, workMode, employmentType, closingAt, sourceUrl);
    }

    /// <summary>
    /// A company draft with the content of this personal job, which stays as it is. The draft is edited and published
    /// like any company job; the copy is never linked back to the personal one.
    /// </summary>
    /// <param name="companyName">The company's own name for the posting; <c>null</c> keeps the copied one.</param>
    public Job CopyToCompany(Guid id, Guid tenantId, string? companyName)
    {
        if (!IsPersonal)
        {
            throw new BusinessException(ExceptionCodes.Job.InvalidState);
        }

        return new Job(
            id,
            Check.NotDefaultOrNull<Guid>(tenantId, nameof(tenantId)),
            ownerUserId: null,
            Title,
            string.IsNullOrWhiteSpace(companyName) ? CompanyName : companyName,
            Description,
            RequiredSkillsJson,
            PreferredSkillsJson,
            LanguageRequirementsJson,
            MinimumExperienceYears,
            MaximumExperienceYears,
            Location,
            WorkMode,
            EmploymentType,
            ClosingAt,
            SourceUrl
        );
    }

    /// <summary>
    /// Corrects the job. A published job stays published and must keep a closing date that has not passed, as when it
    /// was published; a closed job is final.
    /// </summary>
    public void Update(
        string title,
        string companyName,
        string description,
        string requiredSkillsJson,
        string preferredSkillsJson,
        string languageRequirementsJson,
        int? minimumExperienceYears,
        int? maximumExperienceYears,
        string? location,
        JobWorkMode workMode,
        EmploymentType employmentType,
        DateTime? closingAt,
        string? sourceUrl,
        DateTime now
    )
    {
        if (Status == JobStatus.Closed)
        {
            throw new BusinessException(ExceptionCodes.Job.InvalidState);
        }

        if (Status == JobStatus.Published)
        {
            EnsureOpenOn(closingAt, now);
        }

        SetContent(title, companyName, description, requiredSkillsJson, preferredSkillsJson, languageRequirementsJson,
            minimumExperienceYears, maximumExperienceYears, location, workMode, employmentType, closingAt, sourceUrl);
    }

    private void SetContent(
        string title,
        string companyName,
        string description,
        string requiredSkillsJson,
        string preferredSkillsJson,
        string languageRequirementsJson,
        int? minimumExperienceYears,
        int? maximumExperienceYears,
        string? location,
        JobWorkMode workMode,
        EmploymentType employmentType,
        DateTime? closingAt,
        string? sourceUrl
    )
    {
        if (!IsValidExperienceRange(minimumExperienceYears, maximumExperienceYears)
            || !Enum.IsDefined(workMode)
            || !Enum.IsDefined(employmentType))
        {
            throw new BusinessException(ExceptionCodes.Job.InvalidInput);
        }

        Title = Check.NotNullOrWhiteSpace(title, nameof(title), JobConstants.TitleMaxLength).Trim();
        CompanyName = Check.NotNullOrWhiteSpace(companyName, nameof(companyName), JobConstants.CompanyNameMaxLength).Trim();
        Description = Check.NotNullOrWhiteSpace(description, nameof(description), JobConstants.DescriptionMaxLength).Trim();
        RequiredSkillsJson = Check.NotNullOrWhiteSpace(requiredSkillsJson, nameof(requiredSkillsJson), JobConstants.SkillsJsonMaxLength);
        PreferredSkillsJson = Check.NotNullOrWhiteSpace(preferredSkillsJson, nameof(preferredSkillsJson), JobConstants.SkillsJsonMaxLength);
        LanguageRequirementsJson = Check.NotNullOrWhiteSpace(
            languageRequirementsJson, nameof(languageRequirementsJson), JobConstants.LanguagesJsonMaxLength);
        MinimumExperienceYears = minimumExperienceYears;
        MaximumExperienceYears = maximumExperienceYears;
        Location = Check.Length(location.TrimToNull(), nameof(location), JobConstants.LocationMaxLength);
        WorkMode = workMode;
        EmploymentType = employmentType;
        ClosingAt = closingAt;
        SourceUrl = Check.Length(sourceUrl.TrimToNull(), nameof(sourceUrl), JobConstants.SourceUrlMaxLength);
    }

    public void Publish(DateTime now)
    {
        if (IsPersonal || Status != JobStatus.Draft)
        {
            throw new BusinessException(ExceptionCodes.Job.InvalidState);
        }

        EnsureOpenOn(ClosingAt, now);
        Status = JobStatus.Published;
        PublishedAt = now;
    }

    public void Close()
    {
        if (IsPersonal || Status != JobStatus.Published)
        {
            throw new BusinessException(ExceptionCodes.Job.InvalidState);
        }

        Status = JobStatus.Closed;
    }

    /// <summary>A published job takes applications until its closing date, so that date cannot have passed.</summary>
    private static void EnsureOpenOn(DateTime? closingAt, DateTime now)
    {
        if (closingAt <= now)
        {
            throw new BusinessException(ExceptionCodes.Job.ClosingDatePassed);
        }
    }

    private static bool IsValidExperienceRange(int? minimum, int? maximum)
    {
        static bool InRange(int? value) =>
            value is null or >= JobConstants.MinExperienceYears and <= JobConstants.MaxExperienceYears;

        return InRange(minimum) && InRange(maximum) && !(minimum > maximum);
    }
}
