using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CareerPilot.Constants;
using CareerPilot.Entities.IndividualProfiles;
using CareerPilot.Models.IndividualProfiles;
using CareerPilot.Repositories.IndividualProfiles;
using Volo.Abp.Domain.Services;

namespace CareerPilot.Managers.IndividualProfiles;

public class IndividualProfileManager : DomainService
{
    private const char NameSeparator = ' ';

    private readonly IIndividualProfileRepository _iIndividualProfileRepository;

    public IndividualProfileManager(IIndividualProfileRepository individualProfileRepository)
    {
        _iIndividualProfileRepository = individualProfileRepository;
    }

    /// <summary>
    /// Copies approved resume data into the user's profile without overwriting anything the user entered: empty
    /// fields are filled and new experience, education, skill, language and certification entries are added.
    /// A missing profile is created only when the resume carries a usable first and last name.
    /// </summary>
    /// <returns>The profile fields and sections that were filled.</returns>
    public async Task<IReadOnlyList<string>> ApplyResumeDataAsync(
        Guid userId,
        ResumeProfileImport import,
        CancellationToken cancellationToken = default
    )
    {
        var appliedFields = new List<string>();
        var profile = await _iIndividualProfileRepository.FindByUserIdAsync(userId, includeDetails: true, cancellationToken);
        var isNew = profile is null;

        if (profile is null)
        {
            if (!TrySplitFullName(import.FullName, out var firstName, out var lastName))
            {
                return appliedFields;
            }

            profile = new IndividualProfile(GuidGenerator.Create(), userId, firstName, lastName);
            appliedFields.Add(IndividualProfileConstants.AppliedFields.FirstName);
            appliedFields.Add(IndividualProfileConstants.AppliedFields.LastName);
        }

        appliedFields.AddRange(profile.ApplyResumeDataIfMissing(import.Headline, import.Location, import.Summary));
        appliedFields.AddRange(profile.MergeDetails(GuidGenerator, import.Details));

        if (isNew)
        {
            await _iIndividualProfileRepository.InsertAsync(profile, cancellationToken: cancellationToken);
        }
        else if (appliedFields.Count > 0)
        {
            await _iIndividualProfileRepository.UpdateAsync(profile, cancellationToken: cancellationToken);
        }

        return appliedFields;
    }

    private static bool TrySplitFullName(string? fullName, out string firstName, out string lastName)
    {
        var parts = (fullName ?? string.Empty).Split(
            NameSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        firstName = parts.FirstOrDefault() ?? string.Empty;
        lastName = string.Join(NameSeparator, parts.Skip(1));

        return parts.Length >= 2
               && firstName.Length <= IndividualProfileConstants.FirstNameMaxLength
               && lastName.Length <= IndividualProfileConstants.LastNameMaxLength;
    }
}
