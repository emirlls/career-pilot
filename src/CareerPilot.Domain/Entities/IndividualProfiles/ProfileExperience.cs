using System;
using CareerPilot.Constants;
using CareerPilot.Extensions;
using CareerPilot.Models.IndividualProfiles;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace CareerPilot.Entities.IndividualProfiles;

public class ProfileExperience : Entity<Guid>
{
    public Guid IndividualProfileId { get; private set; }
    public string Company { get; private set; } = default!;
    public string Title { get; private set; } = default!;
    public string? StartDate { get; private set; }
    public string? EndDate { get; private set; }
    public bool IsCurrent { get; private set; }
    public string? Description { get; private set; }

    protected ProfileExperience()
    {
    }

    internal ProfileExperience(Guid id, Guid individualProfileId, ProfileExperienceData data) : base(id)
    {
        IndividualProfileId = individualProfileId;
        Company = Check.NotNullOrWhiteSpace(data.Company, nameof(data.Company), IndividualProfileConstants.CompanyMaxLength).Trim();
        Title = Check.NotNullOrWhiteSpace(data.Title, nameof(data.Title), IndividualProfileConstants.TitleMaxLength).Trim();
        StartDate = Check.Length(data.StartDate.TrimToNull(), nameof(data.StartDate), IndividualProfileConstants.DateMaxLength);
        IsCurrent = data.IsCurrent;
        EndDate = data.IsCurrent ? null : Check.Length(data.EndDate.TrimToNull(), nameof(data.EndDate), IndividualProfileConstants.DateMaxLength);
        Description = Check.Length(data.Description.TrimToNull(), nameof(data.Description), IndividualProfileConstants.ExperienceDescriptionMaxLength);
    }
}
