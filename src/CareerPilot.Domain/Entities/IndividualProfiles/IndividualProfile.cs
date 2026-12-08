using System;
using System.Collections.Generic;
using System.Linq;
using CareerPilot.Constants;
using CareerPilot.Extensions;
using CareerPilot.Models.IndividualProfiles;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Guids;

namespace CareerPilot.Entities.IndividualProfiles;

/// <summary>
/// The personal career profile of a global user; it never belongs to a company tenant. Experiences, education,
/// skills, languages and certifications are child rows so matching can query them; preferences are JSON lists.
/// </summary>
public class IndividualProfile : FullAuditedAggregateRoot<Guid>
{
    public Guid UserId { get; private set; }
    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public string? Headline { get; private set; }
    public string? Location { get; private set; }
    public string? Summary { get; private set; }
    public string? CareerGoal { get; private set; }
    public string TargetPositionsJson { get; private set; } = IndividualProfileConstants.EmptyJsonArray;
    public string PreferredLocationsJson { get; private set; } = IndividualProfileConstants.EmptyJsonArray;
    public string WorkModesJson { get; private set; } = IndividualProfileConstants.EmptyJsonArray;
    public string EmploymentTypesJson { get; private set; } = IndividualProfileConstants.EmptyJsonArray;

    public virtual ICollection<ProfileExperience> Experiences { get; protected set; } = new List<ProfileExperience>();
    public virtual ICollection<ProfileEducation> Education { get; protected set; } = new List<ProfileEducation>();
    public virtual ICollection<ProfileSkill> Skills { get; protected set; } = new List<ProfileSkill>();
    public virtual ICollection<ProfileLanguage> Languages { get; protected set; } = new List<ProfileLanguage>();
    public virtual ICollection<ProfileCertification> Certifications { get; protected set; } = new List<ProfileCertification>();

    protected IndividualProfile()
    {
    }

    public IndividualProfile(Guid id, Guid userId, string firstName, string lastName) : base(id)
    {
        UserId = Check.NotDefaultOrNull<Guid>(userId, nameof(userId));
        SetName(firstName, lastName);
    }

    public void Update(
        string firstName,
        string lastName,
        string? headline,
        string? location,
        string? summary,
        string? careerGoal
    )
    {
        SetName(firstName, lastName);
        Headline = Check.Length(headline.TrimToNull(), nameof(headline), IndividualProfileConstants.HeadlineMaxLength);
        Location = Check.Length(location.TrimToNull(), nameof(location), IndividualProfileConstants.LocationMaxLength);
        Summary = Check.Length(summary.TrimToNull(), nameof(summary), IndividualProfileConstants.SummaryMaxLength);
        CareerGoal = Check.Length(careerGoal.TrimToNull(), nameof(careerGoal), IndividualProfileConstants.CareerGoalMaxLength);
    }

    /// <param name="targetPositionsJson">JSON array of position names.</param>
    /// <param name="preferredLocationsJson">JSON array of location names.</param>
    /// <param name="workModesJson">JSON array of <see cref="Enums.JobWorkMode"/> names.</param>
    /// <param name="employmentTypesJson">JSON array of <see cref="Enums.EmploymentType"/> names.</param>
    public void UpdatePreferences(
        string targetPositionsJson,
        string preferredLocationsJson,
        string workModesJson,
        string employmentTypesJson
    )
    {
        TargetPositionsJson = CheckJson(targetPositionsJson, nameof(targetPositionsJson));
        PreferredLocationsJson = CheckJson(preferredLocationsJson, nameof(preferredLocationsJson));
        WorkModesJson = CheckJson(workModesJson, nameof(workModesJson));
        EmploymentTypesJson = CheckJson(employmentTypesJson, nameof(employmentTypesJson));
    }

    /// <summary>Replaces every structured section with what the user submitted; duplicates are kept once.</summary>
    public void ReplaceDetails(IGuidGenerator guidGenerator, ProfileDetailsData details)
    {
        if (details.Experiences.Count > IndividualProfileConstants.MaxExperienceCount
            || details.Education.Count > IndividualProfileConstants.MaxEducationCount
            || details.Skills.Count > IndividualProfileConstants.MaxSkillCount
            || details.Languages.Count > IndividualProfileConstants.MaxLanguageCount
            || details.Certifications.Count > IndividualProfileConstants.MaxCertificationCount)
        {
            throw new BusinessException(ExceptionCodes.IndividualProfile.InvalidDetails);
        }

        Experiences.Clear();
        Education.Clear();
        Skills.Clear();
        Languages.Clear();
        Certifications.Clear();
        MergeDetails(guidGenerator, details);
    }

