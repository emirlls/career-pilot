using CareerPilot.Dtos.Profiles;
using CareerPilot.Entities.Profiles;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.Individuals;

public sealed class IndividualProfileMapper : ITransientDependency
{
    public IndividualProfileDto ToDto(IndividualProfile profile) => new(
        profile.UserId,
        profile.FirstName,
        profile.LastName,
        profile.Headline,
        profile.Location,
        profile.Summary,
        profile.CareerGoal,
        profile.WorkPreference);
}
