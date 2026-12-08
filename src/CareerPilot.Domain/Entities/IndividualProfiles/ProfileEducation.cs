using System;
using CareerPilot.Constants;
using CareerPilot.Extensions;
using CareerPilot.Models.IndividualProfiles;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace CareerPilot.Entities.IndividualProfiles;

public class ProfileEducation : Entity<Guid>
{
    public Guid IndividualProfileId { get; private set; }
    public string Institution { get; private set; } = default!;
    public string? Degree { get; private set; }
    public string? Field { get; private set; }
    public string? StartDate { get; private set; }
    public string? EndDate { get; private set; }

    protected ProfileEducation()
    {
    }

    internal ProfileEducation(Guid id, Guid individualProfileId, ProfileEducationData data) : base(id)
    {
        IndividualProfileId = individualProfileId;
        Institution = Check.NotNullOrWhiteSpace(data.Institution, nameof(data.Institution), IndividualProfileConstants.InstitutionMaxLength).Trim();
        Degree = Check.Length(data.Degree.TrimToNull(), nameof(data.Degree), IndividualProfileConstants.DegreeMaxLength);
        Field = Check.Length(data.Field.TrimToNull(), nameof(data.Field), IndividualProfileConstants.FieldMaxLength);
        StartDate = Check.Length(data.StartDate.TrimToNull(), nameof(data.StartDate), IndividualProfileConstants.DateMaxLength);
        EndDate = Check.Length(data.EndDate.TrimToNull(), nameof(data.EndDate), IndividualProfileConstants.DateMaxLength);
    }
}
