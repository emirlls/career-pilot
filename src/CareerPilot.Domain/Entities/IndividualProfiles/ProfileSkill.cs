using System;
using CareerPilot.Constants;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace CareerPilot.Entities.IndividualProfiles;

public class ProfileSkill : Entity<Guid>
{
    public Guid IndividualProfileId { get; private set; }
    public string Name { get; private set; } = default!;

    protected ProfileSkill()
    {
    }

    internal ProfileSkill(Guid id, Guid individualProfileId, string name) : base(id)
    {
        IndividualProfileId = individualProfileId;
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), IndividualProfileConstants.SkillNameMaxLength).Trim();
    }
}
