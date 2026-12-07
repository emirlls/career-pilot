using System;
using System.Collections.Generic;
using CareerPilot.Constants;
using CareerPilot.Extensions;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace CareerPilot.Entities.IndividualProfiles;

/// <summary>The personal career profile of a global user; it never belongs to a company tenant.</summary>
public class IndividualProfile : FullAuditedAggregateRoot<Guid>
{
    public Guid UserId { get; private set; }
    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public string? Headline { get; private set; }
    public string? Location { get; private set; }
    public string? Summary { get; private set; }
    public string? CareerGoal { get; private set; }
    public string? WorkPreference { get; private set; }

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
        string? careerGoal,
        string? workPreference
    )
    {
        SetName(firstName, lastName);
        Headline = Check.Length(headline.TrimToNull(), nameof(headline), IndividualProfileConstants.HeadlineMaxLength);
        Location = Check.Length(location.TrimToNull(), nameof(location), IndividualProfileConstants.LocationMaxLength);
        Summary = Check.Length(summary.TrimToNull(), nameof(summary), IndividualProfileConstants.SummaryMaxLength);
        CareerGoal = Check.Length(careerGoal.TrimToNull(), nameof(careerGoal), IndividualProfileConstants.CareerGoalMaxLength);
        WorkPreference = Check.Length(workPreference.TrimToNull(), nameof(workPreference), IndividualProfileConstants.WorkPreferenceMaxLength);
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
