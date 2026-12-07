using CareerPilot.Constants;
using CareerPilot.Dtos.Profiles;
using CareerPilot.Entities.Profiles;
using CareerPilot.Permissions;
using CareerPilot.Profiles.Individuals;
using CareerPilot.Repositories.Profiles;
using CareerPilot.Services.Profiles;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Users;

namespace CareerPilot.Services.Profiles;

[Authorize]
public sealed class IndividualProfileAppService : CareerPilotAppService, IIndividualProfileAppService
{
    private readonly IIndividualProfileRepository _profiles;
    private readonly IndividualProfileMapper _profileMapper;

    public IndividualProfileAppService(
        IIndividualProfileRepository profiles,
        IndividualProfileMapper profileMapper)
    {
        _profiles = profiles;
        _profileMapper = profileMapper;
    }

    [Authorize(CareerPilotPermissions.Profiles.Read)]
    public async Task<IndividualProfileDto> GetMineAsync(CancellationToken cancellationToken = default)
    {
        var profile = await _profiles.FindByUserIdAsync(CurrentUser.GetId(), cancellationToken);
        if (profile is null)
        {
            throw new BusinessException(ExceptionCodes.Profile.NotFound);
        }
        return _profileMapper.ToDto(profile);
    }

    [Authorize(CareerPilotPermissions.Profiles.Update)]
    public async Task<IndividualProfileDto> UpdateMineAsync(UpdateIndividualProfileDto input,
        CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var profile = await _profiles.FindByUserIdAsync(userId, cancellationToken);
        if (profile is null)
        {
            profile = new IndividualProfile(GuidGenerator.Create(), userId, input.FirstName, input.LastName);
            profile.Update(input.FirstName, input.LastName, input.Location, input.Summary, input.CareerGoal, input.WorkPreference);
            await _profiles.InsertAsync(profile, autoSave: true, cancellationToken);
        }
        else
        {
            profile.Update(input.FirstName, input.LastName, input.Location, input.Summary, input.CareerGoal, input.WorkPreference);
            await _profiles.UpdateAsync(profile, autoSave: true, cancellationToken);
        }
        return _profileMapper.ToDto(profile);
    }
}
