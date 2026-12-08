using System;
using CareerPilot.Constants;
using CareerPilot.Extensions;
using CareerPilot.Models.IndividualProfiles;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace CareerPilot.Entities.IndividualProfiles;

public class ProfileLanguage : Entity<Guid>
{
    public Guid IndividualProfileId { get; private set; }
    public string Name { get; private set; } = default!;
    public string? Level { get; private set; }

    protected ProfileLanguage()
    {
    }

    internal ProfileLanguage(Guid id, Guid individualProfileId, ProfileLanguageData data) : base(id)
    {
        IndividualProfileId = individualProfileId;
        Name = Check.NotNullOrWhiteSpace(data.Name, nameof(data.Name), IndividualProfileConstants.LanguageNameMaxLength).Trim();
        Level = Check.Length(data.Level.TrimToNull(), nameof(data.Level), IndividualProfileConstants.LanguageLevelMaxLength);
    }
}