    /// <summary>
    /// Adds the entries that are not in the profile yet (an approved resume, for example); existing entries are never
    /// changed. Entries over a section's limit are skipped.
    /// </summary>
    /// <returns>The sections that received at least one entry, as <see cref="IndividualProfileConstants.AppliedFields"/>.</returns>
    public IReadOnlyList<string> MergeDetails(IGuidGenerator guidGenerator, ProfileDetailsData details)
    {
        var appliedFields = new List<string>();

        if (Merge(Experiences, details.Experiences, IndividualProfileConstants.MaxExperienceCount,
                e => Key(e.Company, e.Title, e.StartDate), d => Key(d.Company, d.Title, d.StartDate),
                d => new ProfileExperience(guidGenerator.Create(), Id, d)))
        {
            appliedFields.Add(IndividualProfileConstants.AppliedFields.Experiences);
        }

        if (Merge(Education, details.Education, IndividualProfileConstants.MaxEducationCount,
                e => Key(e.Institution, e.Degree, e.Field), d => Key(d.Institution, d.Degree, d.Field),
                d => new ProfileEducation(guidGenerator.Create(), Id, d)))
        {
            appliedFields.Add(IndividualProfileConstants.AppliedFields.Education);
        }

        if (Merge(Skills, details.Skills, IndividualProfileConstants.MaxSkillCount,
                e => Key(e.Name), d => Key(d),
                d => new ProfileSkill(guidGenerator.Create(), Id, d)))
        {
            appliedFields.Add(IndividualProfileConstants.AppliedFields.Skills);
        }

        if (Merge(Languages, details.Languages, IndividualProfileConstants.MaxLanguageCount,
                e => Key(e.Name), d => Key(d.Name),
                d => new ProfileLanguage(guidGenerator.Create(), Id, d)))
        {
            appliedFields.Add(IndividualProfileConstants.AppliedFields.Languages);
        }

        if (Merge(Certifications, details.Certifications, IndividualProfileConstants.MaxCertificationCount,
                e => Key(e.Name), d => Key(d.Name),
                d => new ProfileCertification(guidGenerator.Create(), Id, d)))
        {
            appliedFields.Add(IndividualProfileConstants.AppliedFields.Certifications);
        }

        return appliedFields;
    }

    /// <summary>
    /// Fills only empty fields from an approved resume parse; values the user already entered are never overwritten.
    /// Values that do not fit are skipped rather than truncated.
    /// </summary>
    public IReadOnlyList<string> ApplyResumeDataIfMissing(string? headline, string? location, string? summary)
    {
        var appliedFields = new List<string>();

        if (Headline is null && TryNormalize(headline, IndividualProfileConstants.HeadlineMaxLength) is { } newHeadline)
        {
            Headline = newHeadline;
            appliedFields.Add(IndividualProfileConstants.AppliedFields.Headline);
        }

        if (Location is null && TryNormalize(location, IndividualProfileConstants.LocationMaxLength) is { } newLocation)
        {
            Location = newLocation;
            appliedFields.Add(IndividualProfileConstants.AppliedFields.Location);
        }

        if (Summary is null && TryNormalize(summary, IndividualProfileConstants.SummaryMaxLength) is { } newSummary)
        {
            Summary = newSummary;
            appliedFields.Add(IndividualProfileConstants.AppliedFields.Summary);
        }

        return appliedFields;
    }

    private static bool Merge<TEntity, TData>(
        ICollection<TEntity> existing,
        IEnumerable<TData> incoming,
        int maxCount,
        Func<TEntity, string> existingKey,
        Func<TData, string> incomingKey,
        Func<TData, TEntity> create
    )
    {
        var keys = existing.Select(existingKey).ToHashSet(StringComparer.Ordinal);
        var added = false;

        foreach (var item in incoming)
        {
            if (existing.Count >= maxCount)
            {
                break;
            }

            if (keys.Add(incomingKey(item)))
            {
                existing.Add(create(item));
                added = true;
            }
        }

        return added;
    }

    /// <summary>Case- and whitespace-insensitive identity of an entry, used to keep each entry once.</summary>
    private static string Key(params string?[] parts)
    {
        return string.Join('\u001F', parts.Select(part => part.ToComparisonKey()));
    }

    private static string CheckJson(string json, string parameterName)
    {
        return Check.NotNullOrWhiteSpace(json, parameterName, IndividualProfileConstants.PreferencesJsonMaxLength);
    }

    private static string? TryNormalize(string? value, int maxLength)
    {
        var normalized = value.TrimToNull();
        return normalized is not null && normalized.Length <= maxLength ? normalized : null;
    }

    private void SetName(string firstName, string lastName)
    {
        FirstName = Check.NotNullOrWhiteSpace(firstName, nameof(firstName), IndividualProfileConstants.FirstNameMaxLength).Trim();
        LastName = Check.NotNullOrWhiteSpace(lastName, nameof(lastName), IndividualProfileConstants.LastNameMaxLength).Trim();
    }
}
