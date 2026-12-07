using CareerPilot.Constants;
using CareerPilot.Dtos.Profiles;
using CareerPilot.Entities.Profiles;
using CareerPilot.Profiles.Individuals;
using CareerPilot.Repositories.Profiles;
using CareerPilot.Services.Profiles;
using Volo.Abp;
using Volo.Abp.Users;

namespace CareerPilot.Services.Profiles;

public class IndividualProfileAppService : CareerPilotAppService, IIndividualProfileAppService
{
    private readonly IIndividualProfileRepository individualProfileRepository;
    private readonly IndividualProfileMapper individualProfileMapper;

    public IndividualProfileAppService(
        IIndividualProfileRepository individualProfileRepository,
        IndividualProfileMapper profileMapper)
    {
        this.individualProfileRepository = individualProfileRepository;
        individualProfileMapper = profileMapper;
    }

    public async Task<IndividualProfileDto> GetMineAsync(CancellationToken cancellationToken = default)
    {
        var profile = await individualProfileRepository.FindByUserIdAsync(CurrentUser.GetId(), cancellationToken);
        if (profile is null)
        {
            throw new BusinessException(ExceptionCodes.Profile.NotFound);
        }
        return individualProfileMapper.ToDto(profile);
    }

    public async Task<IndividualProfileDto> UpdateMineAsync(UpdateIndividualProfileDto input,
        CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var profile = await individualProfileRepository.FindByUserIdAsync(userId, cancellationToken);
        if (profile is null)
        {
            profile = new IndividualProfile(GuidGenerator.Create(), userId, input.FirstName, input.LastName);
            profile.Update(input.FirstName, input.LastName, input.Headline, input.Location, input.Summary, input.CareerGoal, input.WorkPreference);
            await individualProfileRepository.InsertAsync(profile, autoSave: true, cancellationToken);
        }
        else
        {
            profile.Update(input.FirstName, input.LastName, input.Headline, input.Location, input.Summary, input.CareerGoal, input.WorkPreference);
            await individualProfileRepository.UpdateAsync(profile, autoSave: true, cancellationToken);
        }
        return individualProfileMapper.ToDto(profile);
    }
}
