using System;
using CareerPilot.Constants;
using CareerPilot.Extensions;
using CareerPilot.Models.IndividualProfiles;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace CareerPilot.Entities.IndividualProfiles;

public class ProfileCertification : Entity<Guid>
{
    public Guid IndividualProfileId { get; private set; }
    public string Name { get; private set; } = default!;
    public string? Issuer { get; private set; }
    public string? IssueDate { get; private set; }

    protected ProfileCertification()
    {
    }

    internal ProfileCertification(Guid id, Guid individualProfileId, ProfileCertificationData data) : base(id)
    {
        IndividualProfileId = individualProfileId;
        Name = Check.NotNullOrWhiteSpace(data.Name, nameof(data.Name), IndividualProfileConstants.CertificationNameMaxLength).Trim();
        Issuer = Check.Length(data.Issuer.TrimToNull(), nameof(data.Issuer), IndividualProfileConstants.CertificationIssuerMaxLength);
        IssueDate = Check.Length(data.IssueDate.TrimToNull(), nameof(data.IssueDate), IndividualProfileConstants.DateMaxLength);
    }
}
