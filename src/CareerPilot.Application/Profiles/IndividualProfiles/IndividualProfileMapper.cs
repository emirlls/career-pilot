using System.Collections.Generic;
using System.Linq;
using CareerPilot.Dtos.IndividualProfiles;
using CareerPilot.Entities.IndividualProfiles;
using CareerPilot.Enums;
using CareerPilot.Extensions;
using CareerPilot.Models.IndividualProfiles;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.IndividualProfiles;

public class IndividualProfileMapper : ITransientDependency
{
    /// <param name="profile">Loaded with its details; sections that were not loaded are returned empty.</param>
    public IndividualProfileDto ToDto(IndividualProfile profile)
    {
        return new IndividualProfileDto(
            profile.UserId,
            profile.FirstName,
            profile.LastName,
            profile.Headline,
            profile.Location,
            profile.Summary,
            profile.CareerGoal,
            profile.Experiences
                .OrderByDescending(e => e.IsCurrent)
                .ThenByDescending(e => e.StartDate)
                .Select(e => new ProfileExperienceDto(e.Company, e.Title, e.StartDate, e.EndDate, e.IsCurrent, e.Description))
                .ToList(),
            profile.Education
                .OrderByDescending(e => e.StartDate)
                .Select(e => new ProfileEducationDto(e.Institution, e.Degree, e.Field, e.StartDate, e.EndDate))
                .ToList(),
            profile.Skills.Select(s => s.Name).OrderBy(name => name).ToList(),
            profile.Languages.Select(l => new ProfileLanguageDto(l.Name, l.Level)).OrderBy(l => l.Name).ToList(),
            profile.Certifications
                .OrderByDescending(c => c.IssueDate)
                .Select(c => new ProfileCertificationDto(c.Name, c.Issuer, c.IssueDate))
                .ToList(),
            JsonListSerializer.Deserialize<string>(profile.TargetPositionsJson),
            JsonListSerializer.Deserialize<string>(profile.PreferredLocationsJson),
            JsonListSerializer.Deserialize<JobWorkMode>(profile.WorkModesJson),
            JsonListSerializer.Deserialize<EmploymentType>(profile.EmploymentTypesJson)
        );
    }

    public ProfileDetailsData ToDetailsData(IndividualProfileDetailsUpdateDto input)
    {
        return new ProfileDetailsData(
            input.Experiences.Select(e => new ProfileExperienceData(e.Company, e.Title, e.StartDate, e.EndDate, e.IsCurrent, e.Description)).ToList(),
            input.Education.Select(e => new ProfileEducationData(e.Institution, e.Degree, e.Field, e.StartDate, e.EndDate)).ToList(),
            input.Skills,
            input.Languages.Select(l => new ProfileLanguageData(l.Name, l.Level)).ToList(),
            input.Certifications.Select(c => new ProfileCertificationData(c.Name, c.Issuer, c.IssueDate)).ToList()
        );
    }
}
