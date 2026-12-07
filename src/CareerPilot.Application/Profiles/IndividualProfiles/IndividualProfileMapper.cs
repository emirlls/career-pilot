using CareerPilot.Dtos.IndividualProfiles;
using CareerPilot.Entities.IndividualProfiles;
using Volo.Abp.DependencyInjection;

namespace CareerPilot.Profiles.IndividualProfiles;

public class IndividualProfileMapper : ITransientDependency
{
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
            profile.WorkPreference
        );
    }
}
